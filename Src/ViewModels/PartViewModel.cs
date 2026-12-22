using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;
using DynamicData;
using DynamicData.Binding;
using Integra7AuralAlchemist.Models.Data;
using Integra7AuralAlchemist.Models.Domain;
using Integra7AuralAlchemist.Models.Services;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using Serilog;

namespace Integra7AuralAlchemist.ViewModels;

public partial class PartViewModel : ViewModelBase
{
    private readonly IIntegra7Api _i7Api;
    private readonly Integra7Parameters _i7parameters;

    private readonly List<Integra7Preset> _i7presets;
    private readonly Integra7StartAddresses _i7startAddresses;
    private readonly MainWindowViewModel _mwvm;

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMDrumKitCommon2Parameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMDrumKitCommonMFXParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMDrumKitCommonParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMDrumKitCompEQParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMSynthToneCommon2Parameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMSynthToneCommonMFXParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMSynthToneCommonParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _PCMSynthTonePMTParameters = new([]);
    private readonly ReadOnlyObservableCollection<Integra7Preset> _presets = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _setupParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNAcousticToneCommonMFXParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNAcousticToneCommonParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNDrumKitCommonMFXParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNDrumKitCommonParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNDrumKitCompEQParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNSynthToneCommonMFXParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _SNSynthToneCommonParameters = new([]);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMDrumKitCommon2Parameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMDrumKitCommonMFXParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMDrumKitCommonParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMDrumKitCompEQParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMSynthToneCommon2Parameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMSynthToneCommonMFXParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMSynthToneCommonParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCachePCMSynthTonePMTParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<Integra7Preset, int> _sourceCachePresets = new(x => x.Id);


    private readonly SourceCache<FullyQualifiedParameter, string>
        _sourceCacheSetupParameters = new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNAcousticToneCommonMFXParameters =
        new(x => x.ParSpec.Path);


    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNAcousticToneCommonParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNDrumKitCommonMFXParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNDrumKitCommonParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNDrumKitCompEQParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNSynthToneCommonMFXParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSNSynthToneCommonParameters =
        new(x => x.ParSpec.Path);

    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetCommonChorusParameters =
        new(x => x.ParSpec.Path);

    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetCommonMasterEQParameters =
        new(x => x.ParSpec.Path);

    private readonly SourceCache<FullyQualifiedParameter, string>
        _sourceCacheStudioSetCommonMotionalSurroundParameters = new(x => x.ParSpec.Path);

    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetCommonParameters =
        new(x => x.ParSpec.Path);

    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetCommonReverbParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetMidiParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetPartEQParameters =
        new(x => x.ParSpec.Path);

    //
    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheStudioSetPartParameters =
        new(x => x.ParSpec.Path);

    private readonly SourceCache<FullyQualifiedParameter, string> _sourceCacheSystem = new(x => x.ParSpec.Path);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetCommonChorusParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetCommonMasterEQParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetCommonMotionalSurroundParameters =
        new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetCommonParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetCommonReverbParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetMidiParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _StudioSetPartEQParameters = new([]);

    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _studioSetPartParameters = new([]);
    private readonly ReadOnlyObservableCollection<FullyQualifiedParameter> _systemParameters = new([]);
    private IDisposable? _cleanupMidiParams;
    private IDisposable? _cleanupMotionalSurround;
    private IDisposable? _cleanupPCMDrumKitCommon2Params;
    private IDisposable? _cleanupPCMDrumKitCommonMFXParams;

    private IDisposable? _cleanupPCMDrumKitCommonParams;
    private IDisposable? _cleanupPCMDrumKitCompEQParametersParams;
    private IDisposable? _cleanupPCMSynthToneCommon2Params;
    private IDisposable? _cleanupPCMSynthToneCommonMFXParams;

    private IDisposable? _cleanupPCMSynthToneCommonParams;
    private IDisposable? _cleanupPCMSynthTonePMTParametersParams;

    private IDisposable? _cleanupPresets;

    private IDisposable? _cleanupSetup;
    private IDisposable? _cleanupSNAcousticToneCommonMFXParams;

    private IDisposable? _cleanupSNAcousticToneCommonParams;
    private IDisposable? _cleanupSNDrumKitCommonMFXParams;

    private IDisposable? _cleanupSNDrumKitCommonParams;
    private IDisposable? _cleanupSNDrumKitCompEQParametersParams;
    private IDisposable? _cleanupSNSynthToneCommonMFXParams;

    private IDisposable? _cleanupSNSynthToneCommonParams;
    [Reactive] private SNSynthToneEditorViewModel? _sNSynthToneEditor;
    [Reactive] private SNAcousticToneEditorViewModel? _sNAcousticToneEditor;
    [Reactive] private PCMSynthToneEditorViewModel? _pcmSynthToneEditor;
    [Reactive] private PCMDrumKitEditorViewModel? _pcmDrumKitEditor;
    [Reactive] private SNDrumKitEditorViewModel? _sNDrumKitEditor;
    [Reactive] private StudioSetPartEditorViewModel? _studioSetPartEditor;
    [Reactive] private StudioSetPartEqEditorViewModel? _studioSetPartEqEditor;
    [Reactive] private StudioSetEffectEditorViewModel? _studioSetChorusEditor;
    [Reactive] private StudioSetEffectEditorViewModel? _studioSetReverbEditor;
    [Reactive] private StudioSetMasterEqEditorViewModel? _studioSetMasterEqEditor;
    [Reactive] private StudioSetCommonEditorViewModel? _studioSetCommonEditor;
    [Reactive] private SystemEditorViewModel? _systemEditor;
    private IDisposable? _cleanupStudioSetChorus;
    private IDisposable? _cleanupStudioSetCommon;
    private IDisposable? _cleanupStudioSetMasterEQ;
    private IDisposable? _cleanupStudioSetPartEQParams;
    private IDisposable? _cleanupStudioSetPartParams;
    private IDisposable? _cleanupStudioSetReverb;
    private IDisposable? _cleanupSystem;
    private Integra7Domain _i7domain;
    private ViewModelBase _parent;

    //

    //
    [Reactive] private string _searchSystem = "";

    [Reactive] private string _searchTextPCMDrumKitCommon = "";
    [Reactive] private string _searchTextPCMDrumKitCommon2 = "";
    [Reactive] private string _searchTextPCMDrumKitCommonMFX = "";
    [Reactive] private string _searchTextPCMDrumKitCompEQ = "";

    [Reactive] private string _searchTextPCMSynthToneCommon = "";
    [Reactive] private string _searchTextPCMSynthToneCommon2 = "";
    [Reactive] private string _searchTextPCMSynthToneCommonMFX = "";
    [Reactive] private string _searchTextPCMSynthTonePMT = "";

    [Reactive] private string _searchTextPreset = "";
    [Reactive] private bool _showUnloadedSrxPresets;

    [Reactive] private string _searchTextSetup = "";

    [Reactive] private string _searchTextSNAcousticToneCommon = "";
    [Reactive] private string _searchTextSNAcousticToneCommonMFX = "";

    [Reactive] private string _searchTextSNDrumKitCommon = "";
    [Reactive] private string _searchTextSNDrumKitCommonMFX = "";
    [Reactive] private string _searchTextSNDrumKitCompEQ = "";

    [Reactive] private string _searchTextSNSynthToneCommon = "";
    [Reactive] private string _searchTextSNSynthToneCommonMFX = "";
    [Reactive] private string _searchTextStudioSetCommon = "";
    [Reactive] private string _searchTextStudioSetCommonChorus = "";
    [Reactive] private string _searchTextStudioSetCommonMasterEQ = "";
    [Reactive] private string _searchTextStudioSetCommonMotionalSurround = "";
    [Reactive] private string _searchTextStudioSetCommonReverb = "";
    [Reactive] private string _searchTextStudioSetMidi = "";
    [Reactive] private string _searchTextStudioSetPart = "";
    [Reactive] private string _searchTextStudioSetPartEQ = "";

    // Stable key (the tone type) of the part's tone-section tab to select. When the tone type changes
    // this changes too, and TabControlBehaviors.SelectTabByTag selects the tab whose Tag matches
    // (Avalonia #16879 workaround, see ResyncPartAsync). Same-type changes leave it unchanged, so the
    // user's current tab is kept.
    [Reactive] private string _toneTabKey = "";

    // The same idea for the common tab's own tab strip: the friendly Chorus / Reverb / Master EQ
    // editors set this to open their raw grid under "Advanced".
    [Reactive] private string _commonTabKey = "";

    // Selected partial in the raw "Advanced — Partials" SN-S tab. The friendly editor's
    // "Advanced … parameters…" links set this so the advanced view opens on the same partial.
    [Reactive] private int _advancedPartialIndex;
    private Integra7Preset? _selectedPreset;

    /// <summary>Where this part is in its load lifecycle, and what to do about each request that
    /// touches it. See <see cref="PartLoadState"/>.</summary>
    private readonly PartLoadState _load = new();

    /// <summary>The running load, so concurrent callers await one load rather than starting three.</summary>
    private Task? _loadTask;

    /// <summary>Cancels a load that is reading a tone the device is about to drop.</summary>
    private CancellationTokenSource? _loadCts;

    /// <summary>The reload owed after a preset change, so a caller arriving during the settle delay
    /// waits for it instead of racing ahead with a read the device is not ready to answer.</summary>
    private Task? _reloadTask;

    /// <summary>How long to let the device load a patch before reading it back.</summary>
    private const int PresetSettleMilliseconds = 250;

    //

    //


    public PartViewModel(ViewModelBase parent, byte zeroBasedPartNo, Integra7StartAddresses i7startAddr,
        Integra7Parameters i7par, IIntegra7Api i7, Integra7Domain i7dom,
        List<Integra7Preset> i7presets,
        bool commonTab = false)
    {
        _parent = parent;
        _mwvm = (MainWindowViewModel)parent;
        PartNo = zeroBasedPartNo;
        _i7startAddresses = i7startAddr;
        _i7parameters = i7par;
        _i7Api = i7;
        _i7domain = i7dom;
        _i7presets = i7presets;
        IsCommonTab = commonTab;
        _selectedPreset = null;

        _sourceCachePresets.AddOrUpdate(i7presets);
        // InitializeParameterSourceCachesAsync(); // call outside constructor

        if (!commonTab)
        {
            var parFilterPreset = this.WhenAnyValue(
                    x => x.SearchTextPreset,
                    x => x._mwvm.SrxSlot1,
                    x => x._mwvm.SrxSlot2,
                    x => x._mwvm.SrxSlot3,
                    x => x._mwvm.SrxSlot4,
                    x => x.ShowUnloadedSrxPresets)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(properties =>
                {
                    return FilterProvider.PresetFilter(
                        properties.Property1,
                        properties.Property2,
                        properties.Property3,
                        properties.Property4,
                        properties.Property5,
                        properties.Property6);
                });
            var parFilterStudioSetMidiParameters = this.WhenAnyValue(x => x.SearchTextStudioSetMidi)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterStudioSetPartParameters = this.WhenAnyValue(x => x.SearchTextStudioSetPart)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterStudioSetPartEQParameters = this.WhenAnyValue(x => x.SearchTextStudioSetPartEQ)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMSynthToneCommonParameters = this.WhenAnyValue(x => x.SearchTextPCMSynthToneCommon)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMSynthToneCommon2Parameters = this.WhenAnyValue(x => x.SearchTextPCMSynthToneCommon2)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMSynthToneCommonMFXParameters = this.WhenAnyValue(x => x.SearchTextPCMSynthToneCommonMFX)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMSynthTonePMTParameters = this.WhenAnyValue(x => x.SearchTextPCMSynthTonePMT)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterPCMDrumKitCommonParameters = this.WhenAnyValue(x => x.SearchTextPCMDrumKitCommon)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMDrumKitCommon2Parameters = this.WhenAnyValue(x => x.SearchTextPCMDrumKitCommon2)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMDrumKitCommonMFXParameters = this.WhenAnyValue(x => x.SearchTextPCMDrumKitCommonMFX)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterPCMDrumKitCompEQParameters = this.WhenAnyValue(x => x.SearchTextPCMDrumKitCompEQ)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterSNSynthToneCommonParameters = this.WhenAnyValue(x => x.SearchTextSNSynthToneCommon)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterSNSynthToneCommonMFXParameters = this.WhenAnyValue(x => x.SearchTextSNSynthToneCommonMFX)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterSNAcousticToneCommonParameters = this.WhenAnyValue(x => x.SearchTextSNAcousticToneCommon)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterSNAcousticToneCommonMFXParameters = this.WhenAnyValue(x => x.SearchTextSNAcousticToneCommonMFX)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterSNDrumKitCommonParameters = this.WhenAnyValue(x => x.SearchTextSNDrumKitCommon)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterSNDrumKitCommonMFXParameters = this.WhenAnyValue(x => x.SearchTextSNDrumKitCommonMFX)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);
            var parFilterSNDrumKitCompEQParameters = this.WhenAnyValue(x => x.SearchTextSNDrumKitCompEQ)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);


            _cleanupPresets = _sourceCachePresets.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPreset)
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _presets,
                    SortExpressionComparer<Integra7Preset>.Ascending(t => t.Id))
                .DisposeMany()
                .Subscribe();
            _cleanupMidiParams = _sourceCacheStudioSetMidiParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetMidiParameters)
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetMidiParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupStudioSetPartParams = _sourceCacheStudioSetPartParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetPartParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheStudioSetPartParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheStudioSetPartParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetPartParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupStudioSetPartEQParams = _sourceCacheStudioSetPartEQParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetPartEQParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheStudioSetPartEQParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheStudioSetPartEQParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _StudioSetPartEQParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMSynthToneCommonParams = _sourceCachePCMSynthToneCommonParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMSynthToneCommonParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMSynthToneCommonParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMSynthToneCommonParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMSynthToneCommonParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMSynthToneCommon2Params = _sourceCachePCMSynthToneCommon2Parameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMSynthToneCommon2Parameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMSynthToneCommon2Parameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMSynthToneCommon2Parameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMSynthToneCommon2Parameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMSynthToneCommonMFXParams = _sourceCachePCMSynthToneCommonMFXParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMSynthToneCommonMFXParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMSynthToneCommonMFXParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMSynthToneCommonMFXParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMSynthToneCommonMFXParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMSynthTonePMTParametersParams = _sourceCachePCMSynthTonePMTParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMSynthTonePMTParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMSynthTonePMTParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMSynthTonePMTParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMSynthTonePMTParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupPCMDrumKitCommonParams = _sourceCachePCMDrumKitCommonParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMDrumKitCommonParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMDrumKitCommonParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMDrumKitCommonParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMDrumKitCommonParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMDrumKitCommon2Params = _sourceCachePCMDrumKitCommon2Parameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMDrumKitCommon2Parameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMDrumKitCommon2Parameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMDrumKitCommon2Parameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMDrumKitCommon2Parameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMDrumKitCommonMFXParams = _sourceCachePCMDrumKitCommonMFXParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMDrumKitCommonMFXParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMDrumKitCommonMFXParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMDrumKitCommonMFXParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMDrumKitCommonMFXParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupPCMDrumKitCompEQParametersParams = _sourceCachePCMDrumKitCompEQParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterPCMDrumKitCompEQParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCachePCMDrumKitCompEQParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCachePCMDrumKitCompEQParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _PCMDrumKitCompEQParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupSNSynthToneCommonParams = _sourceCacheSNSynthToneCommonParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNSynthToneCommonParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNSynthToneCommonParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNSynthToneCommonParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNSynthToneCommonParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupSNSynthToneCommonMFXParams = _sourceCacheSNSynthToneCommonMFXParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNSynthToneCommonMFXParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNSynthToneCommonMFXParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNSynthToneCommonMFXParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNSynthToneCommonMFXParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupSNAcousticToneCommonParams = _sourceCacheSNAcousticToneCommonParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNAcousticToneCommonParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNAcousticToneCommonParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNAcousticToneCommonParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNAcousticToneCommonParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupSNAcousticToneCommonMFXParams = _sourceCacheSNAcousticToneCommonMFXParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNAcousticToneCommonMFXParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNAcousticToneCommonMFXParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNAcousticToneCommonMFXParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNAcousticToneCommonMFXParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupSNDrumKitCommonParams = _sourceCacheSNDrumKitCommonParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNDrumKitCommonParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNDrumKitCommonParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNDrumKitCommonParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNDrumKitCommonParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupSNDrumKitCommonMFXParams = _sourceCacheSNDrumKitCommonMFXParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNDrumKitCommonMFXParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNDrumKitCommonMFXParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNDrumKitCommonMFXParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNDrumKitCommonMFXParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
            _cleanupSNDrumKitCompEQParametersParams = _sourceCacheSNDrumKitCompEQParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterSNDrumKitCompEQParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheSNDrumKitCompEQParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheSNDrumKitCompEQParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _SNDrumKitCompEQParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
        }
        else
        {
            var parFilterSetup = this.WhenAnyValue(x => x.SearchTextSetup)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterSystem = this.WhenAnyValue(x => x.SearchSystem)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterStudioSetCommon = this.WhenAnyValue(x => x.SearchTextStudioSetCommon)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterStudioSetCommonChorus = this.WhenAnyValue(x => x.SearchTextStudioSetCommonChorus)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterStudioSetCommonReverb = this.WhenAnyValue(x => x.SearchTextStudioSetCommonReverb)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterStudioSetCommonMotionalSurroundParameters = this
                .WhenAnyValue(x => x.SearchTextStudioSetCommonMotionalSurround)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            var parFilterStudioSetCommonMasterEQParameters = this.WhenAnyValue(x => x.SearchTextStudioSetCommonMasterEQ)
                .Throttle(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .DistinctUntilChanged()
                .Select(FilterProvider.ParameterFilter);

            _cleanupSetup = _sourceCacheSetupParameters.Connect()
                .Filter(parFilterSetup)
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _setupParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupSystem = _sourceCacheSystem.Connect()
                .Filter(parFilterSystem)
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _systemParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupStudioSetCommon = _sourceCacheStudioSetCommonParameters.Connect()
                .Filter(parFilterStudioSetCommon)
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetCommonParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupStudioSetChorus = _sourceCacheStudioSetCommonChorusParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetCommonChorus)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheStudioSetCommonChorusParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheStudioSetCommonChorusParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetCommonChorusParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupStudioSetReverb = _sourceCacheStudioSetCommonReverbParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetCommonReverb)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheStudioSetCommonReverbParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheStudioSetCommonReverbParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetCommonReverbParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupMotionalSurround = _sourceCacheStudioSetCommonMotionalSurroundParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetCommonMotionalSurroundParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheStudioSetCommonMotionalSurroundParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheStudioSetCommonMotionalSurroundParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetCommonMotionalSurroundParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();

            _cleanupStudioSetMasterEQ = _sourceCacheStudioSetCommonMasterEQParameters.Connect()
                .Batch(TimeSpan.FromMilliseconds(Constants.THROTTLE))
                .Filter(parFilterStudioSetCommonMasterEQParameters)
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl != "" && par.ParSpec.ParentCtrl is string parentId
                        ? _sourceCacheStudioSetCommonMasterEQParameters
                            .Watch(parentId)
                            .Select(parentChange => parentChange.Current.StringValue == par.ParSpec.ParentCtrlDispValue)
                        : Observable.Return(true))
                .FilterOnObservable(par =>
                    par.ParSpec.ParentCtrl2 != "" && par.ParSpec.ParentCtrl2 is string parentId2
                        ? _sourceCacheStudioSetCommonMasterEQParameters
                            .Watch(parentId2)
                            .Select(parentChange2 =>
                                parentChange2.Current.StringValue == par.ParSpec.ParentCtrlDispValue2)
                        : Observable.Return(true))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .SortAndBind(
                    out _studioSetCommonMasterEQParameters,
                    SortExpressionComparer<FullyQualifiedParameter>.Ascending(t =>
                        t.ParSpec.AddressInt))
                .DisposeMany()
                .Subscribe();
        }
    }

    public Integra7Domain I7Domain
    {
        get => _i7domain;
        set
        {
            _i7domain = value;
            UpdatePartialViewModelDomains(value);
        }
    }

    public ReadOnlyObservableCollection<Integra7Preset> Presets => _presets;

    /// <summary>Every preset the app knows about, unfiltered and unsorted. This is the one shared list
    /// all part view models are constructed with by reference and that AddUserDefinedPresets appends the
    /// user tones to, so it is the same object for every part.
    ///
    /// <see cref="Presets" /> is not a substitute: it is filtered by this part's search box and by which
    /// SRX banks are loaded, and re-sorted. Anything computing a user memory slot number must count over
    /// this list -- a position in a filtered view is a position in a subset, and the slot number is a
    /// hardware address (see <see cref="UserToneSlots" />).</summary>
    public IReadOnlyList<Integra7Preset> AllPresets => _i7presets;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetMidiParameters => _studioSetMidiParameters;
    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetPartParameters => _studioSetPartParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetPartEQParameters =>
        _StudioSetPartEQParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMSynthToneCommonParameters =>
        _PCMSynthToneCommonParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMSynthToneCommon2Parameters =>
        _PCMSynthToneCommon2Parameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMSynthToneCommonMFXParameters =>
        _PCMSynthToneCommonMFXParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMSynthTonePMTParameters =>
        _PCMSynthTonePMTParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMDrumKitCommonParameters =>
        _PCMDrumKitCommonParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMDrumKitCommon2Parameters =>
        _PCMDrumKitCommon2Parameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMDrumKitCommonMFXParameters =>
        _PCMDrumKitCommonMFXParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> PCMDrumKitCompEQParameters =>
        _PCMDrumKitCompEQParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNSynthToneCommonParameters =>
        _SNSynthToneCommonParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNSynthToneCommonMFXParameters =>
        _SNSynthToneCommonMFXParameters;

    // These four are null until the part loads and are what the "Advanced — Partials" tab strips bind
    // to. They must announce their assignment: a plain auto-property binds once, reads null, and is
    // never told otherwise, which left those tab strips — and so the whole Partials tab — empty.
    private ReadOnlyObservableCollection<PartialViewModel>? _pcmSynthTonePartialViewModels;
    private ReadOnlyObservableCollection<PartialViewModel>? _pcmDrumKitPartialViewModels;
    private ReadOnlyObservableCollection<PartialViewModel>? _snSynthTonePartialViewModels;
    private ReadOnlyObservableCollection<PartialViewModel>? _snDrumKitPartialViewModels;

    public ReadOnlyObservableCollection<PartialViewModel>? PcmSynthTonePartialViewModels
    {
        get => _pcmSynthTonePartialViewModels;
        private set => this.RaiseAndSetIfChanged(ref _pcmSynthTonePartialViewModels, value);
    }

    public ReadOnlyObservableCollection<PartialViewModel>? PcmDrumKitPartialViewModels
    {
        get => _pcmDrumKitPartialViewModels;
        private set => this.RaiseAndSetIfChanged(ref _pcmDrumKitPartialViewModels, value);
    }

    public ReadOnlyObservableCollection<PartialViewModel>? SNSynthTonePartialViewModels
    {
        get => _snSynthTonePartialViewModels;
        private set => this.RaiseAndSetIfChanged(ref _snSynthTonePartialViewModels, value);
    }

    public ReadOnlyObservableCollection<PartialViewModel>? SNDrumKitPartialViewModels
    {
        get => _snDrumKitPartialViewModels;
        private set => this.RaiseAndSetIfChanged(ref _snDrumKitPartialViewModels, value);
    }

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNAcousticToneCommonParameters =>
        _SNAcousticToneCommonParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNAcousticToneCommonMFXParameters =>
        _SNAcousticToneCommonMFXParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNDrumKitCommonParameters =>
        _SNDrumKitCommonParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNDrumKitCommonMFXParameters =>
        _SNDrumKitCommonMFXParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> SNDrumKitCompEQParameters =>
        _SNDrumKitCompEQParameters;

    public byte PartNo { get; }

    public bool SelectedPresetIsPCMSynthTone => _selectedPreset is null ? false : _selectedPreset.ToneTypeStr == "PCMS";
    public bool SelectedPresetIsPCMDrumKit => _selectedPreset is null ? false : _selectedPreset.ToneTypeStr == "PCMD";
    public bool SelectedPresetIsSNSynthTone => _selectedPreset is null ? false : _selectedPreset.ToneTypeStr == "SN-S";

    public bool SelectedPresetIsSNAcousticTone =>
        _selectedPreset is null ? false : _selectedPreset.ToneTypeStr == "SN-A";

    public bool SelectedPresetIsSNDrumKit => _selectedPreset is null ? false : _selectedPreset.ToneTypeStr == "SN-D";

    public string Header => IsCommonTab ? "Common" : $"Part {PartNo + 1}";
    public ReadOnlyObservableCollection<FullyQualifiedParameter> SetupParameters => _setupParameters;
    public ReadOnlyObservableCollection<FullyQualifiedParameter> SystemParameters => _systemParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetCommonParameters =>
        _studioSetCommonParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetCommonChorusParameters =>
        _studioSetCommonChorusParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetCommonReverbParameters =>
        _studioSetCommonReverbParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetCommonMotionalSurroundParameters =>
        _studioSetCommonMotionalSurroundParameters;

    public ReadOnlyObservableCollection<FullyQualifiedParameter> StudioSetCommonMasterEQParameters =>
        _studioSetCommonMasterEQParameters;

    public bool IsCommonTab { get; }

    public bool IsPartTab => !IsCommonTab;

    public Integra7Preset? SelectedPreset
    {
        get => _selectedPreset;
        set => ApplyPreset(value, PresetSource.User);
    }

    /// <summary>Apply a preset the device reported holding, as opposed to one the user picked. The
    /// difference matters twice over: it is allowed through mid-load, and it must not be answered with
    /// a program change for a patch the device is already holding.</summary>
    public void ApplyDevicePreset(Integra7Preset value) => ApplyPreset(value, PresetSource.Device);

    private void ApplyPreset(Integra7Preset? value, PresetSource source)
    {
        if (_selectedPreset == value || value is null) return;

        // Not while Compare is playing the sound from before the edits. Changing a preset clears the
        // journal, and while comparing the journal's buffer is the *only* copy of the edited values --
        // the instrument is deliberately holding the other half of the swap. Clearing it there does not
        // merely lose the ability to step back, as it does for plain undo: it destroys the edits
        // outright, for every part, including parts this preset change has nothing to do with. So a
        // preset the user picks is refused with a reason, exactly as a save is.
        //
        // Only the user's own picks. A preset the device reports has already happened -- refusing it
        // would leave the app describing a patch the instrument is not holding, which is worse. That
        // path says what it cost instead; see ChangePresetAndReloadAsync.
        if (source == PresetSource.User && EditJournal.Default.IsComparing)
        {
            UserActionLog.Action(
                $"part {PartNo}: refusing preset '{value.Name}', a comparison is in progress");
            _mwvm.SnapshotFailed = true;
            _mwvm.SnapshotStatus =
                "Cannot change preset while comparing: the edits Compare is holding would be lost. " +
                "Press Compare again first.";
            // Snap the list back to what is really selected, as the mid-load refusal below does.
            this.RaisePropertyChanged(nameof(SelectedPreset));
            return;
        }

        var decision = _load.RequestPreset(source);
        if (!decision.Accepted)
        {
            UserActionLog.Action(
                $"part {PartNo}: ignoring preset '{value.Name}', the part is still loading");
            // Snap the list back to what is really selected. Named explicitly: the caller-member-name
            // overload would announce this method rather than the bound property.
            this.RaisePropertyChanged(nameof(SelectedPreset));
            return;
        }

        UserActionLog.Action(
            $"part {PartNo}: select preset '{value.Name}' ({value.ToneTypeStr} {value.InternalUserDefinedStr}, " +
            $"msb {value.Msb} lsb {value.Lsb} pc {value.Pc})");

        _selectedPreset = value;

        // Stop a load that is reading the outgoing tone's domains: those reads go to a tone the device
        // is about to stop holding, and each one waits out its timeout.
        if (decision.CancelCurrentLoad)
        {
            _loadCts?.Cancel();
            _loadTask = null;
        }

        _reloadTask = ChangePresetAndReloadAsync(decision);
        this.RaisePropertyChanged(nameof(SelectedPreset));
        RaiseLoadStateChanged();
    }

    /// <summary>Add a preset that arrived after this view model was built (the user tone names are
    /// fetched in the background). The shared preset list this view model was constructed with is the
    /// same object the loader appends to, so only the source cache needs the extra row.</summary>
    public void AddPreset(Integra7Preset p) => _sourceCachePresets.AddOrUpdate(p);

    public async Task EnsurePreselectIsNotNullAsync()
    {
        if (_selectedPreset is null && PartNo != 255)
        {
            // Only preselect from a read that answered. A failed read keeps the previous values, so
            // deriving a preset from them would state which patch this part holds on the strength of
            // data the device never confirmed -- and SelectedPreset.ToneTypeStr is what SaveUserTone
            // uses to decide which engine's tone to write into user memory.
            if (await _i7domain.StudioSetPart(PartNo).ReadFromIntegraAsync())
                PreSelectConfiguredPreset(_i7domain.StudioSetPart(PartNo));
            else
                Log.Warning("Part {Part}: not preselecting a preset, the device did not answer.", PartNo);
        }
    }

    public void PreSelectConfiguredPreset(DomainBase b)
    {
        var msbstr = b.LookupSingleParameterDisplayedValue("Studio Set Part/Tone Bank Select MSB");
        var lsbstr = b.LookupSingleParameterDisplayedValue("Studio Set Part/Tone Bank Select LSB");
        var pcstr = b.LookupSingleParameterDisplayedValue("Studio Set Part/Tone Bank Program Number (PC)");
        foreach (var p in _i7presets)
            if (msbstr == $"{p.Msb}" && lsbstr == $"{p.Lsb}" &&
                pcstr == $"{p.Pc - 1}") // note: seems like integra-7 sends back a one-based program change (PC)??
            {
                UpdatePartialViewModelToneTypeStrings(p);

                // This reflects what the device reports, so it is allowed through even mid-load — and
                // is never answered with a program change for the patch the device already holds.
                ApplyDevicePreset(p);
                return;
            }
    }

    private void UpdatePartialViewModelDomains(Integra7Domain value)
    {
        if (PcmSynthTonePartialViewModels != null)
            foreach (var pvm in PcmSynthTonePartialViewModels)
                pvm.I7Domain = value;

        if (PcmDrumKitPartialViewModels != null)
            foreach (var pvm in PcmDrumKitPartialViewModels)
                pvm.I7Domain = value;

        if (SNSynthTonePartialViewModels != null)
            foreach (var pvm in SNSynthTonePartialViewModels)
                pvm.I7Domain = value;

        if (SNDrumKitPartialViewModels != null)
            foreach (var pvm in SNDrumKitPartialViewModels)
                pvm.I7Domain = value;
    }

    private void UpdatePartialViewModelToneTypeStrings(Integra7Preset p)
    {
        if (PcmSynthTonePartialViewModels != null)
            foreach (var pvm in PcmSynthTonePartialViewModels)
                pvm.UpdateToneTypeString(p.ToneTypeStr);

        if (PcmDrumKitPartialViewModels != null)
            foreach (var pvm in PcmDrumKitPartialViewModels)
                pvm.UpdateToneTypeString(p.ToneTypeStr);

        if (SNSynthTonePartialViewModels != null)
            foreach (var pvm in SNSynthTonePartialViewModels)
                pvm.UpdateToneTypeString(p.ToneTypeStr);

        if (SNDrumKitPartialViewModels != null)
            foreach (var pvm in SNDrumKitPartialViewModels)
                pvm.UpdateToneTypeString(p.ToneTypeStr);
    }

    public void ForceUiRefresh(string StartAddressName, string OffsetAddressName, string Offset2AddressName,
        string ParPath, bool ResyncNeeded)
    {
        if (!ResyncNeeded)
        {
            // Re-evaluate the DynamicData filters/visibility for the affected section by emitting
            // a Refresh from its source cache (the idiomatic way), now that the parameter values
            // have been read from the Integra-7. The displayed values themselves update via
            // INotifyPropertyChanged (FullyQualifiedParameter raises it on every value change).
            if (IsCommonTab)
            {
                if (Offset2AddressName == "Offset2/Studio Set Common Chorus")
                    _sourceCacheStudioSetCommonChorusParameters.Refresh();
                else if (Offset2AddressName == "Offset2/Studio Set Common Reverb")
                    _sourceCacheStudioSetCommonReverbParameters.Refresh();
            }
            else if (IsPartTab)
            {
                if (Offset2AddressName == $"Offset2/Studio Set Part {PartNo + 1}")
                    _sourceCacheStudioSetPartParameters.Refresh();
                else if (Offset2AddressName == $"Offset2/Studio Set Part EQ {PartNo + 1}")
                    _sourceCacheStudioSetPartEQParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Synth Tone Common")
                    _sourceCachePCMSynthToneCommonParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Synth Tone Common 2")
                    _sourceCachePCMSynthToneCommon2Parameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Synth Tone Common MFX")
                    _sourceCachePCMSynthToneCommonMFXParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Synth Tone Partial Mix Table")
                    _sourceCachePCMSynthTonePMTParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Drum Kit Common")
                    _sourceCachePCMDrumKitCommonParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Drum Kit Common 2")
                    _sourceCachePCMDrumKitCommon2Parameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Drum Kit Common MFX")
                    _sourceCachePCMDrumKitCommonMFXParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/PCM Drum Kit Common Comp-EQ")
                    _sourceCachePCMDrumKitCompEQParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Synth Tone Common")
                    _sourceCacheSNSynthToneCommonParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Synth Tone Common MFX")
                    _sourceCacheSNSynthToneCommonMFXParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Acoustic Tone Common")
                    _sourceCacheSNAcousticToneCommonParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Acoustic Tone Common MFX")
                    _sourceCacheSNAcousticToneCommonMFXParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Drum Kit Common")
                    _sourceCacheSNDrumKitCommonParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Drum Kit Common MFX")
                    _sourceCacheSNDrumKitCommonMFXParameters.Refresh();
                else if (StartAddressName == $"Temporary Tone Part {PartNo + 1}" &&
                         Offset2AddressName == "Offset2/SuperNATURAL Drum Kit Common Comp-EQ")
                    _sourceCacheSNDrumKitCompEQParameters.Refresh();

                if ((IsPartTab && ParPath.Contains("Tone Bank Select")) || ParPath.Contains("Tone Bank Program Number"))
                    if (Offset2AddressName == $"Offset2/Studio Set Part {PartNo + 1}")
                        // using MessageBus instead of direct call because it is automatically throttled
                        MessageBus.Current.SendMessage(new UpdateSetPresetAndResyncPart(PartNo));
            }

            if (PcmSynthTonePartialViewModels != null && _selectedPreset?.ToneTypeStr == "PCMS")
                foreach (var pvm in PcmSynthTonePartialViewModels)
                    pvm.ForceUiRefresh(StartAddressName, OffsetAddressName, Offset2AddressName, ParPath, ResyncNeeded);

            if (PcmDrumKitPartialViewModels != null && _selectedPreset?.ToneTypeStr == "PCMD")
                foreach (var pvm in PcmDrumKitPartialViewModels)
                    pvm.ForceUiRefresh(StartAddressName, OffsetAddressName, Offset2AddressName, ParPath, ResyncNeeded);

            if (SNSynthTonePartialViewModels != null && _selectedPreset?.ToneTypeStr == "SN-S")
                foreach (var pvm in SNSynthTonePartialViewModels)
                    pvm.ForceUiRefresh(StartAddressName, OffsetAddressName, Offset2AddressName, ParPath, ResyncNeeded);

            if (SNDrumKitPartialViewModels != null && _selectedPreset?.ToneTypeStr == "SN-D")
                foreach (var pvm in SNDrumKitPartialViewModels)
                    pvm.ForceUiRefresh(StartAddressName, OffsetAddressName, Offset2AddressName, ParPath, ResyncNeeded);
        }
        else
        {
            if (IsPartTab && (OffsetAddressName.Contains($"Part {PartNo + 1}") ||
                              StartAddressName.Contains($"Part {PartNo + 1}")))
                MessageBus.Current.SendMessage(new UpdateResyncPart(PartNo));
            else if (IsCommonTab) MessageBus.Current.SendMessage(new UpdateResyncPart(PartNo));
        }
    }

    /// <summary>Startup initialization. For a part this reads only its Studio Set Part block, which is
    /// what resolves <see cref="SelectedPreset"/> — the Motional Surround pucks, Save User Tone and the
    /// per-tone-type tab visibility all need that for every part, opened or not. Everything else costs
    /// far more and is deferred to <see cref="EnsureInitializedAsync"/>, which runs when the part's tab
    /// is first opened. The common tab is global state, so it is read in full here.</summary>
    public async Task InitializeParameterSourceCachesAsync()
    {
        if (_i7domain is null)
            return;

        if (!IsCommonTab)
            await ResyncMixStateAsync();
        else
            await InitializeCommonTabAsync();
    }

    /// <summary>Read this part's Studio Set Part block and resolve the preset it names — the two things a
    /// part shows even when its own tab has never been opened.
    ///
    /// Startup calls this for every part, through <see cref="InitializeParameterSourceCachesAsync"/>. So does
    /// a Studio Set change, which is why it is a method of its own: the Mixer tab shows all sixteen parts'
    /// level, pan, mute, sends and tone name whether their tabs have been opened or not, and before the mixer
    /// existed an unopened part genuinely had nothing on screen to refresh. Now it does, and leaving it stale
    /// showed the previous Studio Set's tone names next to the new one's sounds.
    ///
    /// One read per part, and no more: a preset the device reports on a part that has never been opened does
    /// not start a tone load (<c>PartLoadState.RequestPreset</c> answers <c>Reload=false</c> unless the part
    /// has reached Loaded or has one owed), so this costs exactly what it costs at startup.</summary>
    public async Task ResyncMixStateAsync()
    {
        if (_i7domain is null || IsCommonTab) return;

        var answered = await _i7domain.StudioSetPart(PartNo).ReadFromIntegraAsync();
        List<FullyQualifiedParameter> p_part = _i7domain.StudioSetPart(PartNo).GetRelevantParameters(true, true);
        _sourceCacheStudioSetPartParameters.AddOrUpdate(p_part);
        // See EnsurePreselectIsNotNullAsync: a preset derived from a failed read is a claim about
        // the device that the device never made.
        if (answered)
            PreSelectConfiguredPreset(_i7domain.StudioSetPart(PartNo));
        else
            Log.Warning("Part {Part}: not preselecting a preset, the device did not answer.", PartNo);
    }

    /// <summary>Everything this part needs that its own tab has to be open to show: its MIDI and EQ
    /// blocks, the tone-type-specific domains, the ~157 partial view models and the friendly editors.
    /// Runs at most once — callers share the same task, so the tab selection, a resync and a hardware
    /// message racing to be first all wait on one initialization rather than starting three.</summary>
    public Task EnsureInitializedAsync()
    {
        if (_i7domain is null || IsCommonTab) return Task.CompletedTask;

        // A preset change owes this part a reload and is waiting out the settle delay. Reading now
        // would return the outgoing patch — and the delayed reload would then find a load already
        // running and simply join it, so the delay would be lost rather than merely bypassed.
        if (_reloadTask is { IsCompleted: false }) return _reloadTask;

        return BeginLoadAsync();
    }

    /// <summary>Start a load, or join one already running, without deferring to a pending reload.
    ///
    /// Called directly by both <see cref="EnsureInitializedAsync"/> and the reload below. The reload
    /// must never reach a load through <see cref="EnsureInitializedAsync"/> instead, and this method
    /// must never grow a <c>_reloadTask</c> check of its own "for consistency": either would make the
    /// reload await its own task.</summary>
    private Task BeginLoadAsync()
    {
        switch (_load.RequestOpen())
        {
            case OpenDecision.None:
                return Task.CompletedTask;
            case OpenDecision.JoinExisting:
                return _loadTask ?? Task.CompletedTask;
        }

        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        RaiseLoadStateChanged();
        _loadTask = RunDeferredInitAsync(_loadCts.Token, _load.Epoch);
        return _loadTask;
    }

    /// <summary>True once the deferred work has finished. Callers that only want to refresh a part
    /// use this to skip parts that were never opened: those read current hardware state when they are
    /// opened, so refreshing them early would spend round trips on data nobody is looking at.</summary>
    public bool IsInitialized => _load.Phase == PartLoadPhase.Loaded;

    /// <summary>True for a part that was opened and then had its load cancelled or failed. It has no
    /// usable tone state, so a refresh must re-initialize it rather than skip it the way it skips
    /// parts nobody ever opened.</summary>
    public bool NeedsReinitialization => _load.Phase == PartLoadPhase.Abandoned;

    /// <summary>True for a part that has been opened at some point and is not currently loading — the
    /// parts a refresh should actually visit.</summary>
    public bool WantsRefresh => _load.Phase is PartLoadPhase.Loaded or PartLoadPhase.Abandoned;

    /// <summary>This part's tone type, as the key the Advanced tabs repair their selection against.
    /// Which of those tabs are visible depends on it, and Avalonia keeps rendering a selected tab's
    /// content after it is hidden (#16879) — so opening a part whose engine differs from the selected
    /// sub-tab would show the other engine's parameters, which were never read.</summary>
    public string ToneTypeKey => _selectedPreset?.ToneTypeStr ?? "";

    /// <summary>True while this part is loading or owes a reload. The preset list is disabled
    /// meanwhile: changing the preset mid-load means the load is reading a tone the device is about to
    /// drop. This is the same predicate the state machine refuses user changes on, so the visible rule
    /// and the enforced rule cannot drift apart.</summary>
    public bool IsLoading => _load.Busy;

    /// <summary>Announce every property that reads off the load state. They are computed rather than
    /// stored, so nothing raises these notifications on their behalf.</summary>
    private void RaiseLoadStateChanged()
    {
        this.RaisePropertyChanged(nameof(IsLoading));
        this.RaisePropertyChanged(nameof(IsInitialized));
        this.RaisePropertyChanged(nameof(NeedsReinitialization));
        this.RaisePropertyChanged(nameof(WantsRefresh));
    }

    private async Task RunDeferredInitAsync(CancellationToken token, int epoch)
    {
        // Never run synchronously: BeginLoadAsync assigns _loadTask from the return value, so a body
        // that reset the field before that assignment would have its reset overwritten.
        await Task.Yield();

        var outcome = LoadOutcome.Completed;
        try
        {
            // Bracketed here rather than at the call site, so a re-initialization triggered by a preset
            // change is traced too — not just the one a tab click starts.
            UserActionLog.Begin($"initialize part {PartNo}");
            await InitializeDeferredPartStateAsync(token);
            UserActionLog.End($"initialize part {PartNo}");
        }
        catch (OperationCanceledException)
        {
            // Superseded by a preset change; the fresh load it started owns the part now.
            outcome = LoadOutcome.Cancelled;
            UserActionLog.Action($"part {PartNo}: initialization abandoned, the preset changed");
        }
        catch
        {
            // Let a later open (or resync) try again rather than caching the failure forever.
            outcome = LoadOutcome.Failed;
            throw;
        }
        finally
        {
            // Tagged with the epoch this load started at, so a cancelled load reporting late cannot
            // bury the replacement that took over from it.
            _load.LoadFinished(outcome, epoch);
            RaiseLoadStateChanged();
        }
    }

    private async Task InitializeDeferredPartStateAsync(CancellationToken token)
    {
        if (_i7domain is not null)
        {
            // Decide the tone type once. The preset selector is usable as soon as the tab opens, and
            // the background name loader can resolve a preset too, so re-reading the field after each
            // hardware read could build the tone domains for one tone and the partials for another.
            var toneType = _selectedPreset?.ToneTypeStr ?? "";

            token.ThrowIfCancellationRequested();
            await _i7domain.StudioSetMidi(PartNo).ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_mid = _i7domain.StudioSetMidi(PartNo).GetRelevantParameters(true, true);
            _sourceCacheStudioSetMidiParameters.AddOrUpdate(p_mid);

            await _i7domain.StudioSetPartEQ(PartNo).ReadFromIntegraAsync();
            List<FullyQualifiedParameter>
                p_parteq = _i7domain.StudioSetPartEQ(PartNo).GetRelevantParameters(true, true);
            _sourceCacheStudioSetPartEQParameters.AddOrUpdate(p_parteq);

            // Friendly Studio Set Part / Part EQ editors for this part. Like the tone editors they bind
            // to the live FQP instances of their domain — the same ones the raw grids show — so they
            // track preset and hardware changes for free, and their "Advanced …" buttons clear-then-set
            // ToneTabKey so repeat navigations always fire SelectTabByTag.
            _studioSetPartEditor?.Dispose();
            StudioSetPartEditor = new StudioSetPartEditorViewModel(_i7domain, PartNo, (tag, _) =>
            {
                ToneTabKey = "";
                ToneTabKey = tag;
            });

            _studioSetPartEqEditor?.Dispose();
            StudioSetPartEqEditor = new StudioSetPartEqEditorViewModel(_i7domain, PartNo, (tag, _) =>
            {
                ToneTabKey = "";
                ToneTabKey = tag;
            });

            // From here on every read is specific to `toneType`. The device answers only for the tone a
            // part currently holds, so if the preset has changed these reads would all go unanswered.
            token.ThrowIfCancellationRequested();

            if (toneType == "PCMS")
            {
                await _i7domain.PCMSynthToneCommon(PartNo).ReadFromIntegraAsync();
                await _i7domain.PCMSynthToneCommon2(PartNo).ReadFromIntegraAsync();
                await _i7domain.PCMSynthToneCommonMFX(PartNo).ReadFromIntegraAsync();
                await _i7domain.PCMSynthTonePMT(PartNo).ReadFromIntegraAsync();
            }
            else if (toneType == "PCMD")
            {
                await _i7domain.PCMDrumKitCommon(PartNo).ReadFromIntegraAsync();
                await _i7domain.PCMDrumKitCommon2(PartNo).ReadFromIntegraAsync();
                await _i7domain.PCMDrumKitCommonMFX(PartNo).ReadFromIntegraAsync();
                await _i7domain.PCMDrumKitCompEQ(PartNo).ReadFromIntegraAsync();
            }
            else if (toneType == "SN-S")
            {
                await _i7domain.SNSynthToneCommon(PartNo).ReadFromIntegraAsync();
                await _i7domain.SNSynthToneCommonMFX(PartNo).ReadFromIntegraAsync();
            }
            else if (toneType == "SN-A")
            {
                await _i7domain.SNAcousticToneCommon(PartNo).ReadFromIntegraAsync();
                await _i7domain.SNAcousticToneCommonMFX(PartNo).ReadFromIntegraAsync();
            }
            else if (toneType == "SN-D")
            {
                await _i7domain.SNDrumKitCommon(PartNo).ReadFromIntegraAsync();
                await _i7domain.SNDrumKitCommonMFX(PartNo).ReadFromIntegraAsync();
                await _i7domain.SNDrumKitCompEQ(PartNo).ReadFromIntegraAsync();
            }

            ObservableCollection<PartialViewModel> pvm = [];
            for (byte i = 0; i < Constants.NO_OF_PARTIALS_PCM_SYNTH_TONE; i++)
            {
                token.ThrowIfCancellationRequested();
                var vm = new PCMSynthTonePartialViewModel(this, PartNo, i,
                    toneType,
                    _i7startAddresses, _i7parameters, _i7Api,
                    _i7domain);
                await vm.InitializeParameterSourceCachesAsync();
                pvm.Add(vm);
            }

            // Each partial is initialized once, in the loop above. Initializing again here would just
            // repeat its device read: the read is gated on the tone type passed to the constructor, and
            // the cache write is an idempotent AddOrUpdate.
            PcmSynthTonePartialViewModels = new ReadOnlyObservableCollection<PartialViewModel>(pvm);

            ObservableCollection<PartialViewModel> pvm2 = [];
            for (byte i = 0; i < Constants.NO_OF_PARTIALS_PCM_DRUM; i++)
            {
                token.ThrowIfCancellationRequested();
                var vm = new PCMDrumKitPartialViewModel(this, PartNo, i,
                    toneType,
                    _i7startAddresses, _i7parameters, _i7Api,
                    _i7domain);
                await vm.InitializeParameterSourceCachesAsync();
                pvm2.Add(vm);
            }

            PcmDrumKitPartialViewModels = new ReadOnlyObservableCollection<PartialViewModel>(pvm2);

            ObservableCollection<PartialViewModel> pvm3 = [];
            for (byte i = 0; i < Constants.NO_OF_PARTIALS_SN_SYNTH_TONE; i++)
            {
                token.ThrowIfCancellationRequested();
                var vm = new SNSynthTonePartialViewModel(this, PartNo, i,
                    toneType,
                    _i7startAddresses, _i7parameters, _i7Api,
                    _i7domain);
                await vm.InitializeParameterSourceCachesAsync();
                pvm3.Add(vm);
            }

            SNSynthTonePartialViewModels = new ReadOnlyObservableCollection<PartialViewModel>(pvm3);

            ObservableCollection<PartialViewModel> pvm4 = [];
            for (byte i = 0; i < Constants.NO_OF_PARTIALS_SN_DRUM; i++)
            {
                token.ThrowIfCancellationRequested();
                var vm = new SNDrumKitPartialViewModel(this, PartNo, i,
                    toneType,
                    _i7startAddresses, _i7parameters, _i7Api,
                    _i7domain);
                await vm.InitializeParameterSourceCachesAsync();
                pvm4.Add(vm);
            }

            SNDrumKitPartialViewModels = new ReadOnlyObservableCollection<PartialViewModel>(pvm4);

            List<FullyQualifiedParameter> p_pcmstc =
                _i7domain.PCMSynthToneCommon(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMSynthToneCommonParameters.AddOrUpdate(p_pcmstc);
            List<FullyQualifiedParameter> p_pcmstc2 =
                _i7domain.PCMSynthToneCommon2(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMSynthToneCommon2Parameters.AddOrUpdate(p_pcmstc2);
            List<FullyQualifiedParameter> p_pcmmfx =
                _i7domain.PCMSynthToneCommonMFX(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMSynthToneCommonMFXParameters.AddOrUpdate(p_pcmmfx);
            List<FullyQualifiedParameter>
                p_pcmpmt = _i7domain.PCMSynthTonePMT(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMSynthTonePMTParameters.AddOrUpdate(p_pcmpmt);

            // Friendly PCM Synth editor for this part. Binds to the same live PCM FQP instances
            // populated above, so it tracks preset/hardware changes for free. The navigation callback
            // selects the matching raw "Advanced" tab (clear-then-set so repeat navigations always fire
            // SelectTabByTag) and carries the selected partial for "Advanced — Partials".
            _pcmSynthToneEditor?.Dispose();
            PcmSynthToneEditor = new PCMSynthToneEditorViewModel(_i7domain, PartNo, (tag, partialIdx) =>
            {
                if (partialIdx is int idx) AdvancedPartialIndex = idx;
                ToneTabKey = "";
                ToneTabKey = tag;
            }, async (note, velocity) =>
            {
                // Press-and-hold: note-on on pointer-down, note-off on pointer-up (long notes). The
                // velocity comes from where along the key row the press landed.
                try { await _i7Api.NoteOnAsync((byte)PartNo, (byte)note, (byte)velocity); }
                catch { /* ignore — auditioning is non-essential */ }
            }, async note =>
            {
                try { await _i7Api.NoteOffAsync((byte)PartNo, (byte)note); }
                catch { /* ignore — auditioning is non-essential */ }
            });

            List<FullyQualifiedParameter>
                p_pcmdkc = _i7domain.PCMDrumKitCommon(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMDrumKitCommonParameters.AddOrUpdate(p_pcmdkc);
            List<FullyQualifiedParameter> p_pcmdkc2 =
                _i7domain.PCMDrumKitCommon2(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMDrumKitCommon2Parameters.AddOrUpdate(p_pcmdkc2);
            List<FullyQualifiedParameter> p_pcmdkmfx =
                _i7domain.PCMDrumKitCommonMFX(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMDrumKitCommonMFXParameters.AddOrUpdate(p_pcmdkmfx);
            List<FullyQualifiedParameter> p_pcmcompeq =
                _i7domain.PCMDrumKitCompEQ(PartNo).GetRelevantParameters(true, true);
            _sourceCachePCMDrumKitCompEQParameters.AddOrUpdate(p_pcmcompeq);

            // Friendly PCM Drum Kit editor for this part. Binds to the live PCM-D FQP instances
            // populated above; the nav callback clear-then-sets ToneTabKey so repeat "Advanced …"
            // navigations fire SelectTabByTag, and carries the selected note for "Advanced — Partials".
            _pcmDrumKitEditor?.Dispose();
            PcmDrumKitEditor = new PCMDrumKitEditorViewModel(_i7domain, PartNo, (tag, partialIdx) =>
            {
                if (partialIdx is int idx) AdvancedPartialIndex = idx;
                ToneTabKey = "";
                ToneTabKey = tag;
            }, async (note, velocity) =>
            {
                // Audition the clicked drum on this part's MIDI channel at the velocity taken from where
                // along the key row the click landed (best-effort).
                try
                {
                    await _i7Api.NoteOnAsync((byte)PartNo, (byte)note, (byte)velocity);
                    await Task.Delay(300);
                    await _i7Api.NoteOffAsync((byte)PartNo, (byte)note);
                }
                catch { /* ignore — auditioning is non-essential */ }
            });

            List<FullyQualifiedParameter>
                p_snstc = _i7domain.SNSynthToneCommon(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNSynthToneCommonParameters.AddOrUpdate(p_snstc);
            List<FullyQualifiedParameter> p_snmfx =
                _i7domain.SNSynthToneCommonMFX(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNSynthToneCommonMFXParameters.AddOrUpdate(p_snmfx);

            // Friendly SuperNATURAL Synth editor for this part. Binds to the same live SN-S FQP
            // instances populated above, so it tracks preset/hardware changes for free. The
            // navigation callback points the inner tab control's SelectTabByTag binding at the
            // matching raw "Advanced" tab.
            _sNSynthToneEditor?.Dispose();
            SNSynthToneEditor = new SNSynthToneEditorViewModel(_i7domain, PartNo, (tag, partialIdx) =>
            {
                if (partialIdx is int idx) AdvancedPartialIndex = idx;
                // Force a fresh change even on repeat navigations. SelectTabByTag only reacts to a
                // *change* in ToneTabKey, and manually clicking a tab does not write the value back,
                // so re-setting the same tag would be a no-op and the tab would never switch again.
                // Clearing first (the behavior ignores empty, so no flicker) guarantees the assign fires.
                ToneTabKey = "";
                ToneTabKey = tag;
            }, async (note, velocity) =>
            {
                // Press-and-hold: note-on on pointer-down, note-off on pointer-up (long notes). The
                // velocity comes from where along the key row the press landed.
                try { await _i7Api.NoteOnAsync((byte)PartNo, (byte)note, (byte)velocity); }
                catch { /* ignore — auditioning is non-essential */ }
            }, async note =>
            {
                try { await _i7Api.NoteOffAsync((byte)PartNo, (byte)note); }
                catch { /* ignore — auditioning is non-essential */ }
            });

            List<FullyQualifiedParameter> p_snatc =
                _i7domain.SNAcousticToneCommon(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNAcousticToneCommonParameters.AddOrUpdate(p_snatc);
            List<FullyQualifiedParameter> p_snamfx =
                _i7domain.SNAcousticToneCommonMFX(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNAcousticToneCommonMFXParameters.AddOrUpdate(p_snamfx);

            // Friendly SuperNATURAL Acoustic editor for this part. Mirrors the SN-S editor above:
            // binds to the live SN-A FQP instances and resets ToneTabKey (clear-then-set) so repeat
            // "Advanced …" navigations always fire SelectTabByTag. No partial index for SN-A.
            _sNAcousticToneEditor?.Dispose();
            SNAcousticToneEditor = new SNAcousticToneEditorViewModel(_i7domain, PartNo, (tag, _) =>
            {
                ToneTabKey = "";
                ToneTabKey = tag;
            }, async (note, velocity) =>
            {
                // Press-and-hold: note-on on pointer-down, note-off on pointer-up (long notes). The
                // velocity comes from where along the key row the press landed.
                try { await _i7Api.NoteOnAsync((byte)PartNo, (byte)note, (byte)velocity); }
                catch { /* ignore — auditioning is non-essential */ }
            }, async note =>
            {
                try { await _i7Api.NoteOffAsync((byte)PartNo, (byte)note); }
                catch { /* ignore — auditioning is non-essential */ }
            });

            List<FullyQualifiedParameter> p_sndkc = _i7domain.SNDrumKitCommon(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNDrumKitCommonParameters.AddOrUpdate(p_sndkc);
            List<FullyQualifiedParameter> p_sndkmfx =
                _i7domain.SNDrumKitCommonMFX(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNDrumKitCommonMFXParameters.AddOrUpdate(p_sndkmfx);
            List<FullyQualifiedParameter> p_sncompeq =
                _i7domain.SNDrumKitCompEQ(PartNo).GetRelevantParameters(true, true);
            _sourceCacheSNDrumKitCompEQParameters.AddOrUpdate(p_sncompeq);

            // Friendly SuperNATURAL Drum Kit editor for this part. Binds to the live SN-D FQP
            // instances populated above; the nav callback clear-then-sets ToneTabKey so repeat
            // "Advanced …" navigations fire SelectTabByTag, and carries the selected note for
            // "Advanced — Partials".
            _sNDrumKitEditor?.Dispose();
            SNDrumKitEditor = new SNDrumKitEditorViewModel(_i7domain, PartNo, (tag, partialIdx) =>
            {
                if (partialIdx is int idx) AdvancedPartialIndex = idx;
                ToneTabKey = "";
                ToneTabKey = tag;
            }, async (note, velocity) =>
            {
                // Audition the clicked drum on this part's MIDI channel at the velocity taken from where
                // along the key row the click landed (best-effort).
                try
                {
                    await _i7Api.NoteOnAsync((byte)PartNo, (byte)note, (byte)velocity);
                    await Task.Delay(300);
                    await _i7Api.NoteOffAsync((byte)PartNo, (byte)note);
                }
                catch { /* ignore — auditioning is non-essential */ }
            });

            // The per-engine tabs only become visible now that the tone type is known. Announce it so
            // the Advanced sub-tabs drop a selection belonging to a different engine, whose parameters
            // this part never reads and would otherwise display at their construction defaults.
            this.RaisePropertyChanged(nameof(SelectedPresetIsPCMSynthTone));
            this.RaisePropertyChanged(nameof(SelectedPresetIsPCMDrumKit));
            this.RaisePropertyChanged(nameof(SelectedPresetIsSNSynthTone));
            this.RaisePropertyChanged(nameof(SelectedPresetIsSNAcousticTone));
            this.RaisePropertyChanged(nameof(SelectedPresetIsSNDrumKit));
            this.RaisePropertyChanged(nameof(ToneTypeKey));
        }
    }

    private async Task InitializeCommonTabAsync()
    {
        {
            await _i7domain.Setup.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_s = _i7domain.Setup.GetRelevantParameters();
            _sourceCacheSetupParameters.AddOrUpdate(p_s);

            await _i7domain.System.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> s_s = _i7domain.System.GetRelevantParameters();
            _sourceCacheSystem.AddOrUpdate(s_s);

            await _i7domain.StudioSetCommon.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_ssc = _i7domain.StudioSetCommon.GetRelevantParameters();
            _sourceCacheStudioSetCommonParameters.AddOrUpdate(p_ssc);

            await _i7domain.StudioSetCommonChorus.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_sscc = _i7domain.StudioSetCommonChorus.GetRelevantParameters(true, true);
            _sourceCacheStudioSetCommonChorusParameters.AddOrUpdate(p_sscc);

            await _i7domain.StudioSetCommonReverb.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_sscr = _i7domain.StudioSetCommonReverb.GetRelevantParameters(true, true);
            _sourceCacheStudioSetCommonReverbParameters.AddOrUpdate(p_sscr);

            await _i7domain.StudioSetCommonMotionalSurround.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_ssms =
                _i7domain.StudioSetCommonMotionalSurround.GetRelevantParameters(true, true);
            _sourceCacheStudioSetCommonMotionalSurroundParameters.AddOrUpdate(p_ssms);

            await _i7domain.StudioSetCommonMasterEQ.ReadFromIntegraAsync();
            List<FullyQualifiedParameter> p_meq = _i7domain.StudioSetCommonMasterEQ.GetRelevantParameters(true, true);
            _sourceCacheStudioSetCommonMasterEQParameters.AddOrUpdate(p_meq);

            // Friendly Chorus / Reverb / Master EQ editors. Like the part editors they bind to the live
            // FQP instances read above — the same ones the raw grids show — and their "Advanced …"
            // buttons clear-then-set CommonTabKey so repeat navigations always fire SelectTabByTag.
            void OpenRawCommonTab(string tag)
            {
                CommonTabKey = "";
                CommonTabKey = tag;
            }

            _studioSetChorusEditor?.Dispose();
            StudioSetChorusEditor = StudioSetEffectEditorViewModel.ForChorus(_i7domain, OpenRawCommonTab);

            _studioSetReverbEditor?.Dispose();
            StudioSetReverbEditor = StudioSetEffectEditorViewModel.ForReverb(_i7domain, OpenRawCommonTab);

            _studioSetMasterEqEditor?.Dispose();
            StudioSetMasterEqEditor = new StudioSetMasterEqEditorViewModel(_i7domain, OpenRawCommonTab);

            _studioSetCommonEditor?.Dispose();
            StudioSetCommonEditor = new StudioSetCommonEditorViewModel(_i7domain, OpenRawCommonTab);

            _systemEditor?.Dispose();
            SystemEditor = new SystemEditorViewModel(_i7domain, OpenRawCommonTab);
        }
    }

    /// <summary>Send the program change if this part is the one asking for it, then reload.
    ///
    /// The order is the whole point: reading before the device has switched returns the outgoing
    /// patch, promptly and wrongly. This is the only path that refreshes a part after a preset
    /// change — the UpdateResyncPart that Integra7Api posts alongside every program change is dropped
    /// by ResyncPartAsync while the reload is pending, because it carries no settle delay.</summary>
    private async Task ChangePresetAndReloadAsync(PresetDecision decision)
    {
        try
        {
            // A preset the device reported is already loaded there; sending it back would be an echo.
            if (decision.SendProgramChange) await ChangePresetAsync();

            if (!decision.Reload) return;

            // Another preset was picked while this one was being sent. That change is doing its own
            // reload, and this one would read the device before its program change had arrived — the
            // reads are answered, just for the wrong patch.
            if (!_load.IsCurrent(decision.Epoch)) return;

            // The device needs a moment to actually load the patch. Reading the instant the program
            // change goes out returns the outgoing tone, which is how a part ended up showing a partial
            // that was never read: correct-looking common values, zeroed partials.
            await Task.Delay(PresetSettleMilliseconds);
            if (!_load.IsCurrent(decision.Epoch)) return;

            await BeginLoadAsync();

            // A preset change: this part now holds a different tone, so every step in the history that
            // names one of its parameters describes the tone that just went away. The history is not
            // per-part, so this drops the lot rather than trying to keep the other parts' steps.
            //
            // Reaching here while comparing means the change came from the instrument, since a pick in
            // the app is refused (see ApplyPreset). The buffer goes with the history, and it was the only
            // copy of the edited values -- so those edits are gone, and the instrument keeps whatever
            // Compare had written. Nothing can be done about it at this point; what can be done is not
            // letting it happen in silence.
            if (EditJournal.Default.IsComparing)
            {
                UserActionLog.Action(
                    $"part {PartNo}: a preset changed on the instrument during a comparison; the edits " +
                    "Compare was holding are gone");
                _mwvm.SnapshotFailed = true;
                _mwvm.SnapshotStatus =
                    "A preset changed on the instrument while comparing. The edits Compare was holding " +
                    "could not be put back and are lost; the instrument keeps the values Compare wrote.";
            }

            EditJournal.Default.Clear();
        }
        catch (Exception e)
        {
            // Nobody awaits this task, so the failure would otherwise vanish — and the reload would
            // stay owed forever, leaving the preset list disabled and every resync for this part
            // skipped. Releasing the state machine is what lets a later open retry.
            UserActionLog.Failed($"change preset on part {PartNo}", e.ToString());
            _load.LoadFinished(LoadOutcome.Failed, decision.Epoch);
            RaiseLoadStateChanged();
        }
    }

    public async Task ChangePresetAsync()
    {
        var CurrentSelection = _selectedPreset;
        if (CurrentSelection is null) return;

        // One conversation. Restoring the audition switches must land before the program change, or
        // the OUTGOING tone keeps the audition state -- and the restore writes go out through the
        // domain layer, so they need the lease handed to them explicitly.
        await using var lease = await _i7Api.BeginConversationAsync($"part {PartNo} preset change");

        // Restore any active solo/mute audition (put partial on/off switches back) BEFORE the patch
        // changes, so the outgoing tone is left intact rather than its audition state. No-op otherwise.
        if (PcmSynthToneEditor is { } pcmEditor) await pcmEditor.RestoreAuditionAsync(lease);
        if (SNSynthToneEditor is { } snsEditor) await snsEditor.RestoreAuditionAsync(lease);

        await _i7Api.ChangePresetAsync(PartNo, CurrentSelection.Msb, CurrentSelection.Lsb,
            CurrentSelection.Pc, lease);
    }

    public async Task ResyncPartAsync(byte part)
    {
        if (_i7domain is null)
            return;

        if (part != PartNo)
            return;

        // Integra7Api posts UpdateResyncPart alongside every program change (Integra7Api.cs:450), with
        // no settle delay — so for a preset change it would read the outgoing patch, and would be the
        // second refresh of the same part. The reload started by the preset change owns that refresh
        // and applies the delay. Resyncs from any other trigger — the device's own front panel, an SRX
        // load, ResyncAllPartsAsync — never see this flag set.
        if (!IsCommonTab && _load.ReloadPending)
        {
            UserActionLog.Action($"part {PartNo}: skipping resync, a reload is already pending");
            return;
        }

        if (IsCommonTab)
        {
            var setup = _i7domain.Setup;
            await setup.ReadFromIntegraAsync();
            _sourceCacheSetupParameters.AddOrUpdate(setup.GetRelevantParameters());
            ForceUiRefresh(setup.StartAddressName, setup.OffsetAddressName, setup.Offset2AddressName, "",
                false /* don't cause inf loop */);

            var system = _i7domain.System;
            await system.ReadFromIntegraAsync();
            _sourceCacheSystem.AddOrUpdate(system.GetRelevantParameters());
            ForceUiRefresh(system.StartAddressName, system.OffsetAddressName, system.Offset2AddressName, "", false);

            var setcom = _i7domain.StudioSetCommon;
            await setcom.ReadFromIntegraAsync();
            _sourceCacheStudioSetCommonParameters.AddOrUpdate(setcom.GetRelevantParameters());
            ForceUiRefresh(setcom.StartAddressName, setcom.OffsetAddressName, setcom.Offset2AddressName, "", false);

            var setchor = _i7domain.StudioSetCommonChorus;
            await setchor.ReadFromIntegraAsync();
            _sourceCacheStudioSetCommonChorusParameters.AddOrUpdate(setchor.GetRelevantParameters(true, true));
            ForceUiRefresh(setchor.StartAddressName, setchor.OffsetAddressName, setchor.Offset2AddressName, "", false);

            var setrev = _i7domain.StudioSetCommonReverb;
            await setrev.ReadFromIntegraAsync();
            _sourceCacheStudioSetCommonReverbParameters.AddOrUpdate(setrev.GetRelevantParameters(true, true));
            ForceUiRefresh(setrev.StartAddressName, setrev.OffsetAddressName, setrev.Offset2AddressName, "", false);

            var setsur = _i7domain.StudioSetCommonMotionalSurround;
            await setsur.ReadFromIntegraAsync();
            _sourceCacheStudioSetCommonMotionalSurroundParameters.AddOrUpdate(setsur.GetRelevantParameters(true, true));
            ForceUiRefresh(setsur.StartAddressName, setsur.OffsetAddressName, setsur.Offset2AddressName, "", false);

            var seteq = _i7domain.StudioSetCommonMasterEQ;
            await seteq.ReadFromIntegraAsync();
            _sourceCacheStudioSetCommonMasterEQParameters.AddOrUpdate(seteq.GetRelevantParameters(true, true));
            ForceUiRefresh(seteq.StartAddressName, seteq.OffsetAddressName, seteq.Offset2AddressName, "", false);
        }
        else
        {
            // A resync touches the partial view models and the tone domains, none of which exist until
            // the part has been opened. Make sure they do.
            await EnsureInitializedAsync();

            var midiPart = _i7domain.StudioSetMidi(part);
            await midiPart.ReadFromIntegraAsync();
            _sourceCacheStudioSetMidiParameters.AddOrUpdate(midiPart.GetRelevantParameters(true, true));
            ForceUiRefresh(midiPart.StartAddressName, midiPart.OffsetAddressName, midiPart.Offset2AddressName, "",
                false /* don't cause inf loop */);
            var setPart = _i7domain.StudioSetPart(part);
            // Whether this answered decides both preselects in this method: the one here and the one
            // after the tone domains below. See EnsurePreselectIsNotNullAsync for why a preset must
            // not be derived from values the device did not confirm.
            var setPartAnswered = await setPart.ReadFromIntegraAsync();
            _sourceCacheStudioSetPartParameters.AddOrUpdate(setPart.GetRelevantParameters(true, true));
            if (setPartAnswered)
                PreSelectConfiguredPreset(setPart);
            else
                Log.Warning("Part {Part}: not preselecting a preset, the device did not answer.", part);
            ForceUiRefresh(setPart.StartAddressName, setPart.OffsetAddressName, setPart.Offset2AddressName, "",
                false /* don't cause inf loop */);
            if (_selectedPreset?.ToneTypeStr == "PCMS")
            {
                var setPCMSTone = _i7domain.PCMSynthToneCommon(part);
                await setPCMSTone.ReadFromIntegraAsync();
                _sourceCachePCMSynthToneCommonParameters.AddOrUpdate(setPCMSTone.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMSTone.StartAddressName, setPCMSTone.OffsetAddressName,
                    setPCMSTone.Offset2AddressName, "", false /* don't cause inf loop */);
                var setPCMSTone2 = _i7domain.PCMSynthToneCommon2(part);
                await setPCMSTone2.ReadFromIntegraAsync();
                _sourceCachePCMSynthToneCommon2Parameters.AddOrUpdate(setPCMSTone2.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMSTone2.StartAddressName, setPCMSTone2.OffsetAddressName,
                    setPCMSTone2.Offset2AddressName, "", false /* don't cause inf loop */);
                var setPCMSToneMFX = _i7domain.PCMSynthToneCommonMFX(part);
                await setPCMSToneMFX.ReadFromIntegraAsync();
                _sourceCachePCMSynthToneCommonMFXParameters.AddOrUpdate(setPCMSToneMFX.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMSToneMFX.StartAddressName, setPCMSToneMFX.OffsetAddressName,
                    setPCMSToneMFX.Offset2AddressName, "", false /* don't cause inf loop */);
                var setPCMSTonePMT = _i7domain.PCMSynthTonePMT(part);
                await setPCMSTonePMT.ReadFromIntegraAsync();
                _sourceCachePCMSynthTonePMTParameters.AddOrUpdate(setPCMSTonePMT.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMSTonePMT.StartAddressName, setPCMSTonePMT.OffsetAddressName,
                    setPCMSTonePMT.Offset2AddressName, "", false /* don't cause inf loop */);
                if (PcmSynthTonePartialViewModels is { } partials)
                    foreach (var p in partials) await p.ResyncPartAsync(part);
            }
            else if (_selectedPreset?.ToneTypeStr == "PCMD")
            {
                var setPCMDKit = _i7domain.PCMDrumKitCommon(part);
                await setPCMDKit.ReadFromIntegraAsync();
                _sourceCachePCMDrumKitCommonParameters.AddOrUpdate(setPCMDKit.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMDKit.StartAddressName, setPCMDKit.OffsetAddressName, setPCMDKit.Offset2AddressName,
                    "", false);
                var setPCMDKit2 = _i7domain.PCMDrumKitCommon2(part);
                await setPCMDKit2.ReadFromIntegraAsync();
                _sourceCachePCMDrumKitCommon2Parameters.AddOrUpdate(setPCMDKit2.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMDKit2.StartAddressName, setPCMDKit2.OffsetAddressName,
                    setPCMDKit2.Offset2AddressName, "", false);
                var setPCMDMfx = _i7domain.PCMDrumKitCommonMFX(part);
                await setPCMDMfx.ReadFromIntegraAsync();
                _sourceCachePCMDrumKitCommonMFXParameters.AddOrUpdate(setPCMDMfx.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMDMfx.StartAddressName, setPCMDMfx.OffsetAddressName, setPCMDMfx.Offset2AddressName,
                    "", false);
                var setPCMDCompeq = _i7domain.PCMDrumKitCompEQ(part);
                await setPCMDCompeq.ReadFromIntegraAsync();
                _sourceCachePCMDrumKitCompEQParameters.AddOrUpdate(setPCMDCompeq.GetRelevantParameters(true, true));
                ForceUiRefresh(setPCMDCompeq.StartAddressName, setPCMDCompeq.OffsetAddressName,
                    setPCMDCompeq.Offset2AddressName, "", false);
                if (PcmDrumKitPartialViewModels is { } partials)
                    foreach (var p in partials) await p.ResyncPartAsync(part);
            }
            else if (_selectedPreset?.ToneTypeStr == "SN-S")
            {
                var setSNS = _i7domain.SNSynthToneCommon(part);
                await setSNS.ReadFromIntegraAsync();
                _sourceCacheSNSynthToneCommonParameters.AddOrUpdate(setSNS.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNS.StartAddressName, setSNS.OffsetAddressName, setSNS.Offset2AddressName, "", false);
                var setSNSMFX = _i7domain.SNSynthToneCommonMFX(part);
                await setSNSMFX.ReadFromIntegraAsync();
                _sourceCacheSNSynthToneCommonMFXParameters.AddOrUpdate(setSNSMFX.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNSMFX.StartAddressName, setSNSMFX.OffsetAddressName, setSNSMFX.Offset2AddressName,
                    "", false);
                if (SNSynthTonePartialViewModels is { } partials)
                    foreach (var p in partials) await p.ResyncPartAsync(part);
            }
            else if (_selectedPreset?.ToneTypeStr == "SN-A")
            {
                var setSNA = _i7domain.SNAcousticToneCommon(part);
                await setSNA.ReadFromIntegraAsync();
                _sourceCacheSNAcousticToneCommonParameters.AddOrUpdate(setSNA.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNA.StartAddressName, setSNA.OffsetAddressName, setSNA.Offset2AddressName, "", false);
                var setSNAMFX = _i7domain.SNAcousticToneCommonMFX(part);
                await setSNAMFX.ReadFromIntegraAsync();
                _sourceCacheSNAcousticToneCommonMFXParameters.AddOrUpdate(setSNAMFX.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNAMFX.StartAddressName, setSNAMFX.OffsetAddressName, setSNAMFX.Offset2AddressName,
                    "", false);
            }
            else if (_selectedPreset?.ToneTypeStr == "SN-D")
            {
                var setSNDKit = _i7domain.SNDrumKitCommon(part);
                await setSNDKit.ReadFromIntegraAsync();
                _sourceCacheSNDrumKitCommonParameters.AddOrUpdate(setSNDKit.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNDKit.StartAddressName, setSNDKit.OffsetAddressName, setSNDKit.Offset2AddressName,
                    "", false);
                var setSNDMfx = _i7domain.SNDrumKitCommonMFX(part);
                await setSNDMfx.ReadFromIntegraAsync();
                _sourceCacheSNDrumKitCommonMFXParameters.AddOrUpdate(setSNDMfx.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNDMfx.StartAddressName, setSNDMfx.OffsetAddressName, setSNDMfx.Offset2AddressName,
                    "", false);
                var setSNDCompeq = _i7domain.SNDrumKitCompEQ(part);
                await setSNDCompeq.ReadFromIntegraAsync();
                _sourceCacheSNDrumKitCompEQParameters.AddOrUpdate(setSNDCompeq.GetRelevantParameters(true, true));
                ForceUiRefresh(setSNDCompeq.StartAddressName, setSNDCompeq.OffsetAddressName,
                    setSNDCompeq.Offset2AddressName, "", false);
                if (SNDrumKitPartialViewModels is { } partials)
                    foreach (var p in partials) await p.ResyncPartAsync(part);
            }

            // Again only if the Studio Set Part read above answered -- this repeats the preselect after
            // the tone domains have been re-read, it does not re-derive it from fresher data.
            if (setPartAnswered)
                PreSelectConfiguredPreset(setPart);

            this.RaisePropertyChanged(nameof(SelectedPresetIsPCMSynthTone));
            this.RaisePropertyChanged(nameof(SelectedPresetIsPCMDrumKit));
            this.RaisePropertyChanged(nameof(SelectedPresetIsSNSynthTone));
            this.RaisePropertyChanged(nameof(SelectedPresetIsSNAcousticTone));
            this.RaisePropertyChanged(nameof(SelectedPresetIsSNDrumKit));

            // Avalonia #16879 workaround: a TabControl keeps displaying the content of a selected
            // TabItem even after that tab is hidden via IsVisible. Point ToneTabKey at the new tone
            // type so TabControlBehaviors.SelectTabByTag selects that type's main (now-visible) tab,
            // dropping the previous type's stale content. RaiseAndSetIfChanged only fires on an actual
            // change, so browsing presets of the same type leaves the user's current tab alone.
            ToneTabKey = _selectedPreset?.ToneTypeStr ?? "";
        }
    }
}
