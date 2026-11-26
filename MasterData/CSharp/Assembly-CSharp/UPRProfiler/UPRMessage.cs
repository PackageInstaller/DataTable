using Unity.Collections;

namespace UPRProfiler;

public class UPRMessage
{
	public int type;

	public NativeArray<byte> nativeRawBytes;

	public byte[] rawBytes;

	public int width;

	public int height;

	public string cameraName;
}
