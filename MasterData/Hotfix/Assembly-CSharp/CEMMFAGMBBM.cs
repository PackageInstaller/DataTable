using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using CommonFrameWork;
using Framework.Runtime;
using Ionic.Zip;

public class CEMMFAGMBBM
{
	private struct NEKNHEAHIIA
	{
		public string BPOBEPCMNIC;

		public string GOKPNPOEGEA;

		public string DHJJFJMHEAJ;

		public string AEBLALNFAHP;

		public long EPFEHJOOPNG;

		public string ABABDMGCIJF;
	}

	private struct MLHFOPGPOHE(int LKKIOGEINOL, NEKNHEAHIIA CBJNHMPKKCN)
	{
		public int GPKEOGECABD = LKKIOGEINOL;

		public NEKNHEAHIIA CLHLDHJBMIK = CBJNHMPKKCN;

		public long EPFEINIJADM = 0L;

		public string DHJJFJMHEAJ = null;
	}

	public enum AJIFLNNCBCG
	{
		None,
		Downloading,
		CalculateMd5,
		UnZip,
		Finish
	}

	private class BEHCGEHHMNI
	{
		private class NLMNLDHJLHB : MHENBDMLMAE
		{
			public string KMJFHKHIHJC;

			private readonly byte[] NOEFAMMNMFD = new byte[1024];

			private MLHFOPGPOHE KIOHHMACDFC;

			private MD5CryptoServiceProvider KADDIPDMLEG = new MD5CryptoServiceProvider();

			private BEHCGEHHMNI JKENNFEHHCF;

			public void LPGHBBNLIFA(BEHCGEHHMNI BEINECJEPML, MLHFOPGPOHE ABPEFOGDPBE)
			{
				KIOHHMACDFC = ABPEFOGDPBE;
				JKENNFEHHCF = BEINECJEPML;
			}

			public void HEDCMEFGMLE(object DCNCKLOKFJM)
			{
				using FileStream inputStream = File.OpenRead(KIOHHMACDFC.CLHLDHJBMIK.GOKPNPOEGEA);
				string text = BitConverter.ToString(KADDIPDMLEG.ComputeHash(inputStream));
				KMJFHKHIHJC = text.Replace("-", "");
				JKENNFEHHCF.JMEHBPKAECB(this, KIOHHMACDFC);
			}

			public void Clear()
			{
				KMJFHKHIHJC = null;
				KIOHHMACDFC = default;
				JKENNFEHHCF = null;
				Array.Clear(NOEFAMMNMFD, 0, NOEFAMMNMFD.Length);
			}
		}

		private readonly Dictionary<string, MLHFOPGPOHE> CHCMHIOIOBD = new Dictionary<string, MLHFOPGPOHE>();

		private readonly List<MLHFOPGPOHE> GEDGHHIEFLM = new List<MLHFOPGPOHE>();

		private readonly global::CBJBMMNFNCJ<NLMNLDHJLHB> GAAKNFDDCID = new global::CBJBMMNFNCJ<NLMNLDHJLHB>(8);

		public bool ACICCCDGLIF()
		{
			lock (CHCMHIOIOBD)
			{
				lock (GEDGHHIEFLM)
				{
					return CHCMHIOIOBD.Count == 0 && GEDGHHIEFLM.Count == 0;
				}
			}
		}

		private void JMEHBPKAECB(MHENBDMLMAE KPIIFNPNNOD, MLHFOPGPOHE ABPEFOGDPBE)
		{
			lock (CHCMHIOIOBD)
			{
				lock (GEDGHHIEFLM)
				{
					NLMNLDHJLHB nLMNLDHJLHB = (NLMNLDHJLHB)KPIIFNPNNOD;
					CHCMHIOIOBD.Remove(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC);
					MLHFOPGPOHE item = ABPEFOGDPBE;
					item.DHJJFJMHEAJ = nLMNLDHJLHB.KMJFHKHIHJC;
					GEDGHHIEFLM.Add(item);
					GAAKNFDDCID.GCOIBHGFMOC(nLMNLDHJLHB);
				}
			}
		}

		public void KOBMOFCIPGB(List<MLHFOPGPOHE> EKHEGHBFPLO)
		{
			lock (CHCMHIOIOBD)
			{
				lock (GEDGHHIEFLM)
				{
					EKHEGHBFPLO.AddRange(GEDGHHIEFLM);
					GEDGHHIEFLM.Clear();
				}
			}
		}

		public void ADGGLKKKMBD(MLHFOPGPOHE ABPEFOGDPBE)
		{
			lock (CHCMHIOIOBD)
			{
				CHCMHIOIOBD.Add(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC, ABPEFOGDPBE);
				NLMNLDHJLHB nLMNLDHJLHB = GAAKNFDDCID.KIOMHMGBHLJ();
				nLMNLDHJLHB.LPGHBBNLIFA(this, ABPEFOGDPBE);
				ThreadPool.QueueUserWorkItem(nLMNLDHJLHB.HEDCMEFGMLE);
			}
		}

		public void NIJCKENBIHJ()
		{
			lock (CHCMHIOIOBD)
			{
				lock (GEDGHHIEFLM)
				{
					CHCMHIOIOBD.Clear();
					GEDGHHIEFLM.Clear();
				}
			}
		}
	}

	private class GLBBPDEKILH
	{
		private class EEMIDFDBNHH : MHENBDMLMAE
		{
			public string KMJFHKHIHJC;

			private readonly byte[] NOEFAMMNMFD = new byte[1024];

			private NEKNHEAHIIA KIOHHMACDFC;

			private GLBBPDEKILH MILLLINGGND;

			private string MAONLOJCJOJ = "";

			public void DMGINPEHEGH(object DCNCKLOKFJM)
			{
				bool flag = false;
				string gOKPNPOEGEA = KIOHHMACDFC.GOKPNPOEGEA;
				string text = gOKPNPOEGEA;
				string text2 = MAONLOJCJOJ;
				if (KIOHHMACDFC.GOKPNPOEGEA.Length > 240)
				{
					flag = true;
				}
				if (!flag)
				{
					using ZipFile zipFile = new ZipFile(gOKPNPOEGEA);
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
					string fileName = Path.GetFileName(gOKPNPOEGEA);
					text2 = Path.GetPathRoot(gOKPNPOEGEA) + "/gftemp";
					if (!Directory.Exists(text2))
					{
						Directory.CreateDirectory(text2);
					}
					text = Path.Combine(text2, fileName);
					new FileInfo("\\\\?\\" + gOKPNPOEGEA).CopyTo("\\\\?\\" + text, overwrite: true);
				}
				KIOHHMACDFC.ABABDMGCIJF = string.Empty;
				using (ZipFile zipFile2 = new ZipFile(text))
				{
					foreach (ZipEntry entry in zipFile2.Entries)
					{
						if (string.IsNullOrEmpty(KIOHHMACDFC.ABABDMGCIJF))
						{
							KIOHHMACDFC.ABABDMGCIJF = entry.FileName;
							continue;
						}
						ref string aBABDMGCIJF = ref KIOHHMACDFC.ABABDMGCIJF;
						aBABDMGCIJF = aBABDMGCIJF + "\n" + entry.FileName;
					}
					zipFile2.ExtractProgress += GPLPDGOJGLH;
					zipFile2.ExtractAll(text2, ExtractExistingFileAction.OverwriteSilently);
					if (flag)
					{
						foreach (string entryFileName2 in zipFile2.EntryFileNames)
						{
							string iMJEPJKHLDA = Path.Combine(text2, entryFileName2);
							string iHGGDAAAJIO = Path.Combine(MAONLOJCJOJ, entryFileName2);
							BMGACFOFHMJ.NPLHDJANGAI(iMJEPJKHLDA, iHGGDAAAJIO);
						}
					}
				}
				BMGACFOFHMJ.MJDJGCKFIPP(text);
				if (gOKPNPOEGEA != text)
				{
					BMGACFOFHMJ.MJDJGCKFIPP(gOKPNPOEGEA);
				}
				MILLLINGGND.HCPBACGFJIA(this, KIOHHMACDFC);
			}

			public void Clear()
			{
				KMJFHKHIHJC = null;
				KIOHHMACDFC = default;
				MILLLINGGND = null;
				MAONLOJCJOJ = null;
				Array.Clear(NOEFAMMNMFD, 0, NOEFAMMNMFD.Length);
			}

			public void LPGHBBNLIFA(GLBBPDEKILH OFGNONAHJIK, NEKNHEAHIIA ABPEFOGDPBE, string CJJNMIGJJCD)
			{
				KIOHHMACDFC = ABPEFOGDPBE;
				MILLLINGGND = OFGNONAHJIK;
				MAONLOJCJOJ = CJJNMIGJJCD;
			}

			private void GPLPDGOJGLH(object KLEKEKBHFIK, ExtractProgressEventArgs CJJBMMHGLCC)
			{
			}
		}

		private readonly Dictionary<string, NEKNHEAHIIA> DBIJMAEPELL = new Dictionary<string, NEKNHEAHIIA>();

		private readonly List<NEKNHEAHIIA> GEDGHHIEFLM = new List<NEKNHEAHIIA>();

		private readonly global::CBJBMMNFNCJ<EEMIDFDBNHH> KBCHMPNNCGD = new global::CBJBMMNFNCJ<EEMIDFDBNHH>(8);

		private const string OLMFICOIBJB = "gftemp";

		private bool LDCNDFHFJEI;

		private string HCMNGMLHENF = "";

		public void KOBMOFCIPGB(List<NEKNHEAHIIA> FKGHHEFKOEN)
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

		public void LPGHBBNLIFA(string EJPGHAJGCPP)
		{
			LDCNDFHFJEI = false;
			HCMNGMLHENF = EJPGHAJGCPP;
			ThreadPool.QueueUserWorkItem(PPOPKKCLPBP);
		}

		private void BGAMGBHKJPA()
		{
			lock (DBIJMAEPELL)
			{
				if (DBIJMAEPELL.Count <= 0)
				{
					return;
				}
				foreach (KeyValuePair<string, NEKNHEAHIIA> item in DBIJMAEPELL)
				{
					EEMIDFDBNHH eEMIDFDBNHH = KBCHMPNNCGD.KIOMHMGBHLJ();
					eEMIDFDBNHH.LPGHBBNLIFA(this, item.Value, HCMNGMLHENF);
					ThreadPool.QueueUserWorkItem(eEMIDFDBNHH.DMGINPEHEGH);
				}
			}
		}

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

		private void HCPBACGFJIA(MHENBDMLMAE KPIIFNPNNOD, NEKNHEAHIIA ABPEFOGDPBE)
		{
			lock (DBIJMAEPELL)
			{
				lock (GEDGHHIEFLM)
				{
					DBIJMAEPELL.Remove(ABPEFOGDPBE.BPOBEPCMNIC);
					GEDGHHIEFLM.Add(ABPEFOGDPBE);
					EEMIDFDBNHH bPNAMLNEDMJ = (EEMIDFDBNHH)KPIIFNPNNOD;
					KBCHMPNNCGD.GCOIBHGFMOC(bPNAMLNEDMJ);
				}
			}
		}

		public void ECPEIJDGKPE(NEKNHEAHIIA ABPEFOGDPBE, string CJJNMIGJJCD)
		{
			lock (DBIJMAEPELL)
			{
				DBIJMAEPELL.Add(ABPEFOGDPBE.BPOBEPCMNIC, ABPEFOGDPBE);
				if (LDCNDFHFJEI)
				{
					EEMIDFDBNHH eEMIDFDBNHH = KBCHMPNNCGD.KIOMHMGBHLJ();
					eEMIDFDBNHH.LPGHBBNLIFA(this, ABPEFOGDPBE, CJJNMIGJJCD);
					ThreadPool.QueueUserWorkItem(eEMIDFDBNHH.DMGINPEHEGH);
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
			LDCNDFHFJEI = true;
			BGAMGBHKJPA();
		}
	}

	private JBMGDGGGIDD ALHHMHBGPNG;

	private JBMGDGGGIDD HELBOEABFPF;

	private List<MLHFOPGPOHE> CPNIKALGJGN = new List<MLHFOPGPOHE>();

	private Dictionary<int, MLHFOPGPOHE> ADCBAGAGDPJ = new Dictionary<int, MLHFOPGPOHE>();

	private Dictionary<int, NEKNHEAHIIA> CFEKKFKCCMA = new Dictionary<int, NEKNHEAHIIA>();

	private bool JKHCHNPJIIM;

	private Queue<NEKNHEAHIIA> CDAMOFNMLGG = new Queue<NEKNHEAHIIA>();

	private Dictionary<string, int> LDMNBGDONHI = new Dictionary<string, int>();

	private List<MLHFOPGPOHE> ELOOIIFAJJL = new List<MLHFOPGPOHE>();

	private readonly byte[] FDABHAKCBBL = new byte[32];

	private List<NEKNHEAHIIA> JHOBJHIFBHC = new List<NEKNHEAHIIA>();

	private int BDMFOIJELIP = 3;

	private string HKJABDNMBNG;

	private long CMEDILEMJGK;

	private long PPCPAJIBDII;

	private bool IHJMLFAMNHL;

	private int DGBFDIDPCFL;

	private Action LJFOHCPCGPE;

	private readonly BEHCGEHHMNI JKENNFEHHCF = new BEHCGEHHMNI();

	private GLBBPDEKILH MILLLINGGND = new GLBBPDEKILH();

	private long OJMHEKIDFND;

	private long PPNAFJDEJOM;

	public long JPCLPFHCANI(int LEMFLOLEKCJ)
	{
		DGBFDIDPCFL = LEMFLOLEKCJ;
		string path = FFHMEDHDOCG.AFCJHBHEIOE() + "Version_D.txt";
		string text = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{ClientConfig.ResVersion.Res}";
		string text2 = FFHMEDHDOCG.BHGBKIDALJL() + FFHMEDHDOCG.MKPLGHLIBOA;
		HKJABDNMBNG = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		long num = 0L;
		foreach (string item2 in File.ReadLines(path))
		{
			string[] array = item2.Split(FOLNGIKNDAM.MGNBHHBDMLM);
			string text3 = array[0];
			if (CAOJHKDDDIB(text3, LEMFLOLEKCJ))
			{
				long num2 = long.Parse(array[2]);
				string arg = text;
				if (array.Length >= 4)
				{
					string text4 = array[3];
					text = text2 + text4;
					arg = text;
				}
				string aEBLALNFAHP = string.Format(text3, arg);
				string gOKPNPOEGEA = string.Format(text3, HKJABDNMBNG);
				NEKNHEAHIIA item = new NEKNHEAHIIA
				{
					AEBLALNFAHP = aEBLALNFAHP,
					BPOBEPCMNIC = text3,
					GOKPNPOEGEA = gOKPNPOEGEA,
					EPFEHJOOPNG = num2,
					DHJJFJMHEAJ = array[1]
				};
				num += num2;
				CDAMOFNMLGG.Enqueue(item);
			}
		}
		CMEDILEMJGK = num;
		return num;
	}

	public void CECOBJBHBGA()
	{
		foreach (MLHFOPGPOHE item in CPNIKALGJGN)
		{
			JKENNFEHHCF.ADGGLKKKMBD(item);
		}
	}

	private string NGIHPJHLILL(int LEMFLOLEKCJ)
	{
		foreach (object value in Enum.GetValues(typeof(DMKMMCGGAKC)))
		{
			if (LEMFLOLEKCJ == (int)value)
			{
				return value.ToString().ToUpper();
			}
		}
		return "NotFind";
	}

	public void LKDHGMAEBKI()
	{
		List<MLHFOPGPOHE> list = new List<MLHFOPGPOHE>();
		JKENNFEHHCF.KOBMOFCIPGB(list);
		foreach (MLHFOPGPOHE item in list)
		{
			ALHHMHBGPNG.BCIONBEEPJC(item.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.DHJJFJMHEAJ));
		}
	}

	public bool EEKHENGNOEL()
	{
		return MILLLINGGND.ACICCCDGLIF();
	}

	public void IJKKNMGNEDI()
	{
		List<NEKNHEAHIIA> list = new List<NEKNHEAHIIA>();
		MILLLINGGND.KOBMOFCIPGB(list);
		foreach (NEKNHEAHIIA item in list)
		{
			HELBOEABFPF.BCIONBEEPJC(item.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.ABABDMGCIJF));
		}
		PPNAFJDEJOM += list.Count;
	}

	private bool KLGJDCJAJPK(string KMLIJMOLDBD)
	{
		foreach (object value in Enum.GetValues(typeof(DMKMMCGGAKC)))
		{
			if (KMLIJMOLDBD.StartsWith(value.ToString()))
			{
				return true;
			}
		}
		return false;
	}

	public void FDGDNCIGGFN()
	{
		Singleton<AccountNetCmdHandler>.Instance.GIPHJFCFLJC |= 1 << DGBFDIDPCFL;
		LJFOHCPCGPE?.Invoke();
	}

	private bool CAOJHKDDDIB(string OICLNGFHCKK, int LEMFLOLEKCJ)
	{
		if (!OICLNGFHCKK.EndsWith(".gf"))
		{
			return false;
		}
		string[] array = OICLNGFHCKK.Split(FOLNGIKNDAM.CKOIMEADDLI);
		if (array.Length < 2)
		{
			return false;
		}
		string text = array[1];
		if (!KLGJDCJAJPK(text))
		{
			return false;
		}
		string value = NGIHPJHLILL(LEMFLOLEKCJ);
		if (text.StartsWith(value))
		{
			return true;
		}
		return false;
	}

	public bool JMMMGMMFLNN()
	{
		if (JKENNFEHHCF.ACICCCDGLIF())
		{
			return true;
		}
		return false;
	}

	public void GCOIBHGFMOC()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= EFKKJILNHHJ;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= LOPJPBNANGG;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE -= EEBILBAFPJM;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= PIMOHFGMGNE;
		FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		if (fileSystemComponent != null)
		{
			if (ALHHMHBGPNG != null)
			{
				fileSystemComponent.EHELIGCLBBL(ALHHMHBGPNG, JPBKGJINIHD: false);
				ALHHMHBGPNG = null;
			}
			if (HELBOEABFPF != null)
			{
				fileSystemComponent.EHELIGCLBBL(HELBOEABFPF, JPBKGJINIHD: false);
				HELBOEABFPF = null;
			}
		}
	}

	public long HMAEGCOBEND()
	{
		return OJMHEKIDFND;
	}

	public long NIBCCJHDOKG()
	{
		if (IHJMLFAMNHL)
		{
			BEFGOBJLNDA();
			IHJMLFAMNHL = false;
		}
		return PPCPAJIBDII;
	}

	public long NPPNHNAHGFF()
	{
		return CMEDILEMJGK;
	}

	private void BEPBIBFBOHC()
	{
		if (CDAMOFNMLGG.Count > 0)
		{
			NEKNHEAHIIA value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	public void JLAEICKHJAJ()
	{
		MILLLINGGND.LPGHBBNLIFA(HKJABDNMBNG);
		foreach (NEKNHEAHIIA item in JHOBJHIFBHC)
		{
			MILLLINGGND.ECPEIJDGKPE(item, HKJABDNMBNG);
		}
		OJMHEKIDFND = JHOBJHIFBHC.Count;
	}

	private void EFKKJILNHHJ(object KLEKEKBHFIK, KKLHGHOHIFL FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			BEPBIBFBOHC();
			KFOKHMLKPKJ(value);
			IHJMLFAMNHL = true;
		}
	}

	private void LOPJPBNANGG(object KLEKEKBHFIK, ADFCBOHJHDB FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			if (!FJOHFBDLKDH.HLJNMHALGDL.Contains("404"))
			{
				CDAMOFNMLGG.Enqueue(value.CLHLDHJBMIK);
			}
			BEPBIBFBOHC();
		}
	}

	private void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
	{
		FileSystemComponent fileSystemComponent = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>();
		try
		{
			KLNHMEDOAFO = fileSystemComponent.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
		}
		catch (Exception)
		{
			File.Delete(LJOKKHADJFE);
		}
	}

	private void BEFGOBJLNDA()
	{
		long num = 0L;
		foreach (NEKNHEAHIIA item in CDAMOFNMLGG)
		{
			num += item.EPFEHJOOPNG;
		}
		foreach (KeyValuePair<int, MLHFOPGPOHE> item2 in ADCBAGAGDPJ)
		{
			num += item2.Value.CLHLDHJBMIK.EPFEHJOOPNG - item2.Value.EPFEINIJADM;
		}
		foreach (KeyValuePair<int, NEKNHEAHIIA> item3 in CFEKKFKCCMA)
		{
			num += item3.Value.EPFEHJOOPNG;
		}
		PPCPAJIBDII = CMEDILEMJGK - num;
	}

	private void PIMOHFGMGNE(object KLEKEKBHFIK, OKFFFBBGEJI FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			MLHFOPGPOHE value2 = value;
			value2.EPFEINIJADM = FJOHFBDLKDH.IKEMJHFGGOA;
			ADCBAGAGDPJ.set_Item(FJOHFBDLKDH.ADKKCCMNPCJ, value2);
			IHJMLFAMNHL = true;
		}
	}

	private void KFOKHMLKPKJ(MLHFOPGPOHE ABPEFOGDPBE)
	{
		HELBOEABFPF?.GACHOMNKFBC(ABPEFOGDPBE.CLHLDHJBMIK.BPOBEPCMNIC);
		JHOBJHIFBHC.Add(ABPEFOGDPBE.CLHLDHJBMIK);
		CPNIKALGJGN.Add(ABPEFOGDPBE);
	}

	public void LPGHBBNLIFA()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += EFKKJILNHHJ;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += LOPJPBNANGG;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE += EEBILBAFPJM;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += PIMOHFGMGNE;
	}

	public long OCDIALAOAGC()
	{
		return PPNAFJDEJOM;
	}

	private void EEBILBAFPJM(object KLEKEKBHFIK, CDJHLGGEBIP FJOHFBDLKDH)
	{
		if (CFEKKFKCCMA.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			CFEKKFKCCMA.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			ADCBAGAGDPJ.Add(FJOHFBDLKDH.ADKKCCMNPCJ, new MLHFOPGPOHE(FJOHFBDLKDH.ADKKCCMNPCJ, value));
		}
	}

	public float AAJJEFCHHEO()
	{
		if (CMEDILEMJGK != 0L)
		{
			return (float)NIBCCJHDOKG() * 1f / (float)CMEDILEMJGK;
		}
		return 0f;
	}

	public float KABNDCDKIEJ()
	{
		if (OJMHEKIDFND != 0L)
		{
			return (float)PPNAFJDEJOM * 1f / (float)OJMHEKIDFND;
		}
		return 0f;
	}

	public void FDPDAKJBCLF(Action JJKNCOLEFOO)
	{
		LJFOHCPCGPE = JJKNCOLEFOO;
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
		string fileName = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
		string fileName2 = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		string text = Path.Combine(HKJABDNMBNG, fileName);
		if (File.Exists(text))
		{
			DLFPGCDMLNA(ref ALHHMHBGPNG, text);
		}
		string text2 = Path.Combine(HKJABDNMBNG, fileName2);
		if (File.Exists(text2))
		{
			DLFPGCDMLNA(ref HELBOEABFPF, text2);
		}
		int num = ((CDAMOFNMLGG.Count > BDMFOIJELIP) ? BDMFOIJELIP : CDAMOFNMLGG.Count);
		for (int i = 0; i < num; i++)
		{
			NEKNHEAHIIA value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	public bool GBJAKENCAAA()
	{
		if (CDAMOFNMLGG.Count == 0 && CFEKKFKCCMA.Count == 0 && ADCBAGAGDPJ.Count == 0)
		{
			return true;
		}
		return false;
	}
}
