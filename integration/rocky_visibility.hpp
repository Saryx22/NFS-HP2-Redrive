#pragma once

// Standalone Redrive 1.2 layout check. Compute once when loading the track.
namespace redrive {
constexpr bool rocky_layout(int track, int sections, int zones, int lowest_section) {
    return (track == 23 || track == 26) && sections == 97 &&
           zones == 49 && lowest_section >= 99;
}

// Use the result for BOTH section selection and far-copy suppression.
constexpr bool use_global_pass(bool global_requested, bool rocky,
                               bool current_zone_has_sections) {
    return global_requested && !(rocky && current_zone_has_sections);
}
}
