# Redrive 1.2 / HP2 PC port 0.20. Write corrected files to a NEW directory.
param([Parameter(Mandatory=$true)][string]$Tracks,[Parameter(Mandatory=$true)][string]$Output)
$ErrorActionPreference='Stop'
$files=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'changes.json') -Raw | ConvertFrom-Json
$Tracks=(Resolve-Path -LiteralPath $Tracks).Path
if(Test-Path -LiteralPath $Output){throw 'Choose a new output directory.'}
if($files.Count -ne 18){throw 'Unexpected file count'}
$ready=@{}
foreach($item in $files){
 if($item.file -notmatch '^TEX[146][1-6]LOCATION\.tex$' -or $ready.ContainsKey($item.file)){throw 'Invalid entry'}
 $src=Join-Path $Tracks $item.file
 if((Get-FileHash -LiteralPath $src -Algorithm SHA1).Hash -ne $item.from){throw "Expected Redrive 1.2: $src"}
 $buf=[IO.File]::ReadAllBytes($src)
 foreach($edit in $item.edits){
  $at=[int]$edit[0]
  $count=[int]($edit[1].Length/2)
  if($count -notin 1,4 -or $edit[2] -ne ('00'*$count) -or [BitConverter]::ToString($buf,$at,$count).Replace('-','') -ne $edit[1]){throw "Bad edit at $at"}
  [Array]::Clear($buf,$at,$count)
 }
 $sha=[Security.Cryptography.SHA1]::Create()
 try {if([BitConverter]::ToString($sha.ComputeHash($buf)).Replace('-','') -ne $item.to){throw "Unexpected result for $src"}} finally {$sha.Dispose()}
 $ready[$item.file]=$buf
}
$folder=(New-Item -ItemType Directory -Path $Output).FullName
foreach($item in $files){
 $dst=Join-Path $folder $item.file
 [IO.File]::WriteAllBytes($dst,$ready[$item.file])
 if((Get-FileHash -LiteralPath $dst -Algorithm SHA1).Hash -ne $item.to){throw $dst}
}
"Verified $($ready.Count) corrected files in $folder"
