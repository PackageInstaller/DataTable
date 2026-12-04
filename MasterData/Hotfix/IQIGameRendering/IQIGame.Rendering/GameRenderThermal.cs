using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AdaptivePerformance;
using UnityEngine.AdaptivePerformance.Google.Android;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace IQIGame.Rendering;

public sealed class GameRenderThermal
{
	private static readonly GameRenderThermal _instance = new GameRenderThermal();

	private readonly SmartThermalPolicy _policy = new SmartThermalPolicy();

	private readonly SmartFrameCadence _cadence = new SmartFrameCadence();

	private List<AdaptivePerformanceScaler> _scalers = new List<AdaptivePerformanceScaler>(32);

	private AndroidBatterySampler _batterySampler;

	private double _nextBatterySample;

	private int _frameLimit;

	private int _frameBeforeLimit;

	private int _lastFrame;

	private UniversalRenderPipelineAsset _asset;

	private float _baseScale;

	private float _writtenScale;

	private float _timer;

	private float _qualityProtectionRemaining;

	private float _severeSeconds;

	private float _bottleneckSeconds;

	private PerformanceBottleneck _bottleneck;

	private PerformanceBottleneck _stableBottleneck;

	private IAdaptivePerformance _boundAp;

	private IDevicePerformanceControl _boundControl;

	private AdaptivePerformanceIndexerSettings _boundIndexerSettings;

	private bool _borrowedControl;

	private bool _borrowedIndexer;

	private bool _controlBefore;

	private bool _indexerBefore;

	private bool _controlYielded;

	private bool _indexerYielded;

	private bool _allowAdditionalLightLimit;

	private string _cooperation = "AP协作尚未采样";

	private string _cooperationHardware;

	private string _cooperationIndexer;

	private PerformanceControlMode _cooperationMode;

	private bool _cooperationDetailsValid;

	private int _revision = -1;

	private int _baseFrameRate;

	private int _observedTargetFrameRate;

	private int _refreshRate;

	private int _savedRefreshRate;

	private int _savedFrameSteps;

	private float _actualFrameMs = float.NaN;

	private float _actualMeanFrameMs = float.NaN;

	private bool _isControlling;

	private bool _smartEnabled;

	private bool _hasOverrides;

	private bool _paused;

	private bool _batteryLimited;

	private bool _apTemperatureUnavailable;

	private bool _detailsValid;

	private bool _contextActive;

	private bool _savedContextValid;

	private bool _restoreContextPending;

	private bool _savedBatteryLimited;

	private int _savedLevel;

	private int _savedBaseFrameRate;

	private float _savedRetryDelay;

	private int _detailLevel;

	private int _detailFps;

	private int _detailCadence;

	private GameRender.LODLevel _detailQuality;

	private float _detailScale;

	private string _reason = "智能控温关闭：使用玩家LOD和原动态帧率";

	private string _effective = "无临时限制";

	private string _signalQuality = "尚未采样";

	public static GameRenderThermal Instance => _instance;

	public bool Enabled => _smartEnabled;

	public bool IsControlling
	{
		get
		{
			if (_smartEnabled)
			{
				return _isControlling;
			}
			return false;
		}
	}

	public string Status => _reason;

	public string Details => _effective;

	public string SignalStatus => _signalQuality;

	public string CooperationStatus => _cooperation;

	public bool AllowAdditionalLightLimit
	{
		get
		{
			return _allowAdditionalLightLimit;
		}
		set
		{
			if (_allowAdditionalLightLimit != value)
			{
				_allowAdditionalLightLimit = value;
				if (!value)
				{
					_policy.RemoveLightRestriction();
					_savedLevel = Mathf.Min(_savedLevel, _savedFrameSteps + 2);
					GameRenderLOD.Instance.SetAdaptiveAdditionalLightLimit(0);
					_detailsValid = false;
				}
			}
		}
	}

	private GameRenderThermal()
	{
	}

	internal void CheckApTemperature()
	{
		IAdaptivePerformance instance = Holder.Instance;
		if (instance == null || !instance.Active || !instance.Initialized || !(instance.Subsystem.PerformanceLevelControl is GoogleAndroidAdaptivePerformanceSubsystem.GoogleAndroidAdaptivePerformanceSubsystemProvider googleAndroidAdaptivePerformanceSubsystemProvider) || (googleAndroidAdaptivePerformanceSubsystemProvider.Capabilities & Feature.TemperatureLevel) == 0)
		{
			return;
		}
		bool flag = !_apTemperatureUnavailable;
		float num = float.NaN;
		if (flag)
		{
			num = instance.ThermalStatus.ThermalMetrics.TemperatureLevel;
			if (SmartThermalPolicy.Finite(num) && num >= 0f)
			{
				return;
			}
			_apTemperatureUnavailable = true;
		}
		googleAndroidAdaptivePerformanceSubsystemProvider.Capabilities &= ~(Feature.TemperatureLevel | Feature.TemperatureTrend);
		if (flag)
		{
			Debug.LogWarning($"[智能控温] AP 温度数据无效（{num}），已停止本次运行的温度查询；重启游戏后重试，热警告和性能功能保留。");
		}
	}

	public void SetPaused(bool paused)
	{
		_paused = paused;
		if (_smartEnabled && ValidateOwnership())
		{
			bool flag = _policy.TrialRemaining > 0f;
			_policy.SuspendObservation();
			ResetSignalObservation();
			if (flag)
			{
				ApplySmartLimits();
			}
			_timer = 0f;
			_nextBatterySample = Time.realtimeSinceStartupAsDouble + 60.0;
			_reason = (paused ? "后台暂停：保留控温限制" : "返回前台：保留限制，重新观察热反馈");
		}
	}

	public bool SetEnabled(bool value)
	{
		if (!value)
		{
			_smartEnabled = false;
			_qualityProtectionRemaining = 0f;
			_savedContextValid = (_restoreContextPending = false);
			GameRender.Instance.UpdateEvent -= OnUpdate;
			Application.quitting -= OnQuitting;
			ReleaseOverrides();
			ReleaseCooperation();
			StopSampling();
			_reason = "智能控温关闭：使用玩家LOD和原动态帧率";
			return true;
		}
		if (_smartEnabled)
		{
			return true;
		}
		if (!Application.isPlaying || _paused)
		{
			_reason = "暂不能开启：不在运行状态或游戏处于后台";
			return false;
		}
		if (GameRenderLOD.IsFullScreenUIEnabled)
		{
			_smartEnabled = true;
			Subscribe();
			_reason = "智能控温已开启：退出全屏设置后建立场景基准并采样";
			return true;
		}
		if (HasCompetingWriter())
		{
			_reason = "暂不能开启：其他AP Scaler或动态倍率正在控制画质";
			return false;
		}
		if (!CaptureBase())
		{
			_reason = "暂不能开启：当前没有有效URP管线";
			return false;
		}
		_smartEnabled = true;
		Subscribe();
		_reason = "智能控温已开启：保持当前LOD，等待有效热反馈";
		return true;
	}

	private bool HasCompetingWriter()
	{
		IAdaptivePerformance instance = Holder.Instance;
		if (instance != null && instance.Active && instance.Initialized && instance.Indexer != null)
		{
			instance.Indexer.GetAllRegisteredScalers(ref _scalers);
			for (int i = 0; i < _scalers.Count; i++)
			{
				if (_scalers.get_Item(i).Enabled || _scalers.get_Item(i).CurrentLevel != 0 || _scalers.get_Item(i).OverrideLevel != -1)
				{
					return true;
				}
			}
		}
		if (Mathf.Approximately(ScalableBufferManager.widthScaleFactor, 1f) && Mathf.Approximately(ScalableBufferManager.heightScaleFactor, 1f) && Mathf.Approximately(AdaptivePerformanceRenderSettings.RenderScaleMultiplier, 1f))
		{
			return !Mathf.Approximately(AdaptivePerformanceRenderSettings.MaxShadowDistanceMultiplier, 1f);
		}
		return true;
	}

	private bool CaptureBase()
	{
		_asset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
		if (_asset == null)
		{
			return false;
		}
		_baseScale = (_writtenScale = _asset.renderScale);
		_baseFrameRate = ((Application.targetFrameRate > 0) ? Application.targetFrameRate : 60);
		_observedTargetFrameRate = Application.targetFrameRate;
		_revision = GameRenderLOD.Instance.AdaptiveBaseRevision;
		_refreshRate = Screen.currentResolution.refreshRate;
		_policy.Start(_baseFrameRate, _refreshRate);
		_batteryLimited = false;
		_detailsValid = false;
		RestoreContextIfPending();
		return true;
	}

	private void UpdateCooperation(IAdaptivePerformance ap)
	{
		if (_boundAp != ap)
		{
			ReleaseCooperation();
			_boundAp = ap;
		}
		if (ap == null || !ap.Active || !ap.Initialized)
		{
			_cooperationDetailsValid = false;
			_cooperation = "AP未就绪：仅使用有效辅助热反馈";
			return;
		}
		IDevicePerformanceControl devicePerformanceControl = ap.DevicePerformanceControl;
		AdaptivePerformanceIndexerSettings adaptivePerformanceIndexerSettings = ((ap.Settings == null) ? null : ap.Settings.indexerSettings);
		if (devicePerformanceControl != _boundControl || adaptivePerformanceIndexerSettings != _boundIndexerSettings)
		{
			ReleaseCooperation();
			_boundAp = ap;
			_boundControl = devicePerformanceControl;
			_boundIndexerSettings = adaptivePerformanceIndexerSettings;
		}
		if (_borrowedControl && !devicePerformanceControl.AutomaticPerformanceControl)
		{
			_borrowedControl = false;
			_controlYielded = true;
		}
		if (_borrowedIndexer && !adaptivePerformanceIndexerSettings.active)
		{
			_borrowedIndexer = false;
			_indexerYielded = true;
		}
		bool flag = devicePerformanceControl != null && ap.SupportedFeature(Feature.PerformanceLevelControl) && (devicePerformanceControl.MaxCpuPerformanceLevel >= 0 || devicePerformanceControl.MaxGpuPerformanceLevel >= 0);
		if (flag && !_borrowedControl && !_controlYielded)
		{
			_controlBefore = devicePerformanceControl.AutomaticPerformanceControl;
			devicePerformanceControl.AutomaticPerformanceControl = true;
			_borrowedControl = true;
		}
		if (adaptivePerformanceIndexerSettings != null && ap.Indexer != null && !_borrowedIndexer && !_indexerYielded)
		{
			_indexerBefore = adaptivePerformanceIndexerSettings.active;
			adaptivePerformanceIndexerSettings.active = true;
			_borrowedIndexer = true;
		}
		string text;
		if (_controlYielded)
		{
			text = "AP自动控制已让权给外部设置";
		}
		else
		{
			text = (flag ? "已请求AP自动性能控制（硬件执行由Provider决定）；不启用画质Scaler" : "设备不支持可用CPU/GPU性能档：仅使用AP反馈与项目降载");
		}
		string text2 = ((adaptivePerformanceIndexerSettings != null && adaptivePerformanceIndexerSettings.active && ap.Indexer != null) ? "Indexer反馈开启" : "Indexer关闭");
		PerformanceControlMode performanceControlMode = devicePerformanceControl?.PerformanceControlMode ?? PerformanceControlMode.System;
		if (!_cooperationDetailsValid || _cooperationHardware != text || _cooperationIndexer != text2 || _cooperationMode != performanceControlMode)
		{
			_cooperationHardware = text;
			_cooperationIndexer = text2;
			_cooperationMode = performanceControlMode;
			_cooperationDetailsValid = true;
			_cooperation = text + "；实际模式=" + performanceControlMode.ToString() + "；" + text2;
		}
	}

	private void ReleaseCooperation()
	{
		if (_borrowedControl && _boundControl != null && _boundControl.AutomaticPerformanceControl)
		{
			_boundControl.AutomaticPerformanceControl = _controlBefore;
		}
		if (_borrowedIndexer && _boundIndexerSettings != null && _boundIndexerSettings.active)
		{
			_boundIndexerSettings.active = _indexerBefore;
		}
		_boundAp = null;
		_boundControl = null;
		_boundIndexerSettings = null;
		_borrowedControl = (_borrowedIndexer = (_controlYielded = (_indexerYielded = false)));
		_cooperationDetailsValid = false;
	}

	private void Subscribe()
	{
		_timer = 0f;
		_nextBatterySample = Time.realtimeSinceStartupAsDouble + 60.0;
		GameRender.Instance.UpdateEvent -= OnUpdate;
		GameRender.Instance.UpdateEvent += OnUpdate;
		Application.quitting -= OnQuitting;
		Application.quitting += OnQuitting;
	}

	private void OnQuitting()
	{
		SetEnabled(value: false);
		_paused = false;
		_contextActive = false;
	}

	private void StopSampling()
	{
		if (_batterySampler != null)
		{
			_batterySampler.Dispose();
		}
		_batterySampler = null;
	}

	private void SampleBatteryIfDue()
	{
		double realtimeSinceStartupAsDouble = Time.realtimeSinceStartupAsDouble;
		if (!(realtimeSinceStartupAsDouble < _nextBatterySample))
		{
			_nextBatterySample = realtimeSinceStartupAsDouble + 60.0;
			if (_batterySampler == null || _batterySampler.Closed)
			{
				_batterySampler = AndroidBatterySampler.TryCreate();
			}
			if (_batterySampler != null)
			{
				_batterySampler.RequestSample();
			}
		}
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		if (!_smartEnabled || _paused)
		{
			return;
		}
		_cadence.Add(unscaledDeltaTime);
		_timer += unscaledDeltaTime;
		if (_timer + 1E-05f < 1f)
		{
			return;
		}
		float seconds = Mathf.Min(Mathf.Max(_timer, 1f), 2f);
		_timer = 0f;
		_actualFrameMs = _cadence.Consume();
		_actualMeanFrameMs = _cadence.MeanMilliseconds;
		try
		{
			SampleBatteryIfDue();
			UpdateSmartThermal(seconds);
		}
		catch (Exception ex)
		{
			SetEnabled(value: false);
			_reason = "智能控温异常退出：" + ex.GetType().Name + "；" + ex.Message;
			Debug.LogWarning(_reason);
		}
	}

	private void UpdateSmartThermal(float seconds)
	{
		if (!ValidateOwnership())
		{
			return;
		}
		if (GameRenderLOD.IsFullScreenUIEnabled)
		{
			bool flag = _policy.TrialRemaining > 0f;
			_policy.SuspendObservation();
			ResetSignalObservation();
			if (flag)
			{
				ApplySmartLimits();
			}
			_timer = 0f;
			_reason = "全屏UI期间暂停调整";
			return;
		}
		if (_asset == null && HasCompetingWriter())
		{
			SetEnabled(value: false);
			_reason = "其他画质控制器介入，智能控温已退出";
			return;
		}
		if (_asset == null && !CaptureBase())
		{
			SetEnabled(value: false);
			_reason = "URP不可用，智能控温已退出";
			return;
		}
		IAdaptivePerformance instance = Holder.Instance;
		UpdateCooperation(instance);
		bool flag2 = instance != null && instance.Active && instance.Initialized;
		ThermalMetrics thermalMetrics = (flag2 ? instance.ThermalStatus.ThermalMetrics : default(ThermalMetrics));
		bool flag3 = flag2 && instance.SupportedFeature(Feature.WarningLevel);
		bool flag4 = flag2 && instance.SupportedFeature(Feature.TemperatureLevel) && SmartThermalPolicy.Finite(thermalMetrics.TemperatureLevel) && thermalMetrics.TemperatureLevel >= 0f && thermalMetrics.TemperatureLevel <= 1f;
		bool flag5 = (flag3 && thermalMetrics.WarningLevel != WarningLevel.NoWarning) || (flag4 && thermalMetrics.TemperatureLevel >= 0.8f);
		bool flag6 = flag3 && thermalMetrics.WarningLevel == WarningLevel.Throttling;
		_severeSeconds = (flag6 ? (_severeSeconds + seconds) : 0f);
		bool flag7 = flag2 && instance.Indexer != null && instance.Settings != null && instance.Settings.indexerSettings != null && instance.Settings.indexerSettings.active;
		bool flag8 = flag7 && IsDecrease(instance.Indexer.ThermalAction);
		bool flag9 = flag2 && instance.SupportedFeature(Feature.TemperatureTrend) && SmartThermalPolicy.Finite(thermalMetrics.TemperatureTrend) && thermalMetrics.TemperatureTrend >= -1f && thermalMetrics.TemperatureTrend <= 1f;
		flag5 |= flag8 & flag4 & flag9;
		SmartBatterySignal smartBatterySignal = ((_batterySampler == null) ? default(SmartBatterySignal) : _batterySampler.Read());
		if (smartBatterySignal.Valid && smartBatterySignal.Hot)
		{
			_batteryLimited = true;
		}
		bool flag10 = flag5 || (smartBatterySignal.Valid && smartBatterySignal.Hot);
		bool flag11 = (flag5 | flag4) || smartBatterySignal.Valid;
		bool cool = !flag10 && (flag4 || smartBatterySignal.Valid) && (!flag4 || thermalMetrics.TemperatureLevel < 0.6f) && (smartBatterySignal.Valid ? smartBatterySignal.Cool : (!_batteryLimited));
		if (!_isControlling & flag11)
		{
			if (HasCompetingWriter() || !CaptureBase())
			{
				SetEnabled(value: false);
				_reason = "热反馈就绪但渲染所有权冲突，智能控温已退出";
				return;
			}
			_isControlling = true;
			if (smartBatterySignal.Valid && smartBatterySignal.Hot)
			{
				_batteryLimited = true;
			}
		}
		if (!flag11 && _policy.Level == 0 && _policy.TrialRemaining == 0f)
		{
			if (_hasOverrides)
			{
				ReleaseOverrides();
			}
			_isControlling = false;
			_signalQuality = "热反馈不足：等待连续分钟样本，不猜测冷热";
			_reason = "智能控温已开启但未接管：无有效热反馈，原动态帧率继续工作";
			return;
		}
		RebaseRefreshRate();
		if (_qualityProtectionRemaining > 0f)
		{
			_qualityProtectionRemaining = Mathf.Max(0f, _qualityProtectionRemaining - seconds);
			_policy.SuspendObservation();
			if (_severeSeconds < 10f)
			{
				_reason = "玩家品质保护期：保持新画质，暂不自动降档";
				return;
			}
			_qualityProtectionRemaining = 0f;
			for (int i = 0; i < 9; i++)
			{
				_policy.Tick(1f, hot: true, severe: true, known: true, cool: false, float.NaN, float.NaN);
			}
		}
		float num = (flag2 ? (instance.PerformanceStatus.FrameTiming.AverageGpuFrameTime * 1000f) : float.NaN);
		float num2 = (flag2 ? (instance.PerformanceStatus.FrameTiming.AverageCpuFrameTime * 1000f) : float.NaN);
		if (!SmartThermalPolicy.Finite(num) || num <= 0f)
		{
			num = float.NaN;
		}
		if (!SmartThermalPolicy.Finite(num2) || num2 <= 0f)
		{
			num2 = float.NaN;
		}
		float frameMs;
		if (SmartThermalPolicy.Finite(_actualFrameMs))
		{
			frameMs = _actualFrameMs;
		}
		else
		{
			frameMs = (flag2 ? (instance.PerformanceStatus.FrameTiming.AverageFrameTime * 1000f) : float.NaN);
		}
		PerformanceBottleneck performanceBottleneck = (flag2 ? instance.PerformanceStatus.PerformanceMetrics.PerformanceBottleneck : PerformanceBottleneck.Unknown);
		if (performanceBottleneck != PerformanceBottleneck.CPU && performanceBottleneck != PerformanceBottleneck.GPU && SmartThermalPolicy.Finite(num) && num > 0f && SmartThermalPolicy.Finite(num2) && num2 > 0f)
		{
			performanceBottleneck = ((num > num2 * 1.2f) ? PerformanceBottleneck.GPU : ((num2 > num * 1.2f) ? PerformanceBottleneck.CPU : PerformanceBottleneck.Unknown));
		}
		if (performanceBottleneck != _bottleneck)
		{
			_bottleneck = performanceBottleneck;
			_bottleneckSeconds = 0f;
		}
		_bottleneckSeconds += seconds;
		if (_bottleneckSeconds >= 10f)
		{
			_stableBottleneck = performanceBottleneck;
		}
		bool allowResolution = _stableBottleneck != PerformanceBottleneck.CPU && performanceBottleneck != PerformanceBottleneck.CPU;
		bool allowLight = _allowAdditionalLightLimit && _stableBottleneck == PerformanceBottleneck.GPU && performanceBottleneck == PerformanceBottleneck.GPU && GameRenderLOD.Instance.CanLimitAdaptiveAdditionalLights;
		_policy.Tick(seconds, flag10, flag6, flag11, cool, num, num2, allowResolution, allowLight, (flag7 && IsDecrease(instance.Indexer.PerformanceAction)) || (SmartThermalPolicy.Finite(_actualMeanFrameMs) && _actualMeanFrameMs < _policy.TargetFrameBudgetMs * 0.9f), frameMs);
		ref string signalQuality = ref _signalQuality;
		string text;
		if (flag5)
		{
			text = "AP报告热压力";
		}
		else if (smartBatterySignal.Valid && smartBatterySignal.Hot)
		{
			text = "电池温升辅助热压力（不是机身温度）";
		}
		else if (flag4)
		{
			text = "AP热水平有效";
		}
		else
		{
			text = (smartBatterySignal.Valid ? "使用电池辅助；AP热水平不可用" : "热反馈不足：等待连续分钟样本，不猜测冷热");
		}
		signalQuality = text;
		ref string reason = ref _reason;
		string text2;
		if (_policy.Decision == 1)
		{
			text2 = "持续热压力：小步降低负载";
		}
		else if (_policy.Decision == 2)
		{
			text2 = "冷却稳定且性能有余量：尝试恢复一档";
		}
		else if (_policy.Decision == 3)
		{
			text2 = "恢复后条件不足：回退一档并延迟重试";
		}
		else if (flag11)
		{
			if (flag10)
			{
				text2 = "热压力观察中：按间隔逐档调整，不超出画质下限";
			}
			else if (_policy.TrialRemaining > 0f)
			{
				text2 = "恢复试升观察中";
			}
			else
			{
				text2 = ((_policy.Level == 0) ? "智能控温开启：保持玩家基础画质" : "保持临时限制，等待持续冷却和恢复后的性能余量");
			}
		}
		else
		{
			text2 = "热反馈丢失：保留已有控温限制，不将未知视为冷却";
		}
		reason = text2;
		ApplySmartLimits();
	}

	private static bool IsDecrease(StateAction action)
	{
		if (action != StateAction.Decrease)
		{
			return action == StateAction.FastDecrease;
		}
		return true;
	}

	private void RebaseRefreshRate()
	{
		int refreshRate = Screen.currentResolution.refreshRate;
		if (_refreshRate != refreshRate)
		{
			_policy.SuspendObservation();
			int frameLevel = _policy.FrameLevel;
			int resolutionLevel = _policy.ResolutionLevel;
			int targetFps = _policy.TargetFps;
			bool flag = _policy.AdditionalLightLimit > 0;
			_refreshRate = refreshRate;
			_policy.Start(_baseFrameRate, refreshRate);
			_detailsValid = false;
			int num = (((resolutionLevel > 0) | flag) ? (_policy.FrameSteps + resolutionLevel + (flag ? 1 : 0)) : Math.Min(frameLevel, _policy.FrameSteps));
			_policy.RestoreRestriction(num, 180f);
			while (frameLevel > 0 && _policy.TargetFps > targetFps && _policy.FrameLevel < _policy.FrameSteps)
			{
				_policy.RestoreRestriction(++num, 180f);
			}
			ResetSignalObservation();
			_savedContextValid = false;
		}
	}

	private bool ValidateOwnership()
	{
		if (!_isControlling && !_hasOverrides)
		{
			return true;
		}
		if (_asset == null)
		{
			return true;
		}
		if (HasCompetingWriter())
		{
			SetEnabled(value: false);
			_reason = "其他画质控制器介入，智能控温已退出";
			return false;
		}
		if (_revision != GameRenderLOD.Instance.AdaptiveBaseRevision || GraphicsSettings.currentRenderPipeline != _asset || !Mathf.Approximately(_asset.renderScale, _writtenScale) || Application.targetFrameRate != _observedTargetFrameRate)
		{
			SetEnabled(value: false);
			_reason = "业务画质或帧率改变，智能控温已退出，以新设置为准";
			return false;
		}
		return true;
	}

	private void ApplySmartLimits()
	{
		if (!(_asset == null) && (_policy.Level != 0 || _hasOverrides))
		{
			_hasOverrides = true;
			GameRenderLOD.Instance.SetAdaptiveAdditionalLightLimit(_allowAdditionalLightLimit ? _policy.AdditionalLightLimit : 0);
			int targetFrameRate = Application.targetFrameRate;
			SetFrameLimit((_policy.FrameLevel > 0) ? _policy.TargetFps : 0);
			if (targetFrameRate != Application.targetFrameRate)
			{
				_cadence.Reset();
				_actualFrameMs = (_actualMeanFrameMs = float.NaN);
			}
			_observedTargetFrameRate = Application.targetFrameRate;
			float num = ((_policy.ResolutionLevel == 0) ? _baseScale : (AdaptiveReflectionResolution.EffectiveRenderScale(_baseScale) * _policy.Scale));
			if (!Mathf.Approximately(num, _writtenScale))
			{
				_writtenScale = num;
				_asset.renderScale = _writtenScale;
				GameRenderLOD.Instance.SetAdaptiveRenderScale(_writtenScale / _baseScale, _baseScale);
			}
			GameRender.LODLevel quality = GameRenderLOD.Instance.Quality;
			int num2 = (SmartThermalPolicy.Finite(_actualFrameMs) ? ((SmartThermalPolicy.Finite(_actualMeanFrameMs) && _actualMeanFrameMs < _policy.TargetFrameBudgetMs * 0.9f) ? 3 : ((_actualFrameMs <= _policy.TargetFrameBudgetMs * 1.05f) ? 1 : 2)) : 0);
			if (!_detailsValid || _detailQuality != quality || _detailLevel != _policy.Level || _detailFps != Application.targetFrameRate || _detailCadence != num2 || !Mathf.Approximately(_detailScale, _writtenScale))
			{
				_detailsValid = true;
				_detailQuality = quality;
				_detailLevel = _policy.Level;
				_detailFps = Application.targetFrameRate;
				_detailScale = _writtenScale;
				_detailCadence = num2;
				_effective = "基础LOD=" + quality.ToString() + "；控温档=" + _policy.Level + "；目标请求帧率=" + Application.targetFrameRate + "；刷新率预算FPS=" + (1000f / _policy.TargetFrameBudgetMs).ToString("0.##") + "；实测节奏=" + num2 switch
				{
					3 => "快于请求，限帧未确认执行", 
					1 => "目标预算内", 
					0 => "样本不足", 
					_ => "慢于请求或存在卡顿", 
				} + "；分辨率倍率=" + (_writtenScale / _baseScale).ToString("0.00") + "；额外光源上限=" + (_allowAdditionalLightLimit ? _policy.AdditionalLightLimit : 0) + "；不调整阴影距离/平面反射/描边/后效";
			}
		}
	}

	private void ReleaseOverrides()
	{
		if (_hasOverrides)
		{
			if (_asset != null && Mathf.Approximately(_asset.renderScale, _writtenScale))
			{
				_asset.renderScale = _baseScale;
			}
			GameRenderLOD.Instance.SetAdaptiveRenderScale(1f);
			GameRenderLOD.Instance.SetAdaptiveAdditionalLightLimit(0);
			SetFrameLimit(0);
		}
		_hasOverrides = false;
		_isControlling = false;
		_asset = null;
		_revision = -1;
		_detailsValid = false;
		_policy.Stop();
		_batteryLimited = false;
		ResetSignalObservation();
		_effective = "已解除控温临时限制，使用当前玩家LOD";
	}

	private void ResetSignalObservation()
	{
		_cadence.Reset();
		_actualFrameMs = (_actualMeanFrameMs = float.NaN);
		_severeSeconds = (_bottleneckSeconds = 0f);
		_bottleneck = (_stableBottleneck = PerformanceBottleneck.Unknown);
	}

	public void ProtectPlayerQuality()
	{
		if (_smartEnabled)
		{
			PrepareForRenderSettingsChange();
			_qualityProtectionRemaining = 120f;
			_policy.SuspendObservation();
			_reason = "玩家品质保护期：保持新画质，暂不自动降档";
		}
	}

	public void PrepareForRenderSettingsChange()
	{
		ReleaseOverrides();
		_timer = 0f;
	}

	public void BeginIndependentContext()
	{
		if (_contextActive)
		{
			return;
		}
		_contextActive = true;
		if (_restoreContextPending)
		{
			_savedContextValid = _smartEnabled;
			_restoreContextPending = false;
			PrepareForRenderSettingsChange();
			return;
		}
		_savedContextValid = _smartEnabled && ValidateOwnership() && _policy.Enabled;
		if (_savedContextValid)
		{
			_policy.SuspendObservation();
			_savedLevel = _policy.Level;
			_savedBaseFrameRate = _baseFrameRate;
			_savedRefreshRate = _refreshRate;
			_savedFrameSteps = _policy.FrameSteps;
			_savedRetryDelay = _policy.RetryDelay;
			_savedBatteryLimited = _batteryLimited;
		}
		PrepareForRenderSettingsChange();
	}

	public void EndIndependentContext()
	{
		if (_contextActive)
		{
			_contextActive = false;
			_restoreContextPending = _smartEnabled && _savedContextValid;
			_savedContextValid = false;
			if (_restoreContextPending && !GameRenderLOD.IsFullScreenUIEnabled && !_paused && (HasCompetingWriter() || !CaptureBase()))
			{
				SetEnabled(value: false);
				_reason = "上下文恢复条件冲突，智能控温已退出";
			}
		}
	}

	private void RestoreContextIfPending()
	{
		if (_restoreContextPending)
		{
			_restoreContextPending = false;
			if (_baseFrameRate == _savedBaseFrameRate && _refreshRate == _savedRefreshRate)
			{
				_policy.RestoreRestriction(_savedLevel, _savedRetryDelay);
				_isControlling = _savedLevel > 0;
				_batteryLimited = _savedBatteryLimited;
				ApplySmartLimits();
				_reason = "已恢复原上下文控温限制，重新观察冷热反馈";
			}
		}
	}

	private void SetFrameLimit(int limit)
	{
		if (limit <= 0)
		{
			if (_frameLimit > 0 && Application.targetFrameRate == _lastFrame)
			{
				GameRenderLOD.LockFrame(_frameBeforeLimit);
			}
			_frameLimit = 0;
			return;
		}
		if (_frameLimit == 0 || Application.targetFrameRate != _lastFrame)
		{
			_frameBeforeLimit = Application.targetFrameRate;
		}
		_frameLimit = limit;
		int a;
		if (Application.targetFrameRate != _lastFrame)
		{
			a = ((Application.targetFrameRate > 0) ? Application.targetFrameRate : 60);
		}
		else
		{
			a = ((_frameBeforeLimit > 0) ? _frameBeforeLimit : 60);
		}
		_lastFrame = Mathf.Min(a, limit);
		if (Application.targetFrameRate != _lastFrame)
		{
			GameRenderLOD.LockFrame(_lastFrame);
		}
	}
}
