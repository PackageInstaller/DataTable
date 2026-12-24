namespace GCloud
{
	public interface IGRomeLink
	{
		IntPtr GetFactory();

		int GetVersion();

		IntPtr CreateSocket(IntPtr factory);

		void DestorySocket(IntPtr factory, IntPtr socket);

		int Connect(IntPtr socket, string url);

		int Send(IntPtr socket, byte[] data);

		int Recv(IntPtr socket, ref byte[] data);

		void UpdateCookie(IntPtr socket, byte[] cookie);
	}
}
