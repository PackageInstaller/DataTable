using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FreshLevelActivityScoreItemUIController : ScrollItemBaseUIController
{
	private List<BagItem> m_temBagItems = new List<BagItem>();

	private int m_score;

	[AutoBind("./VerLineDown", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lineDown;

	[AutoBind("./Centre", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_centerCtrl;

	[AutoBind("./HorLine/Left", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lineLeft;

	[AutoBind("./HorLine/Right", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lineRight;

	[AutoBind("./Centre/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtScore;

	[AutoBind("./LeftDummy/ItemLeft", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftCtrl;

	[AutoBind("./LeftDummy/ItemLeft/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_leftItemDummy;

	[AutoBind("./RightDummy/ItemRight", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rightCtrl;

	[AutoBind("./RightDummy/ItemRight/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightItemDummy;

	[AutoBind("./RightDummy/ItemRight/RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_rightItemRedMark;

	private event Action<int, bool> EventOnClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateView(int p1, int p2, Action<int, bool> p3)
	{
		EventOnClick = p3;
		m_score = p1;
		ConfigDataNoviceLevelMissionRewardInfo configDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(m_score);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataNoviceLevelMissionRewardInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			int p4 = 0;
			bool flag = projectUPlayerContext.GamePlayer._0024qyD(p1, p2: true, out p4);
			bool flag2 = p4 == 4617;
			bool flag3 = projectUPlayerContext.GamePlayer._0024qyD(p1, p2: false, out p4);
			bool flag4 = p4 == 4617;
			bool flag5 = p4 == 4615;
			m_txtScore.text = p1.ToString() ?? "";
			m_lineDown.SetActiveSafely(p2 != 0);
			m_lineLeft.SetToUIStateExtra((flag | flag2) ? "Light" : "Normal");
			m_lineRight.SetToUIStateExtra((flag | flag2) ? "Light" : "Normal");
			m_centerCtrl.SetToUIStateExtra((flag | flag2) ? "Light" : "Normal");
			float num = p1 - p2;
			float num2 = projectUPlayerContext.GamePlayer._0024Gzd() - p2;
			m_lineDown.SetToUIStateExtra((num2 > 0f) ? "Light" : "Normal");
			m_lineDown.transform.Find("ImageLight").GetComponent<Image>().fillAmount = num2 / num;
			CommonUIStateController leftCtrl = m_leftCtrl;
			string p5;
			if (flag2)
			{
				p5 = "Gotten";
			}
			else
			{
				p5 = (flag ? "CanGet" : "Normal");
			}
			leftCtrl.SetToUIStateExtra(p5);
			CommonUIStateController rightCtrl = m_rightCtrl;
			string p6;
			if (flag4)
			{
				p6 = "Gotten";
			}
			else if (flag3)
			{
				p6 = "CanGet";
			}
			else
			{
				p6 = (flag5 ? "Lock" : "Normal");
			}
			rightCtrl.SetToUIStateExtra(p6);
			FreshLevelActivityUIController.UpdateItemIcon(m_leftItemDummy, configDataNoviceLevelMissionRewardInfo.FreeReward, m_temBagItems, OnLeftItemClick);
			FreshLevelActivityUIController.UpdateItemIcon(m_rightItemDummy, configDataNoviceLevelMissionRewardInfo.ChargeReward, m_temBagItems, OnRightItemClick);
		}
	}

	private void OnLeftItemClick(UIControllerBase p1)
	{
		ConfigDataNoviceLevelMissionRewardInfo configDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(m_score);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataNoviceLevelMissionRewardInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int p2 = 0;
		if (projectUPlayerContext.GamePlayer._0024qyD(m_score, p2: true, out p2) && EventOnClick != null)
		{
			EventOnClick(m_score, arg2: true);
			return;
		}
		m_temBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataNoviceLevelMissionRewardInfo.FreeReward, m_temBagItems);
		if (m_temBagItems.Count > 0)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_temBagItems.get_Item(0).m_type, m_temBagItems.get_Item(0).m_itemId, m_leftItemDummy.gameObject);
		}
	}

	private void OnRightItemClick(UIControllerBase p1)
	{
		ConfigDataNoviceLevelMissionRewardInfo configDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(m_score);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataNoviceLevelMissionRewardInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int p2 = 0;
		if (projectUPlayerContext.GamePlayer._0024qyD(m_score, p2: false, out p2) && EventOnClick != null)
		{
			EventOnClick(m_score, arg2: false);
			return;
		}
		m_temBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(configDataNoviceLevelMissionRewardInfo.ChargeReward, m_temBagItems);
		if (m_temBagItems.Count > 0)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_temBagItems.get_Item(0).m_type, m_temBagItems.get_Item(0).m_itemId, m_leftItemDummy.gameObject);
		}
	}
}
