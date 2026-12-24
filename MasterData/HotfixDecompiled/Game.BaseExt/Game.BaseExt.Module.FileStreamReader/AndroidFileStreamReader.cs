namespace Game.BaseExt.Module.FileStreamReader
{
	public class AndroidFileStreamReader : IFileStreamReader
	{
		private class ThreadData
		{
			public short FileIndex;

			public string Path;

			public string ApkDataPath;

			public ECopyFileType CopyFileType;

			public ThreadData(short fileIndex, string path, string apkDataPath, ECopyFileType type)
			{
				FileIndex = fileIndex;
				Path = path;
				ApkDataPath = apkDataPath;
				CopyFileType = type;
			}
		}

		private enum ECopyFileType
		{
			Animation,
			UIPrefab
		}

		private Dictionary<int, byte[]> _temp = new Dictionary<int, byte[]>();

		private Dictionary<short, string> _fileIndex2Path = new Dictionary<short, string>();

		private AndroidJavaObject fileStream;

		private object _lock = new object();

		public AndroidFileStreamReader()
		{
			AndroidJavaObject androidJavaObject = ((AndroidJavaObject)(((AndroidJavaObject)(new AndroidJavaClass("com.unity3d.player.UnityPlayer"))).GetStatic<AndroidJavaObject>((string)("currentActivity")))).Call<AndroidJavaObject>((string)("getAssets"), (Array.Empty<object>()));
			fileStream = new AndroidJavaObject("com.tencent.supernba2021.FileStreamNative");
			AndroidJavaObject androidJavaObject2 = fileStream;
			object[] array = new object[1];
			array[0] = androidJavaObject;
			((AndroidJavaObject)(androidJavaObject2)).Call((string)("SetNativeAssetManager"), (array));
		}

		public void MkDir(string path)
		{
			AndroidFileStream.Mkdir((string)(path));
		}

		public int OpenFile(int fileIndex, string filePath)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				default:
					num3 = AndroidFileStream.OpenFile((fileIndex), (string)(filePath));
					if (num3 != -1)
					{
						num2 = num3;
						num = 0;
						break;
					}
					goto IL_0052;
				case 0:
					num3 = num2;
					_fileIndex2Path[(short)fileIndex] = filePath;
					goto IL_0052;
				case 1:
					{
						return num2;
					}
					IL_0052:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public unsafe void CopyFile(short fileIndex, string sourcePath, string targetPath)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = AndroidFileStream.JNIGetLength((fileIndex), (string)(sourcePath));
					if (num2 >= 0)
					{
						break;
					}
					switch (0)
					{
					}
					AndroidFileStream.JNICloseFile((fileIndex));
					UnityEngine.Debug.LogError(("源文件不存在 : " + sourcePath));
					return;
				case 0:
				{
					IntPtr hglobal = Marshal.AllocHGlobal(num2);
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								AndroidFileStream.JNIReadAssetsBytesWithOffset((fileIndex), (string)(sourcePath), (byte*)((UIntPtr)hglobal.ToPointer()), (0), (num2));
								AndroidFileStream.JNICloseFile((fileIndex));
								AndroidFileStream.WriteFile((fileIndex), (string)(targetPath), (byte*)((UIntPtr)hglobal.ToPointer()), (0), (num2));
								AndroidFileStream.CloseFile((fileIndex));
								if (num2 == 0)
								{
									break;
								}
								return;
							case 1:
								UnityEngine.Debug.LogError(("源文件无数据 : " + sourcePath));
								return;
							}
							num = 1;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							Marshal.FreeHGlobal(hglobal);
							break;
						}
					}
				}
				}
				num = 0;
			}
		}

		public void CloseFile(int fileIndex)
		{
			AndroidFileStream.CloseFile((fileIndex));
		}

		public unsafe byte[] LoadFromFile(short fileIndex, long position, int length)
		{
			int num = 4;
			byte[] value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					value = new byte[value.Length * 2];
					_temp[Thread.CurrentThread.ManagedThreadId] = value;
					goto IL_007a;
				case 2:
					value = new byte[8000];
					_temp[Thread.CurrentThread.ManagedThreadId] = value;
					goto IL_007a;
				case 3:
					num = ((value.Length < length) ? 0 : 1);
					break;
				default:
					if (!_temp.TryGetValue(Thread.CurrentThread.ManagedThreadId, out value))
					{
						num = 2;
						break;
					}
					goto IL_007a;
				case 1:
					{
						fixed (byte* ptr = &value[0])
						{
							AndroidFileStream.ReadAssetsBytesWithOffset((fileIndex), (string)(_fileIndex2Path[fileIndex]), (byte*)((UIntPtr)ptr), (position), (length));
						}
						fixed (byte* ptr2 = &System.Runtime.CompilerServices.Unsafe.AsRef<byte>((byte*)(uint)(0)))
						{
							return value;
						}
					}
					IL_007a:
					num = 3;
					break;
				}
			}
		}

		public unsafe byte[] LoadAllBytes(short fileIndex)
		{
			//The blocks IL_0007, IL_0027, IL_0030, IL_0039, IL_004b, IL_0095, IL_00a1, IL_00af, IL_00d2, IL_0100 are reachable both inside and outside the pinned region starting at IL_0092. ILSpy has duplicated these blocks in order to place them both within and outside the `fixed` statement.
			int num = 0;
			byte[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					fixed (byte* ptr = &array[0])
					{
						AndroidFileStream.ReadAssetsBytesWithOffset((fileIndex), (string)(_fileIndex2Path[fileIndex]), (byte*)((UIntPtr)ptr), (0), (num2));
					}
					while (true)
					{
						fixed (byte* ptr2 = &System.Runtime.CompilerServices.Unsafe.AsRef<byte>((byte*)(uint)(0)))
						{
							while (true)
							{
								IL_0039:
								num = 3;
								while (true)
								{
									switch (num)
									{
									case 1:
										fixed (byte* ptr = &array[0])
										{
											AndroidFileStream.ReadAssetsBytesWithOffset((fileIndex), (string)(_fileIndex2Path[fileIndex]), (byte*)((UIntPtr)ptr), (0), (num2));
										}
										goto end_IL_0007;
									case 2:
										num2 = 0;
										goto IL_0030;
									case 4:
										break;
									default:
										num2 = AndroidFileStream.GetLength((fileIndex), (string)(_fileIndex2Path[fileIndex]));
										if (num2 < 0)
										{
											num = 2;
											continue;
										}
										goto IL_0030;
									case 3:
										{
											AndroidFileStream.CloseFile((fileIndex));
											return array;
										}
										IL_0030:
										num = 4;
										continue;
									}
									array = new byte[num2];
									if (num2 > ExprUtility.Multiply((-1691519837), (0)))
									{
										num = 1;
										continue;
									}
									goto IL_0039;
									continue;
									end_IL_0007:
									break;
								}
								break;
							}
						}
					}
				case 2:
					num2 = 0;
					goto IL_0030_2;
				case 4:
					array = new byte[num2];
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 1 : 3);
					break;
				default:
					num2 = AndroidFileStream.GetLength((fileIndex), (string)(_fileIndex2Path[fileIndex]));
					if (num2 < 0)
					{
						num = 2;
						break;
					}
					goto IL_0030_2;
				case 3:
					{
						AndroidFileStream.CloseFile((fileIndex));
						return array;
					}
					IL_0030_2:
					num = 4;
					break;
				}
			}
		}

		public int GetFileLength(short fileIndex)
		{
			return AndroidFileStream.GetLength((fileIndex), (string)(_fileIndex2Path[fileIndex]));
		}

		public unsafe void LoadAllBytes(short fileIndex, byte[] buffer, int length)
		{
			fixed (byte* ptr = &buffer[ExprUtility.Multiply((-1691519837), (0))])
			{
				AndroidFileStream.ReadAssetsBytesWithOffset((fileIndex), (string)(_fileIndex2Path[fileIndex]), (byte*)((UIntPtr)ptr), (0), (length));
			}
			fixed (byte* ptr2 = &System.Runtime.CompilerServices.Unsafe.AsRef<byte>((byte*)(uint)(0)))
			{
				AndroidFileStream.CloseFile((fileIndex));
			}
		}

		public void Release()
		{
			AndroidFileStream.ReleaseAll();
		}
	}
}
