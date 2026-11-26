using System.Collections.Generic;
using Azur.Gameplay.Table;

namespace Assets.Scripts.Gameplay.UI;

public class FormationConst
{
	public enum FormationTipType
	{
		LastOneLeave = 1,
		InReadyStatus,
		TeamEmpty,
		NoAliveExist,
		DeadJoinEmpty,
		UnableSwitch,
		RestModeUnableSwitch,
		UnableSwitchToDead
	}

	public enum FormationType
	{
		world = 1,
		tower = 4,
		kiBoDuel = 5
	}

	public static readonly Dictionary<FormationType, uint> FormationTeamPresetCount;

	public static readonly Dictionary<FormationTipType, string> FormationTipDesc;

	static FormationConst()
	{
		FormationTeamPresetCount = new Dictionary<FormationType, uint> { 
		{
			FormationType.world,
			4u
		} };
		FormationTipDesc = new Dictionary<FormationTipType, string>();
		FormationTeamPresetCount.set_Item(FormationType.world, (uint)TDGameTable.GetDataByDefaultInt("FORMATION_PARTY_NUMBER", 4));
		FormationTipDesc.set_Item(FormationTipType.LastOneLeave, "notice_fightTeam_02");
		FormationTipDesc.set_Item(FormationTipType.InReadyStatus, "notice_fightTeam_03");
		FormationTipDesc.set_Item(FormationTipType.TeamEmpty, "notice_fightTeam_04");
		FormationTipDesc.set_Item(FormationTipType.NoAliveExist, "notice_fightTeam_05");
		FormationTipDesc.set_Item(FormationTipType.DeadJoinEmpty, "notice_fightTeam_06");
		FormationTipDesc.set_Item(FormationTipType.UnableSwitch, "notice_fightTeam_07");
		FormationTipDesc.set_Item(FormationTipType.RestModeUnableSwitch, "notice_fightTeam_08");
		FormationTipDesc.set_Item(FormationTipType.UnableSwitchToDead, "notice_fightTeam_09");
	}
}
