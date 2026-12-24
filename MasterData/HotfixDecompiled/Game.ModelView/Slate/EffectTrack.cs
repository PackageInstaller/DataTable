namespace Slate
{
	[Name("Effect Track")]
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	public class EffectTrack : ActionTrack
	{
		public override string info => "effect track info";
	}
}
