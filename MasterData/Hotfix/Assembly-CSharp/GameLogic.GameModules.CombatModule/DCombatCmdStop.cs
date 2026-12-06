using BProto.V.Combat;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdStop : DCombatCmd
{
	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Stop;

	protected override int Priority => 1;

	public override void Parse(CombatAction protoAction)
	{
	}

	public override CombatAction Produce()
	{
		return new CombatAction
		{
			RemoteSerial = _core.BindChar.RemoteSerial,
			CmdType = CombatCmdType.Stop
		};
	}

	public override void Exec()
	{
		DCombater self = Core.Self;
		if (self != null && self.CanMove() && !self.BindChar.ActiveModel.IsStopped())
		{
			self.BindChar.ActiveModel.StopMove();
		}
	}
}
