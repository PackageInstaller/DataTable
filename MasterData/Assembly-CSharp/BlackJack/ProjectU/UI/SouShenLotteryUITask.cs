using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenLotteryUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenLotteryUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodLotteryUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenLotteryUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenLotteryUICtrl"),
			m_ctrlName = "SouShenLotteryUICtrl"
		}
	};

	private SouShenLotteryUICtrl m_mainCtrl;

	private List<int> m_cardsPool;

	private List<int> m_cards;

	private bool m_needLottery;

	private const string m_cardsPoolParam = "p1";

	private const string m_cardsParam = "p2";

	private const string m_needLotteryParam = "p3";

	private const string m_actionOnFinishParam = "p4";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	private event Action EventOnFinish;

	public static SouShenLotteryUITask StartTask(List<int> _1, List<int> _1, bool _1 = true, Action _1 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SouShenLotteryUITask).Name);
		uIIntentCustom.SetParam("p1", _1);
		uIIntentCustom.SetParam("p2", _1);
		uIIntentCustom.SetParam("p3", _1);
		uIIntentCustom.SetParam("p4", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom) as SouShenLotteryUITask;
	}

	public SouShenLotteryUITask(string _1)
		: base(typeof(SouShenLotteryUITask).Name)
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
		m_mainCtrl = m_uiCtrlArray[0] as SouShenLotteryUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_clickButton", OnCloseClick);
			m_mainCtrl.ActionOnClickOver = OnOverClick;
		}
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClickOver = null;
		}
	}

	protected override void UpdateView()
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true, m_needLottery), _1: true, OnShowEnd);
		m_mainCtrl.UpdateView(m_cardsPool, m_cards, m_needLottery);
	}

	private void OnShowEnd(UIProcess _1, bool _1)
	{
		if (m_needLottery)
		{
			m_mainCtrl.PlayShuffleAni();
		}
		else
		{
			m_mainCtrl.NormalShow();
		}
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_cardsPool = _1.GetClassParam<List<int>>("p1");
		m_cards = _1.GetClassParam<List<int>>("p2");
		m_needLottery = _1.GetStructParam<bool>("p3");
		EventOnFinish = _1.GetClassParam<Action>("p4");
		_1.RemoveParam("p1");
		_1.RemoveParam("p2");
		_1.RemoveParam("p3");
		_1.RemoveParam("p4");
	}

	private void OnCloseClick(UIControllerBase _1)
	{
		if (!m_mainCtrl.CanClose())
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(false, true), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
			if (UIUtility.IsActiveWithType<HallUITask>())
			{
				SouShenResolveCardUITask.StartUITask((UIIntent)null, (Action<bool>)null, EventOnFinish);
			}
			else if (EventOnFinish != null)
			{
				EventOnFinish();
			}
		});
	}

	private void OnOverClick()
	{
		if (m_needLottery)
		{
			OnCloseClick(m_mainCtrl);
		}
	}
}
