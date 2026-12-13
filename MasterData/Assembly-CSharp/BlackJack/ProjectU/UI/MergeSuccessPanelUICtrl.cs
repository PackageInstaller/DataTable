using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MergeSuccessPanelUICtrl : UIControllerBase
{
	public Action OnCloseAction;

	public SoulItemInfo m_item;

	public UIItemList<PropertyItemMergeCtrl> m_propItems = new UIItemList<PropertyItemMergeCtrl>();

	[AutoBind("./SoulIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goSoulIconRoot;

	[AutoBind("./Pattern/TitleGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./DescGroup/PropretyGroup/Group/PropretyItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_modPropItemProType;

	[AutoBind("./DescGroup/PropretyGroup/Group", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propRoot;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnClose;

	[AutoBind("./DescGroup/PropretyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_propState;

	[AutoBind("./ButtonGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_discardState;

	[AutoBind("./ButtonGroup/RefuseState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnDiscard;

	[AutoBind("./ButtonGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_lockState;

	[AutoBind("./ButtonGroup/LockState", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnLock;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_propItems.Create(m_propRoot.gameObject, m_propRoot, m_modPropItemProType, 8);
		m_btnClose.onClick.AddListener(OnClose);
		m_btnDiscard.AddClickListener(OnDiscardSwitch);
		m_btnLock.AddClickListener(OnLockSwitch);
	}

	private void OnClose()
	{
		m_panelState.SetToUIStateExtra("Close");
		m_btnClose.SetActiveSafely(_1: false);
		if (OnCloseAction != null)
		{
			OnCloseAction();
		}
	}

	public void ShowProp(SoulItemInfo _1)
	{
		m_panelState.SetToUIStateExtra("Show");
		m_btnClose.SetActiveSafely(_1: true);
		m_propItems.ClearItem();
		m_propState.SetToUIStateExtra("Normal");
		if (_1.AdvanceProperties != null)
		{
			Dictionary<int, ConfigDataSoulLevelInfo> allConfigDataSoulLevelInfo = ConfigDataLoader.Instance.GetAllConfigDataSoulLevelInfo();
			ConfigDataSoulLevelInfo configDataSoulLevelInfo = ConfigDataLoader.Instance.GetConfigDataSoulLevelInfo(_1.Level);
			IOrderedEnumerable<KeyValuePair<int, ConfigDataSoulLevelInfo>> source = allConfigDataSoulLevelInfo.OrderBy((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Key);
			if (configDataSoulLevelInfo != null)
			{
				int i;
				for (i = 0; i < _1.AdvanceProperties.Count; i++)
				{
					PropertyItemMergeCtrl propertyItemMergeCtrl = m_propItems.CreateItem();
					KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair = source.FirstOrDefault((KeyValuePair<int, ConfigDataSoulLevelInfo> keyValuePair2) => keyValuePair2.Value.UnlockCount > i);
					if (keyValuePair.Value != null)
					{
						propertyItemMergeCtrl.ShowProp(_1.AdvanceProperties.get_Item(i).Id, keyValuePair.Value.ID);
					}
					else
					{
						propertyItemMergeCtrl.ShowProp(_1.AdvanceProperties.get_Item(i).Id, 0);
					}
				}
			}
		}
		m_item = _1;
		CommonItemIconUIController commonItemIconUIController = null;
		if (m_goSoulIconRoot.transform.childCount == 0)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_goSoulIconRoot.transform);
			PrefabControllerCreater.CreateAllControllers(gameObject);
			commonItemIconUIController = gameObject.GetComponent<CommonItemIconUIController>();
			RectTransform obj = gameObject.transform as RectTransform;
			obj.anchorMin = Vector2.zero;
			obj.anchorMax = Vector2.one;
			Vector2 offsetMin = (obj.offsetMax = Vector2.zero);
			obj.offsetMin = offsetMin;
		}
		else
		{
			commonItemIconUIController = m_goSoulIconRoot.transform.GetChild(0).GetComponent<CommonItemIconUIController>();
		}
		if (commonItemIconUIController != null)
		{
			commonItemIconUIController.SetItemInfo(m_item, false);
		}
		m_txtName.text = ConfigDataUtils._0024kGb(m_item.ItemConfig.ItemNameStrKey);
		UpdateLockState();
	}

	public void UpdateLockState()
	{
		if (m_item.IsLocked)
		{
			m_lockState.SetToUIStateExtra("Lock");
			m_btnDiscard.SetActiveSafely(_1: false);
		}
		else if (m_item.PreDiscard)
		{
			m_discardState.SetToUIStateExtra("Lock");
			m_btnLock.SetActiveSafely(_1: false);
		}
		else
		{
			m_lockState.SetToUIStateExtra("Unlock");
			m_discardState.SetToUIStateExtra("Unlock");
		}
	}

	private void OnLockSwitch()
	{
		ItemLockNetTask itemLockNetTask = new ItemLockNetTask(m_item.InstanceId, !m_item.IsLocked);
		itemLockNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemLockNetTask { IsNetworkError: false } itemLockNetTask2)
			{
				if (itemLockNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState();
					}
					if (m_item.IsLocked)
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulLock);
					}
					else
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_SoulUnlock);
					}
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemLockNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnLockSwith error!");
			}
		};
		itemLockNetTask.Start();
	}

	public void OnDiscardSwitch()
	{
		ItemDiscardNetTask itemDiscardNetTask = new ItemDiscardNetTask(m_item.InstanceId, !m_item.PreDiscard);
		itemDiscardNetTask.EventOnStop += (Task task) =>
		{
			if (task is ItemDiscardNetTask { IsNetworkError: false } itemDiscardNetTask2)
			{
				if (itemDiscardNetTask2.Result == 0)
				{
					if (isActiveAndEnabled)
					{
						UpdateLockState();
					}
					TipWindowUITask.ShowTipWindow(itemDiscardNetTask2.m_isDiscard ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip1) : ConfigDataUtils._0024KGb(StringTableId.StringTableId_BagDisCardTip2));
				}
				else
				{
					CommonUtility.ShowErrorCodeStringInfo(itemDiscardNetTask2.Result);
				}
			}
			else
			{
				Debug.LogError("OnDiscardSwith error!");
			}
		};
		itemDiscardNetTask.Start();
	}
}
