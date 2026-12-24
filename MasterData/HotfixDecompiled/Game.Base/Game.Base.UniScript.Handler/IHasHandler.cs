namespace Game.Base.UniScript.Handler
{
	public interface IHasHandler
	{
		T GetHandler<T>() where T : AHandler;

		bool TryGetHandler<T>(out T handler) where T : AHandler;
	}
}
