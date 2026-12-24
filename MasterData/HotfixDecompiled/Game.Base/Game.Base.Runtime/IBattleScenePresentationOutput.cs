namespace Game.Base.Runtime
{
	public interface IBattleScenePresentationOutput
	{
		bool TryPublishPresentation<T>(Scene scene, in T value) where T : struct;
	}
}
