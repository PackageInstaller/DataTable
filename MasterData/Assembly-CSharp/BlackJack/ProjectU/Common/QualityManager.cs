using System;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackJack.ProjectU.Common;

public class QualityManager : Singleton<QualityManager>
{
	public enum EQuality
	{
		ELow,
		EMiddle,
		EHigh,
		EDefault
	}

	public enum EFps
	{
		EHigh,
		EBattleHigh,
		ENormal
	}

	public enum EResolution
	{
		EHigh,
		ENormal
	}

	private const string _0024EwA = "ProjectU_QualitySetting";

	private const string _0024fwA = "ProjectU_FpsSetting";

	private const string _0024FwA = "ProjectU_ResolutionSetting";

	private EQuality _0024gwA;

	private EFps _0024GwA;

	private EResolution _0024hwA;

	[CompilerGenerated]
	private ShadowmaskMode _0024HwA;

	[CompilerGenerated]
	private bool _0024iwA;

	private bool _0024IwA = true;

	private float _0024jwA;

	public EQuality CurrentQuality
	{
		get
		{
			return _0024gwA;
		}
		set
		{
			_0024tOb(value);
		}
	}

	public EFps CurrentFps
	{
		get
		{
			return _0024GwA;
		}
		set
		{
			_0024UOb(value);
		}
	}

	public EResolution CurrentResolution
	{
		get
		{
			return _0024hwA;
		}
		set
		{
			_0024wOb(value);
		}
	}

	public ShadowmaskMode ShadowMode
	{
		[CompilerGenerated]
		get
		{
			return _0024HwA;
		}
		[CompilerGenerated]
		private set
		{
			_0024HwA = value;
		}
	}

	public bool FSR
	{
		[CompilerGenerated]
		get
		{
			return _0024iwA;
		}
		[CompilerGenerated]
		set
		{
			_0024iwA = value;
		}
	}

	public bool EHFEnable
	{
		get
		{
			return _0024IwA;
		}
		set
		{
			_0024uOb(value);
		}
	}

	protected override void Init()
	{
		_0024vOb();
		FSR = false;
		EHFEnable = true;
		EQuality eQuality = _0024qOb();
		if (eQuality == EQuality.EDefault)
		{
			if (_0024OOb())
			{
				eQuality = EQuality.EHigh;
				_0024hwA = EResolution.EHigh;
				_0024wOb(_0024hwA, _1: true);
				_0024UOb(EFps.EHigh, _1: true);
			}
			else
			{
				switch (DeviceInfoRatingHelper._0024iNb())
				{
				case DeviceRatingLevel.DeviceRatingLevel_Perfect:
					eQuality = EQuality.EHigh;
					_0024hwA = EResolution.EHigh;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_High:
					eQuality = EQuality.EHigh;
					_0024hwA = EResolution.ENormal;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_Medium:
					eQuality = EQuality.EMiddle;
					_0024hwA = EResolution.ENormal;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_Low:
					eQuality = EQuality.ELow;
					_0024hwA = EResolution.ENormal;
					break;
				default:
					eQuality = EQuality.EMiddle;
					_0024hwA = EResolution.ENormal;
					break;
				}
				_0024wOb(_0024hwA, _1: true);
				_0024UOb(EFps.ENormal, _1: true);
			}
		}
		else
		{
			_0024GwA = _0024QOb();
			_0024UOb(_0024GwA, _1: true);
			_0024hwA = _0024rOb();
			_0024wOb(_0024hwA, _1: true);
		}
		_0024tOb(eQuality, _1: true);
		Singleton<EventManager>.Instance._0024NNb(EventID.GameState_Change, (ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE, ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE2) =>
		{
			Debug.Log("[QualityManager] OnChangeFps: " + e_GAMESTATE);
			if (e_GAMESTATE == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
			{
				if (_0024GwA == EFps.EHigh || _0024GwA == EFps.EBattleHigh)
				{
					_0024VOb(60);
				}
				else if (_0024GwA == EFps.ENormal)
				{
					_0024VOb(30);
				}
			}
			else if (_0024GwA == EFps.EHigh)
			{
				_0024VOb(60);
			}
			else
			{
				_0024VOb(30);
			}
		});
		base.Init();
	}

	private bool _0024OOb()
	{
		return false;
	}

	private bool _0024pOb()
	{
		return false;
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024qNb(EventID.GameState_Change, (ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE, ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE2) =>
		{
			Debug.Log("[QualityManager] OnChangeFps: " + e_GAMESTATE);
			if (e_GAMESTATE == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
			{
				if (_0024GwA == EFps.EHigh || _0024GwA == EFps.EBattleHigh)
				{
					_0024VOb(60);
				}
				else if (_0024GwA == EFps.ENormal)
				{
					_0024VOb(30);
				}
			}
			else if (_0024GwA == EFps.EHigh)
			{
				_0024VOb(60);
			}
			else
			{
				_0024VOb(30);
			}
		});
		base.UnInit();
	}

	private void _0024POb(ProjectUGameStateMachine.E_GAMESTATE _1, ProjectUGameStateMachine.E_GAMESTATE _1)
	{
		Debug.Log("[QualityManager] OnChangeFps: " + _1);
		if (_1 == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			if (_0024GwA == EFps.EHigh || _0024GwA == EFps.EBattleHigh)
			{
				_0024VOb(60);
			}
			else if (_0024GwA == EFps.ENormal)
			{
				_0024VOb(30);
			}
		}
		else if (_0024GwA == EFps.EHigh)
		{
			_0024VOb(60);
		}
		else
		{
			_0024VOb(30);
		}
	}

	private EQuality _0024qOb()
	{
		if (PlayerPrefs.HasKey("ProjectU_QualitySetting"))
		{
			return (EQuality)PlayerPrefs.GetInt("ProjectU_QualitySetting");
		}
		return EQuality.EDefault;
	}

	private EFps _0024QOb()
	{
		if (PlayerPrefs.HasKey("ProjectU_FpsSetting"))
		{
			return (EFps)PlayerPrefs.GetInt("ProjectU_FpsSetting");
		}
		return EFps.ENormal;
	}

	private EResolution _0024rOb()
	{
		if (PlayerPrefs.HasKey("ProjectU_ResolutionSetting"))
		{
			return (EResolution)PlayerPrefs.GetInt("ProjectU_ResolutionSetting");
		}
		return EResolution.ENormal;
	}

	public void _0024ROb()
	{
		int currentQuality = (int)CurrentQuality;
		PlayerPrefs.SetInt("ProjectU_QualitySetting", currentQuality);
	}

	public void _0024sOb()
	{
		int currentFps = (int)CurrentFps;
		PlayerPrefs.SetInt("ProjectU_FpsSetting", currentFps);
	}

	public void _0024SOb()
	{
		int currentResolution = (int)CurrentResolution;
		PlayerPrefs.SetInt("ProjectU_ResolutionSetting", currentResolution);
	}

	private void _0024tOb(EQuality _1, bool _1 = false)
	{
		if ((_0024gwA != _1) | _1)
		{
			_0024gwA = _1;
			Debug.Log("[QualityManager] Quality: " + _0024gwA);
			_0024TOb();
		}
	}

	private void _0024TOb()
	{
		_0024XOb(CurrentQuality);
		_0024yOb(CurrentQuality);
		_0024YOb(CurrentQuality);
		Singleton<EventManager>.Instance._0024sNb(EventID.Quality_Change, (int)CurrentQuality);
	}

	public void _0024uOb(bool _1)
	{
		_0024IwA = _1;
		Singleton<EventManager>.Instance._0024sNb(EventID.EHF_Change, _0024IwA);
	}

	private void _0024UOb(EFps _1, bool _1 = false)
	{
		if (_1 || _1 != _0024GwA)
		{
			_0024GwA = _1;
			Debug.Log("[QualityManager] FPS: " + _0024GwA);
			_0024POb(Singleton<ProjectUGameStateMachine>.Instance._0024dOb(), Singleton<ProjectUGameStateMachine>.Instance._0024DOb());
		}
	}

	private void _0024vOb()
	{
	}

	private void _0024VOb(int _1)
	{
		Debug.Log("[QualityManager] SetFpsInternal: " + _1);
		FrameRateOverrideManager._0024kOb(_1);
	}

	public void _0024wOb(EResolution _1, bool _1 = false)
	{
		if (_1 || _1 != _0024hwA)
		{
			_0024hwA = _1;
			Debug.Log("[QualityManager] Resolution: " + _0024hwA);
			_0024jwA = 0f;
			_0024WOb(Display.main.systemWidth, Display.main.systemHeight);
		}
	}

	public void _0024WOb(int _1, int _1, bool _1 = false)
	{
		if (_0024pOb() && _0024hwA == EResolution.EHigh)
		{
			Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, fullscreen: true);
			UScreen._0024Bpb(-1, -1);
			Debug.Log("[QualityManager] Use native iPad resolution.");
			return;
		}
		float num = (float)_1 / (float)_1;
		if (Mathf.Abs(num - _0024jwA) < 0.4f)
		{
			Debug.Log($"[QualityManager] Resolution: curRatio={num}; lastRatio={_0024jwA}");
			return;
		}
		int num2 = 1920;
		int num3 = 1080;
		if (_0024hwA == EResolution.EHigh)
		{
			num2 = Mathf.CeilToInt(num * 1080f);
			num3 = 1080;
		}
		else if (_0024hwA == EResolution.ENormal)
		{
			num2 = Mathf.CeilToInt(num * 720f);
			num3 = 720;
		}
		Debug.Log($"[ConfigurationChanged] Resolution Pre: Width={num2} Height={num3} SetWidth={_1} SetHeight={_1}");
		if (!SystemInfo.deviceModel.ToLower().Contains("huawei") && !SystemInfo.deviceModel.ToLower().Contains("vivo") && !_1)
		{
			num2 = Mathf.Min(num2, _1);
			num3 = Mathf.Min(num3, _1);
		}
		if (_1 && num3 == Display.main.systemHeight && Math.Abs(Display.main.systemWidth - num2) < 400)
		{
			Debug.Log($"[QualityManager] Resolution: Width{num2} Height{num3} systemWidth{Display.main.systemWidth} systemHeight{Display.main.systemHeight}");
			num2 = Display.main.systemWidth;
		}
		if (num2 > num3)
		{
			_0024jwA = num;
			Screen.SetResolution(num2, num3, fullscreen: true);
			Debug.Log($"[QualityManager] Resolution: Width{num2} Height{num3}");
		}
		int num4 = num3;
		FSRGrade fsrGrade = FSRGrade.Ultra_Quality;
		if (FSR)
		{
			int num5 = Mathf.CeilToInt(num * (float)num4);
			if (FsrRender.m_gmTestGrade != FSRGrade.None)
			{
				fsrGrade = FsrRender.m_gmTestGrade;
			}
			FsrRender.Instance.SetFsrGrade(fsrGrade);
			float renderTextureScale = FsrRender.Instance.GetRenderTextureScale();
			num3 = Mathf.FloorToInt(renderTextureScale * (float)num4);
			num2 = Mathf.FloorToInt(renderTextureScale * (float)num5);
			UScreen._0024Bpb(num2, num3);
		}
		else
		{
			FsrRender.Instance.SetFsrGrade(FSRGrade.None);
			UScreen._0024Bpb(-1, -1);
		}
	}

	private EQuality _0024xOb()
	{
		EQuality eQuality = EQuality.EHigh;
		int systemMemorySize = SystemInfo.systemMemorySize;
		if (systemMemorySize >= 3072 && SystemInfo.processorCount >= 4)
		{
			return EQuality.EHigh;
		}
		if (systemMemorySize <= 2048 || SystemInfo.processorCount <= 2)
		{
			return EQuality.ELow;
		}
		return EQuality.EMiddle;
	}

	private void _0024XOb(EQuality _1)
	{
		if (Graphics.activeTier != (GraphicsTier)_1)
		{
			Graphics.activeTier = GraphicsTier.Tier3;
		}
	}

	private void _0024yOb(EQuality _1)
	{
		switch (_1)
		{
		case EQuality.EHigh:
			QualitySettings.pixelLightCount = 3;
			QualitySettings.antiAliasing = 0;
			QualitySettings.shadows = ShadowQuality.All;
			QualitySettings.shadowResolution = ShadowResolution.High;
			QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
			QualitySettings.lodBias = 1.2f;
			QualitySettings.asyncUploadTimeSlice = 4;
			QualitySettings.asyncUploadBufferSize = 16;
			break;
		case EQuality.EMiddle:
			QualitySettings.pixelLightCount = 2;
			QualitySettings.antiAliasing = 0;
			QualitySettings.shadows = ShadowQuality.HardOnly;
			QualitySettings.shadowResolution = ShadowResolution.High;
			QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
			QualitySettings.lodBias = 1f;
			QualitySettings.asyncUploadTimeSlice = 4;
			QualitySettings.asyncUploadBufferSize = 16;
			break;
		default:
			QualitySettings.pixelLightCount = 1;
			QualitySettings.antiAliasing = 0;
			QualitySettings.shadows = ShadowQuality.HardOnly;
			QualitySettings.shadowResolution = ShadowResolution.Medium;
			QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
			QualitySettings.lodBias = 0.7f;
			QualitySettings.asyncUploadTimeSlice = 2;
			QualitySettings.asyncUploadBufferSize = 4;
			break;
		}
		ShadowMode = QualitySettings.shadowmaskMode;
	}

	public void _0024YOb(EQuality _1)
	{
		if (Singleton<ProjectUGameStateMachine>.Instance._0024dOb() != ProjectUGameStateMachine.E_GAMESTATE.E_LOGIN)
		{
			switch (_1)
			{
			case EQuality.EHigh:
				QualitySettings.masterTextureLimit = 0;
				break;
			case EQuality.EMiddle:
				QualitySettings.masterTextureLimit = 0;
				break;
			case EQuality.ELow:
				QualitySettings.masterTextureLimit = 1;
				break;
			}
		}
	}
}
