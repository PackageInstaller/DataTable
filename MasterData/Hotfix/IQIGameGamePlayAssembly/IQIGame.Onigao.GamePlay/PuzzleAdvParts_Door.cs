using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class PuzzleAdvParts_Door : PuzzleAdvParts_Submit
{
	private bool _confirm;

	private PuzzleBehaviorController _controller;

	protected override bool OnOpenParts()
	{
		_submitReady = false;
		_confirm = false;
		PuzzleBehaviorController puzzleBehaviorController = Singleton<PuzzleAdvModule>.Instance.manualEntity?.controller;
		if (puzzleBehaviorController == null || puzzleBehaviorController.type != EPuzzle2DPartsType.Door)
		{
			LogGame.LogError($"预设{puzzleBehaviorController?.name} 与 {cid} 机关类型不匹配");
			return false;
		}
		SetSubmit();
		_controller = puzzleBehaviorController;
		puzzleBehaviorController.RegisterOnDoorClicked(OnDoorClicked);
		CfgPuzzleAdvParts cfgPuzzleAdvParts = TableCenter.puzzleAdvParts.Get(cid);
		if (cfgPuzzleAdvParts.Desc.Count > 0 && !string.IsNullOrEmpty(cfgPuzzleAdvParts.Desc.get_Item(0)))
		{
			manualUI.ShowDesc(cfgPuzzleAdvParts.Desc.get_Item(0));
		}
		return false;
	}

	public override void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
	}

	private void OnDoorClicked()
	{
		if (!Singleton<PuzzleAdvModule>.Instance.isInputBlocked && CheckDoor())
		{
			_confirm = true;
			Singleton<PuzzleAdvModule>.Instance.CloseParts(cid);
		}
	}

	protected override bool Check()
	{
		manualUI?.ShowDesc("");
		if (!_confirm)
		{
			return false;
		}
		return base.Check();
	}

	public override void Release()
	{
		if (_controller != null)
		{
			_controller.RegisterOnDoorClicked(null);
			_controller = null;
		}
		base.Release();
	}

	public override void OnReset()
	{
		base.OnReset();
		_confirm = false;
	}
}
