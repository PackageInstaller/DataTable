using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Tick;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleCardShowUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleCardShowUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/SearchGodBattlePrefab/SearchGodSearchHistoryPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleCardShowUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCardHistoryUIController"),
			m_ctrlName = "BattleCardHistoryUIController"
		}
	};

	private BattleCardHistoryUIController m_mainCtrl;

	private CardRecord m_cardRecord;

	private List<CardRecord> m_cards = new List<CardRecord>(1);

	private Action m_endAction;

	private const string m_crParam = "p0";

	private const string m_actionParam = "p1";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static BattleCardShowUITask StartTask(CardRecord p1, Action p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleCardShowUITask).Name);
		uIIntentCustom.SetParam("p1", p2);
		uIIntentCustom.SetParam("p0", p1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as BattleCardShowUITask;
	}

	public BattleCardShowUITask(string p1)
		: base(typeof(BattleCardShowUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		AnalyzeIntent(p1 as UIIntentCustom);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as BattleCardHistoryUIController;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		m_mainCtrl.RefreshUI(m_cards, p2: true);
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: true, p2: true));
		Singleton<TimerManager>.Instance.Start(2f, PlayCloseEffect);
	}

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_endAction = p1.GetClassParam<Action>("p1");
		m_cardRecord = p1.GetClassParam<CardRecord>("p0");
		m_cards.Clear();
		m_cards.Add(m_cardRecord);
		p1.RemoveParam("p1");
		p1.RemoveParam("p0");
	}

	private void PlayCloseEffect()
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(p1: false, p2: true), p2: true, (UIProcess p1, bool p2) =>
		{
			m_mainCtrl.m_splineEffectPlayer._0024Wqb(() =>
			{
				Singleton<EventManager>.Instance._0024BOb(EventID.SouShenBattleHistoryCloseEnd, p2: true);
				OnClose();
			});
		});
	}

	private void OnClose()
	{
		Pause();
		if (m_endAction != null)
		{
			Action endAction = m_endAction;
			m_endAction = null;
			endAction();
		}
	}
}
