namespace GCloud
{
	public class AndroidResourceTools
	{
		public static int GetResourceID(string resName, string typeName)
		{
			if (!AndroidResourceType.Valied(typeName))
			{
				return 0;
			}
			return gcloud_utils_get_res_id(resName, typeName);
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_utils_get_res_id([MarshalAs(UnmanagedType.LPStr)] string resName, [MarshalAs(UnmanagedType.LPStr)] string typeName);
	}
}
