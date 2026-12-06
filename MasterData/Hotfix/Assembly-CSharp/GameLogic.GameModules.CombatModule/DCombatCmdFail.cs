using BProto.V.Combat;
using Framework.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdFail : DCombatCmd
{
	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Fail;

	protected override int Priority => 4;

	public override void Parse(CombatAction protoAction)
	{
	}

	public override CombatAction Produce()
	{
		return new CombatAction
		{
			RemoteSerial = _core.BindChar.RemoteSerial,
			CmdType = CombatCmdType.Fail
		};
	}

	public override void Exec()
	{
		Singleton<DCombatManager>.Get().RemoveCombater(Core.BindChar);
	}
}
