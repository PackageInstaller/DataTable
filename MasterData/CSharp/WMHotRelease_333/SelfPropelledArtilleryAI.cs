using System.Collections.Generic;

public class SelfPropelledArtilleryAI : BaseAI, ISPGMode, IUndo
{
	private SelfPropelledArtilleryMode _mode;

	private List<int> _record = new List<int>();

	public SelfPropelledArtilleryAI()
	{
		UndoCtrl.inst.Add(this);
	}

	public SelfPropelledArtilleryMode GetSPGMode()
	{
		return _mode;
	}

	public void SetSPGMode(SelfPropelledArtilleryMode mode)
	{
		_mode = mode;
	}

	protected override void AddSpecialState()
	{
		AIAddState(AIState.AIIdleState);
		AIAddState(AIState.AITeleportState, typeof(SPG_TeleportState));
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState, typeof(SPG_VirtualMoveState));
		AIAddState(AIState.AIReadyAttackState);
	}

	public override void ShowSelectGrid()
	{
		if (_mode == SelfPropelledArtilleryMode.Move)
		{
			_unit.ShowWalkableGrids();
			return;
		}
		_unit.ShowMainAttackRange();
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
	}

	public override void PlaySelectAnimation()
	{
		if (_mode == SelfPropelledArtilleryMode.Move)
		{
			_unit.view.PlayAnim(AnimState.run);
		}
		else
		{
			_unit.view.PlayAnim(AnimState.idle);
		}
	}

	public override void FindVirtualTargets()
	{
		if (_mode != SelfPropelledArtilleryMode.Move)
		{
			base.FindVirtualTargets();
		}
	}

	public void Undo(PerformData performData)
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

	public void Record()
	{
		_record.Record((int)_mode);
	}
}
