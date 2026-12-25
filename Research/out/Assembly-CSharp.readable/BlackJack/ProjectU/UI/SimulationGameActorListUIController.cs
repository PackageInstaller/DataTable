using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class SimulationGameActorListUIController : UIControllerBase
{
	private List<int> m_actorIds = new List<int>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./Root/Detail", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonState;

	[AutoBind("./Root/Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_closeButton;

	[AutoBind("./Root/Detail/Button", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_recruiteBtn;

	[AutoBind("./Root/Detail/Button/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_money;

	[AutoBind("./Root/Detail/CountGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_count;

	[AutoBind("./Root/Detail/ScrollVewList", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Root/Detail/ScrollVewList", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Root/Detail/Prefab/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_actorItemPrefab;

	[AutoBind("./Root/Detail/MoneyGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_moneyText;

	public UIProcess CreateShowPanelState(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateActorList(List<int> p1, bool p2)
	{
		m_actorIds = p1 ?? new List<int>();
		SimulationGameInfo gameInfo = SimulationGameUtility.GetSimulationGameInfo();
		m_money.SetTextSafely("X" + gameInfo.Conf.GetRecruitCost(gameInfo.RecuritActorIds.Count + 1));
		m_count.SetTextSafely(gameInfo.RecuritActorIds.Count + "/" + m_actorIds.Count);
		m_buttonState.SetToUIStateExtra((gameInfo.RecuritActorIds.Count >= m_actorIds.Count) ? "Got" : "Button");
		m_actorIds.Sort((int num, int num2) =>
		{
			bool flag = gameInfo != null && gameInfo.RecuritActorIds.Contains(num);
			bool flag2 = gameInfo != null && gameInfo.RecuritActorIds.Contains(num2);
			return (flag != flag2) ? (flag ? 1 : (-1)) : (num - num2);
		});
		RefreshScrollView(p2);
		if (m_moneyText != null)
		{
			m_moneyText.text = $"{gameInfo.CurInComes}";
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitScrollRect();
	}

	private void InitScrollRect()
	{
		if (!(m_scrollRect == null) && !(m_easyObjectPool == null))
		{
			m_actorItemPrefab.SetActiveSafely(p2: false);
			m_easyObjectPool.poolInfo[0].prefab = m_actorItemPrefab;
			m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
			m_easyObjectPool.CreatePools();
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		SimulationGameActorListItemUIController simulationGameActorListItemUIController = GameObjectUtility.AddControllerToGameObject<SimulationGameActorListItemUIController>(p2);
		simulationGameActorListItemUIController.Init(simulationGameActorListItemUIController);
		simulationGameActorListItemUIController.RegisterItemNeedFillEvent(OnActorItemNeedFill);
	}

	private void OnActorItemNeedFill(UIControllerBase p1)
	{
		SimulationGameActorListItemUIController simulationGameActorListItemUIController = p1 as SimulationGameActorListItemUIController;
		if (simulationGameActorListItemUIController == null)
		{
			return;
		}
		int itemIndex = simulationGameActorListItemUIController.GetComponent<ScrollItemBaseUIController>().ItemIndex;
		if (itemIndex >= 0 && itemIndex < m_actorIds.Count)
		{
			int num = m_actorIds.get_Item(itemIndex);
			if (num <= 0)
			{
				simulationGameActorListItemUIController.ClearItem();
			}
			else
			{
				simulationGameActorListItemUIController.UpdateItemFromActorList(num);
			}
		}
	}

	private void RefreshScrollView(bool p1 = false)
	{
		if (!(m_scrollRect == null))
		{
			m_scrollRect.totalCount = m_actorIds.Count;
			int p2 = ((!p1) ? m_scrollRect.StartItemIndex : 0);
			m_scrollRect.RefillCells(p2, p1);
		}
	}
}
