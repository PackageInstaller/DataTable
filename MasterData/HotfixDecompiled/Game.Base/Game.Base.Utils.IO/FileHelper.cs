namespace Game.Base.Utils.IO
{
	public static class FileHelper
	{
		public static List<string> GetAllFiles(string dir, string searchPattern = "*")
		{
			List<string> list = new List<string>();
			FileHelper.GetAllFiles((List<string>)(list), (string)(dir), (string)(searchPattern));
			return list;
		}

		public static void GetAllFiles(List<string> files, string dir, string searchPattern = "*")
		{
			int num = 1;
			string[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					string text = array[num2];
					FileHelper.GetAllFiles((List<string>)(files), (string)(text), (string)(searchPattern));
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005a;
				}
				case 3:
					num = ((num2 >= array.Length) ? 0 : 4);
					break;
				default:
					array = Directory.GetFiles(dir);
					num2 = 0;
					goto IL_0096;
				case 0:
					array = Directory.GetDirectories(dir);
					num2 = 0;
					goto IL_005a;
				case 4:
				{
					string item = array[num2];
					files.Add(item);
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0096;
				}
				case 5:
					{
						if (num2 < array.Length)
						{
							num = 2;
							break;
						}
						return;
					}
					IL_005a:
					num = 5;
					break;
					IL_0096:
					num = 3;
					break;
				}
			}
		}

		public static void CleanDirectory(string dir)
		{
			int num = 2;
			int num2 = default;
			string[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < array.Length) ? 4 : 6);
					break;
				case 3:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 1;
					break;
				case 5:
					array = Directory.GetDirectories(dir);
					num2 = 0;
					goto IL_0062;
				default:
					if (!Directory.Exists(dir))
					{
						return;
					}
					num = 5;
					break;
				case 6:
					array = Directory.GetFiles(dir);
					num2 = 0;
					goto IL_0045;
				case 1:
					File.Delete(array[num2]);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0045;
				case 4:
					{
						Directory.Delete(array[num2], (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0);
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0062;
					}
					IL_0045:
					num = 3;
					break;
					IL_0062:
					num = 0;
					break;
				}
			}
		}

		public static void CopyDirectory(string srcDir, string tgtDir)
		{
			int num = 5;
			FileInfo[] files = default;
			int num2 = default;
			DirectoryInfo directoryInfo = default;
			DirectoryInfo directoryInfo2 = default;
			DirectoryInfo[] directories = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					File.Copy(files[num2].FullName, Path.Combine(directoryInfo.FullName, files[num2].Name), (byte)(1) != 0);
					num2 += 1;
					goto IL_00ee;
				default:
					directoryInfo2 = new DirectoryInfo(srcDir);
					directoryInfo = new DirectoryInfo(tgtDir);
					num = ((!directoryInfo.FullName.StartsWith(directoryInfo2.FullName, (StringComparison)ExprUtility.Xor((-2097817526), (-2097817525)))) ? 7 : 1);
					break;
				case 8:
					files = directoryInfo2.GetFiles();
					num2 = 0;
					goto IL_00ee;
				case 6:
					num = ((num2 < files.Length) ? 2 : 9);
					break;
				case 1:
					throw new Exception("父目录不能拷贝到子目录！");
				case 9:
					directories = directoryInfo2.GetDirectories();
					num3 = 0;
					goto IL_00d6;
				case 7:
					if (!directoryInfo2.Exists)
					{
						return;
					}
					num = 4;
					break;
				case 0:
					if (num3 < directories.Length)
					{
						num = 3;
						break;
					}
					return;
				case 3:
					FileHelper.CopyDirectory((string)(directories[num3].FullName), (string)(Path.Combine(directoryInfo.FullName, directories[num3].Name)));
					num3 = ExprUtility.Add((num3), (1));
					goto IL_00d6;
				case 4:
					{
						if (!directoryInfo.Exists)
						{
							directoryInfo.Create();
						}
						num = 8;
						break;
					}
					IL_00ee:
					num = 6;
					break;
					IL_00d6:
					num = 0;
					break;
				}
			}
		}

		public static void ReplaceExtensionName(string srcDir, string extensionName, string newExtensionName)
		{
			int num = 3;
			int num2 = default;
			string[] array = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_014b;
				case 0:
					FileHelper.ReplaceExtensionName((string)(array[num2]), (string)(extensionName), (string)(newExtensionName));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e0;
				case 5:
					File.Move(text, text.Substring(0, text.IndexOf(extensionName)) + newExtensionName);
					File.Delete(text);
					goto IL_008c;
				case 8:
					array = Directory.GetDirectories(srcDir);
					num2 = 0;
					goto IL_00e0;
				case 1:
					num = ((num2 >= array.Length) ? 8 : 7);
					break;
				default:
					if (Directory.Exists(srcDir))
					{
						num = 4;
						break;
					}
					return;
				case 7:
					text = array[num2];
					if (text.EndsWith(extensionName))
					{
						num = 5;
						break;
					}
					goto IL_008c;
				case 4:
					array = Directory.GetFiles(srcDir);
					num2 = 0;
					goto IL_014b;
				case 2:
					{
						if (num2 >= array.Length)
						{
							return;
						}
						num = 0;
						break;
					}
					IL_008c:
					num = 6;
					break;
					IL_00e0:
					num = 2;
					break;
					IL_014b:
					num = 1;
					break;
				}
			}
		}
	}
}
