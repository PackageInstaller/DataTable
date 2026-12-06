using System.Collections.Generic;

public class SPG_Auto : EnemyBaseAI, ISPGMode, IUndo
{
	private SelfPropelledArtilleryMode _mode;

	private List<int> _record = new List<int>();

	public SPG_Auto()
	{
		UndoCtrl.inst.Add(this);
	}

	protected override void AddSpecialState()
	{
		base.AddSpecialState();
		AIAddState(AIState.AISearchState, typeof(SPGAISearchState));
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
		if (num == -1)
		{
			this.RemoveUndo();
		}
		else
		{
			SetSPGMode((SelfPropelledArtilleryMode)num);
		}
	}

	public new void Record()
	{
		_record.Record((int)_mode);
	}
}
