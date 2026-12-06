using System.Collections.Generic;

public class Gun88mmAI : BaseAI, ISPGMode, IUndo
{
	private SelfPropelledArtilleryMode _mode = SelfPropelledArtilleryMode.SetUp;

	private List<int> _88paoWarning = new List<int> { 208, 209, 210 };

	private List<int> _record = new List<int>();

	public Gun88mmAI()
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
		AIAddState(AIState.AITeleportState, typeof(Gun88mmTeleportState));
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AIVirtualMoveState, typeof(Gun88mmVirtualMoveState));
		AIAddState(AIState.AIReadyAttackState);
	}

	public override void ShowSelectGrid()
	{
		_unit.ShowWalkableAndAttackRange();
		UnitSignCtrl.inst.SetCanBeAttackUnitsHPBarState(show: true);
	}

	public override void PlaySelectAnimation()
	{
		if (_unit.BuffContainer.CheckHadBuff(_88paoWarning))
		{
			_unit.view.PlayAnim(AnimState.skill02a);
		}
		else if (_mode == SelfPropelledArtilleryMode.Move)
		{
			_unit.view.PlayAnim(AnimState.run);
		}
	}

	public override void PlayIdleAnimation()
	{
		if (_unit.BuffContainer.CheckHadBuff(_88paoWarning))
		{
			_unit.view.PlayAnim(AnimState.idle);
		}
		else if (_mode == SelfPropelledArtilleryMode.Move)
		{
			_unit.view.PlayAnim(AnimState.idle);
		}
		else
		{
			_unit.view.PlayAnim(AnimState.idle);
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
