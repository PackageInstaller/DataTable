using UnityEngine;
using UnityEngine.Playables;

namespace Lobby.World.Timeline.ChangeCamera;

public class ChangeCameraAsset : PlayableAsset
{
	public ONJBKAJMPKI LobbyCameraState;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		ScriptPlayable<HHNFNJPLIEJ> scriptPlayable = ScriptPlayable<HHNFNJPLIEJ>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().KAEPCNCBLBI = LobbyCameraState;
		return scriptPlayable;
	}

	public ChangeCameraAsset()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}
}
