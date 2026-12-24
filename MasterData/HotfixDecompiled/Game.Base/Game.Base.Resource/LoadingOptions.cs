namespace Game.Base.Resource
{
	public struct LoadingOptions
	{
		public static readonly LoadingOptions Default;

		public string UIPath;

		public int Level;

		public bool DisableWaitHide;

		public Action LoadingShowedCallback;

		public object Param;
	}
}
