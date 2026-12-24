namespace Slate
{
	[Name("Cutscene特效 Track")]
	[Attachable(new System.Type[] { typeof(DirectorGroup) })]
	[Description("Cutscene特效 Track")]
	[Icon(typeof(ParticleSystem))]
	public class CutsceneEffectTrack : CutsceneTrack
	{
		public override string info => "Cutscene特效";
	}
}
