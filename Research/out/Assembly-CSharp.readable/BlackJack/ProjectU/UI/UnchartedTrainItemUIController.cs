using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnchartedTrainItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mainStateCtrl;

	[AutoBind("./StateCtrl", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_greyStateCtrl;

	[AutoBind("./FrameImageLight", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_highLightStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected Button m_btn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	protected CanvasGroup m_canvasGroup;

	[AutoBind("./DaliyRewardValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_leftCountText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redMark;

	[AutoBind("./DoubleGroup", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_doubleGroup;

	[AutoBind("./BottomText", AutoBindAttribute.InitState.NotInit, true)]
	protected Text m_bottomText;

	[AutoBind("./BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coverImage;

	[AutoBind("./GreyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_coverImageGrey;

	public MultiDropViewCtrl m_multiDropViewCtrl;

	public Action<SecretsCopyType, List<int>> actionOnSecretsBtnClicked;

	public Action<GameFunctionType> actionOnOtherActivityBtnClicked;

	public Action<int> actionOnActivityBtnClicked;

	protected ConfigDataSecretsInfo m_info;

	protected int m_errorCode;

	protected bool m_isUnlocked;

	private float m_delayTime;

	private float m_curTime;

	private bool m_isShowPlaying;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnBtnClicked);
		if (m_doubleGroup != null)
		{
			m_multiDropViewCtrl = GameObjectUtility.AddControllerToGameObject<MultiDropViewCtrl>(m_doubleGroup);
		}
	}

	public virtual void UpdateView(ConfigDataSecretsInfo p1)
	{
		m_info = p1;
		m_isUnlocked = false;
		m_highLightStateCtrl.SetToUIStateExtra("Hide");
		if (p1 != null)
		{
			if (p1.CopyType == SecretsCopyType.SecretsCopyType_AbyssChallengeNewHard)
			{
				m_isUnlocked = SoulAbyssNewHardUtil.IsFuncOpen();
				m_bottomText.SetTextSafely(SoulAbyssNewHardUtil.GetDropSoulPreviewStr());
				Sprite sprite = AssetUtility.GetSprite(SoulAbyssNewHardUtil.GetCoverImage());
				m_coverImage.sprite = sprite;
				m_coverImageGrey.sprite = sprite;
			}
			else
			{
				m_isUnlocked = GameStaticVar.gamePlayer._0024dVD(UnchartedUIUtility.AdaptGameFunctionType(p1.CopyType), out m_errorCode);
			}
		}
		m_greyStateCtrl.SetToUIStateExtra(m_isUnlocked ? "Normal" : "Grey", p2: true);
		UpdateRewardCountText();
	}

	public virtual void UpdateDaily()
	{
		UpdateMultiDropMark();
	}

	public virtual void OnTick()
	{
		if (m_info != null && m_info.CopyType == SecretsCopyType.SecretsCopyType_AbyssChallengeNewHard)
		{
			m_bottomText.SetTextSafely(SoulAbyssNewHardUtil.GetDropSoulPreviewStr());
		}
	}

	public virtual bool CheckActive()
	{
		if (m_info != null)
		{
			switch (m_info.CopyType)
			{
			case SecretsCopyType.SecretsCopyType_SpiritLight:
			case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			case SecretsCopyType.SecretsCopyType_ExpInstance:
			case SecretsCopyType.SecretsCopyType_CaveRaid:
				return !OldWorldClassicUtil.OldWorldClassicOpen;
			case SecretsCopyType.SecretsCopyType_JiuRuTower:
				return false;
			default:
				if (UnchartedUIUtility.AdaptGameFunctionType(m_info.CopyType) == GameFunctionType.GameFunctionType_AbysslChallenge)
				{
					return SoulAbyssUITask.IsSoulAbyssLevelsOpen(-1, p2: false);
				}
				return true;
			}
		}
		return false;
	}

	public bool NeedShow(SecretsTopType p1)
	{
		if (CheckTopType(p1))
		{
			return CheckActive();
		}
		return false;
	}

	public virtual bool CheckTopType(SecretsTopType p1)
	{
		if (m_info != null && p1 == m_info.TopType)
		{
			return true;
		}
		return false;
	}

	public void PlayShow(float p1)
	{
		m_curTime = 0f;
		m_delayTime = p1;
		m_canvasGroup.alpha = 0f;
		m_isShowPlaying = true;
	}

	public void UpdateRewardCountText()
	{
		string text = string.Empty;
		if (m_info != null)
		{
			switch (m_info.CopyType)
			{
			case SecretsCopyType.SecretsCopyType_CreateLife:
			case SecretsCopyType.SecretsCopyType_SpiritLight:
			case SecretsCopyType.SecretsCopyType_ArrestWarrant:
			case SecretsCopyType.SecretsCopyType_ExpInstance:
			case SecretsCopyType.SecretsCopyType_JiuRuTower:
			case SecretsCopyType.SecretsCopyType_AbyssChallenge:
			case SecretsCopyType.SecretsCopyType_SixXuanXu:
				text = "∞";
				break;
			case SecretsCopyType.SecretsCopyType_CaveRaid:
				text = Math.Max(UnchartedUIUtility.GetCaveRaidLeftCount(), 0).ToString();
				break;
			case SecretsCopyType.SecretsCopyType_AbyssChallengeNewHard:
			{
				AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
				text = Math.Max((abyssChallengeRoundInfo != null) ? (ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum - abyssChallengeRoundInfo.WeekSweepTimes) : 0, 0).ToString();
				break;
			}
			default:
				text = Math.Max(GameStaticVar.gamePlayer._0024BzD(m_info.CopyType), 0).ToString();
				break;
			}
		}
		if (m_leftCountText != null)
		{
			m_leftCountText.text = text;
		}
	}

	public virtual void UpdateRedMark()
	{
		m_redMark.SetActiveSafely(p2: false);
	}

	public virtual void UpdateMultiDropMark()
	{
		if (!(m_doubleGroup == null) && !(m_multiDropViewCtrl == null))
		{
			bool active = m_info != null && MultiDropUIHelper.HasUnchartMultiDrop(m_info.CopyType).Item1;
			m_multiDropViewCtrl.SetActive(active);
		}
	}

	protected virtual void OnBtnClicked()
	{
		if (!m_isUnlocked)
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_None;
			if (m_info != null)
			{
				gameFunctionType = UnchartedUIUtility.AdaptGameFunctionType(m_info.CopyType);
			}
			if (gameFunctionType == GameFunctionType.GameFunctionType_AbysslChallengeNewHard)
			{
				SoulAbyssNewHardUtil.IsFuncOpen(p1: true);
			}
			else
			{
				CommonUtility.ShoGameFunctionOpenMessage(gameFunctionType);
			}
		}
		else if (m_info != null && actionOnSecretsBtnClicked != null)
		{
			actionOnSecretsBtnClicked(m_info.CopyType, m_info.Params.ToList());
		}
	}

	protected virtual void Update()
	{
		if (m_isShowPlaying)
		{
			m_curTime += Time.deltaTime;
			if (m_curTime > m_delayTime)
			{
				m_isShowPlaying = false;
				m_mainStateCtrl.SetToUIStateExtra("Show");
			}
		}
	}
}
