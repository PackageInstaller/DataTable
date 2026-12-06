using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/Lib/File/AssetBundleInfoManager")]
public class AssetBundleInfoManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public AssetBundleInfoManager _003C_003E4__this;

		public string rootUrl;

		public Action onComplete;

		public Action onFailed;

		public _003C_003Ec__DisplayClass33_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CDownloadManifestAsync_003Eb__0(AssetBundleManifest manifest)
		{
			_003C_003E4__this.AddAssetBundleManifest(rootUrl, manifest);
			if (onComplete != null)
			{
				onComplete();
			}
		}

		internal void _003CDownloadManifestAsync_003Eb__1()
		{
			if (onFailed != null)
			{
				onFailed();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		public AssetBundleInfoManager _003C_003E4__this;

		public string rootUrl;

		public Action onComplete;

		public Action onFailed;

		public _003C_003Ec__DisplayClass35_0()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void _003CLoadCacheManifestAsync_003Eb__0(AssetBundleManifest manifest)
		{
			_003C_003E4__this.AddAssetBundleManifest(rootUrl, manifest);
			if (onComplete != null)
			{
				onComplete();
			}
		}

		internal void _003CLoadCacheManifestAsync_003Eb__1()
		{
			if (onFailed != null)
			{
				onFailed();
			}
		}
	}

	[SerializeField]
	private int retryCount = 5;

	[SerializeField]
	private float timeOut = 5f;

	[SerializeField]
	private bool useCacheManifest = true;

	[SerializeField]
	private string cacheDirectoryName = "Cache";

	[SerializeField]
	private bool cacheLoad = true;

	[SerializeField]
	private AssetFileManager assetFileManager;

	private Dictionary<string, AssetBundleInfo> dictionary = new Dictionary<string, AssetBundleInfo>(StringComparer.OrdinalIgnoreCase);

	private const string AssetBundleManifestName = "assetbundlemanifest";

	public unsafe int RetryCount
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
		set
		{
			//IL_0004: Expected F8, but got I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xF2*/;
		}
	}

	public unsafe int TimeOut
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
		set
		{
			//IL_0004: Expected F8, but got I4
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((double[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0004: Unknown opcode: 0xF2*/;
		}
	}

	public bool UseCacheManifest
	{
		get
		{
			return useCacheManifest;
		}
		set
		{
			useCacheManifest = value;
		}
	}

	public string CacheDirectoryName
	{
		get
		{
			return cacheDirectoryName;
		}
		set
		{
			cacheDirectoryName = value;
		}
	}

	public bool CacheLoad
	{
		get
		{
			return cacheLoad;
		}
		set
		{
			cacheLoad = value;
		}
	}

	private AssetFileManager AssetFileManager => LHNGKALMHLN.MCJFCCOOKJM(this, ref assetFileManager);

	private FileIOManager FileIOManager => AssetFileManager.FileIOManager;

	public AssetBundleInfo FindAssetBundleInfo(string path)
	{
		if (!dictionary.TryGetValue(path, out var value))
		{
			string key = FilePathUtil.ChangeExtension(path, ".asset");
			if (!dictionary.TryGetValue(key, out value))
			{
				return null;
			}
		}
		return value;
	}

	public void AddAssetBundleInfo(string resourcePath, string assetBunleUrl, int assetBunleVersion, int assetBunleSize = 0)
	{
		AddAssetBundleInfo(resourcePath, new AssetBundleInfo(assetBunleUrl, assetBunleVersion, assetBunleSize));
	}

	public void AddAssetBundleInfo(string resourcePath, string assetBunleUrl, Hash128 assetBunleHash, int assetBunleSize = 0)
	{
		AddAssetBundleInfo(resourcePath, new AssetBundleInfo(assetBunleUrl, assetBunleHash, assetBunleSize));
	}

	public void AddAssetBundleInfo(string resourcePath, string assetBundleUrl)
	{
		AddAssetBundleInfo(resourcePath, new AssetBundleInfo(assetBundleUrl));
	}

	public void AddAssetBundleManifest(string rootUrl, AssetBundleManifest manifest)
	{
		string[] allAssetBundles = manifest.GetAllAssetBundles();
		foreach (string text in allAssetBundles)
		{
			string text2 = FilePathUtil.Combine(rootUrl, text);
			if (CacheLoad)
			{
				Hash128 assetBundleHash = manifest.GetAssetBundleHash(text);
				AddAssetBundleInfo(text2, new AssetBundleInfo(text2, assetBundleHash));
			}
			else
			{
				AddAssetBundleInfo(text2, new AssetBundleInfo(text2));
			}
		}
	}

	private void AddAssetBundleInfo(string key, AssetBundleInfo info)
	{
		try
		{
			dictionary.Add(key, info);
		}
		catch
		{
			Debug.LogError(key + "is already contains in AssetBundleManger");
		}
	}

	public IEnumerator DownloadManifestAsync(string rootUrl, string relativeUrl, Action onComplete, Action onFailed)
	{
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals11 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.rootUrl = rootUrl;
		CS_0024_003C_003E8__locals11.onComplete = onComplete;
		CS_0024_003C_003E8__locals11.onFailed = onFailed;
		WWWEx wWWEx = new WWWEx(FilePathUtil.ToCacheClearUrl(FilePathUtil.Combine(CS_0024_003C_003E8__locals11.rootUrl, relativeUrl)));
		if (UseCacheManifest)
		{
			wWWEx.IoManager = FileIOManager;
			wWWEx.WriteLocal = true;
			wWWEx.WritePath = GetCachePath(relativeUrl);
		}
		wWWEx.OnUpdate = OnDownloadingManifest;
		wWWEx.RetryCount = retryCount;
		wWWEx.TimeOut = timeOut;
		return wWWEx.LoadAssetBundleByNameAsync("assetbundlemanifest", unloadAllLoadedObjects: false, (AssetBundleManifest manifest) =>
		{
			CS_0024_003C_003E8__locals11._003C_003E4__this.AddAssetBundleManifest(CS_0024_003C_003E8__locals11.rootUrl, manifest);
			if (CS_0024_003C_003E8__locals11.onComplete != null)
			{
				CS_0024_003C_003E8__locals11.onComplete();
			}
		}, () =>
		{
			if (CS_0024_003C_003E8__locals11.onFailed != null)
			{
				CS_0024_003C_003E8__locals11.onFailed();
			}
		});
	}

	private void OnDownloadingManifest(WWWEx wwwEx)
	{
	}

	public IEnumerator LoadCacheManifestAsync(string rootUrl, string relativeUrl, Action onComplete, Action onFailed)
	{
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.rootUrl = rootUrl;
		CS_0024_003C_003E8__locals10.onComplete = onComplete;
		CS_0024_003C_003E8__locals10.onFailed = onFailed;
		return new WWWEx(FilePathUtil.AddFileProtocol(GetCachePath(relativeUrl)))
		{
			OnUpdate = OnDownloadingManifest,
			RetryCount = 0,
			TimeOut = 0.1f
		}.LoadAssetBundleByNameAsync("assetbundlemanifest", unloadAllLoadedObjects: false, (AssetBundleManifest manifest) =>
		{
			CS_0024_003C_003E8__locals10._003C_003E4__this.AddAssetBundleManifest(CS_0024_003C_003E8__locals10.rootUrl, manifest);
			if (CS_0024_003C_003E8__locals10.onComplete != null)
			{
				CS_0024_003C_003E8__locals10.onComplete();
			}
		}, () =>
		{
			if (CS_0024_003C_003E8__locals10.onFailed != null)
			{
				CS_0024_003C_003E8__locals10.onFailed();
			}
		});
	}

	private string GetCachePath(string relativeUrl)
	{
		return FilePathUtil.Combine(FileIOManagerBase.SdkTemporaryCachePath, cacheDirectoryName, relativeUrl);
	}

	public void DeleteAllCache()
	{
		FileIOManager.DeleteDirectory(FilePathUtil.Combine(FileIOManagerBase.SdkTemporaryCachePath, cacheDirectoryName) + "/");
		WrapperUnityVersion.CleanCache();
	}
}
