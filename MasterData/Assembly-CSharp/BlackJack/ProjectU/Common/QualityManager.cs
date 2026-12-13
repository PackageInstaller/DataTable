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

	private const string _0024VXA = "ProjectU_QualitySetting";

	private const string _0024wXA = "ProjectU_FpsSetting";

	private const string _0024WXA = "ProjectU_ResolutionSetting";

	private EQuality _0024xXA;

	private EFps _0024XXA;

	private EResolution _0024yXA;

	[CompilerGenerated]
	private ShadowmaskMode _0024YXA;

	[CompilerGenerated]
	private bool _0024zXA;

	private bool _0024ZXA = true;

	private float _0024ayA;

	public EQuality CurrentQuality
	{
		get
		{
			return _0024xXA;
		}
		set
		{
			_0024WOb(value);
		}
	}

	public EFps CurrentFps
	{
		get
		{
			return _0024XXA;
		}
		set
		{
			_0024yOb(value);
		}
	}

	public EResolution CurrentResolution
	{
		get
		{
			return _0024yXA;
		}
		set
		{
			_0024ZOb(value);
		}
	}

	public ShadowmaskMode ShadowMode
	{
		[CompilerGenerated]
		get
		{
			return _0024YXA;
		}
		[CompilerGenerated]
		private set
		{
			_0024YXA = value;
		}
	}

	public bool FSR
	{
		[CompilerGenerated]
		get
		{
			return _0024zXA;
		}
		[CompilerGenerated]
		set
		{
			_0024zXA = value;
		}
	}

	public bool EHFEnable
	{
		get
		{
			return _0024ZXA;
		}
		set
		{
			_0024XOb(value);
		}
	}

	protected override void Init()
	{
		_0024YOb();
		FSR = false;
		EHFEnable = true;
		EQuality eQuality = _0024TOb();
		if (eQuality == EQuality.EDefault)
		{
			if (_0024sOb())
			{
				eQuality = EQuality.EHigh;
				_0024yXA = EResolution.EHigh;
				_0024ZOb(_0024yXA, _1: true);
				_0024yOb(EFps.EHigh, _1: true);
			}
			else
			{
				switch (DeviceInfoRatingHelper._0024LNb())
				{
				case DeviceRatingLevel.DeviceRatingLevel_Perfect:
					eQuality = EQuality.EHigh;
					_0024yXA = EResolution.EHigh;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_High:
					eQuality = EQuality.EHigh;
					_0024yXA = EResolution.ENormal;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_Medium:
					eQuality = EQuality.EMiddle;
					_0024yXA = EResolution.ENormal;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_Low:
					eQuality = EQuality.ELow;
					_0024yXA = EResolution.ENormal;
					break;
				default:
					eQuality = EQuality.EMiddle;
					_0024yXA = EResolution.ENormal;
					break;
				}
				_0024ZOb(_0024yXA, _1: true);
				_0024yOb(EFps.ENormal, _1: true);
			}
		}
		else
		{
			_0024XXA = _0024uOb();
			_0024yOb(_0024XXA, _1: true);
			_0024yXA = _0024UOb();
			_0024ZOb(_0024yXA, _1: true);
		}
		_0024WOb(eQuality, _1: true);
		Singleton<EventManager>.Instance._0024rNb(EventID.GameState_Change, (ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE, ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE2) =>
		{
			Debug.Log("[QualityManager] OnChangeFps: " + e_GAMESTATE);
			if (e_GAMESTATE == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
			{
				if (_0024XXA == EFps.EHigh || _0024XXA == EFps.EBattleHigh)
				{
					_0024zOb(60);
				}
				else if (_0024XXA == EFps.ENormal)
				{
					_0024zOb(30);
				}
			}
			else if (_0024XXA == EFps.EHigh)
			{
				_0024zOb(60);
			}
			else
			{
				_0024zOb(30);
			}
		});
		base.Init();
	}

	private bool _0024sOb()
	{
		return false;
	}

	private bool _0024SOb()
	{
		return false;
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024TNb(EventID.GameState_Change, (ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE, ProjectUGameStateMachine.E_GAMESTATE e_GAMESTATE2) =>
		{
			Debug.Log("[QualityManager] OnChangeFps: " + e_GAMESTATE);
			if (e_GAMESTATE == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
			{
				if (_0024XXA == EFps.EHigh || _0024XXA == EFps.EBattleHigh)
				{
					_0024zOb(60);
				}
				else if (_0024XXA == EFps.ENormal)
				{
					_0024zOb(30);
				}
			}
			else if (_0024XXA == EFps.EHigh)
			{
				_0024zOb(60);
			}
			else
			{
				_0024zOb(30);
			}
		});
		base.UnInit();
	}

	private void _0024tOb(ProjectUGameStateMachine.E_GAMESTATE _1, ProjectUGameStateMachine.E_GAMESTATE _1)
	{
		Debug.Log("[QualityManager] OnChangeFps: " + _1);
		if (_1 == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			if (_0024XXA == EFps.EHigh || _0024XXA == EFps.EBattleHigh)
			{
				_0024zOb(60);
			}
			else if (_0024XXA == EFps.ENormal)
			{
				_0024zOb(30);
			}
		}
		else if (_0024XXA == EFps.EHigh)
		{
			_0024zOb(60);
		}
		else
		{
			_0024zOb(30);
		}
	}

	private EQuality _0024TOb()
	{
		if (PlayerPrefs.HasKey("ProjectU_QualitySetting"))
		{
			return (EQuality)PlayerPrefs.GetInt("ProjectU_QualitySetting");
		}
		return EQuality.EDefault;
	}

	private EFps _0024uOb()
	{
		if (PlayerPrefs.HasKey("ProjectU_FpsSetting"))
		{
			return (EFps)PlayerPrefs.GetInt("ProjectU_FpsSetting");
		}
		return EFps.ENormal;
	}

	private EResolution _0024UOb()
	{
		if (PlayerPrefs.HasKey("ProjectU_ResolutionSetting"))
		{
			return (EResolution)PlayerPrefs.GetInt("ProjectU_ResolutionSetting");
		}
		return EResolution.ENormal;
	}

	public void _0024vOb()
	{
		int currentQuality = (int)CurrentQuality;
		PlayerPrefs.SetInt("ProjectU_QualitySetting", currentQuality);
	}

	public void _0024VOb()
	{
		int currentFps = (int)CurrentFps;
		PlayerPrefs.SetInt("ProjectU_FpsSetting", currentFps);
	}

	public void _0024wOb()
	{
		int currentResolution = (int)CurrentResolution;
		PlayerPrefs.SetInt("ProjectU_ResolutionSetting", currentResolution);
	}

	private void _0024WOb(EQuality _1, bool _1 = false)
	{
		if ((_0024xXA != _1) | _1)
		{
			_0024xXA = _1;
			Debug.Log("[QualityManager] Quality: " + _0024xXA);
			_0024xOb();
		}
	}

	private void _0024xOb()
	{
		_0024bpb(CurrentQuality);
		_0024Bpb(CurrentQuality);
		_0024cpb(CurrentQuality);
		Singleton<EventManager>.Instance._0024VNb(EventID.Quality_Change, (int)CurrentQuality);
	}

	public void _0024XOb(bool _1)
	{
		_0024ZXA = _1;
		Singleton<EventManager>.Instance._0024VNb(EventID.EHF_Change, _0024ZXA);
	}

	private void _0024yOb(EFps _1, bool _1 = false)
	{
		FrameRateOverrideManager._0024NOb(60);
	}

	private void _0024YOb()
	{
		int refreshRate = Screen.currentResolution.refreshRate;
		int num = 90;
		int num2 = 150;
		int num3 = 200;
		int num4 = 1;
		if (refreshRate > num3)
		{
			num4 = 4;
		}
		else
		{
			num4 = ((refreshRate > num2) ? 3 : ((refreshRate <= num) ? 1 : 2));
		}
		FrameRateOverrideManager._0024oOb(num4);
	}

	private void _0024zOb(int _1)
	{
		Debug.Log("[QualityManager] SetFpsInternal: " + _1);
		FrameRateOverrideManager._0024NOb(_1);
	}

	public void _0024ZOb(EResolution _1, bool _1 = false)
	{
	}

	public void _0024apb(int _1, int _1, bool _1 = false)
	{
		if (_0024SOb() && _0024yXA == EResolution.EHigh)
		{
			Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, fullscreen: true);
			UScreen._0024fpb(-1, -1);
			Debug.Log("[QualityManager] Use native iPad resolution.");
			return;
		}
		float num = (float)_1 / (float)_1;
		if (Mathf.Abs(num - _0024ayA) < 0.4f)
		{
			Debug.Log($"[QualityManager] Resolution: curRatio={num}; lastRatio={_0024ayA}");
			return;
		}
		int num2 = 1920;
		int num3 = 1080;
		if (_0024yXA == EResolution.EHigh)
		{
			num2 = Mathf.CeilToInt(num * 1080f);
			num3 = 1080;
		}
		else if (_0024yXA == EResolution.ENormal)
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
			_0024ayA = num;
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
			UScreen._0024fpb(num2, num3);
		}
		else
		{
			FsrRender.Instance.SetFsrGrade(FSRGrade.None);
			UScreen._0024fpb(-1, -1);
		}
	}

	private EQuality _0024Apb()
	{
		return EQuality.EHigh;
	}

	private void _0024bpb(EQuality _1)
	{
		Graphics.activeTier = GraphicsTier.Tier3;
	}

	private void _0024Bpb(EQuality _1)
	{
		QualitySettings.pixelLightCount = 4;
		QualitySettings.antiAliasing = 8;
		QualitySettings.shadows = ShadowQuality.All;
		QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
		QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
		QualitySettings.lodBias = 2f;
		ShadowMode = QualitySettings.shadowmaskMode;
	}

	public void _0024cpb(EQuality _1)
	{
		if (Singleton<ProjectUGameStateMachine>.Instance._0024GOb() != ProjectUGameStateMachine.E_GAMESTATE.E_LOGIN)
		{
			QualitySettings.masterTextureLimit = 0;
		}
	}
}
