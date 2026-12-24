namespace VGame.Function
{
	[FriendOf(typeof(LocalStorageComponent))]
	public static class LocalStorageComponentSystem
	{
		[EntitySystem]
		public class VGame_Model_LocalStorageComponent_ResetSystem : ResetSystem<LocalStorageComponent>
		{
			protected override void Reset(LocalStorageComponent self)
			{
				LocalStorageComponentSystem.Reset((LocalStorageComponent)(self));
			}
		}

		[EntitySystem]
		private static void Reset(this LocalStorageComponent self)
		{
		}

		public static string GetStorageRoot(this LocalStorageComponent self)
		{
			return Path.Combine(Application.persistentDataPath, "Storage").Replace((char)(92), (char)47);
		}

		public static ulong GetAccountUid(this LocalStorageComponent self)
		{
			return ((self == null) ? 1 : 0) switch
			{
				1 => (ulong)(0), 
				_ => self.CurrentUid, 
			};
		}

		public static string GetGlobalStorageRoot(this LocalStorageComponent self)
		{
			return ((LocalStorageComponent)(self)).GetStorageRoot();
		}

		public static string GetAccountStorageRoot(this LocalStorageComponent self)
		{
			return ((LocalStorageComponent)(self)).GetAccountStorageRoot((self.CurrentUid));
		}

		public static string GetAccountStorageRoot(this LocalStorageComponent self, ulong userID)
		{
			return Path.Combine(Application.persistentDataPath, "Storage", userID.ToString()).Replace((char)(92), (char)47);
		}

		public static string FormatAccountStorageFolder(this LocalStorageComponent self, string subFolder)
		{
			int num = 1;
			ulong currentUid = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return Path.Combine(Application.persistentDataPath, "Storage", "Local", subFolder);
				case 0:
					return Path.Combine(Application.persistentDataPath, "Storage", currentUid.ToString(), subFolder);
				}
				currentUid = self.CurrentUid;
				num = ((currentUid == 0L) ? 2 : 0);
			}
		}

		public static string FormatAccountStoragePath(this LocalStorageComponent self, string subPath)
		{
			int num = 0;
			ulong currentUid = default;
			while (true)
			{
				switch (num)
				{
				default:
					currentUid = self.CurrentUid;
					num = ((currentUid == 0L) ? 2 : 1);
					break;
				case 2:
					Log.LogError((string)("[Storage] FormatAccountStoragePath 失败, uid==0, 未获取到有效账号"));
					return null;
				case 1:
					return Path.Combine(Application.persistentDataPath, "Storage", currentUid.ToString(), subPath);
				}
			}
		}

		public static string FormatDungeonRecordRoot(this LocalStorageComponent self)
		{
			return ((LocalStorageComponent)(self)).FormatAccountStorageFolder((string)("BattleRecords"));
		}

		public static string FormatDungeonRecordPath(this LocalStorageComponent self, int dungeonType, int dungeonID, bool appendTime)
		{
			int num = 0;
			string text2 = default;
			ulong currentUid = default;
			string path = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					text2 = currentUid.ToString();
					goto IL_0070;
				case 4:
					path = ZString.Format((string)("{0}_{1}_{2}_{3}.rd"), (string)("record"), (string)(text2), (dungeonType), (dungeonID));
					goto IL_0028;
				case 5:
					currentUid = self.CurrentUid;
					text2 = "Local";
					if (currentUid != 0L)
					{
						num = 2;
						break;
					}
					goto IL_0070;
				default:
					text = ((LocalStorageComponent)(self)).FormatDungeonRecordRoot();
					if (!string.IsNullOrEmpty(text))
					{
						num = 5;
						break;
					}
					return null;
				case 3:
					path = ZString.Format((string)("{0}_{1}_{2}_{3}_{4}.rd"), (string)("record"), (string)(text2), (dungeonType), (dungeonID), (string)(DateTime.Now.ToString("yyyyMMdd_HHmmss")));
					goto IL_0028;
				case 1:
					{
						return Path.Combine(text, path);
					}
					IL_0028:
					num = 1;
					break;
					IL_0070:
					num = ((!appendTime) ? 4 : 3);
					break;
				}
			}
		}

		public static T LoadAccountFile<T>(this LocalStorageComponent self, string relativePath, bool deleteIfFailed = false)
		{
			string text = ((LocalStorageComponent)(self)).FormatAccountStoragePath((string)(relativePath));
			if (!File.Exists(text))
			{
				Log.LogInfo((string)("[Storage] 无法读取本地缓存文件，路径 {0} 不存在"), (string)(text));
				return default;
			}
			try
			{
				return MemoryPackSerializeHelper.DeserializeFromBytes<T>(File.ReadAllBytes(text), (byte)(1) != 0);
			}
			catch (Exception ex)
			{
				Log.LogError((string)("[Storage] 无法读取本地缓存文件，路径 {0}，操作异常 {1}"), (string)(text), (Exception)(ex));
				if (deleteIfFailed)
				{
					((LocalStorageComponent)(self)).DeleteAccountFile((string)(relativePath));
				}
				return default;
			}
		}

		public static void SaveAccountFile<T>(this LocalStorageComponent self, T data, string relativePath)
		{
			if (data == null)
			{
				Log.LogError((string)("[Storage] 无法保存本地缓存文件，数据为空"));
				return;
			}
			string text = ((LocalStorageComponent)(self)).FormatAccountStoragePath((string)(relativePath));
			string directoryName = Path.GetDirectoryName(text);
			if (string.IsNullOrEmpty(directoryName))
			{
				Log.LogError((string)("[Storage] 无法保存本地缓存文件，路径 {0} 父目录为空"), (string)(text));
				return;
			}
			try
			{
				if (!Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				byte[] bytes = MemoryPackSerializeHelper.SerializeToBytes(data, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
				File.WriteAllBytes(text, bytes);
			}
			catch (Exception ex)
			{
				Log.LogError((string)("[Storage] 无法保存本地缓存文件，路径 {0}，操作异常 {1}"), (string)(text), (Exception)(ex));
			}
		}

		public static void DeleteAccountFile(this LocalStorageComponent self, string relativePath)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					Log.LogInfo((string)("[Storage] 无法删除本地缓存文件，路径 {0} 不存在"), (string)(text));
					return;
				}
				text = ((LocalStorageComponent)(self)).FormatAccountStoragePath((string)(relativePath));
				if (!File.Exists(text))
				{
					num = 1;
					continue;
				}
				try
				{
					switch (0)
					{
					}
					File.Delete(text);
					return;
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					Log.LogError((string)("[Storage] 无法删除本地缓存文件，路径 {0}，操作异常 {1}"), (string)(text), (Exception)(ex2));
					return;
				}
			}
		}

		public static void DeleteAccountFolder(this LocalStorageComponent self, string relativePath)
		{
			int num = 0;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					text = ((LocalStorageComponent)(self)).FormatAccountStorageFolder((string)(relativePath));
					if (!Directory.Exists(text))
					{
						break;
					}
					try
					{
						switch (0)
						{
						}
						Directory.Delete(text);
						return;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[Storage] 无法删除本地缓存目录，路径 {0}，操作异常 {1}"), (string)(text), (Exception)(ex2));
						return;
					}
				case 1:
					Log.LogInfo((string)("[Storage] 无法删除本地缓存目录，路径 {0} 不存在"), (string)(text));
					return;
				}
				num = 1;
			}
		}

		private static FileStream CreateWalFile(string walPath)
		{
			try
			{
				string directoryName = default;
								goto __obf_state_102_default;
				__obf_state_102_3:
					if (!Directory.Exists(directoryName))
					{
						goto __obf_state_102_1;
					}
					goto IL_0056;
				__obf_state_102_default:
					directoryName = Path.GetDirectoryName(walPath);
					if (!string.IsNullOrEmpty(directoryName))
					{
						goto __obf_state_102_3;
					}
					goto IL_0056;
				__obf_state_102_1:
					Directory.CreateDirectory(directoryName);
					goto IL_0056;
				__obf_state_102_0:
					{
						FileStream fileStream = new FileStream(walPath, (FileMode)2, (FileAccess)2, (FileShare)(0));
						byte[] bytes = BitConverter.GetBytes(DateTime.UtcNow.Ticks);
						fileStream.Write(bytes, 0, 8);
						fileStream.Flush();
						return fileStream;
					}
				IL_0056:
					goto __obf_state_102_0;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.LogError((string)("[Storage] 创建 WAL 文件失败, path={0}, error={1}"), (string)(walPath), (Exception)(ex2));
					return null;
				}
				}
			}
		}

		private unsafe static void AppendWalRecord(FileStream stream, byte opType, string key, LocalStorageUnit unit)
		{
			if (stream == null)
			{
				return;
			}
			try
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 3:
					{
						byte[] array = MemoryPackSerializer.Serialize(in *(LocalStorageUnit?*)((UIntPtr)(&unit)), (MemoryPackSerializerOptions?)(null));
						int value2 = array.Length;
						stream.Write(BitConverter.GetBytes(value2), 0, 4);
						stream.Write(array, 0, array.Length);
						goto IL_0112;
					}
					case 2:
						stream.Write(BitConverter.GetBytes(0), 0, ExprUtility.Add((2018297415), (-2018297411)));
						goto IL_0112;
					default:
					{
						stream.WriteByte(opType);
						byte[] bytes = Encoding.UTF8.GetBytes(key);
						ushort value = (ushort)bytes.Length;
						stream.Write(BitConverter.GetBytes(value), 0, 2);
						stream.Write(bytes, 0, bytes.Length);
						num = ((opType != 0 || unit == null) ? 2 : 3);
						break;
					}
					case 1:
						{
							stream.Flush();
							return;
						}
						IL_0112:
						num = 1;
						break;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] WAL 追加记录失败, op={0}, key={1}, error={2}"), ((opType)), (string)(key), (Exception)(ex2));
			}
		}

		private static bool ReplayWal(string walPath, string datPath, Dictionary<string, LocalStorageUnit> cache)
		{
			int num = 0;
			string key = default;
			LocalStorageUnit localStorageUnit = default;
			int num4 = default;
			byte[] array = default;
			int num2 = default;
			byte b = default;
			long num5 = default;
			ushort num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!File.Exists(walPath))
					{
						break;
					}
					try
					{
						num = 9;
						while (true)
						{
							switch (num)
							{
							case 15:
								cache[key] = localStorageUnit;
								goto IL_0415;
							case 23:
							{
								byte[] array2 = new byte[num4];
								Array.Copy(array, num2, array2, 0, num4);
								localStorageUnit = MemoryPackSerializer.Deserialize<LocalStorageUnit>((array2), (MemoryPackSerializerOptions?)(null));
								if (localStorageUnit != null)
								{
									num = 15;
									break;
								}
								goto IL_0415;
							}
							case 17:
								File.Delete(walPath);
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							case 6:
								num2 = 8;
								goto IL_042d;
							case 3:
								num = ((ExprUtility.Add((num2), (3)) <= array.Length) ? 22 : 14);
								break;
							case 4:
								if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
								{
									num = 21;
									break;
								}
								goto IL_037f;
							case 18:
								num5 = BitConverter.ToInt64(array, 0);
								if (File.Exists(datPath))
								{
									num = 8;
									break;
								}
								goto IL_0232;
							case 0:
								Log.LogError((string)("[Storage] WAL 回放：key 数据不足，停止回放, walPath={0}"), (string)(walPath));
								goto IL_02b7;
							case 20:
								num3 = BitConverter.ToUInt16(array, num2);
								num2 += 2;
								num = ((ExprUtility.Add((num2), (num3)) > array.Length) ? 0 : 5);
								break;
							case 13:
								if (num4 > 0)
								{
									num = 23;
									break;
								}
								goto IL_0415;
							case 11:
								File.Delete(walPath);
								return (byte)(0) != 0;
							case 7:
								if (num2 < array.Length)
								{
									num = 3;
									break;
								}
								goto IL_02b7;
							case 22:
								b = array[num2];
								num2 += ExprUtility.Xor((-2097817526), (-2097817525));
								if (b != 0)
								{
									num = 4;
									break;
								}
								goto IL_037f;
							case 2:
								num = ((ExprUtility.Add((num2), (num4)) <= array.Length) ? 13 : 12);
								break;
							case 14:
								Log.LogError((string)("[Storage] WAL 回放：数据不足，停止回放, walPath={0}, offset={1}"), (string)(walPath), (num2));
								goto IL_02b7;
							case 21:
								Log.LogError((string)("[Storage] WAL 回放：非法 opType={0}，停止回放, walPath={1}, offset={2}"), ((b)), (string)(walPath), (num2));
								goto IL_02b7;
							case 19:
								Log.LogError((string)("[Storage] WAL 回放：unitDataLen 数据不足，停止回放, walPath={0}"), (string)(walPath));
								goto IL_02b7;
							case 12:
								Log.LogError((string)("[Storage] WAL 回放：unitData 数据不足，停止回放, walPath={0}"), (string)(walPath));
								goto IL_02b7;
							default:
								array = File.ReadAllBytes(walPath);
								num = ((array.Length <= 8) ? 11 : 18);
								break;
							case 8:
							{
								long ticks = File.GetLastWriteTimeUtc(datPath).Ticks;
								if (num5 <= ticks)
								{
									num = 17;
									break;
								}
								goto IL_0232;
							}
							case 16:
								cache.Remove(key);
								num2 += num4;
								goto IL_042d;
							case 24:
								num4 = BitConverter.ToInt32(array, num2);
								num2 += ExprUtility.Add((2018297415), (-2018297411));
								num = ((b == 0) ? 2 : 16);
								break;
							case 1:
								num2 += num4;
								goto IL_042d;
							case 5:
								key = Encoding.UTF8.GetString(array, num2, num3);
								num2 += num3;
								num = ((num2 + (4) <= array.Length) ? 24 : 19);
								break;
							case 10:
								{
									return (byte)(1) != 0;
								}
								IL_042d:
								num = 7;
								break;
								IL_02b7:
								num = 10;
								break;
								IL_0232:
								num = 6;
								break;
								IL_037f:
								num = 20;
								break;
								IL_0415:
								num = 1;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							Log.LogError((string)("[Storage] WAL 回放失败, walPath={0}, error={1}"), (string)(walPath), (Exception)(ex2));
							try
							{
								switch (0)
								{
								default:
									File.Delete(walPath);
									break;
								}
							}
							catch
							{
								switch (0)
								{
								case 0:
									break;
								}
							}
							return 0 switch
							{
								_ => (byte)(0) != 0, 
							};
						}
						}
					}
				case 1:
					return (byte)(0) != 0;
				}
				num = 1;
			}
		}

		private static void CloseAndDeleteWal(ref FileStream stream, string walPath)
		{
			try
			{
								goto __obf_state_103_default;
				__obf_state_103_2:
					stream.Close();
					stream = null;
					goto IL_002e;
				__obf_state_103_default:
					if (stream != null)
					{
						goto __obf_state_103_2;
					}
					goto IL_002e;
				__obf_state_103_1:
					{
						if (File.Exists(walPath))
						{
							File.Delete(walPath);
						}
						return;
					}
				IL_002e:
					goto __obf_state_103_1;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] 关闭/删除 WAL 失败, walPath={0}, error={1}"), (string)(walPath), (Exception)(ex2));
				stream = null;
			}
		}

		private static void CheckWalThreshold(LocalStorageComponent self, FileStream stream, bool isGlobal)
		{
			if (stream == null)
			{
				return;
			}
			try
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						((LocalStorageComponent)(self)).FlushGlobalPrefs();
						return;
					case 1:
						((LocalStorageComponent)(self)).FlushAccountPrefs();
						return;
					}
					if (stream.Length < (1024))
					{
						return;
					}
					num = (isGlobal ? 0 : 1);
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] 检查 WAL 阈值异常, isGlobal={0}, error={1}"), ((isGlobal ? ((byte)1) : ((byte)0))) != 0, (Exception)(ex2));
			}
		}

		public static void SetBoolGlobalPref(this LocalStorageComponent self, string key, bool value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetGlobalPref((string)(key), ((value ? ((byte)1) : ((byte)0))) != 0, (string)(tag));
		}

		public static bool GetBoolGlobalPref(this LocalStorageComponent self, string key, bool defaultValue = false)
		{
			return ((LocalStorageComponent)(self)).GetGlobalPref((string)(key), ((defaultValue ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void SetStringGlobalPref(this LocalStorageComponent self, string key, string value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetGlobalPref((string)(key), (string)(value), (string)(tag));
		}

		public static string GetStringGlobalPref(this LocalStorageComponent self, string key, string defaultValue = null)
		{
			return ((LocalStorageComponent)(self)).GetGlobalPref((string)(key), (string)(defaultValue));
		}

		public static void SetIntGlobalPref(this LocalStorageComponent self, string key, int value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetGlobalPref((string)(key), (value), (string)(tag));
		}

		public static int GetIntGlobalPref(this LocalStorageComponent self, string key, int defaultValue = 0)
		{
			return ((LocalStorageComponent)(self)).GetGlobalPref((string)(key), (defaultValue));
		}

		public static void SetLongGlobalPref(this LocalStorageComponent self, string key, long value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetGlobalPref((string)(key), (value), (string)(tag));
		}

		public static long GetLongGlobalPref(this LocalStorageComponent self, string key, long defaultValue = 0L)
		{
			return ((LocalStorageComponent)(self)).GetGlobalPref((string)(key), (defaultValue));
		}

		internal static void SetGlobalPref<T>(this LocalStorageComponent self, string key, T value, string tag = "default")
		{
			if (string.IsNullOrEmpty(key))
			{
				Log.LogError((string)("[Storage] SetGlobalPref key 不能为空"));
				return;
			}
			object obj = (IsFloatRelatedType<T>() ? LocalStorageComponentSystem.ConvertFloatToString((value)) : ((object)value));
			LocalStorageUnit localStorageUnit = new LocalStorageUnit();
			((LocalStorageUnit)(localStorageUnit)).Key = (string)(key);
			((LocalStorageUnit)(localStorageUnit)).Value = (obj);
			((LocalStorageUnit)(localStorageUnit)).Tag = (string)(tag);
			LocalStorageUnit localStorageUnit2 = localStorageUnit;
			self.GlobalPrefsCache[key] = localStorageUnit2;
			self.IsGlobalPrefsDirty = (byte)(1) != 0;
			if (self.GlobalWalStream == null)
			{
				string text = Path.Combine(((LocalStorageComponent)(self)).GetGlobalStorageRoot(), "GlobalPrefs.wal");
				self.GlobalWalStream = LocalStorageComponentSystem.CreateWalFile((string)(text));
			}
			LocalStorageComponentSystem.AppendWalRecord((FileStream)(self.GlobalWalStream), (((byte)ExprUtility.Multiply((-1691519837), (0)))), (string)(key), (LocalStorageUnit)(localStorageUnit2));
			LocalStorageComponentSystem.CheckWalThreshold((LocalStorageComponent)(self), (FileStream)(self.GlobalWalStream), (((byte)(1))) != 0);
		}

		internal static T GetGlobalPref<T>(this LocalStorageComponent self, string key, T defaultValue = default(T))
		{
			if (string.IsNullOrEmpty(key))
			{
				return defaultValue;
			}
			if (self.GlobalPrefsCache != null && self.GlobalPrefsCache.TryGetValue(key, out var value))
			{
				if (IsFloatRelatedType<T>())
				{
					T val = ConvertStringToFloat<T>(((LocalStorageUnit)(value)).Value);
					if (val != null)
					{
						return val;
					}
					return defaultValue;
				}
				object obj = ((LocalStorageUnit)(value)).Value;
				if (obj is T)
				{
					return (T)obj;
				}
				try
				{
					return (T)Convert.ChangeType(((LocalStorageUnit)(value)).Value, typeof(T));
				}
				catch
				{
					return defaultValue;
				}
			}
			return defaultValue;
		}

		public static bool HasGlobalPref(this LocalStorageComponent self, string key)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					return self.GlobalPrefsCache.ContainsKey(key);
				case 2:
					num = ((self.GlobalPrefsCache == null) ? 4 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					num = (string.IsNullOrEmpty(key) ? 1 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				}
			}
		}

		public static void DeleteGlobalPref(this LocalStorageComponent self, string key)
		{
						goto __obf_state_104_default;
			__obf_state_104_5:
				self.GlobalPrefsCache.Remove(key);
				self.IsGlobalPrefsDirty = (byte)(1) != 0;
				if (self.GlobalWalStream == null)
				{
					goto __obf_state_104_4;
				}
				goto IL_00ca;
			__obf_state_104_3:
				if (self.GlobalPrefsCache == null)
				{
					return;
				}
				goto __obf_state_104_2;
			__obf_state_104_default:
				if (!string.IsNullOrEmpty(key))
				{
					goto __obf_state_104_3;
				}
				return;
			__obf_state_104_4:
				{
					string text = Path.Combine(((LocalStorageComponent)(self)).GetGlobalStorageRoot(), "GlobalPrefs.wal");
					self.GlobalWalStream = LocalStorageComponentSystem.CreateWalFile((string)(text));
					goto IL_00ca;
				}
			__obf_state_104_2:
				if (self.GlobalPrefsCache.ContainsKey(key))
				{
					goto __obf_state_104_5;
				}
				return;
			__obf_state_104_1:
				{
					LocalStorageComponentSystem.AppendWalRecord((FileStream)(self.GlobalWalStream), (((byte)(1))), (string)(key), (LocalStorageUnit)(null));
					return;
				}
			IL_00ca:
				goto __obf_state_104_1;


		}

		public static void DeleteGlobalPrefsByTag(this LocalStorageComponent self, string tag)
		{
			int num = 0;
			KeyValuePair<string, LocalStorageUnit> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!string.IsNullOrEmpty(tag))
					{
						num = 2;
						break;
					}
					return;
				case 3:
					if (self.GlobalPrefsCache.Count != 0)
					{
						num = 1;
						break;
					}
					return;
				case 2:
					if (self.GlobalPrefsCache != null)
					{
						num = 3;
						break;
					}
					return;
				case 1:
				{
					List<string> list = new List<string>();
					Dictionary<string, LocalStorageUnit>.Enumerator enumerator = self.GlobalPrefsCache.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00be:
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (((LocalStorageUnit)(current.Value)).Tag == tag)
									{
										num = 0;
										continue;
									}
									break;
								case 0:
									list.Add(current.Key);
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0084;
									}
									num = 1;
									continue;
								}
								goto IL_00be;
								continue;
								end_IL_0084:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 2;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (self.GlobalWalStream == null)
							{
								num = 3;
								break;
							}
							goto IL_0199;
						default:
							if (list.Count != 0)
							{
								num = 1;
								break;
							}
							return;
						case 3:
						{
							string text = Path.Combine(((LocalStorageComponent)(self)).GetGlobalStorageRoot(), "GlobalPrefs.wal");
							self.GlobalWalStream = LocalStorageComponentSystem.CreateWalFile((string)(text));
							goto IL_0199;
						}
						case 0:
							{
								List<string>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0206:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_01b3;
												}
												num = 0;
												continue;
											}
											string current2 = enumerator2.Current;
											self.GlobalPrefsCache.Remove(current2);
											LocalStorageComponentSystem.AppendWalRecord((FileStream)(self.GlobalWalStream), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))), (string)(current2), (LocalStorageUnit)(null));
											goto IL_0206;
											continue;
											end_IL_01b3:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								}
								self.IsGlobalPrefsDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								LocalStorageComponentSystem.CheckWalThreshold((LocalStorageComponent)(self), (FileStream)(self.GlobalWalStream), (((byte)(1))) != 0);
								return;
							}
							IL_0199:
							num = 0;
							break;
						}
					}
				}
				}
			}
		}

		public unsafe static void FlushGlobalPrefs(this LocalStorageComponent self)
		{
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.IsGlobalPrefsDirty)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (self.GlobalWalStream.Length <= 8)
					{
						return;
					}
					break;
				case 0:
					if (self.GlobalWalStream == null)
					{
						return;
					}
					num = 1;
					continue;
				}
				break;
			}
			try
			{
				num = 2;
				string text = default;
								goto __obf_state_105_default;
				__obf_state_105_0:
					Directory.CreateDirectory(text);
					goto IL_0090;
				__obf_state_105_default:
					text = ((LocalStorageComponent)(self)).GetGlobalStorageRoot();
					if (!Directory.Exists(text))
					{
						goto __obf_state_105_0;
					}
					goto IL_0090;
				__obf_state_105_1:
					{
						string path = Path.Combine(text, "GlobalPrefs.dat");
						byte[] bytes = MemoryPackSerializeHelper.SerializeToBytes((Dictionary<string, LocalStorageUnit>)(self.GlobalPrefsCache), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						File.WriteAllBytes(path, bytes);
						string text2 = Path.Combine(text, "GlobalPrefs.wal");
						LocalStorageComponentSystem.CloseAndDeleteWal(ref self.GlobalWalStream, (string)(text2));
						self.IsGlobalPrefsDirty = (byte)(0) != 0;
						return;
					}
				IL_0090:
					goto __obf_state_105_1;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] FlushGlobalPrefs 失败, error={0}"), (Exception)(ex2));
			}
		}

		public static void SetBoolAccountPref(this LocalStorageComponent self, string key, bool value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetAccountPref((string)(key), ((value ? ((byte)1) : ((byte)0))) != 0, (string)(tag));
		}

		public static bool GetBoolAccountPref(this LocalStorageComponent self, string key, bool defaultValue = false)
		{
			return ((LocalStorageComponent)(self)).GetAccountPref((string)(key), ((defaultValue ? ((byte)1) : ((byte)0))) != 0);
		}

		public static void SetStringAccountPref(this LocalStorageComponent self, string key, string value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetAccountPref((string)(key), (string)(value), (string)(tag));
		}

		public static string GetStringAccountPref(this LocalStorageComponent self, string key, string defaultValue = null)
		{
			return ((LocalStorageComponent)(self)).GetAccountPref((string)(key), (string)(defaultValue));
		}

		public static void SetIntAccountPref(this LocalStorageComponent self, string key, int value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetAccountPref((string)(key), (value), (string)(tag));
		}

		public static int GetIntAccountPref(this LocalStorageComponent self, string key, int defaultValue = 0)
		{
			return ((LocalStorageComponent)(self)).GetAccountPref((string)(key), (defaultValue));
		}

		public static void SetLongAccountPref(this LocalStorageComponent self, string key, long value, string tag = "default")
		{
			((LocalStorageComponent)(self)).SetAccountPref((string)(key), (value), (string)(tag));
		}

		public static long GetLongAccountPref(this LocalStorageComponent self, string key, long defaultValue = 0L)
		{
			return ((LocalStorageComponent)(self)).GetAccountPref((string)(key), (defaultValue));
		}

		internal static void SetAccountPref<T>(this LocalStorageComponent self, string key, T value, string tag = "default")
		{
			if (string.IsNullOrEmpty(key))
			{
				Log.LogError((string)("[Storage] SetAccountPref key 不能为空"));
				return;
			}
			if (self.CurrentUid == 0L)
			{
				Log.LogError((string)("[Storage] SetAccountPref 失败, uid==0, 未获取到有效账号"));
				return;
			}
			object obj = (IsFloatRelatedType<T>() ? LocalStorageComponentSystem.ConvertFloatToString((value)) : ((object)value));
			LocalStorageUnit localStorageUnit = new LocalStorageUnit();
			((LocalStorageUnit)(localStorageUnit)).Key = (string)(key);
			((LocalStorageUnit)(localStorageUnit)).Value = (obj);
			((LocalStorageUnit)(localStorageUnit)).Tag = (string)(tag);
			LocalStorageUnit localStorageUnit2 = localStorageUnit;
			self.AccountPrefsCache[key] = localStorageUnit2;
			self.IsAccountPrefsDirty = (byte)(1) != 0;
			if (self.AccountWalStream == null)
			{
				string text = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "AccountPrefs.wal");
				self.AccountWalStream = LocalStorageComponentSystem.CreateWalFile((string)(text));
			}
			LocalStorageComponentSystem.AppendWalRecord((FileStream)(self.AccountWalStream), (((byte)ExprUtility.Multiply((-1691519837), (0)))), (string)(key), (LocalStorageUnit)(localStorageUnit2));
			LocalStorageComponentSystem.CheckWalThreshold((LocalStorageComponent)(self), (FileStream)(self.AccountWalStream), (((byte)(0))) != 0);
		}

		internal static T GetAccountPref<T>(this LocalStorageComponent self, string key, T defaultValue = default(T))
		{
			if (string.IsNullOrEmpty(key))
			{
				return defaultValue;
			}
			if (self.AccountPrefsCache != null && self.AccountPrefsCache.TryGetValue(key, out var value))
			{
				if (IsFloatRelatedType<T>())
				{
					T val = ConvertStringToFloat<T>(((LocalStorageUnit)(value)).Value);
					if (val != null)
					{
						return val;
					}
					return defaultValue;
				}
				object obj = ((LocalStorageUnit)(value)).Value;
				if (obj is T)
				{
					return (T)obj;
				}
				try
				{
					return (T)Convert.ChangeType(((LocalStorageUnit)(value)).Value, typeof(T));
				}
				catch
				{
					return defaultValue;
				}
			}
			return defaultValue;
		}

		public static bool HasAccountPref(this LocalStorageComponent self, string key)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					return self.AccountPrefsCache.ContainsKey(key);
				case 0:
					num = ((self.AccountPrefsCache == null) ? 2 : 4);
					break;
				case 1:
					return (byte)(0) != 0;
				default:
					num = (string.IsNullOrEmpty(key) ? 1 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public static void DeleteAccountPref(this LocalStorageComponent self, string key)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 6:
					Log.LogError((string)("[Storage] DeleteAccountPref 失败, uid==0, 未获取到有效账号"));
					return;
				case 2:
					self.AccountPrefsCache.Remove(key);
					self.IsAccountPrefsDirty = (byte)(1) != 0;
					if (self.AccountWalStream == null)
					{
						num = 1;
						break;
					}
					goto IL_0073;
				case 1:
				{
					string text = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "AccountPrefs.wal");
					self.AccountWalStream = LocalStorageComponentSystem.CreateWalFile((string)(text));
					goto IL_0073;
				}
				case 5:
					if (!self.AccountPrefsCache.ContainsKey(key))
					{
						return;
					}
					num = 2;
					break;
				default:
					if (string.IsNullOrEmpty(key))
					{
						return;
					}
					num = 3;
					break;
				case 3:
					num = ((self.CurrentUid != 0L) ? 0 : 6);
					break;
				case 0:
					if (self.AccountPrefsCache == null)
					{
						return;
					}
					num = 5;
					break;
				case 7:
					{
						LocalStorageComponentSystem.AppendWalRecord((FileStream)(self.AccountWalStream), (((byte)(1))), (string)(key), (LocalStorageUnit)(null));
						return;
					}
					IL_0073:
					num = 7;
					break;
				}
			}
		}

		public static void DeleteAccountPrefsByTag(this LocalStorageComponent self, string tag)
		{
			int num = 0;
			KeyValuePair<string, LocalStorageUnit> current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((self.CurrentUid == 0L) ? 1 : 2);
					break;
				case 1:
					Log.LogError((string)("[Storage] DeleteAccountPrefsByTag 失败, uid==0, 未获取到有效账号"));
					return;
				default:
					if (!string.IsNullOrEmpty(tag))
					{
						num = 4;
						break;
					}
					return;
				case 2:
					if (self.AccountPrefsCache != null)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (self.AccountPrefsCache.Count != 0)
					{
						num = 5;
						break;
					}
					return;
				case 5:
				{
					List<string> list = new List<string>();
					Dictionary<string, LocalStorageUnit>.Enumerator enumerator = self.AccountPrefsCache.GetEnumerator();
					try
					{
						while (true)
						{
							IL_011e:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									goto end_IL_00b8;
								case 2:
									list.Add(current.Key);
									break;
								default:
									current = enumerator.Current;
									if (((LocalStorageUnit)(current.Value)).Tag == tag)
									{
										num = 2;
										continue;
									}
									break;
								}
								goto IL_011e;
								continue;
								end_IL_00b8:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 3;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (self.AccountWalStream == null)
							{
								num = 2;
								break;
							}
							goto IL_01cc;
						case 2:
						{
							string text = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "AccountPrefs.wal");
							self.AccountWalStream = LocalStorageComponentSystem.CreateWalFile((string)(text));
							goto IL_01cc;
						}
						default:
							if (list.Count != 0)
							{
								num = 0;
								break;
							}
							return;
						case 1:
							{
								List<string>.Enumerator enumerator2 = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0245:
										num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_01e7;
												}
												num = 1;
												continue;
											}
											string current2 = enumerator2.Current;
											self.AccountPrefsCache.Remove(current2);
											LocalStorageComponentSystem.AppendWalRecord((FileStream)(self.AccountWalStream), (((byte)(1))), (string)(current2), (LocalStorageUnit)(null));
											goto IL_0245;
											continue;
											end_IL_01e7:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								switch (0)
								{
								}
								self.IsAccountPrefsDirty = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								LocalStorageComponentSystem.CheckWalThreshold((LocalStorageComponent)(self), (FileStream)(self.AccountWalStream), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								return;
							}
							IL_01cc:
							num = 1;
							break;
						}
					}
				}
				}
			}
		}

		public unsafe static void FlushAccountPrefs(this LocalStorageComponent self)
		{
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogError((string)("[Storage] FlushAccountPrefs 失败, uid==0, 未获取到有效账号"));
					return;
				case 0:
					if (self.AccountWalStream == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (self.AccountWalStream.Length <= 8)
					{
						return;
					}
					break;
				case 4:
					if (!self.IsAccountPrefsDirty)
					{
						num = 0;
						continue;
					}
					break;
				default:
					num = ((self.CurrentUid != 0L) ? 4 : 3);
					continue;
				}
				break;
			}
			try
			{
				num = 1;
				string text = default;
								goto __obf_state_106_default;
				__obf_state_106_0:
					Directory.CreateDirectory(text);
					goto IL_00d1;
				__obf_state_106_default:
					text = ((LocalStorageComponent)(self)).GetAccountStorageRoot();
					if (!Directory.Exists(text))
					{
						goto __obf_state_106_0;
					}
					goto IL_00d1;
				__obf_state_106_2:
					{
						string path = Path.Combine(text, "AccountPrefs.dat");
						byte[] bytes = MemoryPackSerializeHelper.SerializeToBytes((Dictionary<string, LocalStorageUnit>)(self.AccountPrefsCache), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						File.WriteAllBytes(path, bytes);
						string text2 = Path.Combine(text, "AccountPrefs.wal");
						LocalStorageComponentSystem.CloseAndDeleteWal(ref self.AccountWalStream, (string)(text2));
						self.IsAccountPrefsDirty = (byte)(0) != 0;
						return;
					}
				IL_00d1:
					goto __obf_state_106_2;


			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] FlushAccountPrefs 失败, error={0}"), (Exception)(ex2));
			}
		}

		public unsafe static void DeleteAccountAllPrefs(this LocalStorageComponent self)
		{
			int num = 0;
			Dictionary<string, LocalStorageUnit> dictionary = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.CurrentUid == 0L)
					{
						break;
					}
					try
					{
						num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								Dictionary<string, LocalStorageUnit> accountPrefsCache = self.AccountPrefsCache;
								if (accountPrefsCache == null)
								{
									dictionary = accountPrefsCache;
									num = 1;
								}
								else
								{
									dictionary = accountPrefsCache;
									num = 2;
								}
								continue;
							}
							case 1:
								num = 4;
								continue;
							case 2:
								dictionary.Clear();
								goto case 1;
							case 4:
								self.IsAccountPrefsDirty = (byte)(0) != 0;
								return;
							}
							string text = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "AccountPrefs.wal");
							LocalStorageComponentSystem.CloseAndDeleteWal(ref self.AccountWalStream, (string)(text));
							string path = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "AccountPrefs.dat");
							if (File.Exists(path))
							{
								File.Delete(path);
							}
							num = 0;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[Storage] DeleteAccountAllPrefs 失败, error={0}"), (Exception)(ex2));
						return;
					}
				case 1:
					Log.LogError((string)("[Storage] DeleteAccountAllPrefs 失败, uid==0, 未获取到有效账号"));
					return;
				}
				num = 1;
			}
		}

		public static void DeleteAccountAllPrefs(this LocalStorageComponent self, ulong uid)
		{
			int num = ((uid != 0L) ? 1 : 2);
			object obj2 = default;
			string path = default;
			while (true)
			{
				switch (num)
				{
				default:
					Log.LogError((string)("[Storage] DeleteAccountAllPrefs 失败, uid==0, 非法uid"));
					return;
				case 0:
					((LocalStorageComponent)(self)).DeleteAccountAllPrefs();
					return;
				case 1:
					if (uid == self.CurrentUid)
					{
						num = 0;
						break;
					}
					try
					{
						num = 0;
						while (true)
						{
							object obj;
							switch (num)
							{
							case 2:
								obj = obj2;
								File.Delete(path);
								goto IL_00d8;
							case 1:
							{
								string path2 = Path.Combine((string)obj2, "AccountPrefs.dat");
								if (File.Exists(path2))
								{
									File.Delete(path2);
								}
								return;
							}
							default:
								{
									obj = ((LocalStorageComponent)(self)).GetAccountStorageRoot((uid));
									path = Path.Combine((string)obj, "AccountPrefs.wal");
									if (File.Exists(path))
									{
										obj2 = obj;
										num = 2;
										break;
									}
									goto IL_00d8;
								}
								IL_00d8:
								obj2 = obj;
								num = 1;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[Storage] DeleteAccountAllPrefs 失败, uid={0}, error={1}"), (uid), (Exception)(ex2));
						return;
					}
				}
			}
		}

		public static void SaveSystemData<T>(this LocalStorageComponent self, string systemKey, T data)
		{
			if (string.IsNullOrEmpty(systemKey))
			{
				Log.LogError((string)("[Storage] SaveSystemData systemKey 不能为空"));
				return;
			}
			if (data == null)
			{
				Log.LogError((string)("[Storage] SaveSystemData data 不能为空, systemKey={0}"), (string)(systemKey));
				return;
			}
			if (self.CurrentUid == 0L)
			{
				Log.LogError((string)("[Storage] SaveSystemData 失败, uid==0, 未获取到有效账号"));
				return;
			}
			try
			{
				string text = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "Systems", systemKey);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string path = Path.Combine(text, ZString.Concat((string)(systemKey), (string)(".dat")));
				byte[] bytes = MemoryPackSerializeHelper.SerializeToBytes(data, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
				File.WriteAllBytes(path, bytes);
			}
			catch (Exception ex)
			{
				Log.LogError((string)("[Storage] SaveSystemData 失败, systemKey={0}, error={1}"), (string)(systemKey), (Exception)(ex));
			}
		}

		public static T LoadSystemData<T>(this LocalStorageComponent self, string systemKey, bool deleteIfFailed = false)
		{
			if (string.IsNullOrEmpty(systemKey))
			{
				Log.LogError((string)("[Storage] LoadSystemData systemKey 不能为空"));
				return default;
			}
			if (self.CurrentUid == 0L)
			{
				Log.LogError((string)("[Storage] LoadSystemData 失败, uid==0, 未获取到有效账号"));
				return default;
			}
			string text = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "Systems", systemKey);
			string path = Path.Combine(text, ZString.Concat((string)(systemKey), (string)(".dat")));
			if (!File.Exists(path))
			{
				return default;
			}
			try
			{
				return MemoryPackSerializeHelper.DeserializeFromBytes<T>(File.ReadAllBytes(path), (byte)(1) != 0);
			}
			catch (Exception ex)
			{
				Log.LogError((string)("[Storage] LoadSystemData 失败, systemKey={0}, error={1}"), (string)(systemKey), (Exception)(ex));
				if (deleteIfFailed)
				{
					try
					{
						Directory.Delete(text, (byte)(1) != 0);
					}
					catch
					{
					}
				}
				return default;
			}
		}

		public static void DeleteSystemData(this LocalStorageComponent self, string systemKey)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (string.IsNullOrEmpty(systemKey))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					num = ((self.CurrentUid == 0L) ? 3 : 2);
					break;
				case 3:
					Log.LogError((string)("[Storage] DeleteSystemData 失败, uid==0, 未获取到有效账号"));
					return;
				case 2:
				{
					string path = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "Systems", systemKey);
					if (!Directory.Exists(path))
					{
						return;
					}
					try
					{
						switch (0)
						{
						}
						Directory.Delete(path, (byte)(1) != 0);
						return;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[Storage] DeleteSystemData 失败, systemKey={0}, error={1}"), (string)(systemKey), (Exception)(ex2));
						return;
					}
				}
				}
			}
		}

		public static void DeleteAllSystemData(this LocalStorageComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.LogError((string)("[Storage] DeleteAllSystemData 失败, uid==0, 未获取到有效账号"));
					return;
				case 0:
				{
					string path = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "Systems");
					if (!Directory.Exists(path))
					{
						return;
					}
					try
					{
						switch (0)
						{
						}
						Directory.Delete(path, (byte)(1) != 0);
						return;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[Storage] DeleteAllSystemData 失败, error={0}"), (Exception)(ex2));
						return;
					}
				}
				default:
					num = ((self.CurrentUid == 0L) ? 2 : 0);
					break;
				}
			}
		}

		public static void DeleteAllSystemData(this LocalStorageComponent self, ulong uid)
		{
			int num = ((uid == 0L) ? 1 : 3);
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string path = Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot((uid)), "Systems");
					if (!Directory.Exists(path))
					{
						return;
					}
					try
					{
						switch (0)
						{
						}
						Directory.Delete(path, (byte)(1) != 0);
						return;
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						Log.LogError((string)("[Storage] DeleteAllSystemData 失败, uid={0}, error={1}"), (uid), (Exception)(ex2));
						return;
					}
				}
				case 3:
					num = ((uid == self.CurrentUid) ? 2 : 0);
					break;
				default:
					Log.LogError((string)("[Storage] DeleteAllSystemData 失败, uid==0, 非法uid"));
					return;
				case 2:
					((LocalStorageComponent)(self)).DeleteAllSystemData();
					return;
				}
			}
		}

		private static bool IsFloatRelatedType<T>()
		{
			System.Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(float) || typeFromHandle == typeof(double))
			{
				return (byte)(1) != 0;
			}
			if (typeFromHandle == typeof(List<float>) || typeFromHandle == typeof(List<double>))
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			if (typeFromHandle.IsGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(Dictionary<, >))
			{
				System.Type[] genericArguments = typeFromHandle.GetGenericArguments();
				if (genericArguments[ExprUtility.Multiply((-1691519837), (0))] == typeof(float) || genericArguments[ExprUtility.Multiply((-1691519837), (0))] == typeof(double) || genericArguments[1] == typeof(float) || genericArguments[ExprUtility.Xor((-2097817526), (-2097817525))] == typeof(double))
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)(0) != 0;
		}

		private static object ConvertFloatToString(object value)
		{
			if (value == null)
			{
				return null;
			}
			int num = 0;
			System.Type[] genericArguments = default;
			System.Type type2 = default;
			List<float> list3 = default;
			List<string> list4 = default;
			int num6 = default;
			Dictionary<string, string> dictionary = default;
			IEnumerator enumerator = default;
			string key = default;
			object obj2 = default;
			bool flag2 = default;
			object value3 = default;
			object value2 = default;
			int num5 = default;
			List<double> list = default;
			List<string> list2 = default;
			bool flag = default;
			int num7 = default;
			object obj = default;
			int num4 = default;
			while (true)
			{
				int num2;
				string text2;
				string text;
				int num3;
				switch (num)
				{
				case 9:
					genericArguments = type2.GetGenericArguments();
					num = ((!(genericArguments[ExprUtility.Multiply((-1691519837), (0))] == typeof(float))) ? 15 : 18);
					continue;
				case 8:
					list3 = (List<float>)value;
					list4 = new List<string>(list3.Count);
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_036c;
				case 10:
					dictionary = new Dictionary<string, string>();
					enumerator = ((IEnumerable)value).GetEnumerator();
					goto IL_0107;
				case 18:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0500;
				case 17:
					key = (string)obj2;
					num = ((!flag2) ? 22 : 27);
					continue;
				case 3:
					text2 = LocalStorageComponentSystem.FloatValueToString((value3));
					goto IL_051c;
				case 27:
					text = LocalStorageComponentSystem.FloatValueToString((value2));
					goto IL_052a;
				case 13:
					if (num5 >= list.Count)
					{
						return list2;
					}
					num = 25;
					continue;
				case 2:
					num3 = 1;
					goto IL_050e;
				case 5:
					if (type2.IsGenericType)
					{
						num = 19;
						continue;
					}
					break;
				case 11:
					num3 = ((genericArguments[1] == typeof(double)) ? 1 : 0);
					goto IL_050e;
				case 6:
					list4.Add(list3[num6].ToString("R", CultureInfo.InvariantCulture));
					num6 += 1;
					goto IL_036c;
				case 19:
					if (type2.GetGenericTypeDefinition() == typeof(Dictionary<, >))
					{
						num = 9;
						continue;
					}
					break;
				case 14:
					if (!enumerator.MoveNext())
					{
						return dictionary;
					}
					num = 12;
					continue;
				case 28:
					if (type2 == typeof(double))
					{
						goto IL_0428;
					}
					num = 20;
					continue;
				case 4:
					flag = (byte)num7 != 0;
					num = ((!(genericArguments[1] == typeof(float))) ? 11 : 2);
					continue;
				case 24:
					text2 = value3.ToString();
					goto IL_051c;
				case 16:
					list = (List<double>)value;
					list2 = new List<string>(list.Count);
					num5 = 0;
					goto IL_00c4;
				case 21:
				{
					string value4 = (string)obj;
					dictionary[key] = value4;
					goto IL_0107;
				}
				case 7:
					num = ((!(type2 == typeof(List<double>))) ? 5 : 16);
					continue;
				case 26:
					flag2 = (byte)num4 != 0;
					if (flag | flag2)
					{
						num = 10;
						continue;
					}
					break;
				case 23:
					if (num6 < list3.Count)
					{
						num = 6;
						continue;
					}
					return list4;
				case 1:
					return LocalStorageComponentSystem.FloatValueToString((value));
				case 25:
					list2.Add(list[num5].ToString("R", CultureInfo.InvariantCulture));
					num5 += 1;
					goto IL_00c4;
				case 12:
				{
					object current = enumerator.Current;
					System.Type type3 = current.GetType();
					value3 = type3.GetProperty("Key").GetValue(current);
					value2 = type3.GetProperty("Value").GetValue(current);
					num = ((!flag) ? 24 : 3);
					continue;
				}
				case 22:
					text = value2.ToString();
					goto IL_052a;
				default:
					type2 = value.GetType();
					if (!(type2 == typeof(float)))
					{
						num = 28;
						continue;
					}
					goto IL_0428;
				case 20:
					num = ((type2 == typeof(List<float>)) ? 8 : 7);
					continue;
				case 15:
					{
						num2 = ((genericArguments[ExprUtility.Multiply((-1691519837), (0))] == typeof(double)) ? 1 : 0);
						goto IL_0500;
					}
					IL_050e:
					num4 = num3;
					num = 26;
					continue;
					IL_0107:
					num = 14;
					continue;
					IL_052a:
					obj = text;
					num = 21;
					continue;
					IL_00c4:
					num = 13;
					continue;
					IL_051c:
					obj2 = text2;
					num = 17;
					continue;
					IL_0428:
					num = 1;
					continue;
					IL_036c:
					num = 23;
					continue;
					IL_0500:
					num7 = num2;
					num = 4;
					continue;
				}
				break;
			}
			return value;
		}

		private static T ConvertStringToFloat<T>(object storedValue)
		{
			if (storedValue == null)
			{
				return default;
			}
			System.Type typeFromHandle = typeof(T);
			if (typeFromHandle == typeof(float) || typeFromHandle == typeof(double))
			{
				if (storedValue is string text)
				{
					return (T)LocalStorageComponentSystem.ParseFloatOrDouble((string)(text), (System.Type)(typeFromHandle));
				}
				return default;
			}
			if (typeFromHandle == typeof(List<float>))
			{
				if (storedValue is List<string> list)
				{
					List<float> list2 = new List<float>(list.Count);
					for (int num = 0; num < list.Count; num = ExprUtility.Add((num), (ExprUtility.Xor((-2097817526), (-2097817525)))))
					{
						list2.Add(float.Parse(list[num], CultureInfo.InvariantCulture));
					}
					return (T)(object)list2;
				}
				return default;
			}
			if (typeFromHandle == typeof(List<double>))
			{
				if (storedValue is List<string> list3)
				{
					List<double> list4 = new List<double>(list3.Count);
					for (int i = 0; i < list3.Count; i += 1)
					{
						list4.Add(double.Parse(list3[i], CultureInfo.InvariantCulture));
					}
					return (T)(object)list4;
				}
				return default;
			}
			if (typeFromHandle.IsGenericType && typeFromHandle.GetGenericTypeDefinition() == typeof(Dictionary<, >))
			{
				System.Type[] genericArguments = typeFromHandle.GetGenericArguments();
				bool flag = ((genericArguments[ExprUtility.Multiply((-1691519837), (0))] == typeof(float)) ? ((byte)(1) != 0) : (genericArguments[ExprUtility.Multiply((-1691519837), (0))] == typeof(double)));
				bool flag2 = ((genericArguments[1] == typeof(float)) ? ((byte)(1) != 0) : (genericArguments[1] == typeof(double)));
				if ((flag | flag2) && storedValue is Dictionary<string, string> dictionary)
				{
					IDictionary dictionary2 = (IDictionary)Activator.CreateInstance(typeFromHandle);
					foreach (KeyValuePair<string, string> item in dictionary)
					{
						object key = (flag ? LocalStorageComponentSystem.ParseFloatOrDouble((string)(item.Key), (System.Type)(genericArguments[ExprUtility.Multiply((-1691519837), (0))])) : Convert.ChangeType(item.Key, genericArguments[0]));
						object value = (flag2 ? LocalStorageComponentSystem.ParseFloatOrDouble((string)(item.Value), (System.Type)(genericArguments[1])) : Convert.ChangeType(item.Value, genericArguments[1]));
						dictionary2.Add(key, value);
					}
					return (T)dictionary2;
				}
				return default;
			}
			return default;
		}

		private static string FloatValueToString(object value)
		{
			int num = 0;
			object obj2 = default;
			object result = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					return ((float)value).ToString("R", CultureInfo.InvariantCulture);
				case 3:
					obj = string.Empty;
					goto IL_00cc;
				case 4:
					if (value is double)
					{
						num = 6;
						break;
					}
					obj2 = value?.ToString();
					num = 5;
					break;
				case 6:
					return ((double)value).ToString("R", CultureInfo.InvariantCulture);
				default:
					num = ((value is float) ? 1 : 4);
					break;
				case 5:
					obj = obj2;
					if (obj == null)
					{
						result = obj;
						num = 3;
						break;
					}
					goto IL_00cc;
				case 2:
					{
						return (string)result;
					}
					IL_00cc:
					result = obj;
					num = 2;
					break;
				}
			}
		}

		private static object ParseFloatOrDouble(string str, System.Type targetType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(targetType == typeof(float))) ? 3 : 2);
					break;
				case 0:
					return double.Parse(str, CultureInfo.InvariantCulture);
				case 2:
					return float.Parse(str, CultureInfo.InvariantCulture);
				case 3:
					if (targetType == typeof(double))
					{
						num = 0;
						break;
					}
					return str;
				}
			}
		}

		public static void FlushAll(this LocalStorageComponent self)
		{
			((LocalStorageComponent)(self)).FlushGlobalPrefs();
			((LocalStorageComponent)(self)).FlushAccountPrefs();
		}

		public static void DeleteAccountStorage(this LocalStorageComponent self)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.CurrentUid == 0L) ? 0 : 2);
					break;
				case 0:
					Log.LogError((string)("[Storage] DeleteAccountStorage 失败, uid==0, 未获取到有效账号"));
					return;
				case 2:
					((LocalStorageComponent)(self)).DeleteAccountAllPrefs();
					((LocalStorageComponent)(self)).DeleteAllSystemData();
					return;
				}
			}
		}

		public static void DeleteAccountStorage(this LocalStorageComponent self, ulong uid)
		{
			switch ((uid == 0L) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Storage] DeleteAccountStorage 失败, uid==0, 非法uid"));
				break;
			case 0:
				((LocalStorageComponent)(self)).DeleteAccountAllPrefs((uid));
				((LocalStorageComponent)(self)).DeleteAllSystemData((uid));
				break;
			}
		}

		public static long GetAvailableDiskSpace(this LocalStorageComponent self)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Log.LogError((string)("[Storage] GetAvailableDiskSpace 失败, GPMAgent 返回: {0}"), (num2));
					return -1;
				default:
					num2 = GPMAgent.GetDiskStorageAvailableSizeInKiB();
					num = ((num2 < 0) ? 0 : 1);
					break;
				case 1:
					return ExprUtility.Multiply((num2), (1024));
				}
			}
		}

		public static long GetAvailableDiskSpaceInMB(this LocalStorageComponent self)
		{
			int num = 2;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return -1;
				case 1:
					return ExprUtility.Divide((num2), (1048576));
				}
				num2 = ((LocalStorageComponent)(self)).GetAvailableDiskSpace();
				num = ((num2 >= 0) ? 1 : 0);
			}
		}

		public static long GetUsedDiskSpace(this LocalStorageComponent self)
		{
			try
			{
				int num = 3;
				string text = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						long num2 = ExprUtility.Multiply((-1691519837), (0));
						string[] files = Directory.GetFiles(text, "*", (SearchOption)ExprUtility.Xor((-2097817526), (-2097817525)));
						int num3 = ExprUtility.Multiply((-1691519837), (0));
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (num3 < files.Length)
									{
										try
										{
											switch (0)
											{
											default:
											{
												FileInfo fileInfo = new FileInfo(files[num3]);
												num2 += fileInfo.Length;
												break;
											}
											}
										}
										catch
										{
											switch (0)
											{
											case 0:
												break;
											}
										}
										num = 2;
									}
									else
									{
										num = 0;
									}
									continue;
								case 0:
									return num2;
								}
								break;
							}
							num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
						}
					}
					default:
						text = ((LocalStorageComponent)(self)).GetGlobalStorageRoot();
						num = (string.IsNullOrEmpty(text) ? 2 : 4);
						break;
					case 2:
						Log.LogError((string)("[Storage] GetUsedDiskSpace 失败, 无法获取存储根目录"));
						return -1;
					case 4:
						num = (Directory.Exists(text) ? 0 : 1);
						break;
					case 1:
						Log.LogWarning((string)("[Storage] GetUsedDiskSpace: 存储根目录不存在, 请确认路径是否正确: {0}"), (string)(text));
						return 0;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				default:
				{
					Exception ex2 = ex;
					Log.LogError((string)("[Storage] GetUsedDiskSpace 失败: {0}"), (string)(ex2.Message));
					return -1;
				}
				}
			}
		}

		public static long GetUsedDiskSpaceInMB(this LocalStorageComponent self)
		{
			int num = 2;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return -1;
				case 1:
					return ExprUtility.Divide((num2), (1048576));
				}
				num2 = ((LocalStorageComponent)(self)).GetUsedDiskSpace();
				num = ((num2 < 0) ? 0 : 1);
			}
		}

		internal static void OnQuitting()
		{
			try
			{
				int num = 4;
				LocalStorageComponent localStorageComponent = default;
				object obj = default;
				Scene scene = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 2:
						obj2 = null;
						goto IL_00a9;
					case 0:
						((LocalStorageComponent)(localStorageComponent)).FlushGlobalPrefs();
						if (localStorageComponent.CurrentUid != 0L)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						localStorageComponent = (LocalStorageComponent)obj;
						if (localStorageComponent == null)
						{
							return;
						}
						num = 0;
						continue;
					case 3:
						obj2 = ((Entity)(scene)).LocalStorageComp();
						goto IL_00a9;
					case 5:
						{
							((LocalStorageComponent)(localStorageComponent)).FlushAccountPrefs();
							return;
						}
						IL_00a9:
						obj = obj2;
						num = 1;
						continue;
					}
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 2;
					}
					else
					{
						scene = scene2;
						num = 3;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] OnQuitting FlushAll 异常, error={0}"), (Exception)(ex2));
			}
		}

		internal static void OnFocusChanged(bool focus)
		{
			if (focus)
			{
				return;
			}
			try
			{
				int num = 2;
				LocalStorageComponent localStorageComponent = default;
				object obj2 = default;
				Scene scene = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 0:
						((LocalStorageComponent)(localStorageComponent)).FlushAccountPrefs();
						return;
					case 3:
						localStorageComponent = (LocalStorageComponent)obj2;
						if (localStorageComponent != null)
						{
							num = 5;
							continue;
						}
						return;
					case 4:
						obj = null;
						goto IL_00aa;
					case 5:
						((LocalStorageComponent)(localStorageComponent)).FlushGlobalPrefs();
						if (localStorageComponent.CurrentUid != 0L)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						{
							obj = ((Entity)(scene)).LocalStorageComp();
							goto IL_00aa;
						}
						IL_00aa:
						obj2 = obj;
						num = 3;
						continue;
					}
					Scene scene2 = SceneUtil.FirstClientScene();
					if (scene2 == null)
					{
						scene = scene2;
						num = 4;
					}
					else
					{
						scene = scene2;
						num = 1;
					}
				}
			}
			catch (Exception ex)
			{
				switch (0)
				{
				}
				Exception ex2 = ex;
				Log.LogError((string)("[Storage] OnFocusChanged FlushAll 异常, error={0}"), (Exception)(ex2));
			}
		}

		public static void LoadGlobalPrefs(LocalStorageComponent self)
		{
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					Directory.CreateDirectory(text2);
					goto IL_001c;
				default:
					text2 = ((LocalStorageComponent)(self)).GetGlobalStorageRoot();
					if (!Directory.Exists(text2))
					{
						num = 0;
						break;
					}
					goto IL_001c;
				case 1:
					{
						string text = Path.Combine(text2, "GlobalPrefs.dat");
						string text3 = Path.Combine(text2, "GlobalPrefs.wal");
						if (File.Exists(text))
						{
							try
							{
								switch (0)
								{
								default:
								{
									byte[] array = File.ReadAllBytes(text);
									self.GlobalPrefsCache = MemoryPackSerializeHelper.DeserializeFromBytes<Dictionary<string, LocalStorageUnit>>((array), (((byte)(1))) != 0);
									break;
								}
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									Log.LogError((string)("[Storage] 加载 GlobalPrefs.dat 失败, error={0}"), (Exception)(ex2));
									self.GlobalPrefsCache = null;
									break;
								}
								}
							}
						}
						num = 2;
												goto __obf_state_107_default;
						__obf_state_107_default:
							if (self.GlobalPrefsCache == null)
							{
								goto __obf_state_107_0;
							}
							goto IL_0143;
						__obf_state_107_3:
							if (LocalStorageComponentSystem.ReplayWal((string)(text3), (string)(text), (Dictionary<string, LocalStorageUnit>)(self.GlobalPrefsCache)))
							{
								goto __obf_state_107_1;
							}
							return;
						__obf_state_107_1:
							self.IsGlobalPrefsDirty = (byte)(1) != 0;
							((LocalStorageComponent)(self)).FlushGlobalPrefs();
							return;
						__obf_state_107_0:
							{
								self.GlobalPrefsCache = new Dictionary<string, LocalStorageUnit>();
								goto IL_0143;
							}
						IL_0143:
							goto __obf_state_107_3;


					}
					IL_001c:
					num = 1;
					break;
				}
			}
		}

		public static void LoadAccountPrefs(LocalStorageComponent self)
		{
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.CurrentUid == 0L) ? 5 : 1);
					break;
				case 0:
					self.AccountPrefsCache = new Dictionary<string, LocalStorageUnit>();
					return;
				case 5:
					Log.LogWarning((string)("[Storage] LoadAccountPrefs 跳过加载, uid==0, 未获取到有效账号"));
					if (self.AccountPrefsCache != null)
					{
						return;
					}
					num = 0;
					break;
				case 1:
					text2 = ((LocalStorageComponent)(self)).GetAccountStorageRoot();
					if (!Directory.Exists(text2))
					{
						num = 2;
						break;
					}
					goto IL_0096;
				case 2:
					Directory.CreateDirectory(text2);
					goto IL_0096;
				case 4:
					{
						string text = Path.Combine(text2, "AccountPrefs.dat");
						string text3 = Path.Combine(text2, "AccountPrefs.wal");
						if (File.Exists(text))
						{
							try
							{
								switch (0)
								{
								default:
								{
									byte[] array = File.ReadAllBytes(text);
									self.AccountPrefsCache = MemoryPackSerializeHelper.DeserializeFromBytes<Dictionary<string, LocalStorageUnit>>((array), (((byte)(1))) != 0);
									break;
								}
								}
							}
							catch (Exception ex)
							{
								switch (0)
								{
								default:
								{
									Exception ex2 = ex;
									Log.LogError((string)("[Storage] 加载 AccountPrefs.dat 失败, error={0}"), (Exception)(ex2));
									self.AccountPrefsCache = null;
									break;
								}
								}
							}
						}
						num = 0;
												goto __obf_state_108_3;
						__obf_state_108_3:
							self.AccountPrefsCache = new Dictionary<string, LocalStorageUnit>();
							goto IL_018b;
						__obf_state_108_2:
							if (LocalStorageComponentSystem.ReplayWal((string)(text3), (string)(text), (Dictionary<string, LocalStorageUnit>)(self.AccountPrefsCache)))
							{
								goto __obf_state_108_1;
							}
							return;
						__obf_state_108_default:
							if (self.AccountPrefsCache == null)
							{
								goto __obf_state_108_3;
							}
							goto IL_018b;
						__obf_state_108_1:
							{
								self.IsAccountPrefsDirty = (byte)(1) != 0;
								((LocalStorageComponent)(self)).FlushAccountPrefs();
								return;
							}
						IL_018b:
							goto __obf_state_108_2;


					}
					IL_0096:
					num = 4;
					break;
				}
			}
		}

		public unsafe static void InitAccountStorage(this LocalStorageComponent self, ulong uid)
		{
			int num = 3;
			FileStream accountWalStream = default;
			bool flag = default;
			string text = default;
			TimerComponent timerComponent = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					num = 10;
					break;
				case 0:
					accountWalStream = self.AccountWalStream;
					if (flag)
					{
						num = 6;
						break;
					}
					goto IL_0183;
				case 4:
					if (accountWalStream.CanWrite && text != null)
					{
						num = 2;
						break;
					}
					goto IL_0183;
				case 14:
					if (self.AccountPrefsCache != null && accountWalStream != null)
					{
						num = 4;
						break;
					}
					goto IL_0183;
				case 12:
					if (!Directory.Exists(text))
					{
						num = 16;
						break;
					}
					goto IL_009b;
				case 16:
					Directory.CreateDirectory(text);
					goto IL_009b;
				case 6:
					if (self.IsAccountPrefsDirty)
					{
						num = 14;
						break;
					}
					goto IL_0183;
				default:
					flag = self.CurrentUid == uid;
					self.CurrentUid = uid;
					num = ((uid == 0L) ? 1 : 9);
					break;
				case 15:
					num2 = 0;
					goto IL_023b;
				case 13:
				{
					TimerComponent timerComponent2 = Singleton<TimerComponent>.Instance;
					if (timerComponent2 == null)
					{
						timerComponent = timerComponent2;
						num = 7;
					}
					else
					{
						timerComponent = timerComponent2;
						num = 17;
					}
					break;
				}
				case 11:
					if (num3 == 0)
					{
						num = 5;
						break;
					}
					goto IL_00a6;
				case 17:
					((TimerComponent)(timerComponent)).Remove(ref self.AccountFlushTimerId);
					goto case 7;
				case 8:
					if (self.AccountFlushTimerId != 0L)
					{
						num = 13;
						break;
					}
					goto case 7;
				case 1:
					Log.LogError((string)("[Storage] InitAccountStorage 失败, uid==0, 请在登录完成后调用"));
					return;
				case 2:
					num2 = (string.Equals(accountWalStream.Name, Path.GetFullPath(Path.Combine(text, "AccountPrefs.wal")), (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) ? 1 : 0);
					goto IL_023b;
				case 9:
					text = ((LocalStorageComponent)(self)).GetAccountStorageRoot();
					if (!string.IsNullOrEmpty(text))
					{
						num = 12;
						break;
					}
					goto IL_009b;
				case 5:
					LocalStorageComponentSystem.LoadAccountPrefs((LocalStorageComponent)(self));
					goto IL_00a6;
				case 10:
					{
						self.AccountFlushTimerId = ((TimerComponent)(Singleton<TimerComponent>.Instance)).NewRepeatedTimer((300000), (ExprUtility.Multiply((718791841), (155287566))), (self));
						Log.LogInfo((string)("[Storage] InitAccountStorage 完成, uid={0}"), (uid));
						return;
					}
					IL_00a6:
					num = 8;
					break;
					IL_009b:
					num = 0;
					break;
					IL_023b:
					num3 = num2;
					num = 11;
					break;
					IL_0183:
					num = 15;
					break;
				}
			}
		}

		public unsafe static void InitGlobalStorage(this LocalStorageComponent self)
		{
			int num = 4;
			string path = default;
			TimerComponent timerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = 3;
					break;
				case 2:
					Directory.CreateDirectory(path);
					goto IL_0032;
				default:
					path = ((LocalStorageComponent)(self)).GetStorageRoot();
					if (!Directory.Exists(path))
					{
						num = 2;
						break;
					}
					goto IL_0032;
				case 6:
				{
					TimerComponent timerComponent2 = Singleton<TimerComponent>.Instance;
					if (timerComponent2 == null)
					{
						timerComponent = timerComponent2;
						num = 5;
					}
					else
					{
						timerComponent = timerComponent2;
						num = 0;
					}
					break;
				}
				case 0:
					((TimerComponent)(timerComponent)).Remove(ref self.GlobalFlushTimerId);
					goto case 5;
				case 1:
					LocalStorageComponentSystem.LoadGlobalPrefs((LocalStorageComponent)(self));
					if (self.GlobalFlushTimerId != 0L)
					{
						num = 6;
						break;
					}
					goto case 5;
				case 3:
					{
						self.GlobalFlushTimerId = ((TimerComponent)(Singleton<TimerComponent>.Instance)).NewRepeatedTimer((300000), (0x30F0116 ^ 51315163), (self));
						Log.LogInfo((string)("[Storage] InitGlobalStorage 完成"));
						return;
					}
					IL_0032:
					num = 1;
					break;
				}
			}
		}

		public unsafe static void ReleaseStorageForWipe(this LocalStorageComponent self)
		{
			int num = 3;
			Dictionary<string, LocalStorageUnit> dictionary2 = default;
			Dictionary<string, LocalStorageUnit> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = 4;
					continue;
				case 0:
					num = 5;
					continue;
				case 2:
					dictionary2.Clear();
					goto case 6;
				case 1:
					dictionary.Clear();
					goto case 0;
				case 4:
				{
					Dictionary<string, LocalStorageUnit> accountPrefsCache = self.AccountPrefsCache;
					if (accountPrefsCache == null)
					{
						dictionary = accountPrefsCache;
						num = 0;
					}
					else
					{
						dictionary = accountPrefsCache;
						num = 1;
					}
					continue;
				}
				case 5:
					self.IsGlobalPrefsDirty = (byte)(0) != 0;
					self.IsAccountPrefsDirty = (byte)(0) != 0;
					return;
				}
				LocalStorageComponentSystem.CloseAndDeleteWal(ref self.GlobalWalStream, (string)(Path.Combine(((LocalStorageComponent)(self)).GetGlobalStorageRoot(), "GlobalPrefs.wal")));
				LocalStorageComponentSystem.CloseAndDeleteWal(ref self.AccountWalStream, (string)(Path.Combine(((LocalStorageComponent)(self)).GetAccountStorageRoot(), "AccountPrefs.wal")));
				Dictionary<string, LocalStorageUnit> globalPrefsCache = self.GlobalPrefsCache;
				if (globalPrefsCache == null)
				{
					dictionary2 = globalPrefsCache;
					num = 6;
				}
				else
				{
					dictionary2 = globalPrefsCache;
					num = 2;
				}
			}
		}

		public static LocalStorageComponent LocalStorageComp(this Entity self)
		{
			return ((Entity)(((Entity)(self)).ResidentDomainComp())).GetComponent<LocalStorageComponent>();
		}
	}
}
