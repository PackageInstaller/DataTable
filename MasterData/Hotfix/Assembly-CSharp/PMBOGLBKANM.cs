using System;
using System.IO;
using System.Runtime.InteropServices;

public static class PMBOGLBKANM
{
	public static class HJHBGNIOEKN
	{
		private const int CNPEDPDCPLP = 4096;

		private static IntPtr JBCAAIEFKCD = IntPtr.Zero;

		private static int PBPPKPNCMPB = 0;

		private static object EBBNMEKOBKL = new object();

		public static int FOJJFONAPLC => PBPPKPNCMPB;

		internal static byte[] HGBIIOIBCDE<T>(T DFLHKKPLGNO, int KCDELAJPGLB)
		{
			if (KCDELAJPGLB < 0)
			{
				throw new Exception("Structure size is invalid.");
			}
			lock (EBBNMEKOBKL)
			{
				KHLIGDNBOJN(KCDELAJPGLB);
				Marshal.StructureToPtr(DFLHKKPLGNO, JBCAAIEFKCD, fDeleteOld: true);
				byte[] array = new byte[KCDELAJPGLB];
				Marshal.Copy(JBCAAIEFKCD, array, 0, KCDELAJPGLB);
				return array;
			}
		}

		public static void NLKEOCGBAKC()
		{
			lock (EBBNMEKOBKL)
			{
				if (JBCAAIEFKCD != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(JBCAAIEFKCD);
					JBCAAIEFKCD = IntPtr.Zero;
					PBPPKPNCMPB = 0;
				}
			}
		}

		internal static T CNJCKOCFKHN<T>(int KCDELAJPGLB, byte[] EJAPKFKLGAL)
		{
			return CNJCKOCFKHN<T>(KCDELAJPGLB, EJAPKFKLGAL, 0);
		}

		public static void HGBIIOIBCDE<T>(T DFLHKKPLGNO, byte[] PLDNADKNAIA, int INLLLLLKLDA)
		{
			HGBIIOIBCDE(DFLHKKPLGNO, Marshal.SizeOf(typeof(T)), PLDNADKNAIA, INLLLLLKLDA);
		}

		public static byte[] HGBIIOIBCDE<T>(T DFLHKKPLGNO)
		{
			return HGBIIOIBCDE(DFLHKKPLGNO, Marshal.SizeOf(typeof(T)));
		}

		internal static void HGBIIOIBCDE<T>(T DFLHKKPLGNO, int KCDELAJPGLB, byte[] PLDNADKNAIA)
		{
			HGBIIOIBCDE(DFLHKKPLGNO, KCDELAJPGLB, PLDNADKNAIA, 0);
		}

		public static T CNJCKOCFKHN<T>(byte[] EJAPKFKLGAL, int INLLLLLKLDA)
		{
			return CNJCKOCFKHN<T>(Marshal.SizeOf(typeof(T)), EJAPKFKLGAL, INLLLLLKLDA);
		}

		public static void KHLIGDNBOJN(int ONJPKPLENNC)
		{
			if (ONJPKPLENNC < 0)
			{
				throw new Exception("Ensure size is invalid.");
			}
			lock (EBBNMEKOBKL)
			{
				if (JBCAAIEFKCD == IntPtr.Zero || PBPPKPNCMPB < ONJPKPLENNC)
				{
					NLKEOCGBAKC();
					int num = (ONJPKPLENNC - 1 + 4096) / 4096 * 4096;
					JBCAAIEFKCD = Marshal.AllocHGlobal(num);
					PBPPKPNCMPB = num;
				}
			}
		}

		public static void HGBIIOIBCDE<T>(T DFLHKKPLGNO, byte[] PLDNADKNAIA)
		{
			HGBIIOIBCDE(DFLHKKPLGNO, Marshal.SizeOf(typeof(T)), PLDNADKNAIA, 0);
		}

		internal static T CNJCKOCFKHN<T>(int KCDELAJPGLB, byte[] EJAPKFKLGAL, int INLLLLLKLDA)
		{
			if (KCDELAJPGLB < 0)
			{
				throw new Exception("Structure size is invalid.");
			}
			if (EJAPKFKLGAL == null)
			{
				throw new Exception("Buffer is invalid.");
			}
			if (INLLLLLKLDA < 0)
			{
				throw new Exception("Start index is invalid.");
			}
			if (INLLLLLKLDA + KCDELAJPGLB > EJAPKFKLGAL.Length)
			{
				throw new Exception("Buffer length is not enough.");
			}
			lock (EBBNMEKOBKL)
			{
				KHLIGDNBOJN(KCDELAJPGLB);
				Marshal.Copy(EJAPKFKLGAL, INLLLLLKLDA, JBCAAIEFKCD, KCDELAJPGLB);
				return (T)Marshal.PtrToStructure(JBCAAIEFKCD, typeof(T));
			}
		}

		public static T CNJCKOCFKHN<T>(byte[] EJAPKFKLGAL)
		{
			return CNJCKOCFKHN<T>(Marshal.SizeOf(typeof(T)), EJAPKFKLGAL, 0);
		}

		internal static void HGBIIOIBCDE<T>(T DFLHKKPLGNO, int KCDELAJPGLB, byte[] PLDNADKNAIA, int INLLLLLKLDA)
		{
			if (KCDELAJPGLB < 0)
			{
				throw new Exception("Structure size is invalid.");
			}
			if (PLDNADKNAIA == null)
			{
				throw new Exception("Result is invalid.");
			}
			if (INLLLLLKLDA < 0)
			{
				throw new Exception("Start index is invalid.");
			}
			if (INLLLLLKLDA + KCDELAJPGLB > PLDNADKNAIA.Length)
			{
				throw new Exception("Result length is not enough.");
			}
			lock (EBBNMEKOBKL)
			{
				KHLIGDNBOJN(KCDELAJPGLB);
				Marshal.StructureToPtr(DFLHKKPLGNO, JBCAAIEFKCD, fDeleteOld: true);
				Marshal.Copy(JBCAAIEFKCD, PLDNADKNAIA, INLLLLLKLDA, KCDELAJPGLB);
			}
		}
	}

	public static class FGFCFJOFAJM
	{
		public static string OGIJHIBNNGD(string LJOKKHADJFE)
		{
			string text = GLNHAEHMHJM(LJOKKHADJFE);
			if (text == null)
			{
				return null;
			}
			if (!text.Contains("://"))
			{
				return ("file:///" + text).Replace("file:////", "file:///");
			}
			return text;
		}

		public static bool EMLADOLNPEC(string MOGHFEMCPCJ)
		{
			if (string.IsNullOrEmpty(MOGHFEMCPCJ))
			{
				throw new Exception("Directory name is invalid.");
			}
			try
			{
				if (!Directory.Exists(MOGHFEMCPCJ))
				{
					return false;
				}
				string[] directories = Directory.GetDirectories(MOGHFEMCPCJ, "*");
				int num = directories.Length;
				string[] array = directories;
				for (int i = 0; i < array.Length; i++)
				{
					if (EMLADOLNPEC(array[i]))
					{
						num--;
					}
				}
				if (num > 0)
				{
					return false;
				}
				if (Directory.GetFiles(MOGHFEMCPCJ, "*").Length != 0)
				{
					return false;
				}
				Directory.Delete(MOGHFEMCPCJ);
				return true;
			}
			catch
			{
				return false;
			}
		}

		public static string GLNHAEHMHJM(string LJOKKHADJFE)
		{
			return LJOKKHADJFE?.Replace('\\', '/');
		}
	}
}
