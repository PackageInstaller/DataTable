using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using Ionic.Zip;
using LogEngine;
using UnityEngine;

public class LAJJBMCMHDI
{
	private class CFKMGGDIFFE : MHENBDMLMAE
	{
		public string KMJFHKHIHJC;

		private readonly byte[] NOEFAMMNMFD = new byte[1024];

		private OBOJLHAINBO KIOHHMACDFC;

		private LAJJBMCMHDI MILLLINGGND;

		private string MAONLOJCJOJ = "";

		public void LPGHBBNLIFA(LAJJBMCMHDI OFGNONAHJIK, OBOJLHAINBO ABPEFOGDPBE, string CJJNMIGJJCD)
		{
			KIOHHMACDFC = ABPEFOGDPBE;
			MILLLINGGND = OFGNONAHJIK;
			MAONLOJCJOJ = CJJNMIGJJCD;
		}

		private void GPLPDGOJGLH(object KLEKEKBHFIK, ExtractProgressEventArgs CJJBMMHGLCC)
		{
		}

		public void DMGINPEHEGH(object DCNCKLOKFJM)
		{
			bool flag = false;
			string text = KIOHHMACDFC.GOKPNPOEGEA;
			string text2 = text;
			string text3 = MAONLOJCJOJ;
			if (KIOHHMACDFC.GOKPNPOEGEA.Length > 240)
			{
				flag = true;
			}
			if (!flag)
			{
				using ZipFile zipFile = new ZipFile(text);
				foreach (string entryFileName in zipFile.EntryFileNames)
				{
					if ((MAONLOJCJOJ + "/" + entryFileName).Length > 240)
					{
						flag = true;
						break;
					}
				}
			}
			if (flag)
			{
				string fileName = Path.GetFileName(text);
				text3 = Path.GetPathRoot(text) + "/gftemp";
				if (!Directory.Exists(text3))
				{
					Directory.CreateDirectory(text3);
				}
				text2 = Path.Combine(text3, fileName);
				new FileInfo("\\\\?\\" + text).CopyTo("\\\\?\\" + text2, overwrite: true);
			}
			KIOHHMACDFC.ABABDMGCIJF = string.Empty;
			try
			{
				using (ZipFile zipFile2 = new ZipFile(text2))
				{
					foreach (ZipEntry entry in zipFile2.Entries)
					{
						string text4 = entry.FileName;
						if (entry.FileName.Contains("08dfe7d89b6fe56375d6dfec87ffcc8a"))
						{
							text4 = text4 + ":" + entry.UncompressedSize;
							LoggerHelper.Info(" saveFileName " + text4);
						}
						if (string.IsNullOrEmpty(KIOHHMACDFC.ABABDMGCIJF))
						{
							KIOHHMACDFC.ABABDMGCIJF = text4;
							continue;
						}
						ref string aBABDMGCIJF = ref KIOHHMACDFC.ABABDMGCIJF;
						aBABDMGCIJF = aBABDMGCIJF + "\n" + text4;
					}
					zipFile2.ExtractProgress += GPLPDGOJGLH;
					zipFile2.ExtractAll(text3, ExtractExistingFileAction.OverwriteSilently);
					if (flag)
					{
						foreach (string entryFileName2 in zipFile2.EntryFileNames)
						{
							string iMJEPJKHLDA = Path.Combine(text3, entryFileName2);
							string iHGGDAAAJIO = Path.Combine(MAONLOJCJOJ, entryFileName2);
							BMGACFOFHMJ.NPLHDJANGAI(iMJEPJKHLDA, iHGGDAAAJIO);
						}
					}
				}
				BMGACFOFHMJ.MJDJGCKFIPP(text2);
				if (text != text2)
				{
					BMGACFOFHMJ.MJDJGCKFIPP(text);
				}
				MILLLINGGND.HCPBACGFJIA(this, KIOHHMACDFC);
			}
			catch (Exception ex)
			{
				Debug.LogError(" UnzipError " + ex.Message);
				if (ex.Message.Contains("Sharing violation"))
				{
					string fileName2 = Path.GetFileName(KIOHHMACDFC.ABABDMGCIJF);
					if (!string.IsNullOrEmpty(fileName2) && fileName2.StartsWith("Loading_Movie") && fileName2.EndsWith(".usm"))
					{
						MILLLINGGND.HCPBACGFJIA(this, KIOHHMACDFC);
					}
				}
			}
		}

		public void Clear()
		{
			KMJFHKHIHJC = null;
			KIOHHMACDFC = default;
			MILLLINGGND = null;
			MAONLOJCJOJ = null;
			Array.Clear(NOEFAMMNMFD, 0, NOEFAMMNMFD.Length);
		}
	}

	private readonly Dictionary<string, OBOJLHAINBO> DBIJMAEPELL = new Dictionary<string, OBOJLHAINBO>();

	private readonly List<OBOJLHAINBO> GEDGHHIEFLM = new List<OBOJLHAINBO>();

	private readonly global::CBJBMMNFNCJ<CFKMGGDIFFE> KBCHMPNNCGD = new global::CBJBMMNFNCJ<CFKMGGDIFFE>(8);

	private const string OLMFICOIBJB = "gftemp";

	private bool LDCNDFHFJEI;

	private string HCMNGMLHENF = "";

	public void NIJCKENBIHJ()
	{
		lock (DBIJMAEPELL)
		{
			lock (GEDGHHIEFLM)
			{
				DBIJMAEPELL.Clear();
				GEDGHHIEFLM.Clear();
			}
		}
	}

	private void PPOPKKCLPBP(object DCNCKLOKFJM)
	{
		string hCMNGMLHENF = HCMNGMLHENF;
		if (Directory.Exists(hCMNGMLHENF))
		{
			string[] fileSystemEntries = Directory.GetFileSystemEntries(hCMNGMLHENF, "*", SearchOption.AllDirectories);
			foreach (string text in fileSystemEntries)
			{
				if ((text.EndsWith(".tmp") || text.EndsWith(".PendingOverwrite")) && File.Exists(text))
				{
					try
					{
						File.Delete(text);
					}
					catch (Exception)
					{
					}
				}
			}
		}
		BMGACFOFHMJ.LGDDEBMJAOD(Path.GetPathRoot(HCMNGMLHENF) + "/gftemp");
		LDCNDFHFJEI = true;
		BGAMGBHKJPA();
	}

	public void LPGHBBNLIFA(string EJPGHAJGCPP)
	{
		LDCNDFHFJEI = false;
		HCMNGMLHENF = EJPGHAJGCPP;
		ThreadPool.QueueUserWorkItem(PPOPKKCLPBP);
	}

	public bool ACICCCDGLIF()
	{
		lock (DBIJMAEPELL)
		{
			lock (GEDGHHIEFLM)
			{
				return DBIJMAEPELL.Count == 0 && GEDGHHIEFLM.Count == 0;
			}
		}
	}

	private void BGAMGBHKJPA()
	{
		lock (DBIJMAEPELL)
		{
			if (DBIJMAEPELL.Count <= 0)
			{
				return;
			}
			foreach (KeyValuePair<string, OBOJLHAINBO> item in DBIJMAEPELL)
			{
				CFKMGGDIFFE cFKMGGDIFFE = KBCHMPNNCGD.KIOMHMGBHLJ();
				cFKMGGDIFFE.LPGHBBNLIFA(this, item.Value, HCMNGMLHENF);
				ThreadPool.QueueUserWorkItem(cFKMGGDIFFE.DMGINPEHEGH);
			}
		}
	}

	public void ECPEIJDGKPE(OBOJLHAINBO ABPEFOGDPBE, string CJJNMIGJJCD)
	{
		lock (DBIJMAEPELL)
		{
			DBIJMAEPELL.Add(ABPEFOGDPBE.BPOBEPCMNIC, ABPEFOGDPBE);
			if (LDCNDFHFJEI)
			{
				CFKMGGDIFFE cFKMGGDIFFE = KBCHMPNNCGD.KIOMHMGBHLJ();
				cFKMGGDIFFE.LPGHBBNLIFA(this, ABPEFOGDPBE, CJJNMIGJJCD);
				ThreadPool.QueueUserWorkItem(cFKMGGDIFFE.DMGINPEHEGH);
			}
		}
	}

	private void HCPBACGFJIA(MHENBDMLMAE KPIIFNPNNOD, OBOJLHAINBO ABPEFOGDPBE)
	{
		lock (DBIJMAEPELL)
		{
			lock (GEDGHHIEFLM)
			{
				DBIJMAEPELL.Remove(ABPEFOGDPBE.BPOBEPCMNIC);
				GEDGHHIEFLM.Add(ABPEFOGDPBE);
				CFKMGGDIFFE bPNAMLNEDMJ = (CFKMGGDIFFE)KPIIFNPNNOD;
				KBCHMPNNCGD.GCOIBHGFMOC(bPNAMLNEDMJ);
			}
		}
	}

	public void KOBMOFCIPGB(List<OBOJLHAINBO> FKGHHEFKOEN)
	{
		lock (DBIJMAEPELL)
		{
			lock (GEDGHHIEFLM)
			{
				FKGHHEFKOEN.AddRange(GEDGHHIEFLM);
				GEDGHHIEFLM.Clear();
			}
		}
	}
}
