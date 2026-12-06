using BProto.V.Combat;
using Framework.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdRespawn : DCombatCmd
{
	public int teamID;

	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Respawn;

	protected override int Priority => 5;

	public override void Parse(CombatAction protoAction)
	{
		teamID = protoAction.Respawn.TeamId;
	}

	public override CombatAction Produce()
	{
		CombatAction combatAction = new CombatAction();
		combatAction.RemoteSerial = 0u;
		combatAction.CmdType = CombatCmdType.Respawn;
		combatAction.Respawn = new CombatCmdRespawn();
		combatAction.Respawn.TeamId = teamID;
		return combatAction;
	}

	public override void Exec()
	{
		Singleton<DCombatManager>.Get().GetCombatTeamByID(teamID)?.Respawn();
	}

	public override void Dispose()
	{
	}
}
