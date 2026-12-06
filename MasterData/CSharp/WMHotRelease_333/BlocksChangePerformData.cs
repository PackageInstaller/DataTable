using System.Collections.Generic;

public class BlocksChangePerformData : BattlePerformData
{
	private List<MapGridItemCtrl> _grids;

	private int _blockId;

	public void Init(List<MapGridItemCtrl> grids, int blockId)
	{
		HadDuration = true;
		_blockId = blockId;
		_grids = grids;
	}

	public override void OnPerform()
	{
		BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
		GridVector zero = GridVector.zero;
		int count = _grids.Count;
		for (int i = 0; i < count; i++)
		{
			GridVector gridPos = _grids.get_Item(i).gridPos;
			zero.x += gridPos.x;
			zero.y += gridPos.y;
		}
		zero.x /= count;
		zero.y /= count;
		GameCamera.inst.LookAtSmooth(zero, () =>
		{
			for (int j = 0; j < _grids.Count; j++)
			{
				_grids.get_Item(j).ChangeBlock(_blockId);
			}
		});
		WMTimer.Delay(1f, () =>
		{
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		_grids = null;
		_blockId = 0;
		HadDuration = true;
	}
}
