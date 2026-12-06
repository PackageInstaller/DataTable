using BProto.V.Combat;
using Framework.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatCmdSwitch : DCombatCmd
{
	public int teamID;

	public int teamIndex;

	public override DCombatDefine.Cmd Type => DCombatDefine.Cmd.Switch;

	protected override int Priority => 3;

	public override void Parse(CombatAction protoAction)
	{
		teamID = protoAction.Switch.TeamId;
		teamIndex = protoAction.Switch.TeamIndex;
	}

	public override CombatAction Produce()
	{
		CombatAction combatAction = new CombatAction();
		combatAction.RemoteSerial = 0u;
		combatAction.CmdType = CombatCmdType.Switch;
		combatAction.Switch = new CombatCmdSwitch();
		combatAction.Switch.TeamId = teamID;
		combatAction.Switch.TeamIndex = teamIndex;
		return combatAction;
	}

	public override void Exec()
	{
		Singleton<DCombatManager>.Get().GetCombatTeamByID(teamID)?.SwitchCombater(teamIndex);
	}

	public override void Dispose()
	{
	}
}
