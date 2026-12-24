namespace Patch
{
	public static class HDiffPatchNative
	{
		public class PatchResult
		{
			public bool success;

			public string patchedFile;

			public string errorMessage;
		}

		public static bool EnableNativeWindows = false;

		public static bool EnableNativeAndroid = false;

		public static bool EnableNativeIOS = false;

		public static bool EnableNativeEditor = true;

		private const uint kChecksumNewData = 1u;

		private const string DLL_NAME_ANDROID = "hpatchz";

		public static bool IsNativeAvailable
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(177))
				{
					return WrappersManagerImpl.GetPatch(177).__Gen_Wrap_34();
				}
				return EnableNativeAndroid;
			}
		}

		[DllImport("hpatchz", CallingConvention = CallingConvention.Cdecl, EntryPoint = "hpatchz")]
		private static extern int hpatchz_native(string oldFileName, string diffFileName, string outNewFileName, long cacheMemory, UIntPtr threadNum, uint isChecksumNewData);

		public static bool Patch(string oldFile, string diffFile, string outNewFile, int cacheMemoryMB = 8, int threadNum = 1)
		{
			if (WrappersManagerImpl.IsPatched(17))
			{
				return WrappersManagerImpl.GetPatch(17).__Gen_Wrap_7(oldFile, diffFile, outNewFile, cacheMemoryMB, threadNum);
			}
			if (string.IsNullOrEmpty(oldFile) || string.IsNullOrEmpty(diffFile) || string.IsNullOrEmpty(outNewFile))
			{
				PatchLog.Error("[HDiffPatchNative] Patch 参数为空");
				return false;
			}
			if (!File.Exists(oldFile))
			{
				PatchLog.Error("[HDiffPatchNative] 旧文件不存在: " + oldFile);
				return false;
			}
			if (!File.Exists(diffFile))
			{
				PatchLog.Error("[HDiffPatchNative] Diff文件不存在: " + diffFile);
				return false;
			}
			string directoryName = Path.GetDirectoryName(outNewFile);
			if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			if (File.Exists(outNewFile))
			{
				File.Delete(outNewFile);
			}
			PatchLog.Info("[HDiffPatchNative] Patch: old=" + Path.GetFileName(oldFile) + " diff=" + Path.GetFileName(diffFile) + " out=" + Path.GetFileName(outNewFile));
			if (EnableNativeAndroid)
			{
				return PatchNative(oldFile, diffFile, outNewFile, cacheMemoryMB, threadNum);
			}
			return PatchCommandLine(oldFile, diffFile, outNewFile, cacheMemoryMB, threadNum);
		}

		public static bool VerifyPatchResult(string patchedFile, string expectedHash, long expectedSize = -1L)
		{
			if (WrappersManagerImpl.IsPatched(21))
			{
				return WrappersManagerImpl.GetPatch(21).__Gen_Wrap_9(patchedFile, expectedHash, expectedSize);
			}
			if (!File.Exists(patchedFile))
			{
				PatchLog.Error("[HDiffPatchNative] 还原文件不存在: " + patchedFile);
				return false;
			}
			if (expectedSize >= 0)
			{
				long length = new FileInfo(patchedFile).Length;
				if (length != expectedSize)
				{
					PatchLog.Error($"[HDiffPatchNative] 文件大小不匹配: expected={expectedSize}, actual={length}");
					return false;
				}
			}
			if (!string.IsNullOrEmpty(expectedHash))
			{
				string text = ComputeMD5(patchedFile);
				if (!string.Equals(text, expectedHash, StringComparison.OrdinalIgnoreCase))
				{
					PatchLog.Error("[HDiffPatchNative] 文件哈希不匹配:\n  expected=" + expectedHash + "\n  actual  =" + text);
					return false;
				}
				PatchLog.Info("[HDiffPatchNative] 哈希校验通过: " + text);
			}
			return true;
		}

		public static PatchResult PatchAndVerify(string oldFile, string diffFile, string expectedHash, long expectedSize, int cacheMemoryMB = 8, int threadNum = 1)
		{
			if (WrappersManagerImpl.IsPatched(178))
			{
				return WrappersManagerImpl.GetPatch(178).__Gen_Wrap_52(oldFile, diffFile, expectedHash, expectedSize, cacheMemoryMB, threadNum);
			}
			PatchResult patchResult = new PatchResult();
			string text = oldFile + ".tmp";
			try
			{
				if (!Patch(oldFile, diffFile, text, cacheMemoryMB, threadNum))
				{
					patchResult.success = false;
					patchResult.errorMessage = "Patch 执行失败";
					SafeDeleteFile(text);
					return patchResult;
				}
				if (!VerifyPatchResult(text, expectedHash, expectedSize))
				{
					patchResult.success = false;
					patchResult.errorMessage = "Patch 还原文件校验失败 (hash或size不匹配)";
					SafeDeleteFile(text);
					return patchResult;
				}
				File.Copy(text, oldFile, overwrite: true);
				SafeDeleteFile(text);
				patchResult.success = true;
				patchResult.patchedFile = oldFile;
				PatchLog.Info("[HDiffPatchNative] Patch+Verify 成功: " + Path.GetFileName(oldFile));
			}
			catch (Exception ex)
			{
				patchResult.success = false;
				patchResult.errorMessage = "PatchAndVerify 异常: " + ex.Message;
				SafeDeleteFile(text);
				PatchLog.Error("[HDiffPatchNative] " + patchResult.errorMessage);
			}
			return patchResult;
		}

		private static bool PatchNative(string oldFile, string diffFile, string outNewFile, int cacheMemoryMB, int threadNum)
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				return WrappersManagerImpl.GetPatch(18).__Gen_Wrap_7(oldFile, diffFile, outNewFile, cacheMemoryMB, threadNum);
			}
			try
			{
				long cacheMemory = (long)cacheMemoryMB * 1024L * 1024;
				UIntPtr threadNum2 = (UIntPtr)(ulong)Math.Max(1, Math.Min(threadNum, 5));
				int num = hpatchz_native(oldFile, diffFile, outNewFile, cacheMemory, threadNum2, 1u);
				if (num != 0)
				{
					PatchLog.Error($"[HDiffPatchNative] hpatchz 返回错误码: {num}");
					return false;
				}
				if (!File.Exists(outNewFile))
				{
					PatchLog.Error("[HDiffPatchNative] hpatchz 执行成功但输出文件不存在");
					return false;
				}
				return true;
			}
			catch (DllNotFoundException ex)
			{
				PatchLog.Error("[HDiffPatchNative] 原生库未找到: " + ex.Message);
				return false;
			}
			catch (EntryPointNotFoundException ex2)
			{
				PatchLog.Error("[HDiffPatchNative] 函数入口未找到: " + ex2.Message);
				return false;
			}
			catch (Exception ex3)
			{
				PatchLog.Error("[HDiffPatchNative] P/Invoke 调用异常: " + ex3.Message);
				return false;
			}
		}

		private static bool PatchEditorDll(string oldFile, string diffFile, string outNewFile, int cacheMemoryMB, int threadNum)
		{
			if (WrappersManagerImpl.IsPatched(180))
			{
				return WrappersManagerImpl.GetPatch(180).__Gen_Wrap_7(oldFile, diffFile, outNewFile, cacheMemoryMB, threadNum);
			}
			return false;
		}

		private static bool PatchCommandLine(string oldFile, string diffFile, string outNewFile, int cacheMemoryMB, int threadNum)
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				return WrappersManagerImpl.GetPatch(19).__Gen_Wrap_7(oldFile, diffFile, outNewFile, cacheMemoryMB, threadNum);
			}
			string text = FindCommandLineTool("hpatchz");
			if (string.IsNullOrEmpty(text))
			{
				PatchLog.Error("[HDiffPatchNative] 未找到 hpatchz 命令行工具");
				return false;
			}
			try
			{
				string text2 = $"-s-{cacheMemoryMB}m";
				string arguments = text2 + " \"" + oldFile + "\" \"" + diffFile + "\" \"" + outNewFile + "\"";
				using (Process process = Process.Start(new ProcessStartInfo
				{
					FileName = text,
					Arguments = arguments,
					UseShellExecute = false,
					CreateNoWindow = true,
					RedirectStandardOutput = true,
					RedirectStandardError = true
				}))
				{
					string arg = process.StandardError.ReadToEnd();
					process.WaitForExit();
					if (process.ExitCode != 0)
					{
						PatchLog.Error($"[hpatchz] 退出码: {process.ExitCode}, 错误: {arg}");
						return false;
					}
				}
				return File.Exists(outNewFile);
			}
			catch (Exception ex)
			{
				PatchLog.Error("[hpatchz] 执行异常: " + ex.Message);
				return false;
			}
		}

		public static string ComputeMD5(string filePath)
		{
			if (WrappersManagerImpl.IsPatched(22))
			{
				return WrappersManagerImpl.GetPatch(22).__Gen_Wrap_8(filePath);
			}
			using MD5 mD = MD5.Create();
			using FileStream inputStream = File.OpenRead(filePath);
			return BitConverter.ToString(mD.ComputeHash(inputStream)).Replace("-", "").ToLowerInvariant();
		}

		private static void SafeDeleteFile(string filePath)
		{
			if (WrappersManagerImpl.IsPatched(179))
			{
				WrappersManagerImpl.GetPatch(179).__Gen_Wrap_4(filePath);
				return;
			}
			try
			{
				if (File.Exists(filePath))
				{
					File.Delete(filePath);
				}
			}
			catch
			{
			}
		}

		private static string FindCommandLineTool(string toolName)
		{
			if (WrappersManagerImpl.IsPatched(20))
			{
				return WrappersManagerImpl.GetPatch(20).__Gen_Wrap_8(toolName);
			}
			string text = Path.Combine(Application.streamingAssetsPath, "HDiffPatchTools", toolName);
			if (File.Exists(text))
			{
				return text;
			}
			try
			{
				string text2 = Directory.GetParent(Application.dataPath)?.FullName;
				if (!string.IsNullOrEmpty(text2))
				{
					string text3 = Path.Combine(text2, toolName);
					if (File.Exists(text3))
					{
						return text3;
					}
					string text4 = Path.Combine(text2, "HDiffPatchTools", toolName);
					if (File.Exists(text4))
					{
						return text4;
					}
				}
			}
			catch
			{
			}
			string environmentVariable = Environment.GetEnvironmentVariable("PATH");
			if (!string.IsNullOrEmpty(environmentVariable))
			{
				string[] array = environmentVariable.Split(Path.PathSeparator);
				foreach (string path in array)
				{
					try
					{
						string text5 = Path.Combine(path, toolName);
						if (File.Exists(text5))
						{
							return text5;
						}
					}
					catch
					{
					}
				}
			}
			return null;
		}
	}
}
