using System.Collections.Generic;

public class ShowBlockDisapearEffectData : BattlePerformData
{
	private List<BlockUnitView> _blockViews;

	private float _wait;

	public ShowBlockDisapearEffectData()
	{
		HadDuration = true;
	}

	public void Init(List<BlockUnitView> blockViews, float wait = 0.8f)
	{
		_blockViews = blockViews;
		_wait = wait;
	}

	public override void OnPerform()
	{
		for (int i = 0; i < _blockViews.Count; i++)
		{
			_blockViews.get_Item(i)?.OnDisappear();
		}
		WMTimer.Delay(_wait, () =>
		{
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		_blockViews = null;
		_wait = 1f;
		HadDuration = true;
	}
}
