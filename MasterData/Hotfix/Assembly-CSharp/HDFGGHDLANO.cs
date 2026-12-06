using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class HDFGGHDLANO
{
	private struct LPFPMMFHOLE
	{
		public int OCIPEFDNGOB;

		public int ADFJIOPPCGK;
	}

	private const int GGEFCJLHGEC = 8388608;

	private static void GACHOMNKFBC(string LJOKKHADJFE)
	{
		if (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer)
		{
			if (LJOKKHADJFE.Length > 240)
			{
				if (!LJOKKHADJFE.StartsWith("\\\\?\\"))
				{
					LJOKKHADJFE = "\\\\?\\" + LJOKKHADJFE;
				}
				new FileInfo(LJOKKHADJFE).Delete();
			}
			else
			{
				File.Delete(LJOKKHADJFE);
			}
		}
		else
		{
			File.Delete(LJOKKHADJFE);
		}
	}

	internal static string BOMONMLHHHF(string LJOKKHADJFE)
	{
		if ((Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer) && LJOKKHADJFE.Length > 240 && !LJOKKHADJFE.StartsWith("\\\\?\\"))
		{
			LJOKKHADJFE = "\\\\?\\" + LJOKKHADJFE;
		}
		return LJOKKHADJFE;
	}

	public static void Update()
	{
	}

	public HDFGGHDLANO()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public unsafe static void PJPLIMNJELH()
	{
		string text;
		if (Application.isEditor)
		{
			text = Path.Combine(Application.dataPath.Replace("Assets", ""), "LocalCache/Log/");
		}
		else
		{
			text = ((Application.platform != RuntimePlatform.WindowsPlayer) ? Path.Combine(Application.persistentDataPath, "LocalCache/Log/") : Path.Combine(Application.dataPath, "LocalCache/Log/"));
		}
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		string[] files = Directory.GetFiles(text, "*.bin_c*");
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		string[] array = files;
		foreach (string text2 in array)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
			if (!dictionary.TryGetValue(fileNameWithoutExtension, out var value))
			{
				value = new List<string>();
				dictionary.Add(fileNameWithoutExtension, value);
			}
			value.Add(text2);
		}
		byte[] array2 = new byte[8192];
		foreach (KeyValuePair<string, List<string>> item in dictionary)
		{
			string text3 = BOMONMLHHHF(Path.Combine(text, item.Key + ".bin"));
			string text4 = BOMONMLHHHF(Path.Combine(text, item.Key + "_last.bin_temp"));
			string path = BOMONMLHHHF(Path.Combine(text, item.Key + "_last.bin"));
			List<string> list = new List<string>();
			if (item.Value.Count > 100)
			{
				SortedDictionary<int, string> sortedDictionary = new SortedDictionary<int, string>();
				foreach (string item2 in item.Value)
				{
					sortedDictionary.Add(int.Parse(item2.Substring(item2.IndexOf(".bin_c") + ".bin_c".Length)), item2);
				}
				int num = 0;
				foreach (KeyValuePair<int, string> item3 in sortedDictionary)
				{
					if (num < 100)
					{
						list.Add(item3.Value);
					}
					else
					{
						GACHOMNKFBC(item3.Value);
					}
					num++;
				}
			}
			else
			{
				list.AddRange(item.Value);
			}
			if (File.Exists(text3))
			{
				using (FileStream fileStream = new FileStream(text4, FileMode.OpenOrCreate, FileAccess.ReadWrite))
				{
					fileStream.SetLength(0L);
					byte[] array3 = new byte[8];
					using (FileStream fileStream2 = new FileStream(text3, FileMode.Open, FileAccess.Read))
					{
						int num2 = fileStream2.Read(array3, 0, array3.Length);
						fileStream.Write(array3, 0, array3.Length);
						int num3 = array3.Length;
						if (num2 == num3)
						{
							int num4 = BitConverter.ToInt32(array3, 4);
							while (num4 > fileStream2.Position)
							{
								int count = fileStream2.Read(array2, 0, array2.Length);
								fileStream.Write(array2, 0, count);
							}
						}
					}
					byte[] array4 = new byte[UnsafeUtility.SizeOf<LPFPMMFHOLE>()];
					foreach (string item4 in list)
					{
						using FileStream fileStream3 = new FileStream(BOMONMLHHHF(item4), FileMode.Open, FileAccess.Read);
						if (fileStream3.Read(array4, 0, array4.Length) != array4.Length)
						{
							continue;
						}
						LPFPMMFHOLE lPFPMMFHOLE = default;
						fixed (byte* ptr = array4)
						{
							lPFPMMFHOLE = *(LPFPMMFHOLE*)ptr;
						}
						while (lPFPMMFHOLE.ADFJIOPPCGK > fileStream3.Position && lPFPMMFHOLE.ADFJIOPPCGK <= 8388608)
						{
							int count2 = Math.Min(lPFPMMFHOLE.ADFJIOPPCGK - (int)fileStream3.Position, array2.Length);
							fileStream3.Read(array2, 0, count2);
							fileStream.Write(array2, 0, count2);
						}
					}
					long position = fileStream.Position;
					fixed (byte* ptr2 = array3)
					{
						((int*)ptr2)[1] = (int)position;
					}
					fileStream.Position = 0L;
					fileStream.Write(array3, 0, array3.Length);
				}
				using GZipStream gZipStream = new GZipStream(new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite), CompressionMode.Compress);
				using FileStream fileStream4 = new FileStream(text4, FileMode.Open, FileAccess.Read);
				int count3;
				while ((count3 = fileStream4.Read(array2, 0, array2.Length)) > 0)
				{
					gZipStream.Write(array2, 0, count3);
				}
			}
			GACHOMNKFBC(text4);
			array = files;
			for (int i = 0; i < array.Length; i++)
			{
				GACHOMNKFBC(array[i]);
			}
			GACHOMNKFBC(text3);
		}
	}
}
