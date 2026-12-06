using UnityEngine;
using UnityEngine.Playables;

namespace CriTimeline.Atom;

public class CriAtomAisacControlAsset : PlayableAsset
{
	public GALDLLMJJGJ atomAisacType;

	public float furnitureDistance;

	private MALMJHGJCLB _behaviour = new MALMJHGJCLB();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		_behaviour.LPGLJLFKGKP = this;
		_behaviour.IMJEPJKHLDA = AGFOOEIJDHF;
		return ScriptPlayable<MALMJHGJCLB>.Create(AGPJGJBJACB, _behaviour);
	}
}
