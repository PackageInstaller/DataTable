using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.UI;

public class SouShenDrawCardUITask : UITask
{
	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SouShenDrawCardUITaskLayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodCardResultUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SouShenDrawCardUITaskLayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SouShenDrawCardUICtrl"),
			m_ctrlName = "SouShenDrawCardUICtrl"
		}
	};

	private readonly int m_timeLineId = 27910656;

	private SouShenDrawCardUICtrl m_mainCtrl;

	private bool m_showAni;

	private List<int> m_cardData = new List<int>();

	private const string m_cardParam = "p0";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(Action<bool> p1 = null)
	{
		DrawCard((bool flag, List<int> p2) =>
		{
			if (flag)
			{
				UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SouShenDrawCardUITask).Name);
				uIIntentCustom.SetParam("p0", p2);
				Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
				UIManager.Instance.StartUITask(uIIntentCustom, p2: false, p3: false, null, p1);
			}
			else if (p1 != null)
			{
				p1(obj: false);
			}
		});
	}

	private static void DrawCard(Action<bool, List<int>> p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024KFe();
		SouShenDrawCardNetTask netTask = new SouShenDrawCardNetTask(p2);
		netTask.EventOnStop += (Task task) =>
		{
			SouShenDrawCardNetTask souShenDrawCardNetTask = task as SouShenDrawCardNetTask;
			if (p1 != null)
			{
				p1(netTask.Result == 0, souShenDrawCardNetTask.Cards);
			}
		};
		netTask.Start();
	}

	public SouShenDrawCardUITask(string p1)
		: base(typeof(SouShenDrawCardUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		m_showAni = true;
		AnalyzeParam(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		m_showAni = true;
		AnalyzeParam(p1);
		return base.OnResume(p1, p2);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SouShenDrawCardUICtrl;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", OnOkClick);
			m_mainCtrl.SetButtonClickListener("m_continueButton", OnContinueClick);
			m_mainCtrl.SetButtonClickListener("m_jumpOverButton", OnJumpOverClick);
		}
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		ConfigDataTimeLineInfo configDataTimeLineInfo = ConfigDataLoader.Instance.GetConfigDataTimeLineInfo(m_timeLineId);
		list.Add(configDataTimeLineInfo.ResPath);
		return list;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.SetActiveSafely(p2: false);
			LockUITask.ShowLockUI(LockUIType.GameLock);
			MonoSingleton<TimelineManager>.Instance.PlayTimeline(m_timeLineId, Vector3.zero, Vector3.zero, DirectorWrapMode.None, PlayTimelineEnd);
		}
		else
		{
			PlayTimelineEnd(0);
		}
		m_mainCtrl.UpdateView(m_cardData);
	}

	private void AnalyzeParam(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			List<int> classParam = uIIntentCustom.GetClassParam<List<int>>("p0");
			UpdateCardData(classParam);
			uIIntentCustom.RemoveParam("p0");
		}
	}

	private void PlayTimelineEnd(int p1)
	{
		m_mainCtrl.SetActiveSafely(p2: true);
		LockUITask.HideLockUI();
		if (m_showAni)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), p2: true, OnMainShowEnd);
		}
		m_showAni = false;
	}

	private void UpdateCardData(List<int> p1)
	{
		m_cardData.Clear();
		m_cardData.AddRange(p1);
	}

	private void OnMainShowEnd(UIProcess p1, bool p2)
	{
		EnableUIInput(p1: false, p2: false);
		m_mainCtrl.PlayCardAni(CardPlayEnd);
	}

	private void CardPlayEnd()
	{
		EnableUIInput(p1: true, p2: true);
	}

	private void OnJumpOverClick(UIControllerBase p1)
	{
		m_mainCtrl.JumpCardAni();
	}

	private void OnContinueClick(UIControllerBase p1)
	{
		if (GameStaticVar.gamePlayer._0024KFe() > 0)
		{
			DrawCard(DrawCardEnd);
		}
	}

	private void DrawCardEnd(bool p1, List<int> p2)
	{
		if (p1)
		{
			UpdateCardData(p2);
			m_showAni = true;
			StartUpdatePipeLine(null, p2: true);
			Singleton<EventManager>.Instance._0024bOb(EventID.Bag_ItemChange);
		}
	}

	private void OnOkClick(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				SouShenResolveCardUITask.StartUITask(null);
			}
		});
	}
}
