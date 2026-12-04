using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvParts_Survey : PuzzleAdvParts
{
	protected override bool OnOpenParts()
	{
		if (manualUI != null)
		{
			manualUI.RegisterPartClicked(Singleton<PuzzleAdvModule>.Instance.OpenParts);
			CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
			if (cfgPuzzleAdvParts.Desc.Count > 0 && !string.IsNullOrEmpty(cfgPuzzleAdvParts.Desc.get_Item(0)))
			{
				manualUI.ShowDesc(cfgPuzzleAdvParts.Desc.get_Item(0));
			}
		}
		return true;
	}

	protected override bool Check()
	{
		manualUI?.ShowDesc("");
		return true;
	}
}
