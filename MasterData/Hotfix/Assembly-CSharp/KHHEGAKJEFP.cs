using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using CommonFrameWork;
using Framework.Runtime;
using LogEngine;
using StaticTable;

public class KHHEGAKJEFP : JCOLJOKIMOK
{
	private readonly GBDPDBMBIHC JKENNFEHHCF = new GBDPDBMBIHC();

	private LAJJBMCMHDI MILLLINGGND = new LAJJBMCMHDI();

	private readonly List<OBOJLHAINBO> FNKDACHGDGB = new List<OBOJLHAINBO>();

	private List<OBOJLHAINBO> JHOBJHIFBHC = new List<OBOJLHAINBO>();

	private JBMGDGGGIDD HCADPOLOELB;

	private JBMGDGGGIDD PJLBAMCBJIH;

	private JBMGDGGGIDD GOKLLNLBLHN;

	private string HKJABDNMBNG;

	private const int PGPJNOKHNOK = 5;

	private Queue<OBOJLHAINBO> CDAMOFNMLGG = new Queue<OBOJLHAINBO>();

	private Dictionary<int, OBOJLHAINBO> CFEKKFKCCMA = new Dictionary<int, OBOJLHAINBO>();

	private Dictionary<string, int> LDMNBGDONHI = new Dictionary<string, int>();

	private Dictionary<int, MPMPHOOPMFP> ADCBAGAGDPJ = new Dictionary<int, MPMPHOOPMFP>();

	private List<MPMPHOOPMFP> ELOOIIFAJJL = new List<MPMPHOOPMFP>();

	private readonly string IFOEIGMJEFK = ".gf";

	private ANMBJPNCFOB NJKOELJKOJL;

	private bool AHCJJOMEBMD;

	[CompilerGenerated]
	private long OCAAKGBNIGN__BackingField;

	private long OOLEFEBMBLM;

	public long MHJCBJMOKAC
	{
		[CompilerGenerated]
		get
		{
			return OCAAKGBNIGN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OCAAKGBNIGN__BackingField = value;
		}
	}

	public long PBHJOKJHEIF => MHJCBJMOKAC - OOLEFEBMBLM;

	public override void Update()
	{
		if (!LCDCJGGPKIN && !AHCJJOMEBMD)
		{
			CMHFBMJEHGA();
			PHGNFJJBOFH();
			MNBLKGPLHKI();
			IJKKNMGNEDI();
			ONMKLCNBEIG();
		}
	}

	private void EEBILBAFPJM(object KLEKEKBHFIK, CDJHLGGEBIP FJOHFBDLKDH)
	{
		if (CFEKKFKCCMA.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			CFEKKFKCCMA.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			ADCBAGAGDPJ.Add(FJOHFBDLKDH.ADKKCCMNPCJ, new MPMPHOOPMFP(FJOHFBDLKDH.ADKKCCMNPCJ, value));
		}
	}

	private void NAJMJHFFFEF()
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
		string lJOKKHADJFE = Path.Combine(HKJABDNMBNG, Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d"));
		DLFPGCDMLNA(ref HCADPOLOELB, lJOKKHADJFE);
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
		string lJOKKHADJFE2 = Path.Combine(HKJABDNMBNG, Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d"));
		DLFPGCDMLNA(ref PJLBAMCBJIH, lJOKKHADJFE2);
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
		string lJOKKHADJFE3 = Path.Combine(HKJABDNMBNG, Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d"));
		DLFPGCDMLNA(ref GOKLLNLBLHN, lJOKKHADJFE3);
	}

	protected void BBACOIJODHK(ref JBMGDGGGIDD KLNHMEDOAFO)
	{
		if (KLNHMEDOAFO == null)
		{
			return;
		}
		try
		{
			EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>()?.EHELIGCLBBL(KLNHMEDOAFO, JPBKGJINIHD: false);
		}
		catch (Exception ex)
		{
			LoggerHelper.Info(" ReleaseFileSystem Exception  ErrorMessage: " + ex.Message);
		}
	}

	[CompilerGenerated]
	private void FJDFIHAJPDM(object BPHHALPPCME)
	{
		AHCJJOMEBMD = false;
		EKELMLFAEFL();
	}

	protected void DLFPGCDMLNA(ref JBMGDGGGIDD KLNHMEDOAFO, string LJOKKHADJFE)
	{
		try
		{
			KLNHMEDOAFO = EBCIGDFPNIH.HFDJAMHIMAA<FileSystemComponent>()?.CHNGNFIBBGG(LJOKKHADJFE, EGBIDPMOOIH.ReadWrite);
		}
		catch (Exception ex)
		{
			LoggerHelper.Info(" LoadFileSystem Exception : FilePath: " + LJOKKHADJFE + ",  ErrorMessage: " + ex.Message);
		}
	}

	private void CMHFBMJEHGA()
	{
		if (!ResUtils.PGMMPLOMAHH() || NJKOELJKOJL.COGEDLDLOHH)
		{
			return;
		}
		AHCJJOMEBMD = true;
		FANBMNGPLKC();
		ResUtils.LBFEOLIAHPE((object BPHHALPPCME) =>
		{
			NJKOELJKOJL.COGEDLDLOHH = true;
			AHCJJOMEBMD = false;
			EKELMLFAEFL();
		}, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		}, (ulong)OOLEFEBMBLM);
	}

	public override void GCOIBHGFMOC()
	{
		LCDCJGGPKIN = true;
		AKDKGKBFKDK();
		COKCCMIBCIG();
		HFMBBHOJAHH();
		MILLLINGGND.NIJCKENBIHJ();
		FNKDACHGDGB.Clear();
		CDAMOFNMLGG.Clear();
		NJGKICPJIHN = false;
	}

	private void OEBPFPGPADC(MPMPHOOPMFP IJIACAFDKKG)
	{
		OBOJLHAINBO cLHLDHJBMIK = IJIACAFDKKG.CLHLDHJBMIK;
		if (CFEKKFKCCMA.Count < 5)
		{
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(cLHLDHJBMIK.GOKPNPOEGEA, cLHLDHJBMIK.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, cLHLDHJBMIK);
		}
		else
		{
			CDAMOFNMLGG.Enqueue(cLHLDHJBMIK);
		}
	}

	private void HFMBBHOJAHH()
	{
		BBACOIJODHK(ref HCADPOLOELB);
		BBACOIJODHK(ref PJLBAMCBJIH);
		BBACOIJODHK(ref GOKLLNLBLHN);
	}

	public void NIFFBGAIGGE(Queue<OBOJLHAINBO> CDAMOFNMLGG)
	{
		MHJCBJMOKAC = 0L;
		foreach (OBOJLHAINBO item in CDAMOFNMLGG)
		{
			MHJCBJMOKAC += item.EPFEHJOOPNG;
		}
	}

	public override bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	public void PHGNFJJBOFH()
	{
		long num = 0L;
		long num2 = 0L;
		foreach (OBOJLHAINBO item in CDAMOFNMLGG)
		{
			num += item.EPFEHJOOPNG;
		}
		foreach (KeyValuePair<int, OBOJLHAINBO> item2 in CFEKKFKCCMA)
		{
			num += item2.Value.EPFEHJOOPNG;
		}
		foreach (KeyValuePair<int, MPMPHOOPMFP> item3 in ADCBAGAGDPJ)
		{
			num2 += item3.Value.CLHLDHJBMIK.EPFEHJOOPNG - item3.Value.EPFEINIJADM;
		}
		OOLEFEBMBLM = num + num2;
	}

	private void KDMOOPENHBA(MPMPHOOPMFP IJIACAFDKKG)
	{
		if (IJIACAFDKKG.CLHLDHJBMIK.BPOBEPCMNIC.EndsWith(IFOEIGMJEFK))
		{
			PJLBAMCBJIH.BCIONBEEPJC(IJIACAFDKKG.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(IJIACAFDKKG.DHJJFJMHEAJ));
		}
		else
		{
			HCADPOLOELB.BCIONBEEPJC(IJIACAFDKKG.CLHLDHJBMIK.BPOBEPCMNIC, Encoding.ASCII.GetBytes(IJIACAFDKKG.DHJJFJMHEAJ));
		}
	}

	private void BBKAFKBNBFL()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += EFKKJILNHHJ;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += LOPJPBNANGG;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE += EEBILBAFPJM;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA += PIMOHFGMGNE;
	}

	private void PIMOHFGMGNE(object KLEKEKBHFIK, OKFFFBBGEJI FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			MPMPHOOPMFP value2 = value;
			value2.EPFEINIJADM = FJOHFBDLKDH.IKEMJHFGGOA;
			ADCBAGAGDPJ.set_Item(FJOHFBDLKDH.ADKKCCMNPCJ, value2);
		}
	}

	public override void FLKHFKCODLD()
	{
		base.FLKHFKCODLD();
		GCOIBHGFMOC();
	}

	private void CAKEEHJGEMJ(MPMPHOOPMFP IJIACAFDKKG)
	{
		KDMOOPENHBA(IJIACAFDKKG);
		if (IJIACAFDKKG.CLHLDHJBMIK.BPOBEPCMNIC.EndsWith(IFOEIGMJEFK))
		{
			if (File.Exists(IJIACAFDKKG.CLHLDHJBMIK.GOKPNPOEGEA))
			{
				JHOBJHIFBHC.Add(IJIACAFDKKG.CLHLDHJBMIK);
				MILLLINGGND.ECPEIJDGKPE(IJIACAFDKKG.CLHLDHJBMIK, HKJABDNMBNG);
			}
		}
		else
		{
			NJKOELJKOJL.ODIBCAAOLKN(IJIACAFDKKG.CLHLDHJBMIK);
		}
	}

	public override void FANBMNGPLKC()
	{
		base.FANBMNGPLKC();
		COKCCMIBCIG();
	}

	private void MNBLKGPLHKI()
	{
		ELOOIIFAJJL.Clear();
		JKENNFEHHCF.KOBMOFCIPGB(ELOOIIFAJJL);
		foreach (MPMPHOOPMFP item in ELOOIIFAJJL)
		{
			if (GOIPPGOAGEM(item))
			{
				CAKEEHJGEMJ(item);
			}
			else
			{
				OEBPFPGPADC(item);
			}
		}
	}

	[CompilerGenerated]
	private void JEPFMGFALJF(object BPHHALPPCME)
	{
		NJKOELJKOJL.COGEDLDLOHH = true;
		AHCJJOMEBMD = false;
		EKELMLFAEFL();
	}

	private void IJKKNMGNEDI()
	{
		FNKDACHGDGB.Clear();
		MILLLINGGND.KOBMOFCIPGB(FNKDACHGDGB);
		foreach (OBOJLHAINBO item in FNKDACHGDGB)
		{
			int num = -1;
			for (int i = 0; i < JHOBJHIFBHC.Count; i++)
			{
				if (JHOBJHIFBHC.get_Item(i).BPOBEPCMNIC == item.BPOBEPCMNIC)
				{
					num = i;
					break;
				}
			}
			if (num != -1)
			{
				JHOBJHIFBHC.RemoveAt(num);
			}
			GOKLLNLBLHN.BCIONBEEPJC(item.BPOBEPCMNIC, Encoding.ASCII.GetBytes(item.ABABDMGCIJF));
			NJKOELJKOJL.ODIBCAAOLKN(item);
		}
	}

	private bool GOIPPGOAGEM(MPMPHOOPMFP IJIACAFDKKG)
	{
		_ = IJIACAFDKKG.DHJJFJMHEAJ == IJIACAFDKKG.CLHLDHJBMIK.DHJJFJMHEAJ;
		return true;
	}

	private void IHOCPNJPALG(OBOJLHAINBO EAEPGOEEHOH)
	{
		int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(EAEPGOEEHOH.GOKPNPOEGEA, EAEPGOEEHOH.AEBLALNFAHP);
		CFEKKFKCCMA.Add(key, EAEPGOEEHOH);
	}

	[CompilerGenerated]
	private void PAICOAMFNCH(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEA*/;
	}

	public override void Start()
	{
		if (NJKOELJKOJL.KMHMLNKJACO == null || NJKOELJKOJL.KMHMLNKJACO.Count == 0)
		{
			NJGKICPJIHN = true;
			return;
		}
		Queue<OBOJLHAINBO> kONBIEMMDPB = new Queue<OBOJLHAINBO>(NJKOELJKOJL.KMHMLNKJACO);
		MPCNKJNKGOL();
		FDPDAKJBCLF(kONBIEMMDPB);
	}

	[CompilerGenerated]
	private void DNIFEILDKCF(object BPHHALPPCME)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEA*/;
	}

	private void LOPJPBNANGG(object KLEKEKBHFIK, ADFCBOHJHDB FJOHFBDLKDH)
	{
		LoggerHelper.Info(" DownloadFileError " + FJOHFBDLKDH.HLJNMHALGDL);
		if (!ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			return;
		}
		ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
		if (LDMNBGDONHI.TryGetValue(value.CLHLDHJBMIK.BPOBEPCMNIC, out var value2))
		{
			value2++;
			LoggerHelper.Info($" downloadfile {value.CLHLDHJBMIK.BPOBEPCMNIC} count {value2}   errormsg {FJOHFBDLKDH.HLJNMHALGDL}");
			if (value2 <= 3 || (FJOHFBDLKDH.HLJNMHALGDL.Contains("Timeout") && value2 < 10))
			{
				IHOCPNJPALG(value.CLHLDHJBMIK);
				LDMNBGDONHI.set_Item(value.CLHLDHJBMIK.BPOBEPCMNIC, value2);
			}
			else
			{
				LDMNBGDONHI.set_Item(value.CLHLDHJBMIK.BPOBEPCMNIC, 0);
				MOAPBPBHLDL();
			}
		}
		else
		{
			LoggerHelper.Info(" downloadfile " + value.CLHLDHJBMIK.BPOBEPCMNIC + " count  " + FJOHFBDLKDH.HLJNMHALGDL);
			LDMNBGDONHI.Add(value.CLHLDHJBMIK.BPOBEPCMNIC, 1);
			IHOCPNJPALG(value.CLHLDHJBMIK);
		}
	}

	private void MPCNKJNKGOL()
	{
		HKJABDNMBNG = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		MILLLINGGND.LPGHBBNLIFA(HKJABDNMBNG);
		NAJMJHFFFEF();
		BBKAFKBNBFL();
	}

	private void EBBABHHACCA()
	{
		int num = ((CDAMOFNMLGG.Count > 5) ? 5 : CDAMOFNMLGG.Count);
		for (int i = 0; i < num; i++)
		{
			OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	private void ONMKLCNBEIG()
	{
		if (ADCBAGAGDPJ.Count == 0 && CFEKKFKCCMA.Count == 0 && CDAMOFNMLGG.Count == 0 && JKENNFEHHCF != null && JKENNFEHHCF.ACICCCDGLIF() && JHOBJHIFBHC.Count == 0 && MILLLINGGND.ACICCCDGLIF())
		{
			NJGKICPJIHN = true;
		}
	}

	private void AKDKGKBFKDK()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= EFKKJILNHHJ;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= LOPJPBNANGG;
		Singleton<ILGCDGNEIGJ>.Instance.HACEEOIOGIE -= EEBILBAFPJM;
		Singleton<ILGCDGNEIGJ>.Instance.JLJIONOJOGA -= PIMOHFGMGNE;
	}

	private void EFKKJILNHHJ(object KLEKEKBHFIK, KKLHGHOHIFL FJOHFBDLKDH)
	{
		if (ADCBAGAGDPJ.TryGetValue(FJOHFBDLKDH.ADKKCCMNPCJ, out var value))
		{
			ADCBAGAGDPJ.Remove(FJOHFBDLKDH.ADKKCCMNPCJ);
			JKENNFEHHCF.ADGGLKKKMBD(value);
			if (value.CLHLDHJBMIK.BPOBEPCMNIC.EndsWith(IFOEIGMJEFK))
			{
				GOKLLNLBLHN?.GACHOMNKFBC(value.CLHLDHJBMIK.BPOBEPCMNIC);
			}
			BEPBIBFBOHC();
		}
	}

	public override void EKELMLFAEFL()
	{
		base.EKELMLFAEFL();
		EBBABHHACCA();
	}

	private void MOAPBPBHLDL()
	{
		FANBMNGPLKC();
		AHCJJOMEBMD = true;
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(108L), null, (object BPHHALPPCME) =>
		{
			AHCJJOMEBMD = false;
			EKELMLFAEFL();
		}, (object BPHHALPPCME) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEA*/;
		});
	}

	private void FDPDAKJBCLF(Queue<OBOJLHAINBO> KONBIEMMDPB)
	{
		CDAMOFNMLGG = KONBIEMMDPB;
		NIFFBGAIGGE(CDAMOFNMLGG);
		int num = ((CDAMOFNMLGG.Count > 5) ? 5 : CDAMOFNMLGG.Count);
		for (int i = 0; i < num; i++)
		{
			OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	private void BEPBIBFBOHC()
	{
		if (!LCDCJGGPKIN && CDAMOFNMLGG.Count > 0)
		{
			OBOJLHAINBO value = CDAMOFNMLGG.Dequeue();
			int key = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(value.GOKPNPOEGEA, value.AEBLALNFAHP);
			CFEKKFKCCMA.Add(key, value);
		}
	}

	private void COKCCMIBCIG()
	{
		foreach (KeyValuePair<int, OBOJLHAINBO> item in CFEKKFKCCMA)
		{
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item.Key);
			CDAMOFNMLGG.Enqueue(item.Value);
		}
		CFEKKFKCCMA.Clear();
		foreach (KeyValuePair<int, MPMPHOOPMFP> item2 in ADCBAGAGDPJ)
		{
			Singleton<ILGCDGNEIGJ>.Instance.DAFGLBMLMBJ(item2.Key);
			CDAMOFNMLGG.Enqueue(item2.Value.CLHLDHJBMIK);
		}
		ADCBAGAGDPJ.Clear();
	}

	public KHHEGAKJEFP(ANMBJPNCFOB IIHMKDNGOAA)
	{
		NJKOELJKOJL = IIHMKDNGOAA;
	}
}
