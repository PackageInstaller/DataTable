using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIPuzzleAdvClueList : UIBaseWindow
{
	protected class UIB_UIPuzzleAdvClueList
	{
		public GameObject topLeftBack { get; protected set; }

		public ExLoopHorizontalScrollRect panel_Clue { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_Info { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<ExLoopHorizontalScrollRect>("panel_Clue", out var value2);
			panel_Clue = value2;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value3);
			text_Name = value3;
			__binding.TryGetVariableValue<ExText>("text_Info", out var value4);
			text_Info = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIPuzzleAdvClueList",
		parentPath = "PuzzleAdv/Common",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_PuzzleClue> loopCells;

	private List<int> clues = new List<int>();

	private int _selectedCid;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIPuzzleAdvClueList ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIPuzzleAdvClueList();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		loopCells = InitLoopScroll<UIN_PuzzleClue>(ui.panel_Clue, OnClueChanged);
		loopCells.InitSelector(OnClueSelected);
		loopCells.InitUnitUpdate();
		isUpdate = true;
	}

	protected override void OnShow(UIBaseData data)
	{
		clues.Clear();
		for (int i = 0; i < Singleton<PuzzleAdvModule>.Instance.context.clues.Count; i++)
		{
			int num = Singleton<PuzzleAdvModule>.Instance.context.clues.get_Item(i);
			if (!string.IsNullOrEmpty(TableCenter.puzzleAdvClue.Get(num).icon))
			{
				clues.Add(num);
			}
		}
		loopCells.RefillCells(clues.Count);
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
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

	private void OnClueChanged(UIN_PuzzleClue cell, int index)
	{
		int cid = clues.get_Item(index);
		cell.Refresh(cid);
	}

	private void OnClueSelected(int index, UIN_PuzzleClue cell, bool isOn)
	{
		if (isOn)
		{
			CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(clues.get_Item(index));
			ui.text_Name.text = cfgPuzzleAdvClue.Name;
			ui.text_Info.text = cfgPuzzleAdvClue.Desc;
			_selectedCid = clues.get_Item(index);
		}
	}
}
