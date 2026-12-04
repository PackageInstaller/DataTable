namespace CSnap.Performance;

public class DeviceInfo
{
	public string modelInfo = "Unknown";

	public string socInfo = "";

	public string gpuName = "Unknown";

	public SOCDesc socDesc;

	public int ram;

	public string graphicDeviceType = "";

	public string graphicDeviceVendor = "";

	public string graphicDeviceVersion = "";

	public int renderTexturesNum;

	public bool canUseETC2;

	public bool isSupportComputeShader;

	public bool isSupportASTC;

	public bool isSupportInstancing;

	public bool isSupportHSR;

	public int bigCoreCount;

	public int smallCoreCount;

	public int graphicMemorySize;

	public bool isSupportsSetConstantBuffer;

	public bool isSupportsMipStreaming;

	public string processorType = "";

	public int processorFrequency;

	public int graphicsShaderLevel;

	public string isSupportCopyTextureType = "";

	public string deviceUniqueIdentifier = "";

	public bool isEmulator;

	public string emulatorPath = "";
}
