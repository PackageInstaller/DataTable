public class ShowBlockOnceEffectData : BattlePerformData
{
	private BlockUnitView _blockView;

	private float _wait;

	private bool _destroyBlockAfterEff;

	public ShowBlockOnceEffectData()
	{
		HadDuration = true;
	}

	public void Init(BlockUnitView blockView, bool destroyBlockAfterEff, float wait = 0.8f)
	{
		_blockView = blockView;
		_wait = wait;
		_destroyBlockAfterEff = destroyBlockAfterEff;
	}

	public override void OnPerform()
	{
		if ((object)_blockView != null)
		{
			_blockView.PlayOnceEffect();
		}
		if (_destroyBlockAfterEff && (object)_blockView != null)
		{
			_blockView.DelayToDead(_wait);
		}
		WMTimer.Delay(_wait, () =>
		{
			HadDuration = false;
		});
	}

	public override void Clear()
	{
		base.Clear();
		_blockView = null;
		_destroyBlockAfterEff = false;
		_wait = 1f;
		HadDuration = true;
	}
}
