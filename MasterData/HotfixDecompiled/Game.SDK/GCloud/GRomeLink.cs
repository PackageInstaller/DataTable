namespace GCloud
{
	public class GRomeLink : IGRomeLink
	{
		public static readonly GRomeLink Instance = new GRomeLink();

		private GRomeLink()
		{
		}

		public IntPtr GetFactory()
		{
			return gcloud_gromelink_getFactory();
		}

		public int GetVersion()
		{
			return gcloud_gromelink_getVersion();
		}

		public IntPtr CreateSocket(IntPtr factory)
		{
			return gcloud_gromelink_createSocket(factory);
		}

		public void DestorySocket(IntPtr factory, IntPtr socket)
		{
			gcloud_gromelink_destorySocket(factory, socket);
		}

		public int Connect(IntPtr socket, string url)
		{
			return gcloud_gromelink_connect(socket, url);
		}

		public int Send(IntPtr socket, byte[] data)
		{
			return gcloud_gromelink_send(socket, data, data.Length);
		}

		public int Recv(IntPtr socket, ref byte[] data)
		{
			return gcloud_gromelink_recv(socket, data, data.Length);
		}

		public void UpdateCookie(IntPtr socket, byte[] cookie)
		{
			gcloud_gromelink_updateCookie(socket, cookie, cookie.Length);
		}

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr gcloud_gromelink_getFactory();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_gromelink_getVersion();

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern IntPtr gcloud_gromelink_createSocket(IntPtr factory);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_gromelink_destorySocket(IntPtr factory, IntPtr socket);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_gromelink_connect(IntPtr socket, [MarshalAs(UnmanagedType.LPArray)] string URL);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern void gcloud_gromelink_updateCookie(IntPtr socket, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_gromelink_send(IntPtr socket, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size);

		[DllImport("gcloud", CallingConvention = CallingConvention.Cdecl)]
		private static extern int gcloud_gromelink_recv(IntPtr socket, [MarshalAs(UnmanagedType.LPArray)] byte[] buff, int size);
	}
}
