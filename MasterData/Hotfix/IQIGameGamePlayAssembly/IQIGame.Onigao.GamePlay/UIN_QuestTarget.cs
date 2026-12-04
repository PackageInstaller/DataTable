using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestTarget : UIBaseNode
{
	protected class UIB_UIN_QuestTarget
	{
		public ExText textTarget { get; protected set; }

		public ExText textTargetNormal { get; protected set; }

		public ExText textTargetFailed { get; protected set; }

		public GameObject state_Completed { get; protected set; }

		public GameObject state_Failed { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTarget", out var value);
			textTarget = value;
			__binding.TryGetVariableValue<ExText>("textTargetNormal", out var value2);
			textTargetNormal = value2;
			__binding.TryGetVariableValue<ExText>("textTargetFailed", out var value3);
			textTargetFailed = value3;
			__binding.TryGetVariableValue<GameObject>("state_Completed", out var value4);
			state_Completed = value4;
			__binding.TryGetVariableValue<GameObject>("state_Failed", out var value5);
			state_Failed = value5;
		}
	}

	protected UIB_UIN_QuestTarget ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestTarget();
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
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int questCid)
	{
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(questCid);
		int targetProgress = Singleton<QuestModule>.Instance.GetTargetProgress(questCid);
		string targetDesc = APIUIQuest.GetTargetDesc(cfgQuest.TargetDescription, targetProgress, cfgQuest.TargetNum, (int)questStatus);
		ui.textTarget.text = targetDesc;
		ui.textTargetNormal.text = targetDesc;
		ui.textTargetFailed.text = targetDesc;
		ui.state_Completed.SetActive(questStatus == QuestStatusAll.Finished || questStatus == QuestStatusAll.Committed);
		ui.state_Failed.SetActive(questStatus == QuestStatusAll.Failed);
	}
}
