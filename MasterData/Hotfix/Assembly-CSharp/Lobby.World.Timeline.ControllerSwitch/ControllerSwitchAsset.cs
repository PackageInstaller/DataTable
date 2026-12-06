using UnityEngine;
using UnityEngine.Playables;

namespace Lobby.World.Timeline.ControllerSwitch;

public class ControllerSwitchAsset : PlayableAsset
{
	public bool SwitchOn;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<HOMNJAJONMC> scriptPlayable = ScriptPlayable<HOMNJAJONMC>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().NEMEIKAIIFD = SwitchOn;
		return scriptPlayable;
	}

	public ControllerSwitchAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
