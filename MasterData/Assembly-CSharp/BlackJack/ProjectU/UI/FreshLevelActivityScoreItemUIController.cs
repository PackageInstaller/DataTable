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

	public void UpdateView(int _1, int _1, Action<int, bool> _1)
	{
		EventOnClick = _1;
		m_score = _1;
		ConfigDataNoviceLevelMissionRewardInfo configDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(m_score);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataNoviceLevelMissionRewardInfo != null && projectUPlayerContext != null && projectUPlayerContext.GamePlayer != null)
		{
			int _2 = 0;
			bool flag = projectUPlayerContext.GamePlayer._0024oxD(_1, _1: true, out _2);
			bool flag2 = _2 == 4617;
			bool flag3 = projectUPlayerContext.GamePlayer._0024oxD(_1, _1: false, out _2);
			bool flag4 = _2 == 4617;
			bool flag5 = _2 == 4615;
			m_txtScore.text = _1.ToString() ?? "";
			m_lineDown.SetActiveSafely(_1 != 0);
			m_lineLeft.SetToUIStateExtra((flag | flag2) ? "Light" : "Normal");
			m_lineRight.SetToUIStateExtra((flag | flag2) ? "Light" : "Normal");
			m_centerCtrl.SetToUIStateExtra((flag | flag2) ? "Light" : "Normal");
			float num = _1 - _1;
			float num2 = projectUPlayerContext.GamePlayer._0024Eyd() - _1;
			m_lineDown.SetToUIStateExtra((num2 > 0f) ? "Light" : "Normal");
			m_lineDown.transform.Find("ImageLight").GetComponent<Image>().fillAmount = num2 / num;
			CommonUIStateController leftCtrl = m_leftCtrl;
			string text;
			if (flag2)
			{
				text = "Gotten";
			}
			else
			{
				text = (flag ? "CanGet" : "Normal");
			}
			leftCtrl.SetToUIStateExtra(text);
			CommonUIStateController rightCtrl = m_rightCtrl;
			string text2;
			if (flag4)
			{
				text2 = "Gotten";
			}
			else if (flag3)
			{
				text2 = "CanGet";
			}
			else
			{
				text2 = (flag5 ? "Lock" : "Normal");
			}
			rightCtrl.SetToUIStateExtra(text2);
			FreshLevelActivityUIController.UpdateItemIcon(m_leftItemDummy, configDataNoviceLevelMissionRewardInfo.FreeReward, m_temBagItems, OnLeftItemClick);
			FreshLevelActivityUIController.UpdateItemIcon(m_rightItemDummy, configDataNoviceLevelMissionRewardInfo.ChargeReward, m_temBagItems, OnRightItemClick);
		}
	}

	private void OnLeftItemClick(UIControllerBase _1)
	{
		ConfigDataNoviceLevelMissionRewardInfo configDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(m_score);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataNoviceLevelMissionRewardInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int _2 = 0;
		if (projectUPlayerContext.GamePlayer._0024oxD(m_score, _1: true, out _2) && EventOnClick != null)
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

	private void OnRightItemClick(UIControllerBase _1)
	{
		ConfigDataNoviceLevelMissionRewardInfo configDataNoviceLevelMissionRewardInfo = ConfigDataLoader.Instance.GetConfigDataNoviceLevelMissionRewardInfo(m_score);
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		if (configDataNoviceLevelMissionRewardInfo == null || projectUPlayerContext == null || projectUPlayerContext.GamePlayer == null)
		{
			return;
		}
		int _2 = 0;
		if (projectUPlayerContext.GamePlayer._0024oxD(m_score, _1: false, out _2) && EventOnClick != null)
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
