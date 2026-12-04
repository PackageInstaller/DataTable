using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestCell : UIBaseNode
{
	protected class UIB_UIN_QuestCell
	{
		public ExImage imgState { get; protected set; }

		public ExText txtQuestName { get; protected set; }

		public GameObject coverCommitted { get; protected set; }

		public GameObject type_Main { get; protected set; }

		public GameObject type_Branch { get; protected set; }

		public GameObject type_Active { get; protected set; }

		public GameObject Red { get; protected set; }

		public GameObject tag_Track { get; protected set; }

		public GameObject tag_CantMove { get; protected set; }

		public GameObject tag_Warning { get; protected set; }

		public ExText label { get; protected set; }

		public GameObject tag_WarningChoose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgState", out var value);
			imgState = value;
			__binding.TryGetVariableValue<ExText>("txtQuestName", out var value2);
			txtQuestName = value2;
			__binding.TryGetVariableValue<GameObject>("coverCommitted", out var value3);
			coverCommitted = value3;
			__binding.TryGetVariableValue<GameObject>("type_Main", out var value4);
			type_Main = value4;
			__binding.TryGetVariableValue<GameObject>("type_Branch", out var value5);
			type_Branch = value5;
			__binding.TryGetVariableValue<GameObject>("type_Active", out var value6);
			type_Active = value6;
			__binding.TryGetVariableValue<GameObject>("Red", out var value7);
			Red = value7;
			__binding.TryGetVariableValue<GameObject>("tag_Track", out var value8);
			tag_Track = value8;
			__binding.TryGetVariableValue<GameObject>("tag_CantMove", out var value9);
			tag_CantMove = value9;
			__binding.TryGetVariableValue<GameObject>("tag_Warning", out var value10);
			tag_Warning = value10;
			__binding.TryGetVariableValue<ExText>("label", out var value11);
			label = value11;
			__binding.TryGetVariableValue<GameObject>("tag_WarningChoose", out var value12);
			tag_WarningChoose = value12;
		}
	}

	protected UIB_UIN_QuestCell ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestCell();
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

	protected override void OnDispose()
	{
	}

	public void Show(int questCid, bool showWarning)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(questCid);
		ui.txtQuestName.text = cfgQuest.Name;
		ui.label.text = cfgQuest.Name;
		bool active = Singleton<QuestModule>.Instance.IsTrackingQuest(questCid);
		ui.tag_Track.SetActive(active);
		ui.tag_CantMove.SetActive(cfgQuest.CanFail);
		ui.coverCommitted.SetActive(questStatus == QuestStatusAll.Committed);
		ui.type_Main.SetActive(cfgQuest.RewardShowType == 1);
		ui.type_Branch.SetActive(cfgQuest.RewardShowType == 2);
		ui.type_Active.SetActive(cfgQuest.RewardShowType == 3);
		ui.Red.SetActive(questStatus == QuestStatusAll.Finished);
		ui.tag_Warning.SetActive(showWarning);
		ui.tag_WarningChoose.SetActive(showWarning);
	}
}
