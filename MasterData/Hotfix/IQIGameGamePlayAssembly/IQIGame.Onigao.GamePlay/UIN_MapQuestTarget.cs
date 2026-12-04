using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapQuestTarget : UIBaseNode
{
	protected class UIB_UIN_MapQuestTarget
	{
		public ExText textTaget { get; protected set; }

		public GameObject targetFailBg { get; protected set; }

		public ExButton btn_NavToTarget { get; protected set; }

		public ExText textTargetDesc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textTaget", out var value);
			textTaget = value;
			__binding.TryGetVariableValue<GameObject>("targetFailBg", out var value2);
			targetFailBg = value2;
			__binding.TryGetVariableValue<ExButton>("btn_NavToTarget", out var value3);
			btn_NavToTarget = value3;
			__binding.TryGetVariableValue<ExText>("textTargetDesc", out var value4);
			textTargetDesc = value4;
		}
	}

	private int _questCid;

	protected UIB_UIN_MapQuestTarget ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapQuestTarget();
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
		ui.btn_NavToTarget.onClick.AddListener(OnClickBtnNavToTarget);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_questCid = 0;
	}

	public void Show(int questCid)
	{
		_questCid = questCid;
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		if (cfgQuest == null)
		{
			Hide();
			return;
		}
		QuestStatusAll questStatus = Singleton<QuestModule>.Instance.GetQuestStatus(questCid);
		int targetProgress = Singleton<QuestModule>.Instance.GetTargetProgress(questCid);
		ui.textTaget.text = APIUIQuest.GetTargetDesc(cfgQuest.TargetDescription, targetProgress, cfgQuest.TargetNum, (int)questStatus);
		ui.targetFailBg.SetActive(questStatus == QuestStatusAll.Failed);
		CfgRegionInstance cfgRegionInstance = ((cfgQuest.TargetRegion > 0) ? TableCenter.regionInstance.Get(cfgQuest.TargetRegion) : null);
		ui.textTargetDesc.text = cfgRegionInstance?.Name ?? string.Empty;
		ui.btn_NavToTarget.gameObject.SetActive(cfgRegionInstance != null);
	}

	private void OnClickBtnNavToTarget()
	{
		if (_questCid > 0 && GameScenePlayUtil.CheckSpeUIOperation())
		{
			UIMapUtil.OpenMapByQuest(_questCid);
		}
	}
}
