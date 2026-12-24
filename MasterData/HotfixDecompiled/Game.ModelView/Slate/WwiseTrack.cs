namespace Slate
{
	[Name("Wwise Track")]
	[Attachable(new System.Type[]
	{
		typeof(ActorGroup),
		typeof(DirectorGroup)
	})]
	[Description("Wwise audio track for managing Wwise events and states.")]
	[Icon(typeof(AudioClip))]
	public class WwiseTrack : CutsceneTrack
	{
		public override string info => "Wwise Audio";
	}
}
