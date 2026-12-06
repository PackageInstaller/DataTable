using System;
using UnityEngine;
using UnityEngine.Playables;

namespace GF2.Timeline;

[Serializable]
public class SetActiveTrack : PlayableAsset
{
	public string m_Path;

	public bool m_startClose = true;

	public override Playable CreatePlayable(PlayableGraph AGPJGJBJACB, GameObject PJIBLJBPEAO)
	{
		ScriptPlayable<BDANAJPHIDM> scriptPlayable = ScriptPlayable<BDANAJPHIDM>.Create(AGPJGJBJACB);
		scriptPlayable.GetBehaviour().HMJBFGGCMLI = m_Path;
		scriptPlayable.GetBehaviour().LMPIFLMPPFN = m_startClose;
		return scriptPlayable;
	}
}
