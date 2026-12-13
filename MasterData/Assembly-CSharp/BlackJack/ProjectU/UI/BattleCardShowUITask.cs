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

	public static BattleCardShowUITask StartTask(CardRecord _1, Action _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleCardShowUITask).Name);
		uIIntentCustom.SetParam("p1", _1);
		uIIntentCustom.SetParam("p0", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as BattleCardShowUITask;
	}

	public BattleCardShowUITask(string _1)
		: base(typeof(BattleCardShowUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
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
		m_mainCtrl.RefreshUI(m_cards, _1: true);
		PlayUIProcess(m_mainCtrl.ShowMainUI(true, true));
		Singleton<TimerManager>.Instance.Start(2f, PlayCloseEffect);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_endAction = _1.GetClassParam<Action>("p1");
		m_cardRecord = _1.GetClassParam<CardRecord>("p0");
		m_cards.Clear();
		m_cards.Add(m_cardRecord);
		_1.RemoveParam("p1");
		_1.RemoveParam("p0");
	}

	private void PlayCloseEffect()
	{
		PlayUIProcess(m_mainCtrl.ShowMainUI(false, true), _1: true, delegate
		{
			m_mainCtrl.m_splineEffectPlayer._0024LPb(() =>
			{
				Singleton<EventManager>.Instance._0024sNb(EventID.SouShenBattleHistoryCloseEnd, _1: true);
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
