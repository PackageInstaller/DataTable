using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleStoryLevelItemUIController : UIControllerBase
{
	private int m_mapPointId;

	private int m_levelId;

	private int m_activityId;

	private List<CommonItemIconUIController> m_rewardItemList = new List<CommonItemIconUIController>();

	private List<CommonUIStateController> m_rewardStateCtrlList = new List<CommonUIStateController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelStateCtrl;

	[AutoBind("./SlectState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelRewardStateCtrl;

	[AutoBind("./LevelTitle/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_button;

	[AutoBind("./LevelDetails/RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	public RectTransform Rect => gameObject.GetComponent<RectTransform>();

	public int LevelId => m_levelId;

	public float ItemWidth => 284f;

	public float ItemExpendWidth => 780.172f;

	private event Action<int, int> EventOnButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			if (child.name.Contains("ItemDummy"))
			{
				CommonItemIconUIController.CreateItemIcon(child.transform, null);
			}
		}
	}

	public void Init(Action<int, int> p1)
	{
		m_button.onClick.RemoveListener(OnButtonClick);
		m_button.onClick.AddListener(OnButtonClick);
		EventOnButtonClick = null;
		EventOnButtonClick += p1;
		m_rewardItemList.Clear();
		m_rewardStateCtrlList.Clear();
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			if (child.name.Contains("ItemDummy"))
			{
				CommonItemIconUIController componentInChildren = child.GetComponentInChildren<CommonItemIconUIController>();
				componentInChildren.RegisterDefaultItemClick();
				m_rewardItemList.Add(componentInChildren);
				CommonUIStateController component = child.GetComponent<CommonUIStateController>();
				m_rewardStateCtrlList.Add(component);
			}
		}
	}

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_mapPointId = p1;
		m_levelId = p2;
		m_activityId = p3;
		ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(p2);
		m_levelNameText.SetTextSafely(configDataUnrealSeaLevelInfo.Desc);
		int p4 = 0;
		bool flag = GameStaticVar.gamePlayer._0024qae(p2);
		bool flag2 = GameStaticVar.gamePlayer._0024Rae(m_activityId, configDataUnrealSeaLevelInfo.Belong.Belong.ID, out p4) && (configDataUnrealSeaLevelInfo.PreLevel == null || GameStaticVar.gamePlayer._0024qae(configDataUnrealSeaLevelInfo.PreLevel.ID));
		CommonUIStateController levelStateCtrl = m_levelStateCtrl;
		string p5;
		if (flag2)
		{
			p5 = (flag ? "Complete" : "Normal");
		}
		else
		{
			p5 = "Lock";
		}
		levelStateCtrl.SetToUIStateExtra(p5);
		List<ItemInfo> list = new List<ItemInfo>();
		if (configDataUnrealSeaLevelInfo != null)
		{
			UIUtility.AddItemInfoToListByDropGroup(configDataUnrealSeaLevelInfo.FirstRewardDropId, list);
		}
		int num = 0;
		foreach (CommonItemIconUIController rewardItem in m_rewardItemList)
		{
			if (num < list.Count)
			{
				rewardItem.SetItemInfo(list.get_Item(num));
				rewardItem.SetActiveSafely(p2: true);
				m_rewardStateCtrlList.get_Item(num).SetToUIStateExtra(flag ? "Got" : "Normal");
			}
			else
			{
				rewardItem.SetActiveSafely(p2: false);
				m_rewardStateCtrlList.get_Item(num).SetToUIStateExtra("Normal");
			}
			num++;
		}
	}

	public void Refresh()
	{
		UpdateItem(m_mapPointId, m_levelId, m_activityId);
	}

	public void ShowOrHideLevelDetail(bool p1, bool p2)
	{
		m_levelRewardStateCtrl.SetToUIStateExtra(p1 ? "Select" : "Normal", p2, p3: false);
	}

	private void OnButtonClick()
	{
		if (EventOnButtonClick != null)
		{
			EventOnButtonClick(m_mapPointId, m_levelId);
		}
	}
}
