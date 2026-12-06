using System.Collections.Generic;

public class FlakCannonAI : BaseAI, ISPGMode, IUndo
{
	private SelfPropelledArtilleryMode _mode;

	private List<int> _record = new List<int>();

	public FlakCannonAI()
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
		AIAddState(AIState.AIStaticSelectState);
		AIAddState(AIState.AITeleportState, typeof(FlakCannonTeleportState));
		AIAddState(AIState.AIVirtualMoveState);
		AIAddState(AIState.AIReadyAttackState);
	}

	public override void ShowSelectGrid()
	{
		if (_mode == SelfPropelledArtilleryMode.Move)
		{
			_unit.ShowSelectGrids(needSearchTarget: true);
		}
		else
		{
			_unit.ShowSecondAttackRange();
		}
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

	public override WeaponShootWay GetWeaponShootWay(bool isAttackBack)
	{
		if (_mode == SelfPropelledArtilleryMode.Move)
		{
			return _unit.model.MainWeaponShootWay;
		}
		return _unit.model.SecondWeaponShootWay;
	}

	public override int GetWeaponForcePercent(bool isAttackBack)
	{
		if (_mode == SelfPropelledArtilleryMode.Move)
		{
			return _unit.model.MainWeaponForcePercent;
		}
		return _unit.model.SecondWeaponForcePercent;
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
