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

	public void SetIcon(string p1)
	{
		m_iconImage.sprite = (string.IsNullOrEmpty(p1) ? null : AssetUtility.GetSprite(p1));
	}

	public void SetMapState(int p1)
	{
		m_bgState.SetToUIStateExtra((p1 == 2) ? "MuDi" : "YangZhou");
	}

	public void SetData(TaiWuXiShuaiCaptureGridInfo p1, bool p2, int p3, float p4, float p5, float p6, int p7)
	{
		if (p1 != null)
		{
			m_gridIndex = p1.GridIndex;
			m_resultMode = false;
			m_cricketGrade = ((p1.CricketInfo == null) ? 1 : p1.CricketInfo.Grade);
			if (p1.ColorRevealed && p1.CricketInfo != null)
			{
				SetRootState("GoodQuality1");
				SetCricketColorState(p1.CricketInfo);
			}
			else
			{
				SetRootState("Calling");
			}
			RefreshCalling(p2, p3, p4, p5, p6, p7);
			m_bestMarker.SetActiveSafely(p1.BestRevealed);
			m_gmText.gameObject.SetActiveSafely(p2: false);
		}
	}

	public void SetInputEnabled(bool p1)
	{
		if (!m_resultMode)
		{
			m_button.interactable = p1;
		}
	}

	public void ShowResult(TaiWuXiShuaiCricketInfo p1)
	{
		StopCallingPerformance();
		m_resultMode = true;
		SetRootState("GoodQuality1");
		m_callingRoot.SetActiveSafely(p2: false);
		m_bestMarker.SetActiveSafely(p2: false);
		m_button.interactable = p1 != null;
	}

	private void SetCricketColorState(TaiWuXiShuaiCricketInfo p1)
	{
		int cricketColorType = (int)GetCricketColorType(p1);
		if (cricketColorType > 0 && cricketColorType <= 9)
		{
			string p2 = cricketColorType.ToString();
			m_qualityState.SetToUIStateExtra(p2, p2: false, p3: false);
		}
	}

	private static TaiWuXiShuaiCricketColorType GetCricketColorType(TaiWuXiShuaiCricketInfo p1)
	{
		if (p1 == null)
		{
			return TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All;
		}
		return p1.CricketType switch
		{
			TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Normal => ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiCricketNormalColorInfo(p1.ColorId)?.ColorType ?? TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
			TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_TrueColor => ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiTrueColorCricketInfo(p1.SpecialId)?.ColorType ?? TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
			TaiWuXiShuaiCricketType.TaiWuXiShuaiCricketType_Rare => ConfigDataLoader.Instance.GetConfigDataTaiWuXiShuaiRareCricketInfo(p1.SpecialId)?.ColorType ?? TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
			_ => TaiWuXiShuaiCricketColorType.TaiWuXiShuaiCricketColorType_All, 
		};
	}

	private void RefreshCalling(bool p1, int p2, float p3, float p4, float p5, int p6)
	{
		m_callingRoot.SetActiveSafely(p1);
		if (!p1)
		{
			if (HasCallingPerformance())
			{
				StopCallingPerformance();
			}
			return;
		}
		RefreshCallingSound(p2, p3);
		RefreshShake(p2, p6);
		if (m_pulseIndex != p6 || m_waveSingLevel != p2)
		{
			m_pulseIndex = p6;
			m_waveSingLevel = p2;
			PlayCallingWave(p2, p4, p5);
		}
	}

	private void PlayCallingWave(int p1, float p2, float p3)
	{
		bool flag = p1 >= 80;
		float num = (0.2f + 0.8f * Mathf.Clamp01((float)p1 / 100f)) * (flag ? 1f : 0.5f);
		float endValue = Mathf.Max(0.15f, num * p2) * 2.5f;
		float num2;
		if (flag)
		{
			num2 = 0.6f;
		}
		else
		{
			num2 = ((p3 > 0f) ? p3 : 1.2f);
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

	private void RefreshCallingSound(int p1, float p2)
	{
		AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Pitch", p2, gameObject);
		AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", TaiWuXiShuaiUIUtility.CalcTaiWuCricketCallingWwiseVolume(p1, m_cricketGrade), gameObject);
		if (!m_isCallingSoundPlaying)
		{
			AudioPlayUtility.Play3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject);
			m_isCallingSoundPlaying = true;
		}
	}

	private void RefreshShake(int p1, int p2)
	{
		if (m_iconRect == null || m_shakePulseIndex == p2)
		{
			return;
		}
		m_shakePulseIndex = p2;
		int num = ((p1 >= 80) ? 40 : 20);
		float z = (float)num + (float)(num * TaiWuXiShuaiUIUtility.GetCricketSingGradeParam(m_cricketGrade)) * 0.1f;
		m_iconRect.DOKill();
		m_iconRect.localRotation = Quaternion.identity;
		m_iconRect.DOShakeRotation((p1 >= 80) ? 0.1f : 0.2f, new Vector3(0f, 0f, z)).OnComplete(() =>
		{
			if (m_iconRect != null)
			{
				m_iconRect.localRotation = Quaternion.identity;
			}
		});
	}

	private void StopCallingSound(int p1 = 120)
	{
		if (m_isCallingSoundPlaying)
		{
			AudioPlayUtility.SetRTPC("RTPC_EFT_TWHJ_Volume", 0f, gameObject);
			AudioPlayUtility.Stop3DSound("EFT_Scene_LianDong_TWHJ_QuanChang", gameObject, p1);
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

	private void SetRootState(string p1)
	{
		if (!(m_rootStateName == p1))
		{
			m_rootStateName = p1;
			m_rootState.SetToUIStateExtra(p1);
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
