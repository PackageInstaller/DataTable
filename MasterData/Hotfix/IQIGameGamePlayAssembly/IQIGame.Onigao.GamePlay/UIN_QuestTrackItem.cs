using System.Collections.Generic;
using System.Text;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_QuestTrackItem : UIBaseNode
{
	protected class UIB_UIN_QuestTrackItem
	{
		public ExImage imgLabelBg { get; protected set; }

		public ExImage imgLabelMark { get; protected set; }

		public ExImage imgDescMark { get; protected set; }

		public ExText textLabel { get; protected set; }

		public ExText textDesc { get; protected set; }

		public ExButton btnJump { get; protected set; }

		public ExButton btnNavToQuest { get; protected set; }

		public GameObject canFailNode { get; protected set; }

		public GameObject targetFailBg { get; protected set; }

		public ExText textGoOrReset { get; protected set; }

		public ExButton btn_Reset { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imgLabelBg", out var value);
			imgLabelBg = value;
			__binding.TryGetVariableValue<ExImage>("imgLabelMark", out var value2);
			imgLabelMark = value2;
			__binding.TryGetVariableValue<ExImage>("imgDescMark", out var value3);
			imgDescMark = value3;
			__binding.TryGetVariableValue<ExText>("textLabel", out var value4);
			textLabel = value4;
			__binding.TryGetVariableValue<ExText>("textDesc", out var value5);
			textDesc = value5;
			__binding.TryGetVariableValue<ExButton>("btnJump", out var value6);
			btnJump = value6;
			__binding.TryGetVariableValue<ExButton>("btnNavToQuest", out var value7);
			btnNavToQuest = value7;
			__binding.TryGetVariableValue<GameObject>("canFailNode", out var value8);
			canFailNode = value8;
			__binding.TryGetVariableValue<GameObject>("targetFailBg", out var value9);
			targetFailBg = value9;
			__binding.TryGetVariableValue<ExText>("textGoOrReset", out var value10);
			textGoOrReset = value10;
			__binding.TryGetVariableValue<ExButton>("btn_Reset", out var value11);
			btn_Reset = value11;
		}
	}

	private int _questCid;

	private readonly StringBuilder _targetDescriptionBuilder = new StringBuilder();

	protected UIB_UIN_QuestTrackItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_QuestTrackItem();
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
		_questCid = 0;
	}

	protected override void AddUGUIListener()
	{
		ui.btnJump.AddClickEvent(OnClickBtnJump);
		ui.btnNavToQuest.AddClickEvent(OnClickBtnNavToQuest);
		ui.btn_Reset.AddClickEvent(OnClickBtnReset);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(int questCid)
	{
		_questCid = questCid;
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(_questCid);
		CfgQuest cfgQuest = TableCenter.quest.Get(_questCid);
		ui.textLabel.text = cfgQuest.Name;
		ui.canFailNode.SetActive(cfgQuest.CanFail);
		ui.targetFailBg.SetActive(questStatus == QuestStatusAll.Failed);
		ui.btn_Reset.SetActive(questStatus == QuestStatusAll.Failed);
		ui.btnJump.gameObject.SetActive(value: false);
		ui.textGoOrReset.text = string.Empty;
		List<int> list = ListPool<int>.Get();
		if (cfgQuest.ChildQuests.Count == 0)
		{
			if (string.IsNullOrEmpty(cfgQuest.TargetDescription))
			{
				LogGame.LogError($"跟踪任务[{questCid}]目标显示错误：TargetDescription为空，且没有子任务。");
			}
			list.Add(cfgQuest.Id);
		}
		else
		{
			Singleton<QuestModule>.Instance.GetProcessingChildQuest(_questCid, list, out var lastIfNoResult);
			if (list.Count == 0 && lastIfNoResult != 0)
			{
				list.Add(lastIfNoResult);
			}
		}
		if (list.Count > 0)
		{
			_targetDescriptionBuilder.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				CfgQuest cfgQuest2 = TableCenter.quest.Get(list.get_Item(i));
				int targetProgress = Singleton<QuestModule>.Instance.GetTargetProgress(cfgQuest2.Id);
				string targetDesc = APIUIQuestTrack.GetTargetDesc(cfgQuest2.TargetDescription, targetProgress, cfgQuest2.TargetNum, questStatus == QuestStatusAll.Failed);
				if (i > 0)
				{
					_targetDescriptionBuilder.Append('\n');
				}
				_targetDescriptionBuilder.Append(targetDesc);
			}
			ui.textDesc.text = _targetDescriptionBuilder.ToString();
			CfgQuest cfgQuest3 = TableCenter.quest.Get(list.get_Item(0));
			if (cfgQuest3.TargetRegion == 0)
			{
				LogGame.LogError($"追踪任务的目标区域没有配置, questCid = {cfgQuest3.Id}");
			}
			else
			{
				CfgRegionInstance cfgRegionInstance = TableCenter.regionInstance.Get(cfgQuest3.TargetRegion);
				ui.btnJump.gameObject.SetActive(value: true);
				ui.textGoOrReset.text = ((questStatus == QuestStatusAll.Failed) ? APIUIQuestTrack.GetResetBtnText() : cfgRegionInstance.Name);
			}
		}
		else
		{
			ui.textDesc.text = "Err:找不到进行中的子任务";
		}
		ListPool<int>.Put(list);
		SetImageSprite(ui.imgLabelMark, APIUIQuestTrack.GetLabelMark(cfgQuest.Type));
		SetImageSprite(ui.imgLabelBg, APIUIQuestTrack.GetLabelBg(cfgQuest.Type));
		SetImageSprite(ui.imgDescMark, APIUIQuestTrack.GetDescMark(cfgQuest.Type));
	}

	private void OnClickBtnJump()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			if (Singleton<QuestModule>.Instance.GetQuestStatus(_questCid) == QuestStatusAll.Failed)
			{
				Singleton<QuestModule>.Instance.TeleportAndRetryQuest(_questCid);
			}
			else
			{
				UIMapUtil.OpenMapByQuest(_questCid);
			}
		}
	}

	private void OnClickBtnNavToQuest()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			ManagerCenter.UI.ShowWindow<UIQuest>(UD_Quest.GetFromPool(_questCid));
		}
	}

	private void OnClickBtnReset()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation() && _questCid > 0 && Singleton<QuestModule>.Instance.GetQuestStatus(_questCid) == QuestStatusAll.Failed)
		{
			Singleton<QuestModule>.Instance.TeleportAndRetryQuest(_questCid);
		}
	}
}
