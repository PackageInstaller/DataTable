namespace GCloud
{
	public class GFMPlugin
	{
		public static readonly GFMPlugin Instance = new GFMPlugin();

		public IntPtr GetConnectorFactory()
		{
			return gfm_connector_get_factory_instance();
		}

		private GFMPlugin()
		{
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr gfm_connector_get_factory_instance();
	}
}
