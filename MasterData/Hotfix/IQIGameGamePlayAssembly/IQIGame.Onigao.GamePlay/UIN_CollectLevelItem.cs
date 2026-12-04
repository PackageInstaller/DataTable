using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIN_CollectLevelItem : UIBaseNode
{
	protected class UIB_UIN_CollectLevelItem
	{
		public ExButton button { get; protected set; }

		public ExText levelTitle { get; protected set; }

		public ExText progress { get; protected set; }

		public GameObject off { get; protected set; }

		public GameObject reward { get; protected set; }

		public ExLoopHorizontalScrollRect scrollRect { get; protected set; }

		public LayoutElement layoutElement { get; protected set; }

		public ExButton btnTeleport { get; protected set; }

		public GameObject on { get; protected set; }

		public GameObject progressBg { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButton>("button", out var value);
			button = value;
			__binding.TryGetVariableValue<ExText>("levelTitle", out var value2);
			levelTitle = value2;
			__binding.TryGetVariableValue<ExText>("progress", out var value3);
			progress = value3;
			__binding.TryGetVariableValue<GameObject>("off", out var value4);
			off = value4;
			__binding.TryGetVariableValue<GameObject>("reward", out var value5);
			reward = value5;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("scrollRect", out var value6);
			scrollRect = value6;
			__binding.TryGetVariableValue<LayoutElement>("layoutElement", out var value7);
			layoutElement = value7;
			__binding.TryGetVariableValue<ExButton>("btnTeleport", out var value8);
			btnTeleport = value8;
			__binding.TryGetVariableValue<GameObject>("on", out var value9);
			on = value9;
			__binding.TryGetVariableValue<GameObject>("progressBg", out var value10);
			progressBg = value10;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value11);
			image_Icon = value11;
		}
	}

	private readonly List<CfgQuestPhase> _phases = new List<CfgQuestPhase>();

	private LoopScrollAdapter<UIN_QuestPhase> _phaseList;

	private Action<int> _onToggle;

	private Action<int> _onTeleport;

	private Action<CfgQuestPhase> _onClaim;

	private int _regionId;

	private int _questId;

	private int _currentProgress;

	protected UIB_UIN_CollectLevelItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_CollectLevelItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_phaseList = InitLoopScroll<UIN_QuestPhase>(ui.scrollRect, RefreshPhaseItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button.onClick.AddListener(OnClickHeader);
		ui.btnTeleport.onClick.AddListener(OnClickTeleport);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_onToggle = null;
		_onTeleport = null;
		_onClaim = null;
		_phases.Clear();
	}

	public void Refresh(CfgRegionInstance region, bool expanded, Action<int> onToggle, Action<int> onTeleport, Action<CfgQuestPhase> onClaim)
	{
		_regionId = region.Id;
		_onToggle = onToggle;
		_onTeleport = onTeleport;
		_onClaim = onClaim;
		APIUIWorldCollect.FillQuestPhases(region, _phases);
		_questId = APIUIWorldCollect.GetQuestId(_phases);
		_currentProgress = APIUIWorldCollect.GetCurrentProgress(_questId);
		int maxProgress = APIUIWorldCollect.GetMaxProgress(_phases);
		bool flag = _phases.Count > 0;
		bool flag2 = expanded & flag;
		ui.levelTitle.text = region.Name;
		ui.progress.text = APIUIWorldCollect.GetLevelProgressText(_currentProgress, maxProgress);
		SetRawImageTexture(ui.image_Icon, region.Icon_fullPath);
		ui.off.SetActive(flag && !expanded);
		ui.on.SetActive(flag2);
		ui.button.interactable = flag;
		ui.reward.SetActive(flag2);
		ui.progressBg.SetActive(!flag2);
		float num = (flag2 ? 465f : 201f);
		ui.layoutElement.minHeight = num;
		ui.layoutElement.preferredHeight = num;
		transform?.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num);
		_phaseList.RefillCells(flag2 ? _phases.Count : 0);
	}

	private void RefreshPhaseItem(UIN_QuestPhase item, int index)
	{
		int prevProgress = ((index > 0) ? _phases.get_Item(index - 1).Progress : 0);
		item.Refresh(_phases.get_Item(index), _currentProgress, prevProgress, _onClaim);
	}

	private void OnClickTeleport()
	{
		_onTeleport?.Invoke(_regionId);
	}

	private void OnClickHeader()
	{
		_onToggle?.Invoke(_regionId);
	}
}
