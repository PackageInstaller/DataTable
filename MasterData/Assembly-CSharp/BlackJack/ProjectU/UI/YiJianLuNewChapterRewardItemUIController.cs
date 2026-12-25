using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class YiJianLuNewChapterRewardItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	private ActivityParam m_itemMissionCnf;

	private EmbedMissionInfoForClient m_missionInfo;

	private ItemInfo m_itemInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateController;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_processText;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText;

	public event Action<ActivityParam> EventOnItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		CommonItemIconUIController.CreateItemIcon(m_rewardRoot.transform, null);
	}

	public void Init()
	{
		m_itemCtrl = m_rewardRoot.GetComponentInChildren<CommonItemIconUIController>();
		m_itemCtrl.Init();
		m_itemCtrl.RegisterItemClickEvent(OnItemClick);
	}

	public void UpdatePos(float p1)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (!(component == null))
		{
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = p1;
			component.anchoredPosition = anchoredPosition;
		}
	}

	public void UpdateItem(ILBOperationalActivityBase p1, EmbedMissionInfoForClient p2, ActivityParam p3)
	{
		m_itemMissionCnf = p3;
		m_missionInfo = p2;
		int index = p1._0024Fke().OperationalActivityParms.IndexOf(p3);
		int p4 = p1._0024Fke().Reward.get_Item(index);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(p4, list);
		if (list.Count != 0)
		{
			m_itemInfo = list.get_Item(0);
			m_itemCtrl.SetItemInfo(m_itemInfo, p2: false);
			m_numText.SetTextSafely(m_itemInfo.Count);
			m_processText.SetTextSafely(p2.MaxProgress);
			CommonUIStateController stateController = m_stateController;
			string p5;
			if (p2.Status == OperationalActivityMissionStatus.Completed)
			{
				p5 = "HighLight";
			}
			else
			{
				p5 = ((p2.Status == OperationalActivityMissionStatus.GetReward) ? "Got" : "Normal");
			}
			stateController.SetToUIStateExtra(p5);
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		if (m_missionInfo.Status == OperationalActivityMissionStatus.Completed)
		{
			if (EventOnItemClick != null)
			{
				EventOnItemClick(m_itemMissionCnf);
			}
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_itemInfo.ItemType, m_itemInfo.ItemId, m_rewardRoot);
		}
	}
}
