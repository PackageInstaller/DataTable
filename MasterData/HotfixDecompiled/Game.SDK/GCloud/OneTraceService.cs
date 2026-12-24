namespace GCloud
{
	public class OneTraceService : IOneTraceService
	{
		public static readonly OneTraceService Instance = new OneTraceService();

		private OneTraceService()
		{
		}

		public string GetTraceId()
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			bool flag = gcloudcore_onetrace_GetTraceId(stringBuilder, 128);
			string text = stringBuilder.ToString();
			if (flag && text.Length > 0)
			{
				return text;
			}
			return null;
		}

		public string CreateContext(string parentContext, string privateType)
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			bool flag = gcloudcore_onetrace_CreateContext(parentContext, privateType, stringBuilder, 128);
			string text = stringBuilder.ToString();
			if (flag && text.Length > 0)
			{
				return text;
			}
			return null;
		}

		public void SpanStart(string context, string name, string caller, string callee)
		{
			gcloudcore_onetrace_SpanStart(context, name, caller, callee);
		}

		public void SpanFlush(string context, string key, string value)
		{
			gcloudcore_onetrace_SpanFlush(context, key, value);
		}

		public void SpanFinish(string context, string errCode, string errMsg)
		{
			gcloudcore_onetrace_SpanFinish(context, errCode, errMsg);
		}

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloudcore_onetrace_GetTraceId([MarshalAs(UnmanagedType.LPStr)] StringBuilder value, int len);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi)]
		private static extern bool gcloudcore_onetrace_CreateContext(string parentContext, string privateType, [MarshalAs(UnmanagedType.LPStr)] StringBuilder value, int len);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_onetrace_SpanStart(string context, string name, string caller, string callee);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_onetrace_SpanFlush(string context, string key, string value);

		[DllImport("gcloudcore", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloudcore_onetrace_SpanFinish(string context, string errCode, string errMsg);
	}
}
