using Integra7AuralAlchemist.Models.Data;
using Integra7AuralAlchemist.Models.Services;
using Integra7AuralAlchemist.ViewModels;

namespace Tests;

[TestFixture]
public class PresetFilterTests
{
    [Test]
    public void Unloaded_srx_presets_are_hidden_by_default()
    {
        var filter = FilterProvider.PresetFilter("", 0, 0, 0, 0);

        Assert.That(filter(Preset("SRX07", "Bright Pad")), Is.False);
    }

    [Test]
    public void Enabling_unloaded_srx_includes_matches_in_search()
    {
        var filter = FilterProvider.PresetFilter("bright pad", 0, 0, 0, 0, includeUnloadedSrx: true);

        Assert.That(filter(Preset("SRX07", "Bright Pad")), Is.True);
        Assert.That(filter(Preset("SRX07", "Warm Strings")), Is.False);
    }

    [Test]
    public void Enabling_unloaded_srx_does_not_unhide_other_unloaded_banks()
    {
        var filter = FilterProvider.PresetFilter("", 0, 0, 0, 0, includeUnloadedSrx: true);

        Assert.That(filter(Preset("ExSN1", "Acoustic Piano")), Is.False);
        Assert.That(filter(Preset("PRST", "Grand Piano")), Is.True);
    }

    [Test]
    public void Preset_marks_only_unloaded_srx_banks_as_unloaded()
    {
        var state = LoadedSrxState.Default;
        state.SetFromSlots(7, 0, 0, 0);

        try
        {
            Assert.That(Preset("SRX07", "Loaded board").IsUnloadedSrx, Is.False);
            Assert.That(Preset("SRX08", "Unloaded board").IsUnloadedSrx, Is.True);
            Assert.That(Preset("PRST", "Preset bank").IsUnloadedSrx, Is.False);
        }
        finally
        {
            state.SetFromSlots(0, 0, 0, 0);
        }
    }

    private static Integra7Preset Preset(string bank, string name) =>
        new(1, "INT", "PCMS", bank, 1, name, 0, 0, 1, "Ac.Piano");
}