namespace uLipSync.Timeline
{
	[Serializable]
	public class uLipSyncClip : PlayableAsset, ITimelineClipAsset
	{
		public BakedData bakedData;

		[Range(0f, 1f)]
		public float volume = 1f;

		[Range(-0.3f, 0.3f)]
		public float timeOffset;

		public uLipSyncBehaviour behaviour { get; private set; }

		public override double duration
		{
			get
			{
				if (!bakedData)
				{
					return base.duration;
				}
				return bakedData.duration;
			}
		}

		public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier | ClipCaps.Blending;

		public override Playable CreatePlayable(PlayableGraph graph, GameObject go)
		{
			ScriptPlayable<uLipSyncBehaviour> scriptPlayable = ScriptPlayable<uLipSyncBehaviour>.Create(graph);
			behaviour = scriptPlayable.GetBehaviour();
			behaviour.asset = this;
			return scriptPlayable;
		}
	}
}
