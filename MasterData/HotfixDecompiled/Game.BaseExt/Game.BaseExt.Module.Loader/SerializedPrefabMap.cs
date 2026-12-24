namespace Game.BaseExt.Module.Loader
{
	public static class SerializedPrefabMap
	{
		public static bool EnableSerialzePrefab = (byte)(0) != 0;

		public static Func<AssetLoadItem, ETTask> LoadAsyncFunc;

		public static Func<AssetLoadItem, GameObject> LoadFunc;

		public static Action<object> ReleaseFunc;

		private static Dictionary<string, SerializedPrefabFileInfo> _fileAddress2FileIndex = new Dictionary<string, SerializedPrefabFileInfo>();

		private static SerializedPrefabFileInfo _notFounded;

		private static bool _isInitNotFound = (byte)(0) != 0;

		public static void Init(string streamingAssetPath, string persistentDataPath, List<string> addressList, List<string> fileNames, List<SerializedPrefabFileInfo> fileInfos)
		{
			SerializedPrefabMap.OpenSerializePrefabFiles((string)(streamingAssetPath), (string)(persistentDataPath), (List<string>)(addressList), (List<string>)(fileNames), (List<SerializedPrefabFileInfo>)(fileInfos));
		}

		public static SerializedPrefabFileInfo GetSerializeFileInfoByName(string fileName)
		{
			int num;
			if (!_isInitNotFound)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006f;
			IL_006f:
			if (!EnableSerialzePrefab)
			{
				return _notFounded;
			}
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				if (_fileAddress2FileIndex.TryGetValue(fileName, out var value))
				{
					return value;
				}
				return _notFounded;
			}
			}
			_isInitNotFound = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			_notFounded = default;
			_notFounded.FileIndex = (short)-1;
			goto IL_006f;
		}

		private static void OpenSerializePrefabFiles(string streamingAssetPath, string persistentDataPath, List<string> addressList, List<string> fileNames, List<SerializedPrefabFileInfo> fileInfos)
		{
			if (!EnableSerialzePrefab)
			{
				return;
			}
			int num2 = default;
			int num3 = default;
			short num4 = default;
			string text = default;
			string text3 = default;
			int num5 = default;
			string text2 = default;
						goto __obf_state_3_default;
			__obf_state_3_8:
				num2 = 0;
				goto IL_0048;
			__obf_state_3_0:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0102;
			__obf_state_3_3:
				if (num2 >= fileInfos.Count)
				{
					goto IL_0072;
				}
				goto __obf_state_3_5;
			__obf_state_3_4:
				((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).CopyFile(((num4)), (string)("SerializedPrefab/" + text), (string)(text3));
				goto IL_0051;
			__obf_state_3_default:
				_fileAddress2FileIndex.Clear();
				if (addressList == null || fileNames == null)
				{
					return;
				}
				goto __obf_state_3_1;
			__obf_state_3_9:
				if (num3 < fileNames.Count)
				{
					goto __obf_state_3_6;
				}
				return;
			__obf_state_3_10:
				if (((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).OpenFile((num4), (string)(text3)) != -1)
				{
					goto __obf_state_3_8;
				}
				goto IL_0072;
			__obf_state_3_1:
				num5 = ExprUtility.Multiply((-1691519837), (0));
				text2 = PatchPathLayout.ReadResDir;
				((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).MkDir((string)(text2));
				num3 = 0;
				goto IL_0102;
			__obf_state_3_7:
				{
					SerializedPrefabFileInfo value = fileInfos[num2];
					value.FileIndex = num4;
					_fileAddress2FileIndex[addressList[num2]] = value;
					goto IL_007b;
				}
			__obf_state_3_6:
				text = fileNames[num3];
				num4 = (short)ExprUtility.Add((num3), (num5));
				text2 += "/Android/SerializedPrefab";
				((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).MkDir((string)(text2));
				text3 = text2 + "/" + text;
				if (((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).OpenFile((num4), (string)(text3)) == -1)
				{
					goto __obf_state_3_4;
				}
				goto IL_0051;
			__obf_state_3_5:
				if (fileInfos[num2].FileIndex == num3)
				{
					goto __obf_state_3_7;
				}
				goto IL_007b;
			__obf_state_3_11:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0048;
				}
			IL_0072:
				goto __obf_state_3_0;
			IL_007b:
				goto __obf_state_3_11;
			IL_0048:
				goto __obf_state_3_3;
			IL_0102:
				goto __obf_state_3_9;
			IL_0051:
				goto __obf_state_3_10;


		}

		public static void CloseSerializePrefabFiles()
		{
			switch (0)
			{
			default:
			{
				Dictionary<string, SerializedPrefabFileInfo>.Enumerator enumerator = _fileAddress2FileIndex.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						KeyValuePair<string, SerializedPrefabFileInfo> current = enumerator.Current;
						((IFileStreamReader)(GlobalFileStreamReader.FileStreamReader)).CloseFile((current.Value.FileIndex));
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
			}
			}
		}
	}
}
