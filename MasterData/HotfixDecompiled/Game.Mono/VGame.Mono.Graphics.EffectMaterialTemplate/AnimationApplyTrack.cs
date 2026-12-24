namespace VGame.Mono.Graphics.EffectMaterialTemplate
{
	[TrackColor(0.8f, 0.2f, 0.6f)]
	[TrackClipType(typeof(AnimationApplyAsset))]
	[TrackBindingType(typeof(Transform))]
	public class AnimationApplyTrack : TrackAsset
	{
		public override void GatherProperties(PlayableDirector director, IPropertyCollector driver)
		{
			((TrackAsset)(this)).GatherProperties((PlayableDirector)(director), (IPropertyCollector)(driver));
		}
	}
}
