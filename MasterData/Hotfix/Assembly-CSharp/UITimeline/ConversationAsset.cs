using UnityEngine;
using UnityEngine.Playables;

namespace UITimeline;

public class ConversationAsset : PlayableAsset
{
	public int AdjutantConversationId;

	public int AudioId;

	private DFFCPOMOMBL _behaviour = new DFFCPOMOMBL();

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF)
	{
		_behaviour.DBJNMNBCCNB = AdjutantConversationId;
		_behaviour.KGFHPBMADND = AudioId;
		return ScriptPlayable<DFFCPOMOMBL>.Create(AGPJGJBJACB, _behaviour);
	}
}
