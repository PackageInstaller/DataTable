using UnityEngine;
using UnityEngine.Rendering;

namespace IQIGame.Onigao.Game;

public readonly struct DeviceProfile
{
	public readonly string deviceModel;

	public readonly string gpuName;

	public readonly string operatingSystem;

	public readonly int systemMemoryMB;

	public readonly int graphicsMemoryMB;

	public readonly int processorCount;

	public readonly GraphicsDeviceType graphicsAPI;

	public readonly RuntimePlatform platform;

	public static DeviceProfile Capture()
	{
		return new DeviceProfile(SystemInfo.deviceModel, SystemInfo.graphicsDeviceName, SystemInfo.operatingSystem, SystemInfo.systemMemorySize, SystemInfo.graphicsMemorySize, SystemInfo.processorCount, SystemInfo.graphicsDeviceType, Application.platform);
	}

	private DeviceProfile(string deviceModel, string gpuName, string operatingSystem, int systemMemoryMB, int graphicsMemoryMB, int processorCount, GraphicsDeviceType graphicsAPI, RuntimePlatform platform)
	{
		this.deviceModel = deviceModel;
		this.gpuName = gpuName;
		this.operatingSystem = operatingSystem;
		this.systemMemoryMB = systemMemoryMB;
		this.graphicsMemoryMB = graphicsMemoryMB;
		this.processorCount = processorCount;
		this.graphicsAPI = graphicsAPI;
		this.platform = platform;
	}

	public override string ToString()
	{
		return "model=" + deviceModel + ", gpu=" + gpuName + ", os=" + operatingSystem + ", " + $"mem={systemMemoryMB}MB, gfxMem={graphicsMemoryMB}MB, cpu={processorCount}, api={graphicsAPI}";
	}
}
