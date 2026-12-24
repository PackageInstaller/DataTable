namespace Slate
{
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	public class ActorPropertiesTrack : PropertiesTrack
	{
		protected override void OnCreate()
		{
			((CutsceneTrack)(this)).OnCreate();
			((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).TryAddParameter((Slate.IKeyable)(this), (System.Type)(typeof(Transform)), (string)("localPosition"), (string)(null));
			((Slate.AnimationDataCollection)(((PropertiesTrack)(this)).animationData)).TryAddParameter((Slate.IKeyable)(this), (System.Type)(typeof(Transform)), (string)("localEulerAngles"), (string)(null));
		}
	}
}
