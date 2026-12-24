namespace Game.Base.Resource
{
	public interface IExtraResPreloader
	{
		ETTask PreloadExtraResources();

		ETTask UnloadExtraResources();
	}
}
