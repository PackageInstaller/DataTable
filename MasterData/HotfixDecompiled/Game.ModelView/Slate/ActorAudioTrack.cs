namespace Slate
{
	[Attachable(new System.Type[] { typeof(ActorGroup) })]
	public class ActorAudioTrack : AudioTrack
	{
		[SerializeField]
		protected bool _useAudioSourceOnActor;

		public override bool useAudioSourceOnActor => _useAudioSourceOnActor;
	}
}
