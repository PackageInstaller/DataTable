using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace Framework.Resource;

[Serializable]
public class CombineResBundle
{
	public string path;

	public long length;

	public uint crc;

	public string[] bundlePaths;

	public ResBundle[] bundles { get; set; }

	public async Task SplitResBundleAsync(string uri, CombineResBundle downLoadBundle, Action<ResBundle, long> callback)
	{
		long startIndex = 0L;
		try
		{
			if (downLoadBundle.bundles.Length > 1 || downLoadBundle.bundles[0].path != downLoadBundle.path)
			{
				string localPath = Path.Combine(uri, downLoadBundle.path);
				byte[] datas = await File.ReadAllBytesAsync(localPath);
				if (crc != 0 && Crc32.Compute(datas) != crc)
				{
					callback(null, 0L);
					return;
				}
				for (int i = 0; i < downLoadBundle.bundles.Length; i++)
				{
					ResBundle curBundle = downLoadBundle.bundles[i];
					byte[] array = new byte[curBundle.length];
					for (int j = 0; j < curBundle.length; j++)
					{
						array[j] = datas[startIndex + j];
					}
					string text = Path.Combine(uri, curBundle.path);
					Directory.CreateDirectory(Path.GetDirectoryName(text));
					await File.WriteAllBytesAsync(text, array);
					startIndex += curBundle.length;
					if (CrcCheck(uri, curBundle))
					{
						callback(curBundle, 0L);
						continue;
					}
					callback(null, startIndex);
					break;
				}
				File.Delete(localPath);
			}
			else
			{
				ResBundle resBundle = downLoadBundle.bundles[0];
				if (CrcCheck(uri, resBundle))
				{
					callback(resBundle, 0L);
				}
				else
				{
					callback(null, startIndex);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("SaveFileAsync: " + ex.Message);
			callback(null, startIndex);
		}
	}

	private bool CrcCheck(string uri, ResBundle bundle)
	{
		bool flag = true;
		if (flag && bundle.crc != 0)
		{
			string text = Path.Combine(uri, bundle.path);
			if (bundle.path.EndsWith(".bundle"))
			{
				AssetBundle assetBundle = AssetBundle.LoadFromFile(text, bundle.crc, 0uL);
				if (assetBundle != null)
				{
					assetBundle.Unload(unloadAllLoadedObjects: false);
				}
				else
				{
					flag = false;
				}
			}
			else
			{
				flag = Crc32.Compute(File.ReadAllBytes(text)) == bundle.crc;
			}
		}
		return flag;
	}
}
