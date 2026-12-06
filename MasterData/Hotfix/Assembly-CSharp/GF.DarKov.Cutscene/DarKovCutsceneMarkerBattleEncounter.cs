using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[DisplayName("战斗-任务动作")]
[HideInMenu]
[CustomStyle("DarKovCutscene_Signal")]
public sealed class DarKovCutsceneMarkerBattleEncounter : DarKovCutsceneMarkerBase
{
	public uint encounterId;

	public int encounterAction;

	public override string TaskKey => "Battle.Encounter";

	public override FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string DisplayTitle => ((encounterAction == 1) ? "战斗-激活任务组 " : "战斗-重置任务组 ") + encounterId;

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		encounterId = BLBAOLKJKLI.encounterId;
		encounterAction = BLBAOLKJKLI.encounterAction;
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.encounterId = encounterId;
		BLBAOLKJKLI.encounterAction = encounterAction;
	}
}
