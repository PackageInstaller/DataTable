using System.ComponentModel;
using UnityEngine.Timeline;

namespace GF.DarKov.Cutscene;

[MenuCategory("新暗区演出系统")]
[DisplayName("演员-播放动作")]
[CustomStyle("DarKovCutscene_ActorPlayAnim")]
public sealed class DarKovCutsceneClipActorPlayAnim : DarKovCutsceneActorClipBase
{
	public string clipName = string.Empty;

	public int layerIndex;

	public float fadeSeconds;

	public override string TaskKey => "Actor.PlayAnim";

	public override FPHHMNIFGGA UpdateType => FPHHMNIFGGA.Clip;

	public override LJEDEACNLEH RequiredCap
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string DisplayTitle
	{
		get
		{
			if (!string.IsNullOrEmpty(clipName))
			{
				return "动作:" + clipName;
			}
			return "播放动作";
		}
	}

	public override void GFNMCEJHOEN(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		BLBAOLKJKLI.clipName = clipName;
		BLBAOLKJKLI.layerIndex = layerIndex;
		BLBAOLKJKLI.fadeSeconds = fadeSeconds;
	}

	public override void JIBALHGIGND(DarKovCutsceneMarkParam BLBAOLKJKLI)
	{
		clipName = ((BLBAOLKJKLI.clipName != null) ? BLBAOLKJKLI.clipName : string.Empty);
		layerIndex = BLBAOLKJKLI.layerIndex;
		fadeSeconds = BLBAOLKJKLI.fadeSeconds;
	}
}
