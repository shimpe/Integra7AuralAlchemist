using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using Integra7AuralAlchemist.Models.Data;
using Integra7AuralAlchemist.Models.Services;

namespace Integra7AuralAlchemist.Views;

public partial class PresetSelector : UserControl
{
    // add an argument "SearchText" to the user control
    public static readonly StyledProperty<string> SearchTextProperty =
        AvaloniaProperty.Register<PresetSelector, string>(nameof(SearchText));

    public static readonly StyledProperty<bool> ShowUnloadedSrxPresetsProperty =
        AvaloniaProperty.Register<PresetSelector, bool>(nameof(ShowUnloadedSrxPresets));

    // add an argument "Presets" to the user control
    public static readonly StyledProperty<ReadOnlyObservableCollection<Integra7Preset>> PresetsProperty =
        AvaloniaProperty.Register<PresetSelector, ReadOnlyObservableCollection<Integra7Preset>>(nameof(Presets));

    // add an argument "SelectedPreset" to the user control
    public static readonly StyledProperty<Integra7Preset> SelectedPresetProperty =
        AvaloniaProperty.Register<PresetSelector, Integra7Preset>(nameof(SelectedPreset));

    public PresetSelector()
    {
        InitializeComponent();
    }

    public static Comparison<object> KindSortAscending => CreateStringComparison(preset => preset?.InternalUserDefinedStr);
    public static Comparison<object> KindSortDescending => CreateStringComparison(preset => preset?.InternalUserDefinedStr, true);
    public static Comparison<object> ToneTypeSortAscending => CreateStringComparison(preset => preset?.ToneTypeStr);
    public static Comparison<object> ToneTypeSortDescending => CreateStringComparison(preset => preset?.ToneTypeStr, true);
    public static Comparison<object> ToneBankSortAscending => CreateStringComparison(preset => preset?.ToneBankStr);
    public static Comparison<object> ToneBankSortDescending => CreateStringComparison(preset => preset?.ToneBankStr, true);
    public static Comparison<object> ToneNameSortAscending => CreateStringComparison(preset => preset?.Name);
    public static Comparison<object> ToneNameSortDescending => CreateStringComparison(preset => preset?.Name, true);
    public static Comparison<object> CategorySortAscending => CreateStringComparison(preset => preset?.CategoryStr);
    public static Comparison<object> CategorySortDescending => CreateStringComparison(preset => preset?.CategoryStr, true);

    private static Comparison<object> CreateStringComparison(Func<Integra7Preset?, string?> valueSelector, bool descending = false) =>
        (left, right) => StringComparer.CurrentCultureIgnoreCase.Compare(
            valueSelector((descending ? right : left) as Integra7Preset),
            valueSelector((descending ? left : right) as Integra7Preset));

    public string SearchText
    {
        get => GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    public bool ShowUnloadedSrxPresets
    {
        get => GetValue(ShowUnloadedSrxPresetsProperty);
        set => SetValue(ShowUnloadedSrxPresetsProperty, value);
    }

    public ReadOnlyObservableCollection<Integra7Preset> Presets
    {
        get => GetValue(PresetsProperty);
        set => SetValue(PresetsProperty, value);
    }

    public Integra7Preset SelectedPreset
    {
        get => (Integra7Preset)GetValue(SelectedPresetProperty);
        set => SetValue(SelectedPresetProperty, value);
    }

    /// <summary>Reports the selected preset, and only the preset. This control used to publish the row
    /// index alongside it; nothing may reintroduce that. The rows here are a filtered, re-sorted view of
    /// the preset list, so a row index is an index into a subset -- and the one caller that consumed it
    /// used it as a user memory slot number, which meant a non-empty search box made Save User Tone
    /// overwrite a different saved sound. See <c>UserToneSlots</c> for how that number is derived now.</summary>
    public void PresetTreeDataGrid_SelectionChanged(object? sender, TreeDataGridSelectionChangedEventArgs args)
    {
        if (sender is TreeDataGrid { RowSelection.SelectedItem: Integra7Preset preset }) SelectedPreset = preset;
    }

    /// <summary>Keep the selected preset visible. Reacting to the property *change* (rather than to the
    /// CLR setter) is what makes this work when the values arrive through bindings — switching part tabs
    /// rebinds Presets/SelectedPreset via SetValue, which never runs the CLR setter.</summary>
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        if (change.Property == PresetsProperty)
        {
            if (change.OldValue is INotifyCollectionChanged oldPresets)
                oldPresets.CollectionChanged -= Presets_CollectionChanged;
            if (change.NewValue is INotifyCollectionChanged newPresets)
                newPresets.CollectionChanged += Presets_CollectionChanged;
        }

        if (change.Property == SelectedPresetProperty || change.Property == PresetsProperty)
            ScrollToSelected();
    }

    private void Presets_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (SelectedPreset is not { } selected) return;
        if ((e.Action == NotifyCollectionChangedAction.Reset && Presets?.Contains(selected) == true) ||
            e.NewItems?.Contains(selected) == true)
            ScrollToSelected();
    }

    protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
    {
        base.OnAttachedToVisualTree(e);
        LoadedSrxState.Default.Changed += LoadedSrxState_Changed;
        RefreshPresetLoadedState();
        // The template may only be realized after the bindings have already delivered their values.
        ScrollToSelected();
    }

    protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
    {
        LoadedSrxState.Default.Changed -= LoadedSrxState_Changed;
        base.OnDetachedFromVisualTree(e);
    }

    private void LoadedSrxState_Changed()
    {
        Dispatcher.UIThread.Post(RefreshPresetLoadedState);
    }

    private void RefreshPresetLoadedState()
    {
        if (Presets is not { } presets) return;
        foreach (var preset in presets) preset.NotifyLoadedSrxStateChanged();
    }

    private void ScrollToSelected()
    {
        // Deferred: the TreeDataGrid can only scroll to a row once it has been measured and its rows exist.
        Dispatcher.UIThread.Post(() =>
        {
            var selected = SelectedPreset;
            var presets = Presets;
            // Resolve by identity rather than retaining a previously displayed index: the list is filtered
            // (search text, unloaded SRX banks) and re-sorted. The selection can also be filtered out of
            // the visible list entirely while remaining the selected preset — nothing to scroll to then.
            var selection = PresetTreeDataGrid.RowSelection;
            if (selected is null || presets is null || !presets.Contains(selected))
            {
                selection?.Clear();
                return;
            }

            var index = presets.IndexOf(selected);
            if (index < 0) return;
            // Header sorting changes row order without changing the preset collection's model index.
            var rowIndex = PresetTreeDataGrid.Source?.Rows.ModelIndexToRowIndex(new IndexPath(index)) ?? -1;
            if (rowIndex < 0) return;
            // Selection is keyed by source-data index; scrolling is keyed by displayed-row index.
            selection?.Select(index);
            PresetTreeDataGrid.RowsPresenter?.BringIntoView(rowIndex);
        }, DispatcherPriority.Loaded);
    }
}