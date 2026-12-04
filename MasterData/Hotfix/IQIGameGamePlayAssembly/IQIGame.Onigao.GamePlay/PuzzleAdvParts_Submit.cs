using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvParts_Submit : PuzzleAdvParts
{
	public readonly Dictionary<int, bool> submits = new Dictionary<int, bool>();

	private Dictionary<int, PuzzlePartsBehaviorController> _partsItem = new Dictionary<int, PuzzlePartsBehaviorController>();

	private int _curSelectPartClueCid;

	private bool _submitDirty;

	protected bool _submitReady;

	protected override bool OnOpenParts()
	{
		_submitReady = false;
		PuzzleBehaviorController puzzleBehaviorController = Singleton<PuzzleAdvModule>.Instance.manualEntity?.controller;
		if (puzzleBehaviorController == null || puzzleBehaviorController.type != EPuzzle2DPartsType.Submit)
		{
			LogGame.LogError($"预设{puzzleBehaviorController?.name} 与 {cid} 机关类型不匹配");
			return false;
		}
		SetSubmit();
		CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
		if (cfgPuzzleAdvParts.Desc.Count > 0 && !string.IsNullOrEmpty(cfgPuzzleAdvParts.Desc.get_Item(0)))
		{
			manualUI.ShowDesc(cfgPuzzleAdvParts.Desc.get_Item(0));
		}
		return false;
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		base.OnUpdate(deltaTime, unscaledDeltaTime);
		if (isOpened && _submitDirty)
		{
			_submitDirty = false;
			if (CheckDoor())
			{
				Singleton<PuzzleAdvModule>.Instance.CloseParts(cid);
			}
		}
	}

	protected void SetSubmit()
	{
		_submitReady = false;
		_curSelectPartClueCid = 0;
		submits.Clear();
		_partsItem.Clear();
		PuzzleAdvEntity manualEntity = Singleton<PuzzleAdvModule>.Instance.manualEntity;
		if (manualEntity != null)
		{
			for (int i = 0; i < manualEntity.controller.parts.Count; i++)
			{
				PuzzlePartsBehaviorController puzzlePartsBehaviorController = manualEntity.controller.parts.get_Item(i);
				if ((bool)puzzlePartsBehaviorController.icon)
				{
					puzzlePartsBehaviorController.icon.gameObject.SetActive(value: false);
					puzzlePartsBehaviorController.icon.sprite = null;
				}
				if ((bool)puzzlePartsBehaviorController.toggle)
				{
					ToggleGroup toggleGroup = puzzlePartsBehaviorController.toggle.group;
					bool allowSwitchOff = toggleGroup != null && toggleGroup.allowSwitchOff;
					try
					{
						if (toggleGroup != null)
						{
							toggleGroup.allowSwitchOff = true;
						}
						puzzlePartsBehaviorController.toggle.SetIsOnWithoutNotify(value: false);
					}
					finally
					{
						if (toggleGroup != null)
						{
							toggleGroup.allowSwitchOff = allowSwitchOff;
						}
					}
				}
				if ((bool)puzzlePartsBehaviorController.unlockGameObject)
				{
					puzzlePartsBehaviorController.unlockGameObject.SetActive(value: false);
				}
				submits.set_Item(puzzlePartsBehaviorController.cid, false);
				_partsItem.set_Item(puzzlePartsBehaviorController.cid, puzzlePartsBehaviorController);
			}
		}
		manualUI.RegisterPartClicked(OnPartsClicked);
		manualUI.RefreshSubmitList();
		_submitReady = true;
		_submitDirty = true;
	}

	public bool SubmitClue(int cid, PuzzlePartsBehaviorController item = null)
	{
		bool value;
		if (Singleton<PuzzleAdvModule>.Instance.isInputBlocked)
		{
			return submits.TryGetValue(cid, out value) & value;
		}
		if (_curSelectPartClueCid == cid && Singleton<PuzzleAdvModule>.Instance.ExistClue(cid))
		{
			if (submits.TryGetValue(cid, out var value2) && !value2)
			{
				if (item == null)
				{
					_partsItem.TryGetValue(cid, out item);
				}
				CfgPuzzleAdvClue cfgPuzzleAdvClue = TableCenter.puzzleAdvClue.Get(cid);
				if ((bool)item.icon)
				{
					item.icon.sprite = manualUI.resLoader.LoadABAsset<Sprite>(cfgPuzzleAdvClue.icon_fullPath);
					item.icon.gameObject.SetActive(value: true);
				}
				if ((bool)item.unlockGameObject)
				{
					item.unlockGameObject.SetActive(value: true);
				}
			}
			submits.set_Item(cid, true);
			_submitDirty = true;
		}
		return submits.get_Item(cid);
	}

	public bool RemoveSubmitClue(int cid, PuzzlePartsBehaviorController item = null)
	{
		bool value;
		if (Singleton<PuzzleAdvModule>.Instance.isInputBlocked)
		{
			return submits.TryGetValue(cid, out value) & value;
		}
		bool value2 = default;
		if ((_curSelectPartClueCid == cid && submits.TryGetValue(cid, out value2)) & value2)
		{
			if (item == null && !_partsItem.TryGetValue(cid, out item))
			{
				return false;
			}
			if ((bool)item.icon)
			{
				item.icon.gameObject.SetActive(value: false);
			}
			if ((bool)item.unlockGameObject)
			{
				item.unlockGameObject.SetActive(value: false);
			}
			submits.set_Item(cid, false);
			_submitDirty = true;
		}
		return submits.get_Item(cid);
	}

	private void OnPartsClicked(int partCid, PuzzlePartsBehaviorController item)
	{
		if (!Singleton<PuzzleAdvModule>.Instance.isInputBlocked)
		{
			_curSelectPartClueCid = partCid;
		}
	}

	protected override bool Check()
	{
		bool flag = CheckDoor();
		_submitDirty = false;
		if (flag)
		{
			CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
			if (cfgPuzzleAdvParts.Desc.Count > 1 && !string.IsNullOrEmpty(cfgPuzzleAdvParts.Desc.get_Item(1)))
			{
				context.showDescBeforeChangeRoom = cfgPuzzleAdvParts.Desc.get_Item(1);
			}
		}
		return flag;
	}

	protected bool CheckDoor()
	{
		if (_submitReady)
		{
			return !submits.ContainsValue(value: false);
		}
		return false;
	}

	public override void Release()
	{
		_partsItem.Clear();
		_submitDirty = false;
		base.Release();
	}

	public override void OnReset()
	{
		base.OnReset();
		submits.Clear();
		_partsItem.Clear();
		_submitDirty = false;
		_submitReady = false;
		_curSelectPartClueCid = 0;
	}
}
