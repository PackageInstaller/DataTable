using System.Collections.Generic;

public class B4_Auto : EnemyBaseAI, ISPGMode, IUndo
{
	private SelfPropelledArtilleryMode _mode;

	private List<int> _record = new List<int>();

	public B4_Auto()
	{
		UndoCtrl.inst.Add(this);
	}

	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AIActionState, typeof(B4AIActionState));
		AIAddState(AIState.AISearchState, typeof(B4AISearchState));
	}

	public SelfPropelledArtilleryMode GetSPGMode()
	{
		return _mode;
	}

	public void SetSPGMode(SelfPropelledArtilleryMode mode)
	{
		_mode = mode;
	}

	public new void Undo(PerformData performData)
	{
		int num = _record.Undo();
		if (num != -1)
		{
			SetSPGMode((SelfPropelledArtilleryMode)num);
		}
	}

	public new void Record()
	{
		_record.Record((int)_mode);
	}
}
