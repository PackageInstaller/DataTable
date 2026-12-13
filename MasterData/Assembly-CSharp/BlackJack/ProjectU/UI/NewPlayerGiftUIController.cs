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
		m_missionItemProto.SetActiveSafely(_1: false);
		m_missionTabRemainTime.SetActiveSafely(_1: false);
		m_giftScrollRect.prefabPool.EventOnPoolObjectCreated += OnGiftItemCreated;
		m_giftScrollRect.prefabPool.CreatePools();
		m_giftItemProto.SetActiveSafely(_1: false);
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
		m_activityTime.SetActiveSafely(_1: false);
	}

	private void OnMissionItemCreated(string _1, GameObject _1)
	{
		NewPlayerMissionItemUIController newPlayerMissionItemUIController = GameObjectUtility.AddControllerToGameObject<NewPlayerMissionItemUIController>(_1);
		newPlayerMissionItemUIController.Init(newPlayerMissionItemUIController);
		newPlayerMissionItemUIController.EventOnUIItemNeedFill = OnMissionItemNeedFill;
		newPlayerMissionItemUIController.ActionOnMissionItemClickCb = OnMissionItemClick;
	}

	private void OnMissionItemNeedFill(UIControllerBase _1)
	{
		NewPlayerMissionItemUIController newPlayerMissionItemUIController = _1 as NewPlayerMissionItemUIController;
		if (newPlayerMissionItemUIController == null || newPlayerMissionItemUIController.ItemIndex >= m_missionParams.Count)
		{
			Debug.LogError("missionItemCtrl == null || missionItemCtrl.ItemIndex >= m_missionParams.Count");
			return;
		}
		ActivityParam activityParam = m_missionParams.get_Item(newPlayerMissionItemUIController.ItemIndex);
		newPlayerMissionItemUIController.FillInfo(m_activityInfo, activityParam);
	}

	private void OnGiftItemCreated(string _1, GameObject _1)
	{
		NewPlayerGiftItemUIController newPlayerGiftItemUIController = GameObjectUtility.AddControllerToGameObject<NewPlayerGiftItemUIController>(_1);
		newPlayerGiftItemUIController.Init(newPlayerGiftItemUIController);
		newPlayerGiftItemUIController.EventOnUIItemNeedFill = OnGiftItemNeedFill;
		newPlayerGiftItemUIController.ActionOnGiftItemClick = OnGiftItemClick;
	}

	private void OnGiftItemNeedFill(UIControllerBase _1)
	{
		NewPlayerGiftItemUIController newPlayerGiftItemUIController = _1 as NewPlayerGiftItemUIController;
		if (newPlayerGiftItemUIController == null || newPlayerGiftItemUIController.ItemIndex >= m_giftItemsData.Count)
		{
			Debug.LogError("giftItemCtrl == null || giftItemCtrl.ItemIndex >= m_missionParams.Count");
			return;
		}
		GiftWareItemData giftWareItemData = m_giftItemsData.get_Item(newPlayerGiftItemUIController.ItemIndex);
		newPlayerGiftItemUIController.FillInfo(giftWareItemData);
	}

	public void ShowUI(ILBOperationalActivityBase _1, List<GiftWareItemData> _1, int _1 = 0, bool _1 = false)
	{
		m_activityInfo = _1;
		m_giftItemsData = _1;
		m_missionParams.Clear();
		m_missionParams.AddRange(_1._0024QIe().OperationalActivityParms);
		m_missionParams.Sort(SortMissionItem);
		DateTime dateTime = ((_1.Count > 0) ? _1.Min((GiftWareItemData giftWareItemData) => giftWareItemData.EndSaleTime) : DateTime.MinValue);
		string text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_Time_Day);
		TimeSpan timeSpan = dateTime - GameStaticVar.playerContext.GetCurrServerTime();
		if (timeSpan >= TimeSpan.Zero && CanBuyGift())
		{
			text = timeSpan.Days + 1 + text;
			string text2 = string.Format(StringTableId.StringTableId_OperationalActivityRemainTime.GetString(), text);
			m_giftTabRemainTime.SetTextSafely(text2);
			m_giftTabRemainTime.SetActiveSafely(_1: true);
		}
		else
		{
			m_giftTabRemainTime.SetActiveSafely(_1: false);
		}
		OnTabChange(_1);
		if (_1)
		{
			m_mainState.SetToUIStateExtra("Show");
		}
	}

	private void ShowMissionGiftList(bool _1 = true)
	{
		m_missionScrollRect.totalCount = m_missionParams.Count;
		m_missionScrollRect.RefillCells(0, _1);
		m_scrollViewGroupState.SetToUIStateExtra("ScrollView1");
	}

	private void ShowNewPlayerGiftList(bool _1 = true)
	{
		m_giftScrollRect.totalCount = m_giftItemsData.Count;
		m_giftScrollRect.RefillCells(0, _1);
		m_scrollViewGroupState.SetToUIStateExtra("ScrollView2");
	}

	private int SortMissionItem(ActivityParam _1, ActivityParam _1)
	{
		int num = ((OperateActivityUIUtil.GetMissionStatus(m_activityInfo, _1) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		int num2 = ((OperateActivityUIUtil.GetMissionStatus(m_activityInfo, _1) == OperationalActivityMissionStatus.GetReward) ? 1 : 0);
		if (num != num2)
		{
			return num - num2;
		}
		return m_activityInfo._0024QIe().OperationalActivityParms.IndexOf(_1) - m_activityInfo._0024QIe().OperationalActivityParms.IndexOf(_1);
	}

	public void CloseUI(Action _1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnExplainBtnClick()
	{
		if (m_activityInfo != null)
		{
			ConfigDataOperationalActivityDescription configDataOperationalActivityDescription = ConfigDataLoader.Instance.GetConfigDataOperationalActivityDescription(m_activityInfo._0024pIe());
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
		return m_giftItemsData.Any((GiftWareItemData giftWareItemData) => !giftWareItemData.SellOut);
	}

	private void OnTabChange(int _1)
	{
		if (_1 == 1 && !CanBuyGift())
		{
			_1 = 0;
		}
		for (int i = 0; i < m_tabStates.Length; i++)
		{
			if (i == 1)
			{
				CommonUIStateController obj = m_tabStates[i];
				string text;
				if (_1 == i)
				{
					text = "Normal";
				}
				else
				{
					text = (CanBuyGift() ? "Gray" : "Lock");
				}
				obj.SetToUIStateExtra(text);
			}
			else
			{
				m_tabStates[i].SetToUIStateExtra((_1 == i) ? "Normal" : "Gray");
			}
		}
		RefreshList(_1);
		RefreshRedPoint();
	}

	private void RefreshList(int _1, bool _1 = true)
	{
		switch (_1)
		{
		case 0:
			ShowMissionGiftList(_1);
			break;
		case 1:
			ShowNewPlayerGiftList(_1);
			break;
		}
		CurrentSelectTabIndex = _1;
	}

	private void RefreshRedPoint()
	{
		NewPlayerGiftUITask.UpdateRedPoint();
	}

	private void OnGiftItemClick(StoreGiftWareItem _1)
	{
		if (ActionOnGiftItemClick != null)
		{
			ActionOnGiftItemClick(_1);
		}
	}

	private void OnMissionItemClick(ILBOperationalActivityBase _1, ActivityParam _1)
	{
		if (ActionOnMissionItemClick != null)
		{
			ActionOnMissionItemClick(_1, _1, 0);
		}
	}
}
