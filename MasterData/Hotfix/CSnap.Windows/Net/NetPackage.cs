namespace Net;

public class NetPackage
{
	public int id;

	public byte[] bytes;

	public void Dispose()
	{
		if (bytes != null && bytes.Length != 0)
		{
			bytes.Free();
		}
	}
}
