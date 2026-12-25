using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AppointBorrowItemCtrl : UIControllerBase
{
	public Action<AppointBorrowItemCtrl> EventOnItemClick;

	public Action<AppointBorrowItemCtrl> EventOnBorrowCb;

	public ConfigDataAppointInfo m_appointInfoConf;

	private ConfigDataSecretsInfo m_info;

	protected int m_errorCode;

	protected bool m_isUnlocked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_btn;

	[AutoBind("./StateCtrl", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BannerImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bannerImage;

	[AutoBind("./DoubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_doubleGroup;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardCountText;

	[AutoBind("./Borrowing", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_borrowing;

	[AutoBind("./Borrowing", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_borrowCtrl;

	[AutoBind("./FrameImageLight", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_frameImageLight;

	public ConfigDataSecretsInfo SecretConf => m_info;

	public void ShowItem(ConfigDataAppointInfo p1)
	{
		m_appointInfoConf = p1;
		if (m_info != null)
		{
			m_isUnlocked = GameStaticVar.gamePlayer._0024dVD(UnchartedUIUtility.AdaptGameFunctionType(m_info.CopyType), out m_errorCode);
		}
		ShowInternal();
	}

	public void SetCopyInfo(ConfigDataSecretsInfo p1)
	{
		m_info = p1;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_btn.onClick.AddListener(OnClick);
		m_borrowing.onClick.AddListener(OnBorrowClick);
	}

	private void ShowInternal()
	{
		UpdateRewardCountText();
		m_stateCtrl.SetToUIStateExtra(m_isUnlocked ? "Normal" : "Grey");
		List<GameFunctionType> list = GameStaticVar.gamePlayer._0024eud();
		m_borrowCtrl.SetToUIStateExtra(list.Contains(m_appointInfoConf.FunctionType) ? "Borrow" : "Borrowing");
		bool flag = GameStaticVar.gamePlayer._0024Eud() == m_appointInfoConf.FunctionType;
		m_doubleGroup.SetActiveSafely(flag);
		m_frameImageLight.SetActiveSafely(list.Contains(m_appointInfoConf.FunctionType) & flag);
	}

	public void UpdateRewardCountText()
	{
		int val = 0;
		if (m_info != null)
		{
			if (m_info.CopyType == SecretsCopyType.SecretsCopyType_ArrestWarrant)
			{
				val = GameStaticVar.gamePlayer._0024DzD(m_info.CopyType);
			}
			else if (m_info.CopyType == SecretsCopyType.SecretsCopyType_CaveRaid)
			{
				val = UnchartedUIUtility.GetCaveRaidLeftCount();
			}
			else if (m_info.CopyType == SecretsCopyType.SecretsCopyType_JiuRuTower)
			{
				val = JiuRuTowerUtil.GetTowerChallengeRemainCount();
			}
			else if (m_info.CopyType == SecretsCopyType.SecretsCopyType_AbyssChallenge)
			{
				val = GameStaticVar.gamePlayer._0024vGD();
			}
			else if (m_info.CopyType == SecretsCopyType.SecretsCopyType_AbyssChallengeNewHard)
			{
				AbyssChallengeRoundInfo abyssChallengeRoundInfo = GameStaticVar.gamePlayer._0024EhD();
				val = ((abyssChallengeRoundInfo != null) ? (ConfigDataAbysslChallengeExtInfo.Default.NewHardSweepNum - abyssChallengeRoundInfo.WeekSweepTimes) : 0);
			}
			else
			{
				val = GameStaticVar.gamePlayer._0024BzD(m_info.CopyType);
			}
		}
		if (m_rewardCountText != null)
		{
			m_rewardCountText.text = Math.Max(val, 0).ToString();
		}
	}

	private void OnClick()
	{
		if (!m_isUnlocked)
		{
			GameFunctionType p = GameFunctionType.GameFunctionType_None;
			if (m_info != null)
			{
				p = UnchartedUIUtility.AdaptGameFunctionType(m_info.CopyType);
			}
			CommonUtility.ShoGameFunctionOpenMessage(p);
		}
		else if (EventOnItemClick != null)
		{
			EventOnItemClick(this);
		}
	}

	private void OnBorrowClick()
	{
		if (EventOnBorrowCb != null)
		{
			EventOnBorrowCb(this);
		}
	}
}
