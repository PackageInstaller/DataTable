using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using NetProtocol.POD;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIMainQuestComplete : UIBaseWindow
{
	protected class UIB_UIMainQuestComplete
	{
		public ExButton btnClose { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public ExText textChapter { get; protected set; }

		public ExText textQuestName { get; protected set; }

		public ExRawImage imgChapter { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value2);
			loopVerticalScrollRect = value2;
			__binding.TryGetVariableValue<ExText>("textChapter", out var value3);
			textChapter = value3;
			__binding.TryGetVariableValue<ExText>("textQuestName", out var value4);
			textQuestName = value4;
			__binding.TryGetVariableValue<ExRawImage>("imgChapter", out var value5);
			imgChapter = value5;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMainQuestComplete",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_OneItem> _awardList;

	private List<ItemShowPOD> _awards = new List<ItemShowPOD>();

	private int _questCid;

	private List<ItemShowPOD> _awardDataList;

	private uint _timer;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMainQuestComplete ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMainQuestComplete();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_awardList = InitLoopScroll<UIN_OneItem>(ui.loopVerticalScrollRect, OnAwardCellRefresh);
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_MainQuestComplete uD_MainQuestComplete = data as UD_MainQuestComplete;
		Refresh(uD_MainQuestComplete.questCid, uD_MainQuestComplete.awards);
		StartCloseCountdown().Forget();
	}

	protected override void OnHide()
	{
		_awards.Clear();
		if (_timer != 0)
		{
			_timer.StopTimer();
			_timer = 0u;
		}
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return UD_MainQuestComplete.Create(_questCid, _awardDataList);
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_questCid = 0;
		_awardDataList = null;
	}

	private void Refresh(int questCid, List<ItemShowPOD> awards)
	{
		_questCid = questCid;
		_awardDataList = awards;
		CfgQuest cfgQuest = TableCenter.quest.Get(questCid);
		ui.textChapter.text = cfgQuest.ChapterName;
		ui.textQuestName.text = cfgQuest.Name;
		ui.imgChapter.texture = null;
		SetRawImageTexture(ui.imgChapter, cfgQuest.ChapterIcon_fullPath);
		_awards.Clear();
		_awards.AddRange(awards);
		_awardList.RefillCells(awards.Count);
	}

	private void OnAwardCellRefresh(UIN_OneItem cell, int index)
	{
		ItemShowPOD itemShowPOD = _awards.get_Item(index);
		cell.Show(itemShowPOD.cid, itemShowPOD.num);
	}

	private async UniTaskVoid StartCloseCountdown()
	{
		_timer = ManagerCenter.Timer.StartOneTimer(3f);
		try
		{
			await _timer.AwaitTimer();
			_timer = 0u;
			Close();
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
	}
}
