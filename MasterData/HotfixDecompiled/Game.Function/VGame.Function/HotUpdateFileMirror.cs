namespace VGame.Function
{
	public static class HotUpdateFileMirror
	{
		private const string EngConfigRelativePath = "EngConfig.csv";

		public unsafe static void MirrorEngConfig()
		{
			string text = null;
			try
			{
				byte[] array = default;
				string directoryName = default;
								goto __obf_state_182_default;
				__obf_state_182_0:
					if (array.Length == 0)
					{
						goto IL_0036;
					}
					goto __obf_state_182_2;
				__obf_state_182_5:
					if (!File.Exists(text))
					{
						return;
					}
					goto __obf_state_182_4;
				__obf_state_182_6:
					directoryName = Path.GetDirectoryName(text);
					if (!string.IsNullOrEmpty(directoryName))
					{
						goto __obf_state_182_1;
					}
					goto IL_00dc;
				__obf_state_182_default:
					text = Path.Combine(PatchPathLayout.Root, "EngConfig.csv");
					if (PatchPathLayout.TryReadHotUpdateBytes((string)("EngConfig.csv"), out *(byte[]*)((UIntPtr)(&array))) && array != null)
					{
						goto __obf_state_182_0;
					}
					goto IL_0036;
				__obf_state_182_1:
					if (!Directory.Exists(directoryName))
					{
						goto __obf_state_182_7;
					}
					goto IL_00dc;
				__obf_state_182_4:
					File.Delete(text);
					PatchLog.Info((ZString.Format((string)("[HotUpdateFileMirror] 热更层无 {0}，已删除旧镜像: {1}"), (string)("EngConfig.csv"), (string)(text))));
					return;
				__obf_state_182_2:
					if (HotUpdateFileMirror.IsSameContent((string)(text), (array)))
					{
						return;
					}
					goto __obf_state_182_6;
				__obf_state_182_7:
					Directory.CreateDirectory(directoryName);
					goto IL_00dc;
				__obf_state_182_3:
					{
						File.WriteAllBytes(text, array);
						PatchLog.Info((ZString.Format((string)("[HotUpdateFileMirror] 已同步 {0} -> {1} ({2} bytes)"), (string)("EngConfig.csv"), (string)(text), (array.Length))));
						return;
					}
				IL_00dc:
					goto __obf_state_182_3;
				IL_0036:
					goto __obf_state_182_5;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				PatchLog.Warning((ZString.Format((string)("[HotUpdateFileMirror] 同步 {0} 失败 target={1}: {2}"), (string)("EngConfig.csv"), (string)(text), (string)(ex2.Message))));
			}
		}

		private static bool IsSameContent(string path, byte[] bytes)
		{
			try
			{
				int num = 1;
				int num2 = default;
				byte[] array = default;
				while (true)
				{
					switch (num)
					{
					case 3:
						return (byte)(0) != 0;
					case 2:
						num2 += ExprUtility.Xor((-2097817526), (-2097817525));
						goto IL_004f;
					default:
						num = (File.Exists(path) ? 9 : 5);
						break;
					case 9:
						num = ((new FileInfo(path).Length == bytes.Length) ? 7 : 10);
						break;
					case 8:
						num = ((num2 < bytes.Length) ? 0 : 6);
						break;
					case 5:
						return (byte)(0) != 0;
					case 0:
						num = ((array[num2] == bytes[num2]) ? 2 : 3);
						break;
					case 10:
						return (byte)(0) != 0;
					case 4:
						return (byte)(0) != 0;
					case 7:
						array = File.ReadAllBytes(path);
						num = ((array.Length == bytes.Length) ? 11 : 4);
						break;
					case 11:
						num2 = 0;
						goto IL_004f;
					case 6:
						{
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						IL_004f:
						num = 8;
						break;
					}
				}
			}
			catch (Exception)
			{
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
		}
	}
}
