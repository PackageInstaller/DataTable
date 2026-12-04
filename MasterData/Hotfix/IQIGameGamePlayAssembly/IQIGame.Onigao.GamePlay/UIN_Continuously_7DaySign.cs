using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.Enum;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_Continuously_7DaySign : UIBaseNode
{
	protected class UIB_UIN_Continuously_7DaySign
	{
		public GameObject continuously_1 { get; protected set; }

		public GameObject continuously_2 { get; protected set; }

		public GameObject continuously_3 { get; protected set; }

		public GameObject continuously_4 { get; protected set; }

		public GameObject continuously_5 { get; protected set; }

		public GameObject continuously_6 { get; protected set; }

		public ExImage image_Icon_continuously_7 { get; protected set; }

		public ExText text_Num_continuously_7 { get; protected set; }

		public ExText text { get; protected set; }

		public ExButton buttonSubmit { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("continuously_1", out var value);
			continuously_1 = value;
			__binding.TryGetVariableValue<GameObject>("continuously_2", out var value2);
			continuously_2 = value2;
			__binding.TryGetVariableValue<GameObject>("continuously_3", out var value3);
			continuously_3 = value3;
			__binding.TryGetVariableValue<GameObject>("continuously_4", out var value4);
			continuously_4 = value4;
			__binding.TryGetVariableValue<GameObject>("continuously_5", out var value5);
			continuously_5 = value5;
			__binding.TryGetVariableValue<GameObject>("continuously_6", out var value6);
			continuously_6 = value6;
			__binding.TryGetVariableValue<ExImage>("image_Icon_continuously_7", out var value7);
			image_Icon_continuously_7 = value7;
			__binding.TryGetVariableValue<ExText>("text_Num_continuously_7", out var value8);
			text_Num_continuously_7 = value8;
			__binding.TryGetVariableValue<ExText>("text", out var value9);
			text = value9;
			__binding.TryGetVariableValue<ExButton>("buttonSubmit", out var value10);
			buttonSubmit = value10;
		}
	}

	private int _questID = TableCenter.global.ContinuousSignInQuest;

	protected UIB_UIN_Continuously_7DaySign ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_Continuously_7DaySign();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
		RefreshUI();
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.buttonSubmit.onClick.AddListener(OnClickButton);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<List<QuestPOD>>(MsgEventType.QuestAdd, OnQuestAdd);
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChange);
	}

	protected override void OnDispose()
	{
	}

	private void OnQuestStateChange(QuestPOD arg1)
	{
		RefreshUI();
	}

	private void OnQuestAdd(List<QuestPOD> arg1)
	{
		RefreshUI();
	}

	private void RefreshUI()
	{
		if (GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(_questID, out var value))
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(value.cid);
			ui.continuously_1.SetActive(value.progress >= 1);
			ui.continuously_2.SetActive(value.progress >= 2);
			ui.continuously_3.SetActive(value.progress >= 3);
			ui.continuously_4.SetActive(value.progress >= 4);
			ui.continuously_5.SetActive(value.progress >= 5);
			ui.continuously_6.SetActive(value.progress >= 6);
			ui.text.text = APIUIActivitySign.GetContinuouslySignNum(value.progress);
			int key = cfgQuest.Reward.get_Item(0);
			int num = cfgQuest.Reward.get_Item(1);
			CfgItem cfgItem = TableCenter.item.Get(key);
			SetImageSprite(ui.image_Icon_continuously_7, cfgItem.Icon_fullPath);
			ui.text_Num_continuously_7.text = APIUIActivitySign.GetRewardNum(num);
			ui.buttonSubmit.SetActive(value.status == QuestStatus.Finished);
		}
	}

	private void OnClickButton()
	{
		if (GameDataCenter.PlayerData.quest.currentQuests.TryGetValue(_questID, out var value) && value.status == QuestStatus.Finished)
		{
			CommitQuest(_questID).Forget();
		}
	}

	private async UniTaskVoid CommitQuest(int cid)
	{
		List<int> list = ListPool<int>.Get();
		list.Add(cid);
		CNetQuest.CommitQuestResultData commitQuestResultData = await QuestModule.NetCore.CS_commitQuest(list, batch: false);
		ListPool<int>.Put(list);
		if (commitQuestResultData.IsSuccess)
		{
			RefreshUI();
		}
	}
}
