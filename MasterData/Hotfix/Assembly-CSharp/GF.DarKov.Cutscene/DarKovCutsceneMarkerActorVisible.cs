using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[HideInMenu]
[CustomStyle("DarKovCutscene_ActorVisible")]
[DisplayName("演员-显隐")]
public sealed class DarKovCutsceneMarkerActorVisible : DarKovCutsceneMarkerBase
{
	public bool visible = true;

	public override string TaskKey => "Actor.Visible";

	public override LJEDEACNLEH RequiredCap => LJEDEACNLEH.Visible;

	public override string DisplayTitle
	{
		get
		{
			if (!visible)
			{
				return "隐藏";
			}
			return "显示";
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
