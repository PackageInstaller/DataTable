using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class EmotionUITask(string p1) : UITask(p1)
{
	private EmotionUIController m_mainCtrl;

	private bool m_isSending;

	private string m_targetUserId;

	private const string TargetUserIdKey = "TargetUserIdKey";

	private Vector2 m_emotionPosition;

	private const string EmotionPositionKey = "EmotionPositionKey";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "EmotionUILayer",
			m_layerResPath = ConstDefine.m_emotionUIResPath,
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "EmotionUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.EmotionUIController"),
			m_ctrlName = "EmotionUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static EmotionUITask StartEmotionUITaskInBattle(Vector2 p1)
	{
		string p2 = string.Empty;
		if (Singleton<BattleManager>.HasInstance && Singleton<BattleManager>.Instance.mainBattle != null)
		{
			BattleCamp p3 = ((BattleStaticVar.hostTeamCamp == BattleCamp.Attack) ? BattleCamp.Defend : BattleCamp.Attack);
			foreach (ControllerId item in Singleton<BattleManager>.Instance.mainBattle._0024BYC(p3))
			{
				FormationPlayerInfo formationPlayerInfo = Singleton<BattleManager>.Instance.mainBattle._0024vyC(item);
				if (formationPlayerInfo != null)
				{
					p2 = formationPlayerInfo.UserId;
					break;
				}
			}
		}
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(EmotionUITask).Name);
		uIIntentCustom.SetParam("TargetUserIdKey", p2);
		uIIntentCustom.SetParam("EmotionPositionKey", p1);
		if (!(UIManager.Instance.StartUITask(uIIntentCustom, p2: true) is EmotionUITask result))
		{
			Debug.LogError("start EmotionUITask error! ");
			return null;
		}
		return result;
	}

	public static void StopEmotionUITask()
	{
		UIManager.Instance.FindUITaskWithName(typeof(EmotionUITask).Name, p2: false)?.Pause();
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_targetUserId = uIIntentCustom.GetClassParam<string>("TargetUserIdKey");
			m_emotionPosition = uIIntentCustom.GetStructParam<Vector2>("EmotionPositionKey");
		}
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_targetUserId = uIIntentCustom.GetClassParam<string>("TargetUserIdKey");
			m_emotionPosition = uIIntentCustom.GetStructParam<Vector2>("EmotionPositionKey");
		}
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_targetUserId = uIIntentCustom.GetClassParam<string>("TargetUserIdKey");
			m_emotionPosition = uIIntentCustom.GetStructParam<Vector2>("EmotionPositionKey");
		}
		return base.OnNewIntent(p1, p2);
	}

	protected override void PostOnLoadAllResCompleted()
	{
		if (m_mainCtrl == null)
		{
			InitAllUIControllers();
		}
		base.PostOnLoadAllResCompleted();
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<int, ConfigDataBigExpressionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataBigExpressionInfo())
		{
			list.Add(item.Value.IconPath);
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as EmotionUIController;
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeButton", OnCloseButtonClick);
		}
	}

	protected override void RegisterPlayerContextEvents()
	{
		base.RegisterPlayerContextEvents();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnTrySendEmotion += EventOnTrySendEmotion;
		}
	}

	protected override void UnregisterPlayerContextEvents()
	{
		base.UnregisterPlayerContextEvents();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnTrySendEmotion -= EventOnTrySendEmotion;
		}
	}

	protected override void UpdateView()
	{
		m_isSending = false;
		if (m_mainCtrl == null)
		{
			Debug.LogError("EmotionUITask.UpdateView failed: m_mainCtrl is null");
			return;
		}
		m_mainCtrl.Init(m_dynamicResCacheDict);
		m_mainCtrl.SetEmotionPanelPosition(m_emotionPosition);
		m_mainCtrl.ShowOrHideUI(p1: true);
	}

	private void OnCloseButtonClick(UIControllerBase p1)
	{
		m_mainCtrl.ShowOrHideUI(p1: false, (bool flag) =>
		{
			Pause();
		});
	}

	private void EventOnTrySendEmotion(int p1)
	{
		if (m_isSending)
		{
			return;
		}
		PeakArenaExpressionReqNetTask peakArenaExpressionReqNetTask = new PeakArenaExpressionReqNetTask(m_targetUserId, p1);
		peakArenaExpressionReqNetTask.EventOnStop += (Task task) =>
		{
			m_isSending = false;
			if (!(task is PeakArenaExpressionReqNetTask peakArenaExpressionReqNetTask2))
			{
				Debug.LogError("PeakArenaExpressionReqNetTask netTask.type error");
			}
			else if (peakArenaExpressionReqNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaExpressionReqNetTask2.Result);
			}
			else
			{
				OnCloseButtonClick(null);
				Singleton<EventManager>.Instance._0024cOb(EventID.OnPeakArenaExpressionChatAck, m_playerContext.GamePlayer._0024qkD(), p1);
			}
		};
		peakArenaExpressionReqNetTask.Start();
		m_isSending = true;
	}
}
