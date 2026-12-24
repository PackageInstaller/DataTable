namespace Slate
{
	public interface ICutscenePreloadBlendShape
	{
		void GetBlendShapeDependencies(out ActorGroup outGroup, List<string> outNames);
	}
}
