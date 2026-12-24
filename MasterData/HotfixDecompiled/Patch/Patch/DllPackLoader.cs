namespace Patch
{
	public static class DllPackLoader
	{
		private static bool s_initialized;

		private static readonly List<DllPack.Archive> s_layers = new List<DllPack.Archive>();

		private static Dictionary<string, DllPack.Archive> s_lookup;

		public static bool HasUnreadableLayers { get; private set; }

		public static int EntryCount
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(146))
				{
					return WrappersManagerImpl.GetPatch(146).__Gen_Wrap_47();
				}
				EnsureInit();
				if (s_lookup != null)
				{
					return s_lookup.Count;
				}
				return 0;
			}
		}

		public static bool Available
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(163))
				{
					return WrappersManagerImpl.GetPatch(163).__Gen_Wrap_34();
				}
				return EntryCount > 0;
			}
		}

		private static void EnsureInit()
		{
			if (WrappersManagerImpl.IsPatched(147))
			{
				WrappersManagerImpl.GetPatch(147).__Gen_Wrap_17();
			}
			else
			{
				if (s_initialized)
				{
					return;
				}
				s_initialized = true;
				s_layers.Clear();
				s_lookup = new Dictionary<string, DllPack.Archive>(StringComparer.Ordinal);
				HasUnreadableLayers = false;
				List<byte[]> list = new List<byte[]>(DllPack.AllRelativePaths.Length * 3);
				string[] allRelativePaths = DllPack.AllRelativePaths;
				foreach (string text in allRelativePaths)
				{
					try
					{
						List<byte[]> list2 = PatchPathLayout.ReadBytesAllLayers(text);
						if (list2 != null && list2.Count > 0)
						{
							list.AddRange(list2);
						}
					}
					catch (Exception ex)
					{
						PatchLog.Error("[DllPackLoader] 枚举容器层失败 " + text + ": " + ex.Message);
					}
				}
				if (list == null || list.Count == 0)
				{
					PatchLog.Info("[DllPackLoader] 未找到容器文件，全部回落散文件");
					return;
				}
				int num = 0;
				for (int j = 0; j < list.Count; j++)
				{
					DllPack.Archive archive = DllPack.Parse(list[j], $"layer{j}");
					if (archive == null)
					{
						num++;
						continue;
					}
					s_layers.Add(archive);
					foreach (string name in archive.Names)
					{
						if (!s_lookup.ContainsKey(name))
						{
							s_lookup[name] = archive;
						}
					}
				}
				HasUnreadableLayers = s_layers.Count == 0 && num > 0;
				if (HasUnreadableLayers)
				{
					PatchLog.Error($"[DllPackLoader] 发现 {num} 个容器文件但全部无法解开" + $"（密钥来源={DllPackCrypto.KeySource}）。" + "若密钥尚未下发属预期；否则请检查下发的 dllPackKey 是否与本批包一致。");
				}
				else
				{
					PatchLog.Info($"[DllPackLoader] 可用容器层数={s_layers.Count}（解析失败 {num} 层）, " + $"合并后条目数={s_lookup.Count}, 密钥来源={DllPackCrypto.KeySource}");
				}
			}
		}

		public static byte[] Read(string entryName)
		{
			if (WrappersManagerImpl.IsPatched(164))
			{
				return WrappersManagerImpl.GetPatch(164).__Gen_Wrap_30(entryName);
			}
			EnsureInit();
			if (s_lookup == null || s_lookup.Count == 0)
			{
				return null;
			}
			string text = DllPack.NormalizeName(entryName);
			if (!s_lookup.TryGetValue(text, out var value))
			{
				return null;
			}
			byte[] array = value.Read(text);
			if (array == null)
			{
				PatchLog.Error("[DllPackLoader] 条目读取失败，尝试其它层: " + text);
				for (int i = 0; i < s_layers.Count; i++)
				{
					if (s_layers[i] != value && s_layers[i].Contains(text))
					{
						array = s_layers[i].Read(text);
						if (array != null)
						{
							PatchLog.Info($"[DllPackLoader] 已从第 {i} 层恢复条目: {text}");
							return array;
						}
					}
				}
			}
			return array;
		}

		public static bool Contains(string entryName)
		{
			if (WrappersManagerImpl.IsPatched(165))
			{
				return WrappersManagerImpl.GetPatch(165).__Gen_Wrap_14(entryName);
			}
			EnsureInit();
			if (s_lookup != null)
			{
				return s_lookup.ContainsKey(DllPack.NormalizeName(entryName));
			}
			return false;
		}

		public static void Reset()
		{
			if (WrappersManagerImpl.IsPatched(142))
			{
				WrappersManagerImpl.GetPatch(142).__Gen_Wrap_17();
				return;
			}
			s_initialized = false;
			s_layers.Clear();
			s_lookup = null;
			PatchLog.Info("[DllPackLoader] Reset complete");
		}
	}
}
