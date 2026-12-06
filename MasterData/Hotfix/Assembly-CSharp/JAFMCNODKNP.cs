using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using CommonFrameWork;

public class JAFMCNODKNP
{
	private string GILNGJDCDAF;

	private string OMMLLCIBLEJ;

	private string JPGJJOOAKAG;

	private int CJKICGNCEBJ = -1;

	private int LKMDJGEIFFJ = -1;

	private int OLLILFLDPKN = -1;

	[CompilerGenerated]
	private int FKIMPJPBBAA__BackingField;

	private bool NJGKICPJIHN;

	private bool BBOIBFNNBPH;

	private bool ECDJHJCJPHF;

	private bool IJBJGAOIOOL;

	private bool NKABEOGPEMC;

	private bool EIFCGMOMHAB;

	private bool FAJHBCEILIA;

	private Dictionary<int, bool> PBLMGDLEIEP = new Dictionary<int, bool>();

	public int BBHNAIEALAD
	{
		[CompilerGenerated]
		get
		{
			return FKIMPJPBBAA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FKIMPJPBBAA__BackingField = value;
		}
	}

	private string BMDFBCCIKLO(string FMBBPDFFBOA, int HNHNIDJHOGL, bool JJBNPCKNPAH)
	{
		//IL_000b: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0010: Stack underflow*/ < -1676685653058255545L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0010: Invalid branch target*/;
		}
		if ((int)/*Error near IL_001f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_001f: Invalid branch target*/;
	}

	private void OCONAMDCBCD()
	{
		if (IJBJGAOIOOL && NKABEOGPEMC && (EIFCGMOMHAB || FAJHBCEILIA))
		{
			NJGKICPJIHN = true;
		}
	}

	[CompilerGenerated]
	private void JCACMKECANE(int BFHNBHMGFHM)
	{
		BBHNAIEALAD = BFHNBHMGFHM;
		if (BFHNBHMGFHM != 0 && BFHNBHMGFHM > ClientConfig.ResVersion.Res)
		{
			INKFJBEFCKE();
		}
		else
		{
			NJGKICPJIHN = true;
		}
	}

	public bool EJDNGDNKGOK()
	{
		return NJGKICPJIHN;
	}

	private void AKDKGKBFKDK()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI -= NGEHDDFHPIM;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH -= FMKOMPIHILK;
	}

	public void Start()
	{
		BBOIBFNNBPH = false;
		NJGKICPJIHN = false;
		ECDJHJCJPHF = false;
		IJBJGAOIOOL = false;
		NKABEOGPEMC = false;
		EIFCGMOMHAB = false;
		FAJHBCEILIA = false;
		BBKAFKBNBFL();
		GameRoot.Instance.StartCoroutineSys(ResUtils.HLAEGMBHMHK((int BFHNBHMGFHM) =>
		{
			BBHNAIEALAD = BFHNBHMGFHM;
			if (BFHNBHMGFHM != 0 && BFHNBHMGFHM > ClientConfig.ResVersion.Res)
			{
				INKFJBEFCKE();
			}
			else
			{
				NJGKICPJIHN = true;
			}
		}));
	}

	private void FMKOMPIHILK(object KLEKEKBHFIK, ADFCBOHJHDB ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM.ADKKCCMNPCJ == OLLILFLDPKN)
		{
			FAJHBCEILIA = true;
			OCONAMDCBCD();
		}
		else if (ILCDDLDDHCM.ADKKCCMNPCJ == LKMDJGEIFFJ || ILCDDLDDHCM.ADKKCCMNPCJ == CJKICGNCEBJ)
		{
			AHGECBGBPGK();
		}
	}

	private void PGPNDKFMMBL()
	{
		int res = ClientConfig.ResVersion.Res;
		string fMBBPDFFBOA = $"{FFHMEDHDOCG.BHGBKIDALJL()}{FFHMEDHDOCG.MKPLGHLIBOA}{BBHNAIEALAD}";
		string bACMMHGFDBC = BMDFBCCIKLO(fMBBPDFFBOA, res, JJBNPCKNPAH: true);
		OLLILFLDPKN = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(JPGJJOOAKAG, bACMMHGFDBC);
	}

	private void NJFEPKGPBIK()
	{
		string arg = FFHMEDHDOCG.BHGBKIDALJL() + FFHMEDHDOCG.MKPLGHLIBOA;
		string fMBBPDFFBOA = $"{arg}{ClientConfig.ResVersion.Res}";
		string fMBBPDFFBOA2 = $"{arg}{BBHNAIEALAD}";
		string bACMMHGFDBC = BMDFBCCIKLO(fMBBPDFFBOA, -1, JJBNPCKNPAH: false);
		string bACMMHGFDBC2 = BMDFBCCIKLO(fMBBPDFFBOA2, -1, JJBNPCKNPAH: false);
		CJKICGNCEBJ = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(GILNGJDCDAF, bACMMHGFDBC);
		LKMDJGEIFFJ = Singleton<ILGCDGNEIGJ>.Instance.JNPPBAGDHKA(OMMLLCIBLEJ, bACMMHGFDBC2);
	}

	private void NGEHDDFHPIM(object KLEKEKBHFIK, KKLHGHOHIFL ILCDDLDDHCM)
	{
		if (ILCDDLDDHCM.ADKKCCMNPCJ == OLLILFLDPKN)
		{
			EIFCGMOMHAB = true;
		}
		else if (ILCDDLDDHCM.ADKKCCMNPCJ == CJKICGNCEBJ)
		{
			IJBJGAOIOOL = true;
		}
		else if (ILCDDLDDHCM.ADKKCCMNPCJ == LKMDJGEIFFJ)
		{
			NKABEOGPEMC = true;
		}
		OCONAMDCBCD();
	}

	public bool BEHJPHMPDJJ()
	{
		return BBOIBFNNBPH;
	}

	private void AHGECBGBPGK()
	{
		BBOIBFNNBPH = true;
		AKDKGKBFKDK();
	}

	private void INKFJBEFCKE()
	{
		string path = FFHMEDHDOCG.AFCJHBHEIOE();
		string path2 = Path.Combine(path, FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		if (!Directory.Exists(path2))
		{
			Directory.CreateDirectory(path2);
		}
		GILNGJDCDAF = Path.Combine(path, "Version_CurRes.txt");
		OMMLLCIBLEJ = Path.Combine(path, "Version_PreRes.txt");
		JPGJJOOAKAG = Path.Combine(path, "Version_PreResDiff.txt");
		if (File.Exists(GILNGJDCDAF))
		{
			File.Delete(GILNGJDCDAF);
		}
		if (File.Exists(OMMLLCIBLEJ))
		{
			File.Delete(OMMLLCIBLEJ);
		}
		if (File.Exists(JPGJJOOAKAG))
		{
			File.Delete(JPGJJOOAKAG);
		}
		PGPNDKFMMBL();
		NJFEPKGPBIK();
	}

	private void BBKAFKBNBFL()
	{
		Singleton<ILGCDGNEIGJ>.Instance.NNJJDFBCCEI += NGEHDDFHPIM;
		Singleton<ILGCDGNEIGJ>.Instance.CNIJGMKKHJH += FMKOMPIHILK;
	}

	public void GCOIBHGFMOC()
	{
		if (!ECDJHJCJPHF)
		{
			ECDJHJCJPHF = true;
			BBOIBFNNBPH = false;
			NJGKICPJIHN = false;
			AKDKGKBFKDK();
		}
	}
}
