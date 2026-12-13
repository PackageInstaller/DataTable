using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class TaiWuXiShuaiCaptureGridItemUIController : UIControllerBase
{
	public Action<int, GameObject> ActionOnClick;

	private const string StateCalling = "Calling";

	private const string StateGoodQuality1 = "GoodQuality1";

	private const string StateYangZhou = "YangZhou";

	private const string StateMuDi = "MuDi";

	private const int MuDiMapClientId = 2;

	private const int LoudLevel = 80;

	private const float MinWaveScale = 0.15f;

	private const float WaveScaleMultiplier = 2.5f;

	private const float DefaultWaveDuration = 1.2f;

	private const float LoudWaveDuration = 0.6f;

	private int m_gridIndex;

	private int m_pulseIndex = -1;

	private int m_waveSingLevel = -1;

	private int m_shakePulseIndex = -1;

	private int m_cricketGrade = 1;

	private bool m_resultMode;

	private bool m_isCallingSoundPlaying;

	private Sequence m_callingWaveSequence;

	private string m_rootStateName;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_button;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_rootState;

	[AutoBind("./BGState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bgState;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_iconRect;

	[AutoBind("./GoodQuality1State", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_qualityState;

	[AutoBind("./GoodQuality2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_bestMarker;

	[AutoBind("./Calling", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_callingRoot;

	[AutoBind("./Calling", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_callingRect;

	[AutoBind("./Calling/Image", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_callingImage;

	[AutoBind("./GMText", AutoBindAttribute.InitState.Inactive, false)]
	private Text m_gmText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnButtonClick);
	}

	public override void Clear()
	{
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
		}
		StopCallingPerformance();
		ActionOnClick = null;
		base.Clear();
	}

	public void SetIcon(string _1)
	{
		m_iconImage.sprite = (string.IsNullOrEmpty(_1) ? null : AssetUtility.GetSprite(_1));
	}

	public void SetMapState(int _1)
	{
		m_bgState.SetToUIStateExtra((_1 == 2) ? "MuDi" : "YangZhou");
	}

	public void SetData(TaiWuXiShuaiCaptureGridInfo _1, bool _1, int _1, float _1, float _1, float _1, int _1)
	{
		if (_1 != null)
		{
			m_gridIndex = _1.GridIndex;
			m_resultMode = false;
			m_cricketGrade = ((_1.CricketInfo == null) ? 1 : _1.CricketInfo.Grade);
			if (_1.ColorRevealed && _1.CricketInfo != null)
			{
				SetRootState("GoodQuality1");
				SetCricketColorState(_1.CricketInfo);
			}
			else
			{
				SetRootState("Calling");
			}
			RefreshCalling(_1, _1, _1, _1, _1, _1);
			m_bestMarker.SetActiveSafely(_1.BestRevealed);
			m_gmText.gameObject.SetActiveSafely(_1: false);
		}
	}

	public void SetInputEnabled(bool _1)
	{
		if (!m_resultMode)
		{
			m_button.interactable = _1;
		}
	}

	public void ShowResult(TaiWuXiShuaiCricketInfo _1)
	{
		StopCallingPerformance();
		m_resultMode = true;
		SetRootState("GoodQuality1");
		m_callingRoot.SetActiveSafely(_1: false);
		m_bestMarker.SetActiveSafely(_1: false);
		m_button.interactable = _1 != null;
	}

	private void SetCricketColorState(TaiWuXiShuaiCricketInfo _1)
	{
		int cricketColorType = (int)GetCricketColorType(_1);
		if (cricketColorType > 0 && cricketColorType <= 9)
		{
			string text = cricketColorType.ToString();
			m_qualityState.SetToUIStateExtra(text, false, false);
		}
	}

	private static TaiWuXiShuaiCricketColorType GetCricketColorType(TaiWuXiShuaiCricketInfo _1)
	{
		if (_1 == null)
		{
			return TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All;
		}
		return _1.CricketType switch
		{
			TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal => ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(_1.ColorId)?.ColorType ?? TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
			TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor => ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(_1.SpecialId)?.ColorType ?? TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
			TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare => ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(_1.SpecialId)?.ColorType ?? TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
			_ => TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
		};
	}

	private void RefreshCalling(bool _1, int _1, float _1, float _1, float _1, int _1)
	{
		m_callingRoot.SetActiveSafely(_1);
		if (!_1)
		{
			if (HasCallingPerformance())
			{
				StopCallingPerformance();
			}
			return;
		}
		RefreshCallingSound(_1, _1);
		RefreshShake(_1, _1);
		if (m_pulseIndex != _1 || m_waveSingLevel != _1)
		{
			m_pulseIndex = _1;
			m_waveSingLevel = _1;
			PlayCallingWave(_1, _1, _1);
		}
	}

	private void PlayCallingWave(int _1, float _1, float _1)
	{
		bool flag = _1 >= 80;
		float num = (0.2f + 0.8f * Mathf.Clamp01((float)_1 / 100f)) * (flag ? 1f : 0.5f);
		float endValue = Mathf.Max(0.15f, num * _1) * 2.5f;
		float num2;
		if (flag)
		{
			num2 = 0.6f;
		}
		else
		{
			num2 = ((_1 > 0f) ? _1 : 1.2f);
		}
		if (m_callingWaveSequence != null)
		{
			m_callingWaveSequence.Kill();
		}
		m_callingRect.DOKill();
		m_callingImage.DOKill();
		m_callingRect.localScale = Vector3.forward;
		m_callingImage.color = Color.white;
		float num3 = num2 * 0.5f;
		m_callingWaveSequence = DOTween.Sequence();
		m_callingWaveSequence.Append(m_callingRect.DOScale(endValue, num2));
		m_callingWaveSequence.Insert(num3, m_callingImage.DOFade(0f, num3));
		if (flag)
		{
			m_callingWaveSequence.SetLoops(-1, LoopType.Restart);
		}
	}

	public void StopCallingPerformance()
	{
		StopCallingSound();
		if (m_callingWaveSequence != null)
		{
			m_callingWaveSequence.Kill();
			m_callingWaveSequence = null;
		}
		if (m_callingRect != null)
		{
			m_callingRect.DOKill();
			m_callingRect.localScale = Vector3.forward;
		}
		if (m_callingImage != null)
		{
			m_callingImage.DOKill();
			Color color = m_callingImage.color;
			color.a = 0f;
			m_callingImage.color = color;
		}
		if (m_iconRect != null)
		{
			m_iconRect.DOKill();
			m_iconRect.localRotation = Quaternion.identity;
		}
		m_pulseIndex = -1;
		m_waveSingLevel = -1;
		m_shakePulseIndex = -1;
	}

	private void RefreshCallingSound(int _1, float _1)
	{
		AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Pitch", _1, gameObject);
		AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingWwiseVolume(_1, m_cricketGrade), gameObject);
		if (!m_isCallingSoundPlaying)
		{
			AudioPlayUtility.Play3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject);
			m_isCallingSoundPlaying = true;
		}
	}

	private void RefreshShake(int _1, int _1)
	{
		if (m_iconRect == null || m_shakePulseIndex == _1)
		{
			return;
		}
		m_shakePulseIndex = _1;
		int num = ((_1 >= 80) ? 40 : 20);
		float z = (float)num + (float)(num * TaiWuXiShuaiUIUtility.GetCricketSingGradeParam(m_cricketGrade)) * 0.1f;
		m_iconRect.DOKill();
		m_iconRect.localRotation = Quaternion.identity;
		m_iconRect.DOShakeRotation((_1 >= 80) ? 0.1f : 0.2f, new Vector3(0f, 0f, z)).OnComplete(() =>
		{
			if (m_iconRect != null)
			{
				m_iconRect.localRotation = Quaternion.identity;
			}
		});
	}

	private void StopCallingSound(int _1 = 120)
	{
		if (m_isCallingSoundPlaying)
		{
			AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", 0f, gameObject);
			AudioPlayUtility.Stop3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject, _1);
			m_isCallingSoundPlaying = false;
		}
	}

	private bool HasCallingPerformance()
	{
		if (!m_isCallingSoundPlaying && m_pulseIndex < 0)
		{
			return m_shakePulseIndex >= 0;
		}
		return true;
	}

	private void SetRootState(string _1)
	{
		if (!(m_rootStateName == _1))
		{
			m_rootStateName = _1;
			m_rootState.SetToUIStateExtra(_1);
		}
	}

	private void OnButtonClick()
	{
		if (m_button.interactable || m_resultMode)
		{
			ActionOnClick?.Invoke(m_gridIndex, gameObject);
		}
	}
}
