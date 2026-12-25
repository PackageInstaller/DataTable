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

	public static SouShenLotteryUITask StartTask(List<int> p1, List<int> p2, bool p3 = true, Action p4 = null)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SouShenLotteryUITask).Name);
		uIIntentCustom.SetParam("p1", p1);
		uIIntentCustom.SetParam("p2", p2);
		uIIntentCustom.SetParam("p3", p3);
		uIIntentCustom.SetParam("p4", p4);
		return UIManager.Instance.StartUITask(uIIntentCustom) as SouShenLotteryUITask;
	}

	public SouShenLotteryUITask(string p1)
		: base(typeof(SouShenLotteryUITask).Name)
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
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true, m_needLottery), p2: true, OnShowEnd);
		m_mainCtrl.UpdateView(m_cardsPool, m_cards, m_needLottery);
	}

	private void OnShowEnd(UIProcess p1, bool p2)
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

	private void AnalyzeIntent(UIIntentCustom p1)
	{
		m_cardsPool = p1.GetClassParam<List<int>>("p1");
		m_cards = p1.GetClassParam<List<int>>("p2");
		m_needLottery = p1.GetStructParam<bool>("p3");
		EventOnFinish = p1.GetClassParam<Action>("p4");
		p1.RemoveParam("p1");
		p1.RemoveParam("p2");
		p1.RemoveParam("p3");
		p1.RemoveParam("p4");
	}

	private void OnCloseClick(UIControllerBase p1)
	{
		if (!m_mainCtrl.CanClose())
		{
			return;
		}
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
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
