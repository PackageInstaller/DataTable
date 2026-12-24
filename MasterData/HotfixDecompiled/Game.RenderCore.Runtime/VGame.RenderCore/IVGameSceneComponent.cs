namespace VGame.RenderCore
{
	public interface IVGameSceneComponent
	{
		EVGameSceneComponentType ComponentType { get; }

		void Apply();
	}
}
