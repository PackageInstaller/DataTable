using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_ClueItem : UIBaseNode
{
	protected class UIB_UIN_ClueItem
	{
		public ExImage icon { get; protected set; }

		public ExText text { get; protected set; }

		public GameObject selected { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("icon", out var value);
			icon = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
			__binding.TryGetVariableValue<GameObject>("selected", out var value3);
			selected = value3;
		}
	}

	public bool isSelected;

	protected UIB_UIN_ClueItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_ClueItem();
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

	public void Refresh(int clueId)
	{
		CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(clueId);
		SetImageSprite(ui.icon, cfgPuzzleAdvClue.icon_fullPath);
		ui.text.text = cfgPuzzleAdvClue.Name;
	}

	public void SetSelected(bool isSelected)
	{
		ui.selected.SetActive(isSelected);
		this.isSelected = isSelected;
	}
}
