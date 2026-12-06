public class BlockAnimPerformData : BattlePerformData
{
	private BlockUnitView _blockView;

	private string _animName;

	private float _wait;

	public void Init(BlockUnitView blockView, string animName, float wait = 0f)
	{
		HadDuration = wait > 0f;
		_wait = wait;
		_blockView = blockView;
		_animName = animName;
	}

	public override void OnPerform()
	{
		_blockView.PlayBlockAnim(_animName);
		if (HadDuration)
		{
			WMTimer.Delay(_wait, () =>
			{
				HadDuration = false;
			});
		}
		else
		{
			HadDuration = false;
		}
	}

	public override void Clear()
	{
		base.Clear();
		_blockView = null;
		_animName = null;
		_wait = 0f;
		HadDuration = true;
	}
}
