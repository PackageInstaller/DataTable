namespace VGame.Battle.Model
{
	public static class BattleRecordPersistent
	{
		public const string BytesExtension = ".bytes";

		public static bool AutoSave;

		private static readonly List<string> s_cycleCache = new List<string>();

		private static int s_cycleIndex = -1;

		public static string RootPath => ZString.Concat((string)(Application.persistentDataPath), (string)("/BattleRecord/"));

		public static bool SupportsFileDialog
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0037;
				IL_0037:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				TraceRt.E0((384345487));
				goto IL_0037;
			}
		}

		public static string GetBytesPath(string fileName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ZString.Concat((string)(BattleRecordPersistent.RootPath), (string)(fileName), (string)(".bytes"));
			}
			TraceRt.E0((101648493));
			goto IL_0020;
		}

		[LogTrackIgnore]
		public static bool Exists(string fileName)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return File.Exists(BattleRecordPersistent.GetBytesPath((string)(fileName)));
				}
				num = ((!string.IsNullOrEmpty(fileName)) ? 2 : 0);
			}
		}

		[LogTrackIgnore]
		public static void Save(BattleRecord record, string fileName)
		{
			if (record == null)
			{
				return;
			}
			switch (0)
			{
			}
			if (string.IsNullOrEmpty(fileName))
			{
				return;
			}
			try
			{
				string path = default;
								goto __obf_state_2465_default;
				__obf_state_2465_0:
					Directory.CreateDirectory(path);
					goto IL_004f;
				__obf_state_2465_default:
					path = BattleRecordPersistent.RootPath;
					if (!Directory.Exists(path))
					{
						goto __obf_state_2465_0;
					}
					goto IL_004f;
				__obf_state_2465_2:
					{
						byte[] array = MemoryPackSerializeHelper.SerializeToBytes((BattleRecord)(record), (((byte)(1))) != 0);
						BattleRecordPersistent.WriteAtomically((string)(BattleRecordPersistent.GetBytesPath((string)(fileName))), (array));
						return;
					}
				IL_004f:
					goto __obf_state_2465_2;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Log.Error((Exception)(ex));
			}
		}

		[LogTrackIgnore]
		public static BattleRecord LoadData(string fileName)
		{
			byte[] array = default;
			string path = default;
						goto __obf_state_2466_default;
			__obf_state_2466_1:
				if (array.Length != 0)
				{
					goto __obf_state_2466_0;
				}
				goto IL_0046;
			__obf_state_2466_default:
				if (string.IsNullOrEmpty(fileName))
				{
					return null;
				}
				goto __obf_state_2466_3;
			__obf_state_2466_3:
				path = BattleRecordPersistent.GetBytesPath((string)(fileName));
				if (!File.Exists(path))
				{
					return null;
				}
				goto __obf_state_2466_4;
			__obf_state_2466_4:
				array = File.ReadAllBytes(path);
				if (array != null)
				{
					goto __obf_state_2466_1;
				}
				goto IL_0046;
			__obf_state_2466_0:
				{
					return MemoryPackSerializeHelper.DeserializeFromBytes<BattleRecord>((array), (((byte)(1))) != 0);
				}
			IL_0046:
				return null;


		}

		[LogTrackIgnore]
		public static void GetAllFiles(List<string> ret)
		{
			int num = 0;
			string path = default;
			string fileNameWithoutExtension = default;
			while (true)
			{
				switch (num)
				{
				default:
					ret.Clear();
					path = BattleRecordPersistent.RootPath;
					if (!Directory.Exists(path))
					{
						return;
					}
					break;
				case 1:
				{
					using IEnumerator<string> enumerator = Directory.EnumerateFiles(path, ZString.Concat((string)("*"), (string)(".bytes"))).GetEnumerator();
					while (true)
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 1:
								ret.Add(fileNameWithoutExtension);
								break;
							default:
								fileNameWithoutExtension = Path.GetFileNameWithoutExtension(enumerator.Current);
								if (!string.IsNullOrEmpty(fileNameWithoutExtension))
								{
									num = 1;
									continue;
								}
								break;
							}
							break;
						}
					}
				}
				}
				num = 1;
			}
		}

		private static void WriteAtomically(string path, byte[] data)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				string text = ZString.Concat((string)(path), (string)(".tmp"));
				using (FileStream fileStream = new FileStream(text, (FileMode)2, (FileAccess)2, (FileShare)ExprUtility.Multiply((-1691519837), (0))))
				{
					switch (0)
					{
					default:
						fileStream.Write(data, 0, data.Length);
						fileStream.Flush();
						break;
					}
				}
				switch (0)
				{
				}
				if (File.Exists(path))
				{
					try
					{
						switch (0)
						{
						default:
							File.Replace(text, path, null);
							break;
						}
						return;
					}
					catch (Exception)
					{
						switch (0)
						{
						default:
							File.Delete(path);
							File.Move(text, path);
							break;
						}
						return;
					}
				}
				switch (0)
				{
				}
				File.Move(text, path);
				return;
			}
			}
			TraceRt.E0((262648551));
			goto IL_002f;
		}

		[LogTrackIgnore]
		public static bool GetNextFile(out string fileName)
		{
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((s_cycleCache.Count == 0) ? 5 : 1);
					break;
				case 4:
					BattleRecordPersistent.GetAllFiles((List<string>)(s_cycleCache));
					s_cycleIndex = -1;
					goto IL_014b;
				case 3:
					if (s_cycleIndex + ExprUtility.Xor((-2097817526), (-2097817525)) >= s_cycleCache.Count)
					{
						goto IL_00b8;
					}
					goto IL_014b;
				case 6:
					s_cycleIndex = 0;
					goto IL_00ce;
				case 1:
					s_cycleIndex = ExprUtility.Add((s_cycleIndex), (1));
					if (s_cycleIndex >= s_cycleCache.Count)
					{
						num = 6;
						break;
					}
					goto IL_00ce;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					fileName = null;
					if (s_cycleIndex >= 0)
					{
						num = 3;
						break;
					}
					goto IL_00b8;
				case 2:
					{
						fileName = s_cycleCache[s_cycleIndex];
						return (byte)(1) != 0;
					}
					IL_014b:
					num = 0;
					break;
					IL_00ce:
					num = 2;
					break;
					IL_00b8:
					num = 4;
					break;
				}
			}
		}

		[LogTrackIgnore]
		public static bool TryPickFileByDialog(out string fileName)
		{
			fileName = null;
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}
	}
}
