using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[CustomStyle("DarKovCutscene_Signal")]
[DisplayName("战斗-显隐")]
[HideInMenu]
public sealed class DarKovCutsceneMarkerBattleVisible : DarKovCutsceneMarkerBase
{
	public bool visible = true;

	public override string TaskKey => "Battle.Visible";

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
			if (!visible)
			{
				return "战斗-隐藏真实单位";
			}
			return "战斗-显示真实单位";
		}
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.visible = visible;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		visible = BLBAOLKJKLI.visible;
	}
}
