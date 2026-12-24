namespace GCloud.MSDK
{
	public class MSDKPxView
	{
		public static event OnMSDKRetEventHandler<MSDKPxViewRet> PxViewRetEvent;

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern int createViewAdapter();

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setPositionAdapter(int viewId, int left, int top);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setSizeAdapter(int viewId, int width, int height);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void addViewAdapter(int viewId);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void loadUrlAdapter(int viewId, [MarshalAs(UnmanagedType.LPStr)] string url);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void setVisibilityAdapter(int viewId, bool visible);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern bool isVisibleAdapter(int viewId);

		[DllImport("MSDKUnityAdapter", CallingConvention = CallingConvention.Cdecl)]
		private static extern void removeViewAdapter(int viewId);

		public static int CreatePxView()
		{
			try
			{
				return createViewAdapter();
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("CreatePxView with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return -1;
		}

		public static void SetPosition(int viewId, int left, int top)
		{
			try
			{
				setPositionAdapter(viewId, left, top);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetPosition with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetSize(int viewId, int width, int height)
		{
			try
			{
				setSizeAdapter(viewId, width, height);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetSize with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void AddView(int viewId)
		{
			try
			{
				addViewAdapter(viewId);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("AddView with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void LoadUrl(int viewId, string url)
		{
			try
			{
				loadUrlAdapter(viewId, url);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("LoadUrl with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static void SetVisibility(int viewId, bool visible)
		{
			try
			{
				setVisibilityAdapter(viewId, visible);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("SetVisibility with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		public static bool IsVisible(int viewId)
		{
			try
			{
				return isVisibleAdapter(viewId);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("IsVisible with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
			return false;
		}

		public static void RemoveView(int viewId)
		{
			try
			{
				removeViewAdapter(viewId);
			}
			catch (Exception ex)
			{
				MSDKLog.LogError("RemoveView with unknown error = \n" + ex.Message + "\n" + ex.StackTrace);
			}
		}

		internal static void OnPxViewRet(string json)
		{
			MSDKLog.Log("OnPxViewRet  json= " + json);
			if (PxViewRetEvent != null)
			{
				MSDKPxViewRet ret = new MSDKPxViewRet(json);
				try
				{
					PxViewRetEvent(ret);
					return;
				}
				catch (Exception ex)
				{
					MSDKLog.LogError(ex.StackTrace);
					return;
				}
			}
			MSDKLog.LogError("No callback for PxViewRetEvent !");
		}
	}
}
