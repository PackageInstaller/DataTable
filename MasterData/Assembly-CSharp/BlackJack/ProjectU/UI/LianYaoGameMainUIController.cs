using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class LianYaoGameMainUIController : UIControllerBase
{
	public GameObjectPool<LianYaoOrderItemUI> m_orderItemPool = new GameObjectPool<LianYaoOrderItemUI>();

	public List<LianYaoDemonMatItemUI> m_demonMatItemUis = new List<LianYaoDemonMatItemUI>();

	public List<LianYaoGemMatItemUI> m_gemMatItemUis = new List<LianYaoGemMatItemUI>();

	public List<LianYaoWeaponMatItemUI> m_weaponMatItemUis = new List<LianYaoWeaponMatItemUI>();

	public List<LianYaoFurnaceItemUI> m_furnaceItemUis = new List<LianYaoFurnaceItemUI>();

	public List<LianYaoOrderItemUI> m_orderItemUis = new List<LianYaoOrderItemUI>();

	public CommonUIStateController m_mainUIState;

	[AutoBind("./TopGroup/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_returnBtn;

	[AutoBind("./TopGroup/ScoreGroup/CountDown/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countDownSecondsText;

	[AutoBind("./TopGroup/ScoreGroup/Score/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	[AutoBind("./RefiningAndRetry/RefiningButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_lianhuaBtn;

	[AutoBind("./RefiningAndRetry/RetryButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_retryLianhua;

	[AutoBind("./FireLevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_firePowerBtn;

	[AutoBind("./FireLevelButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fureLevelUiState;

	[AutoBind("./BottomGroup/LeftDownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_demonMatGroup;

	[AutoBind("./BottomGroup/BottomMiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_gemMatGroup;

	[AutoBind("./BottomGroup/RightDownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_weaponMatGroup;

	[AutoBind("./MiddleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_furnaceGroup;

	[AutoBind("./RefiningAndRetry", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_refiningAndRetryUIState;

	[AutoBind("./Prefab/OrderItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_orderItemPrefab;

	[AutoBind("./Prefab", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_orderItemPrefabParent;

	[AutoBind("./TopGroup/ListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_orderListRoot;

	[AutoBind("./RoundGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_roundUIState;

	public event Action<LianYaoDemonMatItemUI> EventOnDemonMatClick;

	public event Action<LianYaoGemMatItemUI> EventOnGemMatClick;

	public event Action<LianYaoWeaponMatItemUI> EventOnWeaponMatClick;

	public event Action<LianYaoFurnaceItemUI> EventOnFurnaceSelect;

	public event Action<LianYaoFurnaceItemUI> EventOnFuraceSubmit;

	public event Action<LianYaoFurnaceItemUI> EventOnFurnaceCancel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainUIState = GetComponent<CommonUIStateController>();
		m_orderItemPrefabParent.SetActiveSafely(p2: false);
		BindMatUIs();
		BindFurnaceUIs();
		m_orderItemPool.Setup(m_orderItemPrefab, m_orderListRoot.gameObject);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess UpdateFireLevel(int p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_fureLevelUiState, p1.ToString());
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public UIProcess ShowRoundUI()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_roundUIState, "Round");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void AddOrderItemUI(RefineDemonOrder p1)
	{
		Debug.Log($"AddOrderItemUI order: {p1}");
		LianYaoOrderItemUI lianYaoOrderItemUI = m_orderItemPool.Allocate();
		m_orderItemUis.Add(lianYaoOrderItemUI);
		lianYaoOrderItemUI.transform.SetAsLastSibling();
		lianYaoOrderItemUI.SetOrderData(p1);
		lianYaoOrderItemUI.PlayShowAnim();
		lianYaoOrderItemUI.RefreshUI();
	}

	public void RemoveOrderItemUI(RefineDemonOrder p1)
	{
		Debug.Log($"RemoveOrderItemUI order: {p1}");
		LianYaoOrderItemUI orderItemUI = GetOrderItemUI(p1);
		if (orderItemUI == null)
		{
			Debug.LogError("找不到订单物品UI");
			return;
		}
		m_orderItemUis.Remove(orderItemUI);
		m_orderItemPool.DeactiveGoByComp(orderItemUI);
	}

	public void RefreshAllOrdersProgressUI()
	{
		foreach (LianYaoOrderItemUI orderItemUi in m_orderItemUis)
		{
			orderItemUi.RefreshOrderProgressUI();
		}
	}

	public void RefreshAllFurnaceProgressUI()
	{
		foreach (LianYaoFurnaceItemUI furnaceItemUi in m_furnaceItemUis)
		{
			furnaceItemUi.RefreshFurnaceProgressUI();
		}
	}

	public void RefreshAllFurnaceFireLevelUI()
	{
		foreach (LianYaoFurnaceItemUI furnaceItemUi in m_furnaceItemUis)
		{
			furnaceItemUi.RefreshFireLevelUI();
		}
	}

	public void ClearOrderListUI()
	{
		Debug.Log("ClearOrderListUI");
		for (int num = m_orderItemUis.Count - 1; num >= 0; num--)
		{
			LianYaoOrderItemUI lianYaoOrderItemUI = m_orderItemUis.get_Item(num);
			RemoveOrderItemUI(lianYaoOrderItemUI.m_order);
		}
	}

	private void BindMatUIs()
	{
		for (int i = 0; i < m_demonMatGroup.childCount; i++)
		{
			Transform child = m_demonMatGroup.GetChild(i);
			LianYaoDemonMatItemUI demonMatItemUI = GameObjectUtility.AddControllerToGameObject<LianYaoDemonMatItemUI>(child.gameObject);
			m_demonMatItemUis.Add(demonMatItemUI);
			demonMatItemUI.m_mainBtn.OnClick.AddListener(() =>
			{
				if (EventOnDemonMatClick != null)
				{
					EventOnDemonMatClick(demonMatItemUI);
				}
			});
		}
		for (int num = 0; num < m_gemMatGroup.childCount; num++)
		{
			Transform child2 = m_gemMatGroup.GetChild(num);
			LianYaoGemMatItemUI gemMatItemUI = GameObjectUtility.AddControllerToGameObject<LianYaoGemMatItemUI>(child2.gameObject);
			m_gemMatItemUis.Add(gemMatItemUI);
			gemMatItemUI.m_mainBtn.OnClick.AddListener(() =>
			{
				if (EventOnGemMatClick != null)
				{
					EventOnGemMatClick(gemMatItemUI);
				}
			});
		}
		for (int num2 = 0; num2 < m_weaponMatGroup.childCount; num2++)
		{
			Transform child3 = m_weaponMatGroup.GetChild(num2);
			LianYaoWeaponMatItemUI weaponMatItemUI = GameObjectUtility.AddControllerToGameObject<LianYaoWeaponMatItemUI>(child3.gameObject);
			m_weaponMatItemUis.Add(weaponMatItemUI);
			weaponMatItemUI.m_mainBtn.OnClick.AddListener(() =>
			{
				if (EventOnWeaponMatClick != null)
				{
					EventOnWeaponMatClick(weaponMatItemUI);
				}
			});
		}
	}

	private void BindFurnaceUIs()
	{
		for (int i = 0; i < m_furnaceGroup.childCount; i++)
		{
			Transform child = m_furnaceGroup.GetChild(i);
			LianYaoFurnaceItemUI itemUI = GameObjectUtility.AddControllerToGameObject<LianYaoFurnaceItemUI>(child.gameObject);
			m_furnaceItemUis.Add(itemUI);
			itemUI.BindOrderItemUI(m_orderItemPrefab);
			itemUI.m_mainBtn.OnClick.AddListener(() =>
			{
				if (EventOnFurnaceSelect != null)
				{
					EventOnFurnaceSelect(itemUI);
				}
			});
			itemUI.m_completeButton.OnClick.AddListener(() =>
			{
				if (EventOnFuraceSubmit != null)
				{
					EventOnFuraceSubmit(itemUI);
				}
			});
			itemUI.m_cancelButton.OnClick.AddListener(() =>
			{
				if (EventOnFurnaceCancel != null)
				{
					EventOnFurnaceCancel(itemUI);
				}
			});
		}
	}

	private LianYaoOrderItemUI GetOrderItemUI(RefineDemonOrder p1)
	{
		foreach (LianYaoOrderItemUI orderItemUi in m_orderItemUis)
		{
			if (orderItemUi.m_order == p1)
			{
				return orderItemUi;
			}
		}
		return null;
	}
}
