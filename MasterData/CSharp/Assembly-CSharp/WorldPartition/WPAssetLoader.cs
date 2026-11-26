using System.IO;
using Lens.Framework;
using YooAsset;

namespace WorldPartition;

public static class WPAssetLoader
{
	public static byte[] LoadRuntimeDataBytes(string path)
	{
		if (AzurAssets.CheckRawLocationValid(path))
		{
			RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(path);
			if (rawFileHandle != null && rawFileHandle.Status == EOperationStatus.Succeed)
			{
				string rawFilePath = rawFileHandle.GetRawFilePath();
				byte[] result = null;
				if (!string.IsNullOrEmpty(rawFilePath) && File.Exists(rawFilePath))
				{
					result = File.ReadAllBytes(rawFilePath);
				}
				rawFileHandle.Release();
				return result;
			}
			rawFileHandle?.Release();
		}
		return null;
	}
}
