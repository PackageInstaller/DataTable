using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramUIController : UIControllerBase
{
	private SpineActor m_spineActor;

	public Action<ConfigDataEightDiagramLevelInfo> EventOnBattleClick;

	public Action<EightDiagramItemUICtrl> EventOnAssisClick;

	public ConfigDataEightDiagramEntryInfo m_entryInfo;

	public List<int> m_usedAssistIds = new List<int>();

	public EightDiagramEnterLvCtrl m_enterLv;

	public List<EightDiagramItemUICtrl> m_itemCtrls = new List<EightDiagramItemUICtrl>();

	public List<EightDiagramEntryBtnUICtrl> m_entryCtrls = new List<EightDiagramEntryBtnUICtrl>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./DoorState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_doorState;

	[AutoBind("./ColorState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_colorState;

	[AutoBind("./ZongPanel/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemGroup;

	[AutoBind("./ZongPanel/EntryButtons/EntryButton1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_entryButton1;

	[AutoBind("./ZongPanel/EntryButtons/EntryButton2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_entryButton2;

	[AutoBind("./ZongPanel/EntryButtons/EntryButton3", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_entryButton3;

	[AutoBind("./ZongPanel/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_backButton;

	[AutoBind("./ZongPanel/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_explainButton;

	[AutoBind("./ZongPanel/LoadoutButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_loadoutButton;

	[AutoBind("./ZongPanel/LimitBattleAssistButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_limitBattleAssistButton;

	[AutoBind("./ZongPanel/AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_achievementButton;

	[AutoBind("./ZongPanel/DoorButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_doorButton;

	[AutoBind("./BGGroup/SceneDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sceneDummy;

	public UIProcess CreateUIProcess(bool _1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void ShowView(ConfigDataEightDiagramEntryInfo _1)
	{
		m_entryInfo = _1;
		if (m_entryInfo == null)
		{
			Debug.LogError("in EightDiagramUIController, get conf error !!!");
			return;
		}
		EightDiagramUtils.GetAllUsedAssistLst(ref m_usedAssistIds);
		ShowDoorState();
		ShowList();
		ShowBattleIcon();
	}

	public void CleanCache()
	{
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_explainButton.onClick.AddListener(() =>
		{
			FunctionDescUITask.StartTask(GameFunctionType.GameFunctionType_EightDiagram);
		});
		for (int num = 0; num < m_itemGroup.transform.childCount; num++)
		{
			EightDiagramItemUICtrl eightDiagramItemUICtrl = GameObjectUtility.AddControllerToGameObject<EightDiagramItemUICtrl>(m_itemGroup.transform.GetChild(num).gameObject);
			eightDiagramItemUICtrl.EventOnClick = EventOnClick;
			m_itemCtrls.Add(eightDiagramItemUICtrl);
		}
		CommonUIStateController[] array = new CommonUIStateController[3] { m_entryButton1, m_entryButton2, m_entryButton3 };
		for (int num2 = 0; num2 < array.Length; num2++)
		{
			EightDiagramEntryBtnUICtrl eightDiagramEntryBtnUICtrl = GameObjectUtility.AddControllerToGameObject<EightDiagramEntryBtnUICtrl>(array[num2].gameObject);
			eightDiagramEntryBtnUICtrl.EventOnClick = OnBattleClick;
			m_entryCtrls.Add(eightDiagramEntryBtnUICtrl);
		}
	}

	private void ShowList()
	{
		for (int i = 0; i < m_itemCtrls.Count; i++)
		{
			EightDiagramItemUICtrl eightDiagramItemUICtrl = m_itemCtrls.get_Item(i);
			int valueSafely = m_entryInfo.AssistList.GetValueSafely(i, 0);
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(valueSafely);
			eightDiagramItemUICtrl.ShowView(configDataBattleAssistInfo, m_usedAssistIds.Contains(valueSafely));
		}
	}

	private void ShowDoorState()
	{
		ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = null;
		foreach (int level in m_entryInfo.LevelList)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(level);
			if (configDataEightDiagramLevelInfo2.Boss)
			{
				configDataEightDiagramLevelInfo = configDataEightDiagramLevelInfo2;
			}
		}
		if (configDataEightDiagramLevelInfo == null)
		{
			Debug.LogError("In boss , get conf error !!!!");
			return;
		}
		int  = 0;
		bool flag = EightDiagramUtils.IsLevelPass(configDataEightDiagramLevelInfo.ID, ref );
		string text = "1";
		if (configDataEightDiagramLevelInfo.ActorSign == ActorSign.ActorSign_Fire)
		{
			text = "1";
		}
		else if (configDataEightDiagramLevelInfo.ActorSign == ActorSign.ActorSign_Ice)
		{
			text = "2";
		}
		else if (configDataEightDiagramLevelInfo.ActorSign == ActorSign.ActorSign_Electricity)
		{
			text = "3";
		}
		else if (configDataEightDiagramLevelInfo.ActorSign == ActorSign.ActorSign_Light)
		{
			text = "4";
		}
		else if (configDataEightDiagramLevelInfo.ActorSign == ActorSign.ActorSign_Shadow)
		{
			text = "5";
		}
		else if (configDataEightDiagramLevelInfo.ActorSign == ActorSign.ActorSign_Dusk)
		{
			text = "6";
		}
		m_colorState.SetToUIStateExtra(text);
		if (m_spineActor == null)
		{
			m_spineActor = EightDiagramUtils.CreateBgSpine(configDataEightDiagramLevelInfo.ActorSign, m_sceneDummy);
		}
		if (flag)
		{
			if (m_spineActor != null)
			{
				m_spineActor.Play("idle3", 0f, _1: true, () =>
				{
				});
			}
			return;
		}
		bool flag2 = GameStaticVar.gamePlayer._0024pQD(configDataEightDiagramLevelInfo.ID, _1: false, out var _);
		m_doorState.SetToUIStateExtra(flag2 ? "ClosedToOpen" : "Closed");
		if (m_spineActor != null)
		{
			m_spineActor.Play(flag2 ? "idle2" : "idle1", 0f, _1: true, () =>
			{
			});
		}
	}

	private void ShowBattleIcon()
	{
		RepeatedField<int> levelList = m_entryInfo.LevelList;
		for (int i = 0; i < m_entryCtrls.Count; i++)
		{
			ConfigDataEightDiagramLevelInfo configDataEightDiagramLevelInfo = ConfigDataLoader.Instance.GetConfigDataEightDiagramLevelInfo(levelList.get_Item(i));
			m_entryCtrls.get_Item(i).ShowView(configDataEightDiagramLevelInfo);
		}
	}

	private void EventOnClick(EightDiagramItemUICtrl _1)
	{
		if (EventOnAssisClick != null)
		{
			EventOnAssisClick(_1);
		}
	}

	private void OnBattleClick(EightDiagramEntryBtnUICtrl _1)
	{
		if (EventOnBattleClick != null)
		{
			EventOnBattleClick(_1.m_levelInfo);
		}
	}
}
