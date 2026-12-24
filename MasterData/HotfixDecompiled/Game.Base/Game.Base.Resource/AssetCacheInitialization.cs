namespace Game.Base.Resource
{
	public class AssetCacheInitialization
	{
		public static void Initialize(Action<object> releaseAction)
		{
			AssetDelegates.OnReleaseAsset = releaseAction;
		}
	}
}
