using System;
using System.Collections.Generic;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

public static class IPMDNNDABLG
{
	public abstract class HGDKODNDLCC
	{
		public virtual bool FMPNNELGJKL(ZipEntry AKOPIEPIMGE)
		{
			return true;
		}

		public virtual void BINLFPDDFCJ(ZipEntry AKOPIEPIMGE)
		{
		}

		protected HGDKODNDLCC()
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

		public virtual void CPBMNOHGBKN(bool PLDNADKNAIA)
		{
		}
	}

	public abstract class PGAIANGDHPF
	{
		public virtual void LCGGPFOEDNE(ZipEntry AKOPIEPIMGE)
		{
		}

		protected PGAIANGDHPF()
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

		public virtual void CPBMNOHGBKN(bool PLDNADKNAIA)
		{
		}

		public virtual bool FAKADNJIOCD(ZipEntry AKOPIEPIMGE)
		{
			return true;
		}
	}

	public static bool NONLIKKLOLB(byte[] KOKPCIDIJMM, string GAKGIKHKHOG, string EDHNDFBAKKB = null, PGAIANGDHPF CMOCDKNOJPM = null)
	{
		if (KOKPCIDIJMM == null || string.IsNullOrEmpty(GAKGIKHKHOG))
		{
			CMOCDKNOJPM?.CPBMNOHGBKN(PLDNADKNAIA: false);
			return false;
		}
		bool flag = NONLIKKLOLB(new MemoryStream(KOKPCIDIJMM), GAKGIKHKHOG, EDHNDFBAKKB, CMOCDKNOJPM);
		if (!flag)
		{
			CMOCDKNOJPM?.CPBMNOHGBKN(PLDNADKNAIA: false);
		}
		return flag;
	}

	private static bool PNPNDDMGFEF(string HCMBANMOMIJ, string DMEOKAHDIAJ, ZipOutputStream NIDDBLOCDFL, HGDKODNDLCC KBLPHKEOBIP = null)
	{
		ZipEntry zipEntry = null;
		FileStream fileStream = null;
		try
		{
			zipEntry = new ZipEntry(DMEOKAHDIAJ + "/" + Path.GetFileName(HCMBANMOMIJ));
			zipEntry.DateTime = DateTime.Now;
			if (KBLPHKEOBIP != null && !KBLPHKEOBIP.FMPNNELGJKL(zipEntry))
			{
				return true;
			}
			fileStream = File.OpenRead(HCMBANMOMIJ);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			fileStream.Close();
			zipEntry.Size = array.Length;
			NIDDBLOCDFL.PutNextEntry(zipEntry);
			NIDDBLOCDFL.Write(array, 0, array.Length);
		}
		catch (Exception ex)
		{
			Debug.LogError("[ZipUtility.ZipFile]: " + ex.ToString());
			return false;
		}
		finally
		{
			if (fileStream != null)
			{
				fileStream.Close();
				fileStream.Dispose();
			}
		}
		KBLPHKEOBIP?.BINLFPDDFCJ(zipEntry);
		return true;
	}

	private static bool CDGHLNEGOJA(string LJOKKHADJFE, string DMEOKAHDIAJ, ZipOutputStream NIDDBLOCDFL, HGDKODNDLCC KBLPHKEOBIP = null)
	{
		ZipEntry zipEntry = null;
		try
		{
			zipEntry = new ZipEntry(Path.Combine(DMEOKAHDIAJ, Path.GetFileName(LJOKKHADJFE) + "/"));
			zipEntry.DateTime = DateTime.Now;
			zipEntry.Size = 0L;
			if (KBLPHKEOBIP != null && !KBLPHKEOBIP.FMPNNELGJKL(zipEntry))
			{
				return true;
			}
			NIDDBLOCDFL.PutNextEntry(zipEntry);
			NIDDBLOCDFL.Flush();
			string[] files = Directory.GetFiles(LJOKKHADJFE);
			for (int i = 0; i < files.Length; i++)
			{
				if (!files[i].EndsWith(".meta"))
				{
					PNPNDDMGFEF(files[i], Path.Combine(DMEOKAHDIAJ, Path.GetFileName(LJOKKHADJFE)), NIDDBLOCDFL, KBLPHKEOBIP);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[ZipUtility.ZipDirectory]: " + ex.ToString());
			return false;
		}
		string[] directories = Directory.GetDirectories(LJOKKHADJFE);
		for (int j = 0; j < directories.Length; j++)
		{
			if (!CDGHLNEGOJA(directories[j], Path.Combine(DMEOKAHDIAJ, Path.GetFileName(LJOKKHADJFE)), NIDDBLOCDFL, KBLPHKEOBIP))
			{
				return false;
			}
		}
		KBLPHKEOBIP?.BINLFPDDFCJ(zipEntry);
		return true;
	}

	public static bool BDBADONMDIL(IEnumerable<string> FNGCNACNPPI, string GKAPMHIAHGK, int ECNHLADCDGE, string EDHNDFBAKKB = null, HGDKODNDLCC KBLPHKEOBIP = null)
	{
		if (FNGCNACNPPI == null || string.IsNullOrEmpty(GKAPMHIAHGK))
		{
			KBLPHKEOBIP?.CPBMNOHGBKN(PLDNADKNAIA: false);
			return false;
		}
		using (ZipOutputStream zipOutputStream = new ZipOutputStream(File.Create(GKAPMHIAHGK)))
		{
			zipOutputStream.SetLevel(ECNHLADCDGE);
			if (!string.IsNullOrEmpty(EDHNDFBAKKB))
			{
				zipOutputStream.Password = EDHNDFBAKKB;
			}
			bool flag = false;
			foreach (string item in FNGCNACNPPI)
			{
				if (Directory.Exists(item))
				{
					flag |= CDGHLNEGOJA(item, string.Empty, zipOutputStream, KBLPHKEOBIP);
				}
				else if (File.Exists(item))
				{
					flag |= PNPNDDMGFEF(item, string.Empty, zipOutputStream, KBLPHKEOBIP);
				}
			}
			zipOutputStream.Finish();
			zipOutputStream.Close();
			KBLPHKEOBIP?.CPBMNOHGBKN(flag);
		}
		return true;
	}

	public static bool NONLIKKLOLB(Stream EOCGOCIDNAN, string GAKGIKHKHOG, string EDHNDFBAKKB = null, PGAIANGDHPF CMOCDKNOJPM = null)
	{
		if (EOCGOCIDNAN == null || string.IsNullOrEmpty(GAKGIKHKHOG))
		{
			CMOCDKNOJPM?.CPBMNOHGBKN(PLDNADKNAIA: false);
			return false;
		}
		if (!Directory.Exists(GAKGIKHKHOG))
		{
			Directory.CreateDirectory(GAKGIKHKHOG);
		}
		using (ZipInputStream zipInputStream = new ZipInputStream(EOCGOCIDNAN))
		{
			if (!string.IsNullOrEmpty(EDHNDFBAKKB))
			{
				zipInputStream.Password = EDHNDFBAKKB;
			}
			ZipEntry zipEntry = null;
			while ((zipEntry = zipInputStream.GetNextEntry()) != null)
			{
				if (string.IsNullOrEmpty(zipEntry.Name) || (CMOCDKNOJPM != null && !CMOCDKNOJPM.FAKADNJIOCD(zipEntry)))
				{
					continue;
				}
				string path = Path.Combine(GAKGIKHKHOG, zipEntry.Name);
				if (zipEntry.IsDirectory)
				{
					Directory.CreateDirectory(path);
					continue;
				}
				try
				{
					using FileStream fileStream = File.Create(path);
					byte[] array = new byte[1024];
					while (true)
					{
						int num = zipInputStream.Read(array, 0, array.Length);
						if (num <= 0)
						{
							break;
						}
						fileStream.Write(array, 0, num);
					}
					CMOCDKNOJPM?.LCGGPFOEDNE(zipEntry);
				}
				catch (Exception ex)
				{
					Debug.LogError("[ZipUtility.UnzipFile]: " + ex.ToString());
					CMOCDKNOJPM?.CPBMNOHGBKN(PLDNADKNAIA: false);
					return false;
				}
			}
		}
		CMOCDKNOJPM?.CPBMNOHGBKN(PLDNADKNAIA: true);
		return true;
	}

	public static bool NONLIKKLOLB(string HCMBANMOMIJ, string GAKGIKHKHOG, string EDHNDFBAKKB = null, PGAIANGDHPF ODAIOAMKOBB = null)
	{
		if (string.IsNullOrEmpty(HCMBANMOMIJ) || string.IsNullOrEmpty(GAKGIKHKHOG))
		{
			ODAIOAMKOBB?.CPBMNOHGBKN(PLDNADKNAIA: false);
			return false;
		}
		try
		{
			return NONLIKKLOLB(File.OpenRead(HCMBANMOMIJ), GAKGIKHKHOG, EDHNDFBAKKB, ODAIOAMKOBB);
		}
		catch (Exception ex)
		{
			Debug.LogError("[ZipUtility.UnzipFile]: " + ex.ToString());
			ODAIOAMKOBB?.CPBMNOHGBKN(PLDNADKNAIA: false);
			return false;
		}
	}
}
