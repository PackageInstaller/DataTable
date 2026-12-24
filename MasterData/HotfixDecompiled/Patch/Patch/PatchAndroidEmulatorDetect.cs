namespace Patch
{
	public static class PatchAndroidEmulatorDetect
	{
		private static bool? cached;

		private static readonly string[] BuildTokens = new string[23]
		{
			"goldfish", "ranchu", "vbox86", "generic_x86", "android_x86", "sdk_gphone", "google_sdk", "genymotion", "bluestacks", "microvirt",
			"mumu", "nemu", "ldplayer", "leidian", "dnplayer", "ttvm", "droid4x", "windroy", "gameloop", "primeos",
			"qemu", "bst_x86", "sdk_pc_x86"
		};

		private static readonly string[] HardwareNames = new string[11]
		{
			"goldfish", "ranchu", "vbox86", "vbox86p", "nox", "ttvm_x86", "android_x86", "android_x86_64", "mumu", "nemu",
			"bst"
		};

		private static readonly string[] EmulatorFiles = new string[20]
		{
			"/dev/qemu_pipe", "/dev/goldfish_pipe", "/dev/socket/qemud", "/dev/socket/genyd", "/dev/socket/baseband_genyd", "/sys/qemu_trace", "/system/bin/qemu-props", "/system/bin/microvirt-prop", "/system/bin/nox-prop", "/system/bin/ttVM-prop",
			"/system/lib/libc_malloc_debug_qemu.so", "/system/lib/libhoudini.so", "/system/lib64/libhoudini.so", "/system/lib/arm/libhoudini.so", "/system/lib/arm64/libhoudini.so", "/system/lib64/arm64/libhoudini.so", "/system/lib/libndk_translation.so", "/system/lib64/libndk_translation.so", "/system/bin/ldinit", "/system/bin/ldmountsf"
		};

		public static bool Detect()
		{
			if (WrappersManagerImpl.IsPatched(243))
			{
				return WrappersManagerImpl.GetPatch(243).__Gen_Wrap_34();
			}
			if (cached.HasValue)
			{
				return cached.Value;
			}
			string text = FindReason();
			cached = !string.IsNullOrEmpty(text);
			if (cached.Value)
			{
				UnityEngine.Debug.LogError("[IsEmulator] " + text);
			}
			return cached.Value;
		}

		private static string FindReason()
		{
			if (WrappersManagerImpl.IsPatched(244))
			{
				return WrappersManagerImpl.GetPatch(244).__Gen_Wrap_19();
			}
			string text = MatchProcessor(SystemInfo.processorType);
			if (text != null)
			{
				return text;
			}
			string text2 = MatchBuild();
			if (text2 != null)
			{
				return text2;
			}
			string text3 = MatchProperties();
			if (text3 != null)
			{
				return text3;
			}
			string text4 = MatchFiles();
			if (text4 != null)
			{
				return text4;
			}
			return MatchLoadedLibraries();
		}

		private static string MatchProcessor(string processorType)
		{
			if (WrappersManagerImpl.IsPatched(245))
			{
				return WrappersManagerImpl.GetPatch(245).__Gen_Wrap_8(processorType);
			}
			if (string.IsNullOrEmpty(processorType))
			{
				return null;
			}
			string text = processorType.ToLowerInvariant();
			if (text.Contains("x86") || text.Contains("intel") || text.Contains("amd") || text.Contains("goldfish") || text.Contains("ranchu") || text.Contains("qemu"))
			{
				return "processorType=" + processorType;
			}
			return null;
		}

		private static string MatchBuild()
		{
			if (WrappersManagerImpl.IsPatched(246))
			{
				return WrappersManagerImpl.GetPatch(246).__Gen_Wrap_19();
			}
			try
			{
				using AndroidJavaClass build = new AndroidJavaClass("android.os.Build");
				string text = ReadStatic(build, "HARDWARE");
				if (IsHardwareName(text))
				{
					return "Build.HARDWARE=" + text;
				}
				string text2 = FindToken(string.Join(" ", ReadStatic(build, "FINGERPRINT"), ReadStatic(build, "MODEL"), ReadStatic(build, "MANUFACTURER"), ReadStatic(build, "BRAND"), ReadStatic(build, "DEVICE"), ReadStatic(build, "PRODUCT"), ReadStatic(build, "BOARD"), ReadStatic(build, "HOST"), ReadStatic(build, "BOOTLOADER")).ToLowerInvariant(), BuildTokens);
				if (text2 != null)
				{
					return "Build contains " + text2;
				}
				string text3 = MatchAbis(build);
				if (text3 != null)
				{
					return text3;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[IsEmulator] 读取 Build 失败: " + ex.Message);
			}
			return null;
		}

		private static string MatchAbis(AndroidJavaClass build)
		{
			if (WrappersManagerImpl.IsPatched(250))
			{
				return WrappersManagerImpl.GetPatch(250).__Gen_Wrap_8(build);
			}
			string[] array;
			try
			{
				array = build.GetStatic<string[]>("SUPPORTED_ABIS");
			}
			catch (Exception)
			{
				return null;
			}
			if (array == null)
			{
				return null;
			}
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i] ?? string.Empty;
				if (text.IndexOf("x86", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					return "SUPPORTED_ABIS=" + text;
				}
			}
			return null;
		}

		private static string MatchProperties()
		{
			if (WrappersManagerImpl.IsPatched(251))
			{
				return WrappersManagerImpl.GetPatch(251).__Gen_Wrap_19();
			}
			try
			{
				using AndroidJavaClass properties = new AndroidJavaClass("android.os.SystemProperties");
				if (ReadProp(properties, "ro.kernel.qemu") == "1" || ReadProp(properties, "ro.boot.qemu") == "1")
				{
					return "ro.kernel.qemu/ro.boot.qemu=1";
				}
				string text = ReadProp(properties, "ro.hardware");
				if (IsHardwareName(text))
				{
					return "ro.hardware=" + text;
				}
				string text2 = ReadProp(properties, "ro.dalvik.vm.native.bridge").ToLowerInvariant();
				if (text2.Contains("houdini") || text2.Contains("ndk_translation"))
				{
					return "native.bridge=" + text2;
				}
				string text3 = ReadProp(properties, "ro.product.cpu.abilist").ToLowerInvariant();
				if (text3.Contains("x86"))
				{
					return "ro.product.cpu.abilist=" + text3;
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[IsEmulator] 读取系统属性失败: " + ex.Message);
			}
			return null;
		}

		private static string MatchFiles()
		{
			if (WrappersManagerImpl.IsPatched(253))
			{
				return WrappersManagerImpl.GetPatch(253).__Gen_Wrap_19();
			}
			for (int i = 0; i < EmulatorFiles.Length; i++)
			{
				try
				{
					if (File.Exists(EmulatorFiles[i]))
					{
						return "file=" + EmulatorFiles[i];
					}
				}
				catch (Exception)
				{
				}
			}
			return null;
		}

		private static string MatchLoadedLibraries()
		{
			if (WrappersManagerImpl.IsPatched(254))
			{
				return WrappersManagerImpl.GetPatch(254).__Gen_Wrap_19();
			}
			try
			{
				using StreamReader streamReader = new StreamReader("/proc/self/maps");
				string text;
				while ((text = streamReader.ReadLine()) != null)
				{
					if (text.IndexOf("libhoudini", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("libndk_translation", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("vboxsf", StringComparison.OrdinalIgnoreCase) >= 0)
					{
						return "maps=" + text;
					}
				}
			}
			catch (Exception)
			{
			}
			return null;
		}

		private static bool IsHardwareName(string hardware)
		{
			if (WrappersManagerImpl.IsPatched(248))
			{
				return WrappersManagerImpl.GetPatch(248).__Gen_Wrap_14(hardware);
			}
			if (string.IsNullOrEmpty(hardware))
			{
				return false;
			}
			string text = hardware.Trim().ToLowerInvariant();
			for (int i = 0; i < HardwareNames.Length; i++)
			{
				if (text == HardwareNames[i])
				{
					return true;
				}
			}
			return false;
		}

		private static string FindToken(string haystack, string[] tokens)
		{
			if (WrappersManagerImpl.IsPatched(249))
			{
				return WrappersManagerImpl.GetPatch(249).__Gen_Wrap_2(haystack, tokens);
			}
			if (string.IsNullOrEmpty(haystack))
			{
				return null;
			}
			for (int i = 0; i < tokens.Length; i++)
			{
				if (haystack.IndexOf(tokens[i], StringComparison.Ordinal) >= 0)
				{
					return tokens[i];
				}
			}
			return null;
		}

		private static string ReadStatic(AndroidJavaClass build, string field)
		{
			if (WrappersManagerImpl.IsPatched(247))
			{
				return WrappersManagerImpl.GetPatch(247).__Gen_Wrap_2(build, field);
			}
			try
			{
				return build.GetStatic<string>(field) ?? string.Empty;
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}

		private static string ReadProp(AndroidJavaClass properties, string key)
		{
			if (WrappersManagerImpl.IsPatched(252))
			{
				return WrappersManagerImpl.GetPatch(252).__Gen_Wrap_2(properties, key);
			}
			try
			{
				return properties.CallStatic<string>("get", new object[2] { key, "" }) ?? string.Empty;
			}
			catch (Exception)
			{
				return string.Empty;
			}
		}
	}
}
