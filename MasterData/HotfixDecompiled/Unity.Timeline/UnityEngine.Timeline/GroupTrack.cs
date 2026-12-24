namespace UnityEngine.Timeline
{
	[Serializable]
	[SupportsChildTracks(null, int.MaxValue)]
	[TrackClipType(typeof(TrackAsset))]
	[ExcludeFromPreset]
	public class GroupTrack : TrackAsset
	{
		public override IEnumerable<PlayableBinding> outputs => PlayableBinding.None;

		internal override bool CanCompileClips()
		{
			return false;
		}
	}
}
