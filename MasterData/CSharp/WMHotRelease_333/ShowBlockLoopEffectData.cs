public class ShowBlockLoopEffectData : BattlePerformData
{
	private BlockUnitView _blockView;

	private bool _show;

	public void Init(BlockUnitView blockView, bool show)
	{
		_blockView = blockView;
		_show = show;
	}

	public override void OnPerform()
	{
		if ((object)_blockView != null)
		{
			_blockView.PlayLoopEff(_show);
		}
	}

	public override void PreExcute()
	{
		base.PreExcute();
		if ((object)_blockView != null)
		{
			_blockView.PlayLoopEff(_show);
		}
	}

	public override void Undo()
	{
		base.Undo();
		if ((object)_blockView != null)
		{
			_blockView.PlayLoopEff(!_show);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_blockView = null;
		_show = true;
	}
}
