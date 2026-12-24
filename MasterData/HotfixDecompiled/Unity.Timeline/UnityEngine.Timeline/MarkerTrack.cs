namespace UnityEngine.Timeline
{
	[Serializable]
	[TrackBindingType(typeof(GameObject))]
	[HideInMenu]
	[ExcludeFromPreset]
	public class MarkerTrack : TrackAsset
	{
		public override IEnumerable<PlayableBinding> outputs
		{
			get
			{
				if (!(this == timelineAsset?.markerTrack))
				{
					return base.outputs;
				}
				return new List<PlayableBinding> { ScriptPlayableBinding.Create(name, null, typeof(GameObject)) };
			}
		}
	}
}
