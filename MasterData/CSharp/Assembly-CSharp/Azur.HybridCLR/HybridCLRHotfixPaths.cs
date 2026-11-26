using System;
using System.IO;
using UnityEngine;

namespace Azur.HybridCLR;

public static class HybridCLRHotfixPaths
{
	public const string ManifestFileName = "hotfix_manifest.xml";

	public const string EditorDevPackageFolderUnderWorkspace = "MyFolder/hotfix";

	public const string DefaultPatchDllFileName = "Hotfix.dll";

	public static string GetHotfixDllRelativeDirMobile()
	{
		return AssemblyHotfixUtil.Path.HotfixDllPath.Replace('/', Path.DirectorySeparatorChar);
	}

	public static string GetHotfixDllRelativeDirPC()
	{
		return AssemblyHotfixUtil.Path.HotfixDllPathPC.Replace('/', Path.DirectorySeparatorChar);
	}

	public static string GetHotfixDllRelativeDir()
	{
		return GetHotfixDllRelativeDirMobile();
	}

	public static string GetWritableHotfixRelativeDirForRuntime()
	{
		return GetHotfixDllRelativeDirPC();
	}

	public static string GetEditorDevHotfixRoot()
	{
		string text = "MyFolder/hotfix".Replace('/', Path.DirectorySeparatorChar);
		string text2 = Directory.GetParent(Application.dataPath)?.FullName;
		if (string.IsNullOrEmpty(text2))
		{
			return Path.GetFullPath(Path.Combine(Application.dataPath, "..", text));
		}
		if (string.Equals(new DirectoryInfo(text2).Name, "Client", StringComparison.OrdinalIgnoreCase))
		{
			string text3 = Directory.GetParent(text2)?.FullName;
			if (!string.IsNullOrEmpty(text3))
			{
				return Path.Combine(text3, text);
			}
		}
		return Path.Combine(text2, text);
	}

	public static string GetEditorDevManifestPath()
	{
		return Path.Combine(GetEditorDevHotfixRoot(), "hotfix_manifest.xml");
	}

	public static string EditorDevPatchDllPath(string dllFileName)
	{
		NormalizeDllFileName(ref dllFileName);
		return Path.Combine(GetEditorDevHotfixRoot(), dllFileName);
	}

	public static string WritableOverridePatchDllPath(string dllFileName)
	{
		NormalizeDllFileName(ref dllFileName);
		return Path.Combine(Application.persistentDataPath, GetWritableHotfixRelativeDirForRuntime(), dllFileName);
	}

	public static string BundledPatchDllPath(string dllFileName)
	{
		NormalizeDllFileName(ref dllFileName);
		return Path.Combine(Application.streamingAssetsPath, GetHotfixDllRelativeDir(), dllFileName);
	}

	public static string WritableOverrideManifestPath()
	{
		return Path.Combine(Application.persistentDataPath, GetWritableHotfixRelativeDirForRuntime(), "hotfix_manifest.xml");
	}

	public static string BundledManifestPath()
	{
		return Path.Combine(Application.streamingAssetsPath, GetHotfixDllRelativeDir(), "hotfix_manifest.xml");
	}

	public static void NormalizeDllFileName(ref string dllFileName)
	{
		if (string.IsNullOrEmpty(dllFileName))
		{
			throw new ArgumentException("dllFileName 不能为空", "dllFileName");
		}
		if (!dllFileName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
		{
			dllFileName += ".dll";
		}
	}

	public static string AssemblyNameToDllFileName(string assemblyName)
	{
		if (string.IsNullOrEmpty(assemblyName))
		{
			throw new ArgumentException("程序集名不能为空", "assemblyName");
		}
		if (!assemblyName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
		{
			return assemblyName + ".dll";
		}
		return assemblyName;
	}
}
