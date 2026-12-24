namespace uLipSync.Timeline
{
	[Serializable]
	[TrackColor(0.2f, 0.8f, 0.3f)]
	[TrackClipType(typeof(uLipSyncClip))]
	[TrackBindingType(typeof(uLipSyncTimelineEvent))]
	public class uLipSyncTrack : TrackAsset
	{
		public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
		{
			UpdateClipNames();
			ScriptPlayable<uLipSyncMixer> scriptPlayable = ScriptPlayable<uLipSyncMixer>.Create(graph, inputCount);
			scriptPlayable.GetBehaviour().clips = GetClips().ToArray();
			return scriptPlayable;
		}

		private void UpdateClipNames()
		{
			foreach (TimelineClip clip in GetClips())
			{
				uLipSyncClip uLipSyncClip2 = clip.asset as uLipSyncClip;
				if ((bool)uLipSyncClip2 && (bool)uLipSyncClip2.bakedData && (bool)uLipSyncClip2.bakedData.audioClip)
				{
					clip.displayName = uLipSyncClip2.bakedData.audioClip.name;
				}
			}
		}
	}
}
