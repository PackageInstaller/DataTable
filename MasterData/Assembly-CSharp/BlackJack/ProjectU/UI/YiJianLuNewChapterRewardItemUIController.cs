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

	public void UpdatePos(float _1)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (!(component == null))
		{
			Vector2 anchoredPosition = component.anchoredPosition;
			anchoredPosition.x = _1;
			component.anchoredPosition = anchoredPosition;
		}
	}

	public void UpdateItem(ILBOperationalActivityBase _1, EmbedMissionInfoForClient _1, ActivityParam _1)
	{
		m_itemMissionCnf = _1;
		m_missionInfo = _1;
		int index = _1._0024QIe().OperationalActivityParms.IndexOf(_1);
		int num = _1._0024QIe().Reward.get_Item(index);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(num, list);
		if (list.Count != 0)
		{
			m_itemInfo = list.get_Item(0);
			m_itemCtrl.SetItemInfo(m_itemInfo, _1: false);
			m_numText.SetTextSafely(m_itemInfo.Count);
			m_processText.SetTextSafely(_1.MaxProgress);
			CommonUIStateController stateController = m_stateController;
			string text;
			if (_1.Status == OperationalActivityMissionStatus.Completed)
			{
				text = "HighLight";
			}
			else
			{
				text = ((_1.Status == OperationalActivityMissionStatus.GetReward) ? "Got" : "Normal");
			}
			stateController.SetToUIStateExtra(text);
		}
	}

	private void OnItemClick(UIControllerBase _1)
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
