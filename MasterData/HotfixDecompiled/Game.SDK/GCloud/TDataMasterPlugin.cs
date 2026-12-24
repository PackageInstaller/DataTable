namespace GCloud
{
	public class TDataMasterPlugin
	{
		internal const string LibName = "TDataMaster";

		[DllImport("TDataMaster", CallingConvention = CallingConvention.Cdecl)]
		private static extern long tdm_get_report_plugin();

		public static long Plugin_GetReportPlugin()
		{
			return tdm_get_report_plugin();
		}
	}
}
