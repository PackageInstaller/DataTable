using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CriWare.CriTimeline.Atom;

[TrackBindingType(typeof(CriAtomSourceBase))]
[TrackColor(0.3317462f, 0.6611561f, 105f / 106f)]
[TrackClipType(typeof(CriAtomClipBase))]
public class CriAtomTrack : TrackAsset
{
	public string m_AisacControls;

	public bool m_StopOnWrapping = true;

	public bool m_StopAtGraphEnd = true;

	public bool m_ApplyPlayableSpeed;

	public bool m_CheckPosWithinClip = true;

	public override Playable CreateTrackMixer(PlayableGraph AGPJGJBJACB, GameObject AGFOOEIJDHF, int BGHMDGKALIC)
	{
		ScriptPlayable<CriAtomMixerBehaviour> scriptPlayable = ScriptPlayable<CriAtomMixerBehaviour>.Create(AGPJGJBJACB, BGHMDGKALIC);
		CriAtomMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
		if (behaviour != null)
		{
			behaviour.m_Director = AGFOOEIJDHF.GetComponent<PlayableDirector>();
			behaviour.m_Clips = GetClips() as TimelineClip[];
			if (behaviour.m_Clips == null)
			{
				behaviour.m_Clips = GetClips().ToArray();
			}
			KCOENLLBIBO kCOENLLBIBO = CriWareAudioController.BMGOCIFOGGL(AGFOOEIJDHF);
			if (kCOENLLBIBO != null)
			{
				behaviour.m_Director.SetGenericBinding(this, kCOENLLBIBO.BIOFEJMNAIB);
			}
			behaviour.m_Bind = behaviour.m_Director.GetGenericBinding(this) as CriAtomSourceBase;
			if (behaviour.m_Bind != null)
			{
				TimelineClip[] array = behaviour.m_Clips;
				foreach (TimelineClip obj in array)
				{
					CriAtomClipBase criAtomClipBase = obj.asset as CriAtomClipBase;
					criAtomClipBase.IDOHAEEFGNB(behaviour.m_Bind);
					obj.displayName = criAtomClipBase.CueName;
				}
			}
			behaviour.m_AisacControls = m_AisacControls;
			behaviour.m_StopOnWrapping = m_StopOnWrapping;
			behaviour.m_StopAtGraphEnd = m_StopAtGraphEnd;
			behaviour.m_ApplyPlayableSpeed = m_ApplyPlayableSpeed;
			behaviour.m_CheckPosWithinClip = m_CheckPosWithinClip;
		}
		return scriptPlayable;
	}
}
