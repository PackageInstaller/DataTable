using Framework.Helper;
using Framework.Resource;
using UnityEngine;

namespace behaviac;

public class CUFileManager : FileManager
{
	public override byte[] FileOpen(string filePath, string ext)
	{
		try
		{
			if (ext == ".bson")
			{
				filePath += ext;
			}
			int num = filePath.IndexOf("Resources");
			if (num != -1)
			{
				num += 10;
				string path = filePath.Substring(num);
				TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>(path);
				if (textAsset == null)
				{
					_ = $"FileManager::FileOpen failed:'{filePath}' not loaded";
					return null;
				}
				return textAsset.bytes;
			}
			_ = $"FileManager::FileOpen failed:'{filePath}' should be in /Resources";
		}
		catch
		{
			_ = $"FileManager::FileOpen exception:'{filePath}'";
		}
		return null;
	}
}
