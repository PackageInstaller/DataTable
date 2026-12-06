using CommonFrameWork;
using GF2.Message;

public static class OIIOOCMHDAO
{
	public static void GHLAAEBKPKE(uint BBADBPKMNDA, uint ODMIBDPNFMB)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.H5ClickLog, null, new NLPLMDIKNMG
		{
			FCOKPLKDGLF = BBADBPKMNDA,
			POJKBGCNNDB = ODMIBDPNFMB
		});
	}

	public static void EDGILLAOMKA(bool LNNJAJPDCIK, int FHHHHHIMABG, uint PAPNJOHELJJ, long GOABFOMAKED)
	{
		DAEPCEPHHMC dAEPCEPHHMC = new DAEPCEPHHMC
		{
			OMBDIJEFBBF = (LNNJAJPDCIK ? 1u : 2u),
			BHOIKAIOJIH = (uint)FHHHHHIMABG,
			AKLDKDNDKIP = PAPNJOHELJJ,
			LGLCMOEFFGN = GOABFOMAKED
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GridOptLog, null, dAEPCEPHHMC);
	}

	public static void KBMNAPPHEIC(uint IHCHOJFOAAJ)
	{
		if (IHCHOJFOAAJ != 0)
		{
			GHLAAEBKPKE(IHCHOJFOAAJ, 1u);
		}
	}

	public static void DFODCGCCCOM(LDIPGFPJHDH DJAAJNKDANC)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlatformMiniGamesLog, null, DJAAJNKDANC);
	}

	public static void AMFGFCBLEDG(uint NFOKFNJACEE, uint JJBPJAPNEKF = 0u, uint EAPBDNAAOOL = 0u)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.GeneralJumpLog, null, new AHGAIOPCMFC
		{
			EJNGLLMEPID = NFOKFNJACEE,
			LEEOJJADBJO = JJBPJAPNEKF,
			FOJDEDODOCM = EAPBDNAAOOL
		});
	}

	public static void BHJPHIBLIAB(uint KDLHGDCFANE, uint MOCNOCHBIGD, uint KBDDCINKOPH, uint DEFOAMHMDLH, uint EMOAEIIAJCD, uint JDOAEINPJFL)
	{
		OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(EMOAEIIAJCD);
		if (dataById != null)
		{
			long iEPCHPLIGJL = 0L;
			if (new GHFHPHDBMKO(FFHMEDHDOCG.AFCJHBHEIOE()).KHKKDBDAEGM(out var JEBLCNHOKLF) && JEBLCNHOKLF.StageInto != null)
			{
				iEPCHPLIGJL = JEBLCNHOKLF.StageInto.Id;
			}
			GPPJADEBCDK gPPJADEBCDK = new GPPJADEBCDK
			{
				BAOEPAKCDLP = KDLHGDCFANE,
				JCGILBILHAN = JDOAEINPJFL,
				IEFLEGHBKJN = KBDDCINKOPH,
				GICFPAGICGE = dataById.GICFPAGICGE,
				IEPCHPLIGJL = iEPCHPLIGJL,
				MIABIJBFLBE = dataById.INBEPFFJIJG,
				NAEJIDJEDKH = DEFOAMHMDLH,
				HJOKACKLMNH = MOCNOCHBIGD
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.EndlessTowerRestart, null, gPPJADEBCDK);
		}
	}

	public static void FKFDJMPHOPJ(uint LJIIFBMDKCB, uint JCMDFIOIMBL, uint BBADBPKMNDA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.ReturnActivityJumpLog, null, new MEEENMLCLML
		{
			LJIIFBMDKCB = LJIIFBMDKCB,
			MLFCLCHOPGI = JCMDFIOIMBL,
			FCOKPLKDGLF = BBADBPKMNDA
		});
	}

	public static void LKHCEMLOPDB(uint PNHAKKJCPBE, uint NNPFFDKABPH = 0u, uint GLMHFKJLMDP = 0u, ulong OAMKFKOKJIG = 0uL, uint PLDNADKNAIA = 1u, int ILKGNHOCDGB = 0)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlanImportLog, null, new GCGCPMCFFJN
		{
			FHOJABKBECN = PNHAKKJCPBE,
			KLBJFCNOHED = NNPFFDKABPH,
			KOPEKKOAHAD = GLMHFKJLMDP,
			LNMNIOPABEL = OAMKFKOKJIG,
			PLDNADKNAIA = PLDNADKNAIA,
			CBGHPLMDEPP = ILKGNHOCDGB
		});
	}

	public static void BAHFIJKHLEE(uint NJAHIFGJOKP, PKBIMDCKBGL CKHLCBGIMLD, uint IGJDGCBELDO)
	{
		JPBKGNADFHF content = new JPBKGNADFHF
		{
			CJLCLDBNJKK = NJAHIFGJOKP,
			CKHLCBGIMLD = CKHLCBGIMLD,
			IGJDGCBELDO = IGJDGCBELDO
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.WorldBossShareOperation, null, content);
	}

	public static void FJJEKFGFIFF(uint PNHAKKJCPBE, uint NNPFFDKABPH = 0u, uint GLMHFKJLMDP = 0u, uint BOLCBPLBGMB = 0u)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.PlanShareLog, null, new CICGLJFPIDJ
		{
			FHOJABKBECN = PNHAKKJCPBE,
			KLBJFCNOHED = NNPFFDKABPH,
			KOPEKKOAHAD = GLMHFKJLMDP,
			KLEEPHEGLBK = BOLCBPLBGMB
		});
	}
}
