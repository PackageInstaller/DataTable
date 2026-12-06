using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[HideInMenu]
[DisplayName("战斗-冻结")]
[CustomStyle("DarKovCutscene_Signal")]
public sealed class DarKovCutsceneMarkerBattleFreeze : DarKovCutsceneMarkerBase
{
	public bool frozen = true;

	public bool skipExit;

	public override string TaskKey => "Battle.Freeze";

	public override FPHHMNIFGGA UpdateType
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string DisplayTitle
	{
		get
		{
			if (!frozen)
			{
				return "战斗-解冻";
			}
			if (!skipExit)
			{
				return "战斗-冻结";
			}
			return "战斗-冻结(跳过出口)";
		}
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.frozen = frozen;
		BLBAOLKJKLI.skipExit = skipExit;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		frozen = BLBAOLKJKLI.frozen;
		skipExit = BLBAOLKJKLI.skipExit;
	}
}
