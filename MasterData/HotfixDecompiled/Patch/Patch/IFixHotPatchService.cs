namespace Patch
{
	public static class IFixHotPatchService
	{
		public class LoadedState
		{
			public string Sha1;

			public string Source;

			public long Size;

			public DateTime LoadTime;
		}

		public const string PatchFileExtension = ".patch.bytes";

		public const string PatchIFixDir = "IFix";

		private static readonly Dictionary<string, LoadedState> s_LoadedMap = new Dictionary<string, LoadedState>(StringComparer.OrdinalIgnoreCase);

		public static string GetPatchFileName(string assembly, string ver)
		{
			if (WrappersManagerImpl.IsPatched(194))
			{
				return WrappersManagerImpl.GetPatch(194).__Gen_Wrap_2(assembly, ver);
			}
			if (!string.IsNullOrEmpty(ver))
			{
				return assembly + "_" + ver + ".patch.bytes";
			}
			return assembly + ".patch.bytes";
		}

		public static bool IsLoaded(string assembly)
		{
			if (WrappersManagerImpl.IsPatched(195))
			{
				return WrappersManagerImpl.GetPatch(195).__Gen_Wrap_14(assembly);
			}
			return s_LoadedMap.ContainsKey(assembly);
		}

		public static string GetLoadedSha1(string assembly)
		{
			if (WrappersManagerImpl.IsPatched(196))
			{
				return WrappersManagerImpl.GetPatch(196).__Gen_Wrap_8(assembly);
			}
			if (!s_LoadedMap.TryGetValue(assembly, out var value))
			{
				return null;
			}
			return value.Sha1;
		}

		public static bool ApplyPatchFromFile(string path)
		{
			if (WrappersManagerImpl.IsPatched(197))
			{
				return WrappersManagerImpl.GetPatch(197).__Gen_Wrap_14(path);
			}
			if (string.IsNullOrEmpty(path) || !File.Exists(path))
			{
				return false;
			}
			try
			{
				byte[] array = File.ReadAllBytes(path);
				if (array.Length == 0)
				{
					PatchLog.Warning("[IFixHotPatchService] Persistent EMPTY: " + path);
					return false;
				}
				return ApplyBytesInternal(Path.GetFileName(path), array, "Persistent:" + path);
			}
			catch (Exception arg)
			{
				PatchLog.Error($"[IFixHotPatchService] ApplyPatchFromFile 异常: {arg}");
				MarkInvalid(path);
				return false;
			}
		}

		public static bool ApplyPatchFromHotUpdate(string assembly, string patchVer)
		{
			if (WrappersManagerImpl.IsPatched(201))
			{
				return WrappersManagerImpl.GetPatch(201).__Gen_Wrap_5(assembly, patchVer);
			}
			if (string.IsNullOrEmpty(assembly))
			{
				PatchLog.Warning("[IFixHotPatchService] ApplyPatchFromHotUpdate: assembly 为空");
				return false;
			}
			byte[] array = null;
			string patchFileName = GetPatchFileName(assembly, patchVer);
			string text = "IFix/" + patchFileName;
			try
			{
				if (!PatchPathLayout.FileExists(text))
				{
					return false;
				}
				array = PatchPathLayout.ReadBytes(text);
				if (array == null || array.Length == 0)
				{
					PatchLog.Warning("[IFixHotPatchService] HotUpdate patch 为空或读取失败: " + text);
					return false;
				}
				return ApplyBytesInternal(assembly, array, "HotUpdate:" + text);
			}
			catch (Exception arg)
			{
				PatchLog.Error($"[IFixHotPatchService] ApplyPatchFromHotUpdate ReadBytes 异常 asm={assembly} rel={text}: {arg}");
				return false;
			}
		}

		public static bool Unload(string assemblyName)
		{
			if (WrappersManagerImpl.IsPatched(206))
			{
				return WrappersManagerImpl.GetPatch(206).__Gen_Wrap_14(assemblyName);
			}
			if (string.IsNullOrEmpty(assemblyName))
			{
				return false;
			}
			try
			{
				Assembly assembly = FindAssemblyByName(assemblyName);
				if (assembly == null)
				{
					PatchLog.Warning("[IFixHotPatchService] Unload: 未找到程序集 " + assemblyName);
					return false;
				}
				IFix.Core.PatchManager.Unload(assembly);
				s_LoadedMap.Remove(assemblyName);
				return true;
			}
			catch (Exception arg)
			{
				PatchLog.Error($"[IFixHotPatchService] Unload 异常 ({assemblyName}): {arg}");
				return false;
			}
		}

		private static bool ApplyBytesInternal(string assembly, byte[] bytes, string sourceDesc)
		{
			if (WrappersManagerImpl.IsPatched(198))
			{
				return WrappersManagerImpl.GetPatch(198).__Gen_Wrap_51(assembly, bytes, sourceDesc);
			}
			string text = ComputeSha1(bytes);
			if (s_LoadedMap.TryGetValue(assembly, out var value) && string.Equals(value.Sha1, text, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			try
			{
				using (MemoryStream stream = new MemoryStream(bytes))
				{
					IFix.Core.PatchManager.Load(stream);
				}
				s_LoadedMap[assembly] = new LoadedState
				{
					Sha1 = text,
					Source = sourceDesc,
					Size = bytes.Length,
					LoadTime = DateTime.Now
				};
				return true;
			}
			catch (Exception arg)
			{
				PatchLog.Error($"[IFixHotPatchService] PatchManager.Load 失败 asm={assembly} source={sourceDesc} error={arg}");
				return false;
			}
		}

		private static string ComputeSha1(byte[] bytes)
		{
			if (WrappersManagerImpl.IsPatched(199))
			{
				return WrappersManagerImpl.GetPatch(199).__Gen_Wrap_8(bytes);
			}
			try
			{
				using SHA1 sHA = SHA1.Create();
				return BitConverter.ToString(sHA.ComputeHash(bytes)).Replace("-", "").ToLowerInvariant();
			}
			catch
			{
				return string.Empty;
			}
		}

		private static void MarkInvalid(string filePath)
		{
			if (WrappersManagerImpl.IsPatched(200))
			{
				WrappersManagerImpl.GetPatch(200).__Gen_Wrap_4(filePath);
				return;
			}
			try
			{
				string text = filePath + ".invalid";
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(filePath, text);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[IFixHotPatchService] 改名失败: " + ex.Message);
			}
		}

		private static Assembly FindAssemblyByName(string assemblyName)
		{
			if (WrappersManagerImpl.IsPatched(207))
			{
				return WrappersManagerImpl.GetPatch(207).__Gen_Wrap_57(assemblyName);
			}
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				if (string.Equals(assembly.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase))
				{
					return assembly;
				}
			}
			return null;
		}
	}
}
