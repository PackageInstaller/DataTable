using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CollectEntrance : UIBaseNode
{
	protected class UIB_UIN_CollectEntrance
	{
		public ExText collectNum { get; protected set; }

		public ExButton btnCollect { get; protected set; }

		public ExImage collectIcon { get; protected set; }

		public GameObject collectNumRoot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("collectNum", out var value);
			collectNum = value;
			__binding.TryGetVariableValue<ExButton>("btnCollect", out var value2);
			btnCollect = value2;
			__binding.TryGetVariableValue<ExImage>("collectIcon", out var value3);
			collectIcon = value3;
			__binding.TryGetVariableValue<GameObject>("collectNumRoot", out var value4);
			collectNumRoot = value4;
		}
	}

	private CfgRegionInstance _cfgRegion;

	private readonly List<CfgQuestPhase> _phases = new List<CfgQuestPhase>();

	protected UIB_UIN_CollectEntrance ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public event Action<int, int> onProgressChanged;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CollectEntrance();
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
		onProgressChanged = null;
		_phases.Clear();
	}

	protected override void AddUGUIListener()
	{
		ui.btnCollect.onClick.AddListener(OnBtnItemCollect);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<QuestPOD>(MsgEventType.QuestStateChange, OnQuestStateChanged);
	}

	private void OnQuestStateChanged(QuestPOD quest)
	{
		if (quest.cid == APIUIWorldCollect.GetQuestId(_phases))
		{
			RefreshNum();
		}
	}

	private void OnBtnItemCollect()
	{
		if (GameScenePlayUtil.CheckSpeUIOperation())
		{
			OpenUI<UIWorldCollect>();
		}
	}

	public void Show(CfgRegionInstance cfgRegion)
	{
		Show();
		_cfgRegion = cfgRegion;
		APIUIWorldCollect.FillQuestPhases(_cfgRegion, _phases);
		int key = TableCenter.quest.Get(TableCenter.global.CollectItemQuest).TargetParams.get_Item(0);
		CfgItem cfgItem = TableCenter.item.Get(key);
		SetImageSprite(ui.collectIcon, cfgItem.Icon_fullPath);
		ui.collectNumRoot.SetActive(cfgRegion != null && _phases.Count > 0);
		RefreshNum();
	}

	public void RefreshNum()
	{
		int currentProgress = APIUIWorldCollect.GetCurrentProgress(APIUIWorldCollect.GetQuestId(_phases));
		int maxProgress = APIUIWorldCollect.GetMaxProgress(_phases);
		ui.collectNum.text = APIUIMap.GetRegionCollectionItemProgress(currentProgress, maxProgress);
		onProgressChanged?.Invoke(currentProgress, maxProgress);
	}
}
