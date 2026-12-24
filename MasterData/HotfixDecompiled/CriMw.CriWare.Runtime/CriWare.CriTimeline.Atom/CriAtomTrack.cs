namespace CriWare.CriTimeline.Atom
{
	[TrackColor(0.3317462f, 0.6611561f, 105f / 106f)]
	[TrackClipType(typeof(CriAtomClipBase))]
	[TrackBindingType(typeof(CriAtomSourceBase))]
	public class CriAtomTrack : TrackAsset
	{
		public string m_AisacControls;

		public bool m_StopOnWrapping = true;

		public bool m_StopAtGraphEnd = true;

		public bool m_ApplyPlayableSpeed;

		public bool m_CheckPosWithinClip = true;

		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject owner, int inputCount)
		{
			ScriptPlayable<CriAtomMixerBehaviour> scriptPlayable = ScriptPlayable<CriAtomMixerBehaviour>.Create(graph, inputCount);
			CriAtomMixerBehaviour behaviour = scriptPlayable.GetBehaviour();
			if (behaviour != null)
			{
				behaviour.m_Director = owner.GetComponent<PlayableDirector>();
				behaviour.m_Clips = GetClips() as TimelineClip[];
				if (behaviour.m_Clips == null)
				{
					behaviour.m_Clips = GetClips().ToArray();
				}
				behaviour.m_Bind = behaviour.m_Director.GetGenericBinding(this) as CriAtomSourceBase;
				if (behaviour.m_Bind != null)
				{
					TimelineClip[] array = behaviour.m_Clips;
					foreach (TimelineClip obj in array)
					{
						CriAtomClipBase criAtomClipBase = obj.asset as CriAtomClipBase;
						criAtomClipBase.SetCueFromAtomSource(behaviour.m_Bind);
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
}
