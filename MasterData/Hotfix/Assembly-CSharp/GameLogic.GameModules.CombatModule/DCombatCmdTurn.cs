using BProto.V.Combat;
using UnityEngine;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdTurn : DCombatCmd
{
	public Vector3 dir;

	public int smooth;

	public int bindStateNum;

	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Turn;

	protected override int Priority => 0;

	public override void Parse(CombatAction protoAction)
	{
		dir = ProtoToVector3(protoAction.Turn.Dir);
		smooth = protoAction.Turn.Smooth;
		bindStateNum = protoAction.Turn.BindStateNum;
	}

	public override CombatAction Produce()
	{
		CombatAction combatAction = new CombatAction();
		combatAction.RemoteSerial = _core.BindChar.RemoteSerial;
		combatAction.CmdType = CombatCmdType.Turn;
		combatAction.Turn = new CombatCmdTurn();
		combatAction.Turn.Dir = Vector3ToProto(dir);
		combatAction.Turn.Smooth = smooth;
		combatAction.Turn.BindStateNum = bindStateNum;
		return combatAction;
	}

	public override void Exec()
	{
		DCombater self = Core.Self;
		if (self != null && CanTurn(self))
		{
			self.BindChar.ActiveModel.StopMove();
			self.BindChar.Turn(dir, smooth);
		}
	}

	private bool CanTurn(DCombater combater)
	{
		if (bindStateNum == 0 || combater.StateNum != bindStateNum)
		{
			return combater.CanMove();
		}
		return true;
	}
}
