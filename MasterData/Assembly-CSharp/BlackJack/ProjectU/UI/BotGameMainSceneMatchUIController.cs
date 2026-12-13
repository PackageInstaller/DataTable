using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BotGameMainSceneMatchUIController : UIControllerBase
{
	public Action<int> EventOnMissionClick;

	private List<BotGameMainSceneTaskItemUIController> m_taskCtrls = new List<BotGameMainSceneTaskItemUIController>();

	[AutoBind("./Icon", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_taskIconGroup;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		for (int i = 0; i < m_taskIconGroup.childCount; i++)
		{
			Transform child = m_taskIconGroup.GetChild(i);
			if (child.name.StartsWith("Icon"))
			{
				BotGameMainSceneTaskItemUIController botGameMainSceneTaskItemUIController = GameObjectUtility.AddControllerToGameObject<BotGameMainSceneTaskItemUIController>(child.gameObject);
				botGameMainSceneTaskItemUIController.EventOnClick = OnTaskClick;
				m_taskCtrls.Add(botGameMainSceneTaskItemUIController);
			}
		}
	}

	protected void OnTaskClick(int _1)
	{
		if (EventOnMissionClick != null)
		{
			EventOnMissionClick(_1);
		}
	}

	public override void Clear()
	{
		EventOnMissionClick = null;
		base.Clear();
	}

	public void UpdateView(int _1, BotGameSeasonStage _1)
	{
		ConfigDataBotGameEntryInfo configDataBotGameEntryInfo = ConfigDataLoader.Instance.GetConfigDataBotGameEntryInfo(_1);
		for (int i = 0; i < m_taskCtrls.Count; i++)
		{
			BotGameMainSceneTaskItemUIController botGameMainSceneTaskItemUIController = m_taskCtrls.get_Item(i);
			RepeatedField<int> repeatedField = ((_1 < BotGameSeasonStage.BattleStage) ? configDataBotGameEntryInfo.MissionIds : configDataBotGameEntryInfo.BattleMissionIds);
			if (i >= repeatedField.Count)
			{
				botGameMainSceneTaskItemUIController.gameObject.SetActiveSafely(_1: false);
			}
			else
			{
				botGameMainSceneTaskItemUIController.UpdateView(repeatedField.get_Item(i), _1);
			}
		}
	}
}
