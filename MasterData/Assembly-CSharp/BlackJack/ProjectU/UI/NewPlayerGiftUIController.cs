using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewPlayerGiftUIController : UIControllerBase
{
	public Action ActionOnClose;

	public Action<StoreGiftWareItem> ActionOnGiftItemClick;

	public Action<ILBOperationalActivityBase, ActivityParam, int> ActionOnMissionItemClick;

	private CommonUIStateController[] m_tabStates;

	private ILBOperationalActivityBase m_activityInfo;

	private List<GiftWareItemData> m_giftItemsData;

	private List<ActivityParam> m_missionParams = new List<ActivityParam>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainBtn;

	[AutoBind("./BackGroup/BackBtn", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./ButtonGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_missionGiftTabBtn;

	[AutoBind("./ButtonGroup/LeftButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_missionGiftTabState;

	[AutoBind("./ButtonGroup/LeftButton/RemindTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_missionTabRemainTime;

	[AutoBind("./ButtonGroup/LeftButton/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionTabRedPoint;

	[AutoBind("./ButtonGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_newPlayerGiftTabBtn;

	[AutoBind("./ButtonGroup/RightButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_newPlayerGiftTabState;

	[AutoBind("./ButtonGroup/RightButton/RemindTimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_giftTabRemainTime;

	[AutoBind("./ButtonGroup/RightButton/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftTabRedPoint;

	[AutoBind("./ScrollViewGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_scrollViewGroupState;

	[AutoBind("./ScrollViewGroup/ListScrollView1", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_missionScrollRect;

	[AutoBind("./ScrollViewGroup/ListScrollView1/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_missionItemProto;

	[AutoBind("./ScrollViewGroup/ListScrollView2", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_giftScrollRect;

	[AutoBind("./ScrollViewGroup/ListScrollView2/Viewport/Content/PackageItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_giftItemProto;

	[AutoBind("./TimeGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_activityTime;

	public int CurrentSelectTabIndex { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_missionScrollRect.prefabPool.EventOnPoolObjectCreated += OnMissionItemCreated;
		m_missionScrollRect.prefabPool.CreatePools();
		m_missionItemProto.SetActiveSafely(p2: false);
		m_missionTabRemainTime.SetActiveSafely(p2: false);
		m_giftScrollRect.prefabPool.EventOnPoolObjectCreated += OnGiftItemCreated;
		m_giftScrollRect.prefabPool.CreatePools();
		m_giftItemProto.SetActiveSafely(p2: false);
		m_explainBtn.AddClickListener(OnExplainBtnClick);
		m_backBtn.AddClickListener(OnBackBtnClick);
		m_tabStates = new CommonUIStateController[2] { m_missionGiftTabState, m_newPlayerGiftTabState };
		m_missionGiftTabBtn.AddClickListener(() =>
		{
			OnTabChange(0);
		});
		m_newPlayerGiftTabBtn.AddClickListener(() =>
		{
			OnTabChange(1);
		});
		m_activityTime.SetActiveSafely(p2: false);
	}

	private void OnMissionItemCreated(string p1, GameObject p2)
	{
		NewPlayerMissionItemUIController newPlayerMissionItemUIController = GameObjectUtility.AddControllerToGameObject<NewPlayerMissionItemUIController>(p2);
		newPlayerMissionItemUIController.Init(newPlayerMissionItemUIController);
		newPlayerMissionItemUIController.EventOnUIItemNeedFill = OnMissionItemNeedFill;
		newPlayerMissionItemUIController.ActionOnMissionItemClickCb = OnMissionItemClick;
	}

	private void OnMissionItemNeedFill(UIControllerBase p1)
	{
		NewPlayerMissionItemUIController newPlayerMissionItemUIController = p1 as NewPlayerMissionItemUIController;
		if (newPlayerMissionItemUIController == null || newPlayerMissionItemUIController.ItemIndex >= m_missionParams.Count)
		{
			Debug.LogError("missionItemCtrl == null || missionItemCtrl.ItemIndex >= m_missionParams.Count");
			return;
		}
		ActivityParam p2 = m_missionParams.get_Item(newPlayerMissionItemUIController.ItemIndex);
		newPlayerMissionItemUIController.FillInfo(m_activityInfo, p2);
	}

	private void OnGiftItemCreated(string p1, GameObject p2)
	{
		NewPlayerGiftItemUIController newPlayerGiftItemUIController = GameObjectUtility.AddControllerToGameObject<NewPlayerGiftItemUIController>(p2);
		newPlayerGiftItemUIController.Init(newPlayerGiftItemUIController);
		newPlayerGiftItemUIController.EventOnUIItemNeedFill = OnGiftItemNeedFill;
		newPlayerGiftItemUIController.ActionOnGiftItemClick = OnGiftItemClick;
	}

	private void OnGiftItemNeedFill(UIControllerBase p1)
	{
		NewPlayerGiftItemUIController newPlayerGiftItemUIController = p1 as NewPlayerGiftItemUIController;
		if (newPlayerGiftItemUIController == null || newPlayerGiftItemUIController.ItemIndex >= m_giftItemsData.Count)
		{
			Debug.LogError("giftItemCtrl == null || giftItemCtrl.ItemIndex >= m_missionParams.Count");
			return;
		}
		GiftWareItemData p2 = m_giftItemsData.get_Item(newPlayerGiftItemUIController.ItemIndex);
		newPlayerGiftItemUIController.FillInfo(p2);
	}

	public void ShowUI(ILBOperationalActivityBase p1, List<GiftWareItemData> p2, int p3 = 0, bool p4 = false)
	{
		m_activityInfo = p1;
		m_giftItemsData = p2;
		m_missionParams.Clear();
		m_missionParams.AddRange(p1._0024Fke().OperationalActivityParms);
		m_missionParams.Sort(SortMissionItem);
		DateTime dateTime = ((p2.Count > 0) ? p2.Min((GiftWareItemData giftWareItemData) => giftWareItemData.EndSaleTime) : DateTime.MinValue);
		string text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Time_Day);
		TimeSpan timeSpan = dateTime - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan >= TimeSpan.Zero && CanBuyGift())
		{
			text = timeSpan.Days + 1 + text;
			string p5 = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), text);
			m_giftTabRemainTime.SetTextSafely(p5);
			m_giftTabRemainTime.SetActiveSafely(p2: true);
		}
		else
		{
			m_giftTabRemainTime.SetActiveSafely(p2: false);
		}
		OnTabChange(p3);
		if (p4)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	private void ShowMissionGiftList(bool p1 = true)
	{
		m_missionScrollRect.totalCount = m_missionParams.Count;
		m_missionScrollRect.RefillCells(0, p1);
		m_scrollViewGroupState.SetToUIStateExtra("ScrollView1");
	}

	private void ShowNewPlayerGiftList(bool p1 = true)
	{
		m_giftScrollRect.totalCount = m_giftItemsData.Count;
		m_giftScrollRect.RefillCells(0, p1);
		m_scrollViewGroupState.SetToUIStateExtra("ScrollView2");
	}

	private int SortMissionItem(ActivityParam p1, ActivityParam p2)
	{
		int num = ((OperateActivityUIUtil.GetMissionStatus(m_activityInfo, p1) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		int num2 = ((OperateActivityUIUtil.GetMissionStatus(m_activityInfo, p2) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return m_activityInfo._0024Fke().OperationalActivityParms.IndexOf(p1) - m_activityInfo._0024Fke().OperationalActivityParms.IndexOf(p2);
	}

	public void CloseUI(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnExplainBtnClick()
	{
		if (m_activityInfo != null)
		{
			ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityInfo._0024eke());
			if (configDataOperationalActivityDescription != null)
			{
				FunctionDescUITask.StartTask(configDataOperationalActivityDescription);
			}
		}
	}

	private void OnBackBtnClick()
	{
		if (ActionOnClose != null)
		{
			ActionOnClose();
		}
	}

	private bool CanBuyGift()
	{
		return m_giftItemsData.Any((GiftWareItemData p1) => !p1.SellOut);
	}

	private void OnTabChange(int p1)
	{
		if (p1 == 1 && !CanBuyGift())
		{
			p1 = 0;
		}
		for (int i = 0; i < m_tabStates.Length; i++)
		{
			if (i == 1)
			{
				CommonUIStateController obj = m_tabStates[i];
				string p2;
				if (p1 == i)
				{
					p2 = "Normal";
				}
				else
				{
					p2 = (CanBuyGift() ? "Gray" : "Lock");
				}
				obj.SetToUIStateExtra(p2);
			}
			else
			{
				m_tabStates[i].SetToUIStateExtra((p1 == i) ? "Normal" : "Gray");
			}
		}
		RefreshList(p1);
		RefreshRedPoint();
	}

	private void RefreshList(int p1, bool p2 = true)
	{
		switch (p1)
		{
		case 0:
			ShowMissionGiftList(p2);
			break;
		case 1:
			ShowNewPlayerGiftList(p2);
			break;
		}
		CurrentSelectTabIndex = p1;
	}

	private void RefreshRedPoint()
	{
		NewPlayerGiftUITask.UpdateRedPoint();
	}

	private void OnGiftItemClick(StoreGiftWareItem p1)
	{
		if (ActionOnGiftItemClick != null)
		{
			ActionOnGiftItemClick(p1);
		}
	}

	private void OnMissionItemClick(ILBOperationalActivityBase p1, ActivityParam p2)
	{
		if (ActionOnMissionItemClick != null)
		{
			ActionOnMissionItemClick(p1, p2, 0);
		}
	}
}
