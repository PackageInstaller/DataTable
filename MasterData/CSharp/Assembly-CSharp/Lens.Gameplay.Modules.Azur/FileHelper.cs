using Lens.Framework;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public static class FileHelper
{
	public static string GetRawFilePath(string path)
	{
		string text = path;
		text = text.Replace('\\', '/');
		if (!AzurAssets.CheckRawLocationValid(text))
		{
			return null;
		}
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(text);
		if (rawFileHandle.Status == EOperationStatus.Succeed)
		{
			string rawFilePath = rawFileHandle.GetRawFilePath();
			rawFileHandle.Release();
			return rawFilePath;
		}
		rawFileHandle.Release();
		return null;
	}
}
