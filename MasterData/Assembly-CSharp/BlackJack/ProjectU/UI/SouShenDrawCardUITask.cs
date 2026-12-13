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

	public static void StartTask(Action<bool> _1 = null)
	{
		DrawCard((bool flag, List<int> list) =>
		{
			if (flag)
			{
				UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(SouShenDrawCardUITask).Name);
				uIIntentCustom.SetParam("p0", list);
				Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
				UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1);
			}
			else if (_1 != null)
			{
				_1(obj: false);
			}
		});
	}

	private static void DrawCard(Action<bool, List<int>> _1)
	{
		int num = GameStaticVar.gamePlayer._0024ezD();
		SouShenDrawCardNetTask netTask = new SouShenDrawCardNetTask(num);
		netTask.EventOnStop += (Task task) =>
		{
			SouShenDrawCardNetTask souShenDrawCardNetTask = task as SouShenDrawCardNetTask;
			if (_1 != null)
			{
				_1(netTask.Result == 0, souShenDrawCardNetTask.Cards);
			}
		};
		netTask.Start();
	}

	public SouShenDrawCardUITask(string _1)
		: base(typeof(SouShenDrawCardUITask).Name)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		m_showAni = true;
		AnalyzeParam(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		m_showAni = true;
		AnalyzeParam(_1);
		return base.OnResume(_1, _1);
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
			m_mainCtrl.SetActiveSafely(_1: false);
			LockUITask.ShowLockUI(LockUIType.GameLock);
			MonoSingleton<TimelineManager>.Instance.PlayTimeline(m_timeLineId, Vector3.zero, Vector3.zero, DirectorWrapMode.None, PlayTimelineEnd);
		}
		else
		{
			PlayTimelineEnd(0);
		}
		m_mainCtrl.UpdateView(m_cardData);
	}

	private void AnalyzeParam(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			List<int> classParam = uIIntentCustom.GetClassParam<List<int>>("p0");
			UpdateCardData(classParam);
			uIIntentCustom.RemoveParam("p0");
		}
	}

	private void PlayTimelineEnd(int _1)
	{
		m_mainCtrl.SetActiveSafely(_1: true);
		LockUITask.HideLockUI();
		if (m_showAni)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(), _1: true, OnMainShowEnd);
		}
		m_showAni = false;
	}

	private void UpdateCardData(List<int> _1)
	{
		m_cardData.Clear();
		m_cardData.AddRange(_1);
	}

	private void OnMainShowEnd(UIProcess _1, bool _1)
	{
		EnableUIInput(false, false);
		m_mainCtrl.PlayCardAni(CardPlayEnd);
	}

	private void CardPlayEnd()
	{
		EnableUIInput(true, true);
	}

	private void OnJumpOverClick(UIControllerBase _1)
	{
		m_mainCtrl.JumpCardAni();
	}

	private void OnContinueClick(UIControllerBase _1)
	{
		if (GameStaticVar.gamePlayer._0024ezD() > 0)
		{
			DrawCard(DrawCardEnd);
		}
	}

	private void DrawCardEnd(bool _1, List<int> _1)
	{
		if (_1)
		{
			UpdateCardData(_1);
			m_showAni = true;
			StartUpdatePipeLine(null, true);
			Singleton<EventManager>.Instance._0024RNb(EventID.Bag_ItemChange);
		}
	}

	private void OnOkClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				SouShenResolveCardUITask.StartUITask(null);
			}
		});
	}
}
