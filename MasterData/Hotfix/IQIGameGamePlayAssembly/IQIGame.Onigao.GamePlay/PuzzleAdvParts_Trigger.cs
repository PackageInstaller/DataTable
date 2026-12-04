using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvParts_Trigger : PuzzleAdvParts_Survey
{
	private List<int> _preParts = new List<int>();

	private List<int> _preClues = new List<int>();

	private List<int> _hideClues = new List<int>();

	protected override void OnInitialized()
	{
		base.OnInitialized();
		CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
		if (cfgPuzzleAdvParts.PreParts.Count > 0)
		{
			_preParts.AddRange(cfgPuzzleAdvParts.PreParts);
		}
		if (cfgPuzzleAdvParts.PreClue.Count > 0)
		{
			_preClues.AddRange(cfgPuzzleAdvParts.PreClue);
		}
		if (cfgPuzzleAdvParts.HiddenClues.Count > 0)
		{
			_hideClues.AddRange(cfgPuzzleAdvParts.HiddenClues);
		}
		context.RegisterOnClueGet(CheckClue);
		context.RegisterOnPartComplete(CheckParts);
	}

	private void CheckClue(int clueCid)
	{
		if (_preClues.Contains(clueCid) || _hideClues.Contains(clueCid))
		{
			TryTrigger();
		}
	}

	private void CheckParts(int partsCid)
	{
		if (_preParts.Contains(partsCid))
		{
			TryTrigger();
		}
	}

	private void TryTrigger()
	{
		if (isActive && !context.IsPartsComplete(cid) && CheckConditions())
		{
			Singleton<PuzzleAdvModule>.Instance.ShowParts(this);
		}
	}

	protected override bool OnOpenParts()
	{
		if (context.IsPartsComplete(cid))
		{
			return false;
		}
		return base.OnOpenParts();
	}

	protected override bool Check()
	{
		if (!context.IsPartsComplete(cid) && CheckConditions())
		{
			return base.Check();
		}
		return false;
	}

	private bool CheckConditions()
	{
		bool flag = true;
		for (int i = 0; i < _preParts.Count; i++)
		{
			if (!context.IsPartsComplete(_preParts.get_Item(i)))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			for (int j = 0; j < _preClues.Count; j++)
			{
				if (!context.clues.Contains(_preClues.get_Item(j)))
				{
					flag = false;
					break;
				}
			}
		}
		if (flag)
		{
			for (int k = 0; k < _hideClues.Count; k++)
			{
				if (context.clues.Contains(_hideClues.get_Item(k)))
				{
					flag = false;
					break;
				}
			}
		}
		return flag;
	}

	public override void PrepareRecycle()
	{
		context.UnregisterOnClueGet(CheckClue);
		context.UnregisterOnPartComplete(CheckParts);
		base.PrepareRecycle();
	}

	public override void OnReset()
	{
		base.OnReset();
		_preParts.Clear();
		_preClues.Clear();
		_hideClues.Clear();
	}
}
