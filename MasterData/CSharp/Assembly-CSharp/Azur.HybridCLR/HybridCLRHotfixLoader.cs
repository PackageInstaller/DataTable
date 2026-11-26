using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Azur.Gameplay.Log;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using HybridCLR;
using UnityEngine;
using UnityEngine.Networking;

namespace Azur.HybridCLR;

public static class HybridCLRHotfixLoader
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadPatchDllBytesAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public string dllFileName;

		public CancellationToken ct;

		private string _003Cbundled_003E5__2;

		private string _003Cwritable_003E5__3;

		private string _003CeditorDev_003E5__4;

		private UniTask<byte[]>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			byte[] result;
			try
			{
				UniTask<byte[]>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f8;
				}
				if (num == 1)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01cc;
				}
				HybridCLRHotfixPaths.NormalizeDllFileName(ref dllFileName);
				_003Cbundled_003E5__2 = HybridCLRHotfixPaths.BundledPatchDllPath(dllFileName);
				_003Cwritable_003E5__3 = HybridCLRHotfixPaths.WritableOverridePatchDllPath(dllFileName);
				_003CeditorDev_003E5__4 = HybridCLRHotfixPaths.EditorDevPatchDllPath(dllFileName);
				byte[] bytes;
				byte[] bytes2;
				if (Application.isEditor)
				{
					if (TryReadAllBytes(_003CeditorDev_003E5__4, "Async Editor MyFolder/hotfix", out bytes))
					{
						result = bytes;
					}
					else
					{
						if (!TryReadAllBytes(_003Cbundled_003E5__2, "Async Editor StreamingAssets", out bytes))
						{
							awaiter = LoadStreamingAssetsBytesWithWebRequestAsync(_003Cbundled_003E5__2, ct).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_00f8;
						}
						result = bytes;
					}
				}
				else if (TryReadAllBytes(_003Cwritable_003E5__3, "Async persistent", out bytes2))
				{
					result = bytes2;
				}
				else
				{
					if (!TryReadAllBytes(_003Cbundled_003E5__2, "Async StreamingAssets File", out bytes2))
					{
						awaiter = LoadStreamingAssetsBytesWithWebRequestAsync(_003Cbundled_003E5__2, ct).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01cc;
					}
					result = bytes2;
				}
				goto end_IL_0007;
				IL_01e8:
				throw new FileNotFoundException("未找到或无法读取热更 DLL「" + dllFileName + "」。可写入：\n" + _003Cwritable_003E5__3 + "\n或包内：\n" + _003Cbundled_003E5__2 + "\nEditor 还可试：\n" + _003CeditorDev_003E5__4);
				IL_00f8:
				byte[] result2 = awaiter.GetResult();
				if (result2 != null && result2.Length > 0)
				{
					result = result2;
				}
				else
				{
					if (!TryReadAllBytes(_003Cwritable_003E5__3, "Async Editor persistent", out bytes))
					{
						goto IL_01e8;
					}
					result = bytes;
				}
				goto end_IL_0007;
				IL_01cc:
				byte[] result3 = awaiter.GetResult();
				if (result3 == null || result3.Length <= 0)
				{
					goto IL_01e8;
				}
				result = result3;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cbundled_003E5__2 = null;
				_003Cwritable_003E5__3 = null;
				_003CeditorDev_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cbundled_003E5__2 = null;
			_003Cwritable_003E5__3 = null;
			_003CeditorDev_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadStreamingAssetsBytesWithWebRequestAsync_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<byte[]> _003C_003Et__builder;

		public string url;

		public CancellationToken ct;

		private UnityWebRequest _003Creq_003E5__2;

		private UniTask<UnityWebRequest>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			byte[] result;
			try
			{
				try
				{
					if (num != 0)
					{
						_003Creq_003E5__2 = UnityWebRequest.Get(url);
					}
					try
					{
						UniTask<UnityWebRequest>.Awaiter awaiter;
						if (num != 0)
						{
							_003Creq_003E5__2.downloadHandler = new DownloadHandlerBuffer();
							awaiter = _003Creq_003E5__2.SendWebRequest().WithCancellation(ct).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
						}
						else
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						awaiter.GetResult();
						result = ((_003Creq_003E5__2.result == UnityWebRequest.Result.Success) ? _003Creq_003E5__2.downloadHandler.data : null);
					}
					finally
					{
						if (num < 0 && _003Creq_003E5__2 != null)
						{
							((IDisposable)_003Creq_003E5__2).Dispose();
						}
					}
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception)
				{
					result = null;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private const string LogTag = "[hotfix日志]";

	private static byte[] LoadStreamingAssetsBytesSyncWithWebRequest(string url)
	{
		try
		{
			using UnityWebRequest unityWebRequest = UnityWebRequest.Get(url);
			unityWebRequest.downloadHandler = new DownloadHandlerBuffer();
			unityWebRequest.SendWebRequest();
			while (!unityWebRequest.isDone)
			{
				Thread.Sleep(0);
			}
			if (unityWebRequest.result != UnityWebRequest.Result.Success)
			{
				return null;
			}
			return unityWebRequest.downloadHandler.data;
		}
		catch (Exception)
		{
			return null;
		}
	}

	[AsyncStateMachine(typeof(_003CLoadStreamingAssetsBytesWithWebRequestAsync_003Ed__2))]
	private static UniTask<byte[]> LoadStreamingAssetsBytesWithWebRequestAsync(string url, CancellationToken ct)
	{
		_003CLoadStreamingAssetsBytesWithWebRequestAsync_003Ed__2 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<byte[]>.Create();
		stateMachine.url = url;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public static byte[] LoadPatchDllBytes(string dllFileName = "Hotfix.dll")
	{
		HybridCLRHotfixPaths.NormalizeDllFileName(ref dllFileName);
		string text = HybridCLRHotfixPaths.BundledPatchDllPath(dllFileName);
		string text2 = HybridCLRHotfixPaths.WritableOverridePatchDllPath(dllFileName);
		string text3 = HybridCLRHotfixPaths.EditorDevPatchDllPath(dllFileName);
		if (Application.isEditor)
		{
			if (TryReadAllBytes(text3, "Editor MyFolder/hotfix", out var bytes))
			{
				return bytes;
			}
			if (TryReadAllBytes(text, "Editor StreamingAssets", out bytes))
			{
				return bytes;
			}
			byte[] array = LoadStreamingAssetsBytesSyncWithWebRequest(text);
			if (array != null && array.Length > 0)
			{
				return array;
			}
			if (TryReadAllBytes(text2, "Editor persistentDataPath", out bytes))
			{
				return bytes;
			}
		}
		else
		{
			if (TryReadAllBytes(text2, "persistentDataPath", out var bytes2))
			{
				return bytes2;
			}
			if (TryReadAllBytes(text, "StreamingAssets File", out bytes2))
			{
				return bytes2;
			}
			byte[] array2 = LoadStreamingAssetsBytesSyncWithWebRequest(text);
			if (array2 != null && array2.Length > 0)
			{
				return array2;
			}
		}
		throw new FileNotFoundException("未找到或无法读取热更 DLL「" + dllFileName + "」。可写入（真机优先）：\n" + text2 + "\n或包内：\n" + text + "\nEditor 还可试：\n" + text3);
	}

	[AsyncStateMachine(typeof(_003CLoadPatchDllBytesAsync_003Ed__4))]
	public static UniTask<byte[]> LoadPatchDllBytesAsync(string dllFileName = "Hotfix.dll", CancellationToken ct = default(CancellationToken))
	{
		_003CLoadPatchDllBytesAsync_003Ed__4 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<byte[]>.Create();
		stateMachine.dllFileName = dllFileName;
		stateMachine.ct = ct;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static bool TryReadAllBytes(string path, string sourceLabel, out byte[] bytes)
	{
		bytes = null;
		try
		{
			if (!File.Exists(path))
			{
				return false;
			}
			bytes = File.ReadAllBytes(path);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public static bool TryResolveHotfixPackage(out string manifestXml, out Func<string, byte[]> assemblyBytesProvider)
	{
		manifestXml = null;
		assemblyBytesProvider = null;
		if (Application.isEditor)
		{
			if (TryReadManifestPackageFromDisk(HybridCLRHotfixPaths.GetEditorDevManifestPath(), out manifestXml, out var packageDir))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderFromPackageDir(packageDir);
				return true;
			}
			if (TryReadManifestPackageFromDisk(HybridCLRHotfixPaths.BundledManifestPath(), out manifestXml, out packageDir))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderFromPackageDir(packageDir);
				return true;
			}
			if (TryReadManifestXmlFromUwr(HybridCLRHotfixPaths.BundledManifestPath(), out manifestXml))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderForBundledUwr();
				return true;
			}
			if (TryReadManifestPackageFromDisk(HybridCLRHotfixPaths.WritableOverrideManifestPath(), out manifestXml, out packageDir))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderFromPackageDir(packageDir);
				return true;
			}
		}
		else
		{
			if (TryReadManifestPackageFromDisk(HybridCLRHotfixPaths.WritableOverrideManifestPath(), out manifestXml, out var packageDir2))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderFromPackageDir(packageDir2);
				return true;
			}
			if (TryReadManifestPackageFromDisk(HybridCLRHotfixPaths.BundledManifestPath(), out manifestXml, out packageDir2))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderFromPackageDir(packageDir2);
				return true;
			}
			if (TryReadManifestXmlFromUwr(HybridCLRHotfixPaths.BundledManifestPath(), out manifestXml))
			{
				assemblyBytesProvider = CreateAssemblyBytesProviderForBundledUwr();
				return true;
			}
		}
		return false;
	}

	private static bool TryReadManifestPackageFromDisk(string xmlPath, out string xml, out string packageDir)
	{
		xml = null;
		packageDir = null;
		if (string.IsNullOrEmpty(xmlPath) || !File.Exists(xmlPath))
		{
			return false;
		}
		try
		{
			xml = File.ReadAllText(xmlPath);
			packageDir = Path.GetDirectoryName(xmlPath);
			return !string.IsNullOrEmpty(packageDir);
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool TryReadManifestXmlFromUwr(string bundledXmlPath, out string xml)
	{
		xml = null;
		byte[] array = LoadStreamingAssetsBytesSyncWithWebRequest(bundledXmlPath);
		if (array == null || array.Length == 0)
		{
			return false;
		}
		if (array.Length >= 3 && array[0] == 239 && array[1] == 187 && array[2] == 191)
		{
			xml = Encoding.UTF8.GetString(array, 3, array.Length - 3);
		}
		else
		{
			xml = Encoding.UTF8.GetString(array);
		}
		return true;
	}

	private static Func<string, byte[]> CreateAssemblyBytesProviderFromPackageDir(string packageDir)
	{
		return (string assName) =>
		{
			string path = HybridCLRHotfixPaths.AssemblyNameToDllFileName(assName);
			string text = Path.Combine(packageDir, path);
			if (!File.Exists(text))
			{
				throw new FileNotFoundException("热更包目录缺少 DLL：" + text + "（manifest 程序集名 " + assName + "）");
			}
			return File.ReadAllBytes(text);
		};
	}

	private static Func<string, byte[]> CreateAssemblyBytesProviderForBundledUwr()
	{
		return (string assName) =>
		{
			string text = HybridCLRHotfixPaths.BundledPatchDllPath(HybridCLRHotfixPaths.AssemblyNameToDllFileName(assName));
			byte[] array = LoadStreamingAssetsBytesSyncWithWebRequest(text);
			if (array == null || array.Length == 0)
			{
				throw new FileNotFoundException("UWR 读取热更 DLL 失败：" + text + "（程序集 " + assName + "）");
			}
			return array;
		};
	}

	public static void ApplyHotfix(string targetAssemblyName, string hotfixTypeFullName, IReadOnlyList<HotfixMethod> methods)
	{
		byte[] assemblyBytes = LoadPatchDllBytes(targetAssemblyName);
		List<HotfixType> types = new List<HotfixType>
		{
			new HotfixType
			{
				name = hotfixTypeFullName,
				methods = new List<HotfixMethod>(methods)
			}
		};
		RuntimeApi.HotfixAssembly(targetAssemblyName, assemblyBytes, types);
	}

	public static void ApplyHotfixFromResolvedPackage()
	{
		if (!TryResolveHotfixPackage(out var manifestXml, out var assemblyBytesProvider))
		{
			MJLog.LogError("{0} 未找到热更包 {1}。Editor 请先生成或拷贝到: {2}\n真机可写: {3}\n包内: {4}", "[hotfix日志]", "hotfix_manifest.xml", HybridCLRHotfixPaths.GetEditorDevHotfixRoot(), Path.GetDirectoryName(HybridCLRHotfixPaths.WritableOverrideManifestPath()), Path.GetDirectoryName(HybridCLRHotfixPaths.BundledManifestPath()));
		}
		else
		{
			RuntimeApi.HotfixAssemblies(HotfixManifest.LoadFrom(manifestXml, assemblyBytesProvider));
		}
	}

	public static void ApplyHotfixFromPackageDirectory(string packageDirectory)
	{
		if (string.IsNullOrEmpty(packageDirectory))
		{
			MJLog.LogError("{0} 热更包目录为空", "[hotfix日志]");
			return;
		}
		if (!Directory.Exists(packageDirectory))
		{
			MJLog.LogError("{0} 热更包目录不存在: {1}", "[hotfix日志]", packageDirectory);
			return;
		}
		string text = Path.Combine(packageDirectory, "hotfix_manifest.xml");
		if (!File.Exists(text))
		{
			MJLog.LogError("{0} 未找到 manifest: {1}", "[hotfix日志]", text);
			return;
		}
		string manifestXmlStr;
		try
		{
			manifestXmlStr = File.ReadAllText(text);
		}
		catch (Exception ex)
		{
			MJLog.LogError("{0} 读取 manifest 失败: {1}", "[hotfix日志]", ex.Message);
			return;
		}
		Func<string, byte[]> assemblyBytesProvider = CreateAssemblyBytesProviderFromPackageDir(packageDirectory);
		RuntimeApi.HotfixAssemblies(HotfixManifest.LoadFrom(manifestXmlStr, assemblyBytesProvider));
	}
}
