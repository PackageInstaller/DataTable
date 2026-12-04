using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.Client;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_OpEventDailySignInDay : UIBaseNode
{
	protected class UIB_UIN_OpEventDailySignInDay
	{
		public ExButton btnSignInDay { get; protected set; }

		public GameObject bg_Accepted { get; protected set; }

		public GameObject bg_Finished { get; protected set; }

		public GameObject bg_Committed { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText textNum { get; protected set; }

		public GameObject tag { get; protected set; }

		public ExImage image_Day { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnSignInDay", out var value);
			btnSignInDay = value;
			__binding.TryGetVariableValue<GameObject>("bg_Accepted", out var value2);
			bg_Accepted = value2;
			__binding.TryGetVariableValue<GameObject>("bg_Finished", out var value3);
			bg_Finished = value3;
			__binding.TryGetVariableValue<GameObject>("bg_Committed", out var value4);
			bg_Committed = value4;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value5);
			image_Icon = value5;
			__binding.TryGetVariableValue<ExText>("textNum", out var value6);
			textNum = value6;
			__binding.TryGetVariableValue<GameObject>("tag", out var value7);
			tag = value7;
			__binding.TryGetVariableValue<ExImage>("image_Day", out var value8);
			image_Day = value8;
		}
	}

	private OpDailySignInDayData _opDailySignInDayData;

	private int cfgItemID;

	protected UIB_UIN_OpEventDailySignInDay ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_OpEventDailySignInDay();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnSignInDay.onClick.AddListener(OnClickSignInDay);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChange);
	}

	protected override void OnDispose()
	{
	}

	public void Show(OpDailySignInDayData opDailySignInQuestData)
	{
		_opDailySignInDayData = opDailySignInQuestData;
		Refresh();
		Show();
	}

	private void OnQuestStateChange(QuestPOD arg1)
	{
		if (_opDailySignInDayData != null && _opDailySignInDayData.questID == arg1.cid)
		{
			Refresh();
		}
	}

	private void Refresh()
	{
		if (_opDailySignInDayData != null)
		{
			CfgQuest cfgQuest = TableCenter.quest.Get(_opDailySignInDayData.questID);
			int key = cfgQuest.Reward.get_Item(0);
			int num = cfgQuest.Reward.get_Item(1);
			CfgItem cfgItem = TableCenter.item.Get(key);
			cfgItemID = key;
			SetImageSprite(ui.image_Icon, cfgItem.Icon_fullPath);
			SetImageSprite(ui.image_Day, APIUIActivity.GetOpEventDailySignInDayPath(_opDailySignInDayData.index));
			ui.textNum.text = num.ToString();
			QuestStatusAll opDailySignInQuestStatus = _opDailySignInDayData.GetOpDailySignInQuestStatus();
			ui.tag.SetActive(opDailySignInQuestStatus == QuestStatusAll.Committed);
			ui.bg_Finished.SetActive(opDailySignInQuestStatus == QuestStatusAll.Finished);
			ui.bg_Committed.SetActive(opDailySignInQuestStatus == QuestStatusAll.Committed);
			ui.bg_Accepted.SetActive(opDailySignInQuestStatus == QuestStatusAll.Accepted);
		}
	}

	private void OnClickSignInDay()
	{
		if (_opDailySignInDayData != null)
		{
			if (_opDailySignInDayData.CanGetReward())
			{
				CommitQuest(_opDailySignInDayData.questID).Forget();
			}
			else if (cfgItemID > 0)
			{
				UD_ItemTips uData = UD_ItemTips.NewFromPool().Sync(cfgItemID);
				OpenUI<UIItemTips>(uData);
			}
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
			Refresh();
		}
	}
}
