namespace Slate
{
	[Name("CharacterWwise Track")]
	[Attachable(new System.Type[] { typeof(DialogueActorRefGroup) })]
	[Description("Wwise audio track for managing Wwise events and states.")]
	[Icon(typeof(AudioClip))]
	public class CharacterWwiseTrack : CutsceneTrack
	{
		public override string info => "Wwise Audio";
	}
}
