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

	private const string _0024tyA = "ProjectU_QualitySetting";

	private const string _0024TyA = "ProjectU_FpsSetting";

	private const string _0024uyA = "ProjectU_ResolutionSetting";

	private EQuality _0024UyA;

	private EFps _0024vyA;

	private EResolution _0024VyA;

	[CompilerGenerated]
	private ShadowmaskMode _0024wyA;

	[CompilerGenerated]
	private bool _0024WyA;

	private bool _0024xyA = true;

	private float _0024XyA;

	public EQuality CurrentQuality
	{
		get
		{
			return _0024UyA;
		}
		set
		{
			_0024ePb(value);
		}
	}

	public EFps CurrentFps
	{
		get
		{
			return _0024vyA;
		}
		set
		{
			_0024FPb(value);
		}
	}

	public EResolution CurrentResolution
	{
		get
		{
			return _0024VyA;
		}
		set
		{
			_0024hPb(value);
		}
	}

	public ShadowmaskMode ShadowMode
	{
		[CompilerGenerated]
		get
		{
			return _0024wyA;
		}
		[CompilerGenerated]
		private set
		{
			_0024wyA = value;
		}
	}

	public bool FSR
	{
		[CompilerGenerated]
		get
		{
			return _0024WyA;
		}
		[CompilerGenerated]
		set
		{
			_0024WyA = value;
		}
	}

	public bool EHFEnable
	{
		get
		{
			return _0024xyA;
		}
		set
		{
			_0024fPb(value);
		}
	}

	protected override void Init()
	{
		_0024gPb();
		FSR = false;
		EHFEnable = true;
		EQuality eQuality = _0024bPb();
		if (eQuality == EQuality.EDefault)
		{
			if (_0024Zpb())
			{
				eQuality = EQuality.EHigh;
				_0024VyA = EResolution.EHigh;
				_0024hPb(_0024VyA, p2: true);
				_0024FPb(EFps.EHigh, p2: true);
			}
			else
			{
				switch (DeviceInfoRatingHelper._0024Rob())
				{
				case DeviceRatingLevel.DeviceRatingLevel_Perfect:
					eQuality = EQuality.EHigh;
					_0024VyA = EResolution.EHigh;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_High:
					eQuality = EQuality.EHigh;
					_0024VyA = EResolution.ENormal;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_Medium:
					eQuality = EQuality.EMiddle;
					_0024VyA = EResolution.ENormal;
					break;
				case DeviceRatingLevel.DeviceRatingLevel_Low:
					eQuality = EQuality.ELow;
					_0024VyA = EResolution.ENormal;
					break;
				default:
					eQuality = EQuality.EMiddle;
					_0024VyA = EResolution.ENormal;
					break;
				}
				_0024hPb(_0024VyA, p2: true);
				_0024FPb(EFps.ENormal, p2: true);
			}
		}
		else
		{
			_0024vyA = _0024BPb();
			_0024FPb(_0024vyA, p2: true);
			_0024VyA = _0024cPb();
			_0024hPb(_0024VyA, p2: true);
		}
		_0024ePb(eQuality, p2: true);
		Singleton<EventManager>.Instance._0024xob(EventID.GameState_Change, (ProjectUGameStateMachine.E_GAMESTATE p1, ProjectUGameStateMachine.E_GAMESTATE p2) =>
		{
			Debug.Log("[QualityManager] OnChangeFps: " + p1);
			if (p1 == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
			{
				if (_0024vyA == EFps.EHigh || _0024vyA == EFps.EBattleHigh)
				{
					_0024GPb(60);
				}
				else if (_0024vyA == EFps.ENormal)
				{
					_0024GPb(30);
				}
			}
			else if (_0024vyA == EFps.EHigh)
			{
				_0024GPb(60);
			}
			else
			{
				_0024GPb(30);
			}
		});
		base.Init();
	}

	private bool _0024Zpb()
	{
		return false;
	}

	private bool _0024aPb()
	{
		return false;
	}

	protected override void UnInit()
	{
		Singleton<EventManager>.Instance._0024Zob(EventID.GameState_Change, (ProjectUGameStateMachine.E_GAMESTATE p1, ProjectUGameStateMachine.E_GAMESTATE p2) =>
		{
			Debug.Log("[QualityManager] OnChangeFps: " + p1);
			if (p1 == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
			{
				if (_0024vyA == EFps.EHigh || _0024vyA == EFps.EBattleHigh)
				{
					_0024GPb(60);
				}
				else if (_0024vyA == EFps.ENormal)
				{
					_0024GPb(30);
				}
			}
			else if (_0024vyA == EFps.EHigh)
			{
				_0024GPb(60);
			}
			else
			{
				_0024GPb(30);
			}
		});
		base.UnInit();
	}

	private void _0024APb(ProjectUGameStateMachine.E_GAMESTATE p1, ProjectUGameStateMachine.E_GAMESTATE p2)
	{
		Debug.Log("[QualityManager] OnChangeFps: " + p1);
		if (p1 == ProjectUGameStateMachine.E_GAMESTATE.E_BATTLE)
		{
			if (_0024vyA == EFps.EHigh || _0024vyA == EFps.EBattleHigh)
			{
				_0024GPb(60);
			}
			else if (_0024vyA == EFps.ENormal)
			{
				_0024GPb(30);
			}
		}
		else if (_0024vyA == EFps.EHigh)
		{
			_0024GPb(60);
		}
		else
		{
			_0024GPb(30);
		}
	}

	private EQuality _0024bPb()
	{
		if (PlayerPrefs.HasKey("ProjectU_QualitySetting"))
		{
			return (EQuality)PlayerPrefs.GetInt("ProjectU_QualitySetting");
		}
		return EQuality.EDefault;
	}

	private EFps _0024BPb()
	{
		if (PlayerPrefs.HasKey("ProjectU_FpsSetting"))
		{
			return (EFps)PlayerPrefs.GetInt("ProjectU_FpsSetting");
		}
		return EFps.ENormal;
	}

	private EResolution _0024cPb()
	{
		if (PlayerPrefs.HasKey("ProjectU_ResolutionSetting"))
		{
			return (EResolution)PlayerPrefs.GetInt("ProjectU_ResolutionSetting");
		}
		return EResolution.ENormal;
	}

	public void _0024CPb()
	{
		int currentQuality = (int)CurrentQuality;
		PlayerPrefs.SetInt("ProjectU_QualitySetting", currentQuality);
	}

	public void _0024dPb()
	{
		int currentFps = (int)CurrentFps;
		PlayerPrefs.SetInt("ProjectU_FpsSetting", currentFps);
	}

	public void _0024DPb()
	{
		int currentResolution = (int)CurrentResolution;
		PlayerPrefs.SetInt("ProjectU_ResolutionSetting", currentResolution);
	}

	private void _0024ePb(EQuality p1, bool p2 = false)
	{
		if ((_0024UyA != p1) | p2)
		{
			_0024UyA = p1;
			Debug.Log("[QualityManager] Quality: " + _0024UyA);
			_0024EPb();
		}
	}

	private void _0024EPb()
	{
		_0024IPb(CurrentQuality);
		_0024jPb(CurrentQuality);
		_0024JPb(CurrentQuality);
		Singleton<EventManager>.Instance._0024BOb(EventID.Quality_Change, (int)CurrentQuality);
	}

	public void _0024fPb(bool p1)
	{
		_0024xyA = p1;
		Singleton<EventManager>.Instance._0024BOb(EventID.EHF_Change, _0024xyA);
	}

	private void _0024FPb(EFps p1, bool p2 = false)
	{
		FrameRateOverrideManager._0024vpb(60);
	}

	private void _0024gPb()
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
		FrameRateOverrideManager._0024Vpb(num4);
	}

	private void _0024GPb(int p1)
	{
		Debug.Log("[QualityManager] SetFpsInternal: " + p1);
		FrameRateOverrideManager._0024vpb(p1);
	}

	public void _0024hPb(EResolution p1, bool p2 = false)
	{
	}

	public void _0024HPb(int p1, int p2, bool p3 = false)
	{
		if (_0024aPb() && _0024VyA == EResolution.EHigh)
		{
			Screen.SetResolution(Display.main.systemWidth, Display.main.systemHeight, fullscreen: true);
			UScreen._0024MPb(-1, -1);
			Debug.Log("[QualityManager] Use native iPad resolution.");
			return;
		}
		float num = (float)p1 / (float)p2;
		if (Mathf.Abs(num - _0024XyA) < 0.4f)
		{
			Debug.Log($"[QualityManager] Resolution: curRatio={num}; lastRatio={_0024XyA}");
			return;
		}
		int num2 = 1920;
		int num3 = 1080;
		if (_0024VyA == EResolution.EHigh)
		{
			num2 = Mathf.CeilToInt(num * 1080f);
			num3 = 1080;
		}
		else if (_0024VyA == EResolution.ENormal)
		{
			num2 = Mathf.CeilToInt(num * 720f);
			num3 = 720;
		}
		Debug.Log($"[ConfigurationChanged] Resolution Pre: Width={num2} Height={num3} SetWidth={p1} SetHeight={p2}");
		if (!SystemInfo.deviceModel.ToLower().Contains("huawei") && !SystemInfo.deviceModel.ToLower().Contains("vivo") && !p3)
		{
			num2 = Mathf.Min(num2, p1);
			num3 = Mathf.Min(num3, p2);
		}
		if (p3 && num3 == Display.main.systemHeight && Math.Abs(Display.main.systemWidth - num2) < 400)
		{
			Debug.Log($"[QualityManager] Resolution: Width{num2} Height{num3} systemWidth{Display.main.systemWidth} systemHeight{Display.main.systemHeight}");
			num2 = Display.main.systemWidth;
		}
		if (num2 > num3)
		{
			_0024XyA = num;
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
			UScreen._0024MPb(num2, num3);
		}
		else
		{
			FsrRender.Instance.SetFsrGrade(FSRGrade.None);
			UScreen._0024MPb(-1, -1);
		}
	}

	private EQuality _0024iPb()
	{
		return EQuality.EHigh;
	}

	private void _0024IPb(EQuality p1)
	{
		Graphics.activeTier = GraphicsTier.Tier3;
	}

	private void _0024jPb(EQuality p1)
	{
		QualitySettings.pixelLightCount = 4;
		QualitySettings.antiAliasing = 8;
		QualitySettings.shadows = ShadowQuality.All;
		QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
		QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
		QualitySettings.lodBias = 2f;
		ShadowMode = QualitySettings.shadowmaskMode;
	}

	public void _0024JPb(EQuality p1)
	{
		if (Singleton<ProjectUGameStateMachine>.Instance._0024opb() != ProjectUGameStateMachine.E_GAMESTATE.E_LOGIN)
		{
			QualitySettings.masterTextureLimit = 0;
		}
	}
}
