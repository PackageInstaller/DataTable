using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;

public class GDJPDILGEEJ : FMABEJIKOKB, IAOOPEPOJDO, KJKCOMAABEA, GEPNBLDKMLJ
{
	[CompilerGenerated]
	private BDMBBEEBBJP IMNIPFKBMNG__BackingField;

	public int JLEPJJLANJG;

	private Dictionary<int, int> KLIAGPINKJH = new Dictionary<int, int>();

	private int KLJBHMPMJED = 264;

	private int PFNDJPKKPCK = 260;

	private int JCLMOEOALCA = -1;

	private uint[] OFGLFCHHDKD;

	private uint NCIKKELEGDG;

	private uint PDFHPCDFPDH;

	[CompilerGenerated]
	private bool CGHGDMKFOBM__BackingField;

	private float ILBAKMHMPEE;

	private uint IFKMJJMKBFA;

	private bool HFFHENADCCJ;

	private bool MGONKBNNMMF;

	private float HLEJEJJEGOK = 0.5f;

	private float ICDGPEAGNPD;

	private float GIABKGJAMAN;

	private uint KFKHEANLPNL;

	private KFMHDCDLMCB KPCPLOGAHON;

	private readonly List<uint> IMNDNNKADHM = new List<uint>();

	private CHJKJFJFAFM LFOBJDKHLDG;

	public BDMBBEEBBJP HEOIIIDGGGN
	{
		[CompilerGenerated]
		get
		{
			return IMNIPFKBMNG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IMNIPFKBMNG__BackingField = value;
		}
	}

	public bool EPGIPHKLAAP
	{
		[CompilerGenerated]
		get
		{
			return CGHGDMKFOBM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CGHGDMKFOBM__BackingField = value;
		}
	}

	private void JHLOLKBJMEA(int JLEPJJLANJG)
	{
		if (FJHODCGPEGC(out var LOFOELMBDBM))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000011u, LOFOELMBDBM, null);
		}
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzEnterFinishPerform) && KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.OverState))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(2000047u, null);
			BOMAOJKJEJK dataById = LKPKEOCIFAI.HIHBPIONINF.GetDataById(KFKHEANLPNL, ignoreEmpty: true);
			uint num = 9u;
			if (dataById == null || dataById.FJNEBEOBLNL != num)
			{
				CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
				cHJKJFJFAFM.DMLAAAJAFLL = new object[2]
				{
					IDNKDAHDCBA.DarkCarEscortEnd,
					903568
				};
				CHJKJFJFAFM fCMKJABEDAA = cHJKJFJFAFM;
				DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
				NOMADOMNHNK();
			}
		}
	}

	private void BNBBELHDDJH(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (ILBAKMHMPEE > 0f)
		{
			ILBAKMHMPEE -= fix64.EPKDOJLJKKD(PHLIBECGKMO, FFABEPFMOEI).AEGDKGKFIEC();
			if (ILBAKMHMPEE < 0f)
			{
				ILBAKMHMPEE = 0f;
			}
		}
		if (ICDGPEAGNPD > 0f)
		{
			ICDGPEAGNPD -= PHLIBECGKMO.AEGDKGKFIEC();
		}
		if (GIABKGJAMAN > 0f)
		{
			GIABKGJAMAN -= PHLIBECGKMO.AEGDKGKFIEC();
		}
	}

	void KJKCOMAABEA.GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BNBBELHDDJH
		this.BNBBELHDDJH(PHLIBECGKMO, FFABEPFMOEI);
	}

	public bool ECIONBNMFJI(int DCNCKLOKFJM, CKGMLKHKBNH PLLGHJIBPNG)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void AGKKFDNEBCL(int DCNCKLOKFJM)
	{
		if (JLEPJJLANJG != DCNCKLOKFJM)
		{
			(int, int) tuple = KNOHAFAPDHF.EANMJIGJAOM(JLEPJJLANJG, DCNCKLOKFJM);
			MOCFNBJOLAJ();
			if (KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.None))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000005u, this);
			}
			bool flag = ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverloadState) || ECIONBNMFJI(DCNCKLOKFJM, CKGMLKHKBNH.OverloadState);
			JLEPJJLANJG = DCNCKLOKFJM;
			DPMCLLGAIFK(tuple.Item1, tuple.Item2);
			JHLOLKBJMEA(JLEPJJLANJG);
			if (!ECIONBNMFJI(DCNCKLOKFJM, CKGMLKHKBNH.RunningState))
			{
				EPGIPHKLAAP = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(1000023u, this);
			}
			if (flag)
			{
				float num = HEOIIIDGGGN.OEEIDKKMPHB.HOIHHFNIMMC() - HEOIIIDGGGN.OEEIDKKMPHB.GGNPLEDGDPC();
				ILBAKMHMPEE = num / (float)HEOIIIDGGGN.OEEIDKKMPHB.LCNGNBPLHGF();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1000006u, this, flag);
			if (ECIONBNMFJI(DCNCKLOKFJM, CKGMLKHKBNH.UnactivatedState))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000007u, HEOIIIDGGGN, null);
			}
		}
	}

	public string DJFHMNFPLNN()
	{
		return $"{(int)ILBAKMHMPEE}s";
	}

	public bool OIAGPHKGGBN()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public int DANAGAFJFCJ()
	{
		if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RevertState))
		{
			return 1;
		}
		return 0;
	}

	private uint KKCHPBBACBE(uint EHPLOHAJNFO)
	{
		if (EHPLOHAJNFO == NCIKKELEGDG)
		{
			return (uint)HEOIIIDGGGN.OEEIDKKMPHB.HFNPPGKPKCJ();
		}
		uint num = 0u;
		int num2 = 0;
		while (num2 < OFGLFCHHDKD.Length - 1 && (EHPLOHAJNFO < OFGLFCHHDKD[num2] || EHPLOHAJNFO >= OFGLFCHHDKD[num2 + 1]))
		{
			num2++;
			num++;
		}
		return num;
	}

	private void NCFFBJILFKD(bool IMBDBDFDNLH)
	{
		DMAIBPDOCDD.CNEGNMJOJDI.MMPMEHFGKDJ(IMBDBDFDNLH, MAJJKGOBIAC.LCJGKPGCDHA.GFBJHFEAMFO.OpenTask);
		Singleton<MessageSystemEx>.Instance.SendMessage(1000095u, !IMBDBDFDNLH, CPNPJMDIHLD.DzCarToEscort);
	}

	public bool BCKMIFIDLKB()
	{
		if (!HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
		{
			return false;
		}
		if (KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.None) || KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState))
		{
			return false;
		}
		return IFKMJJMKBFA <= HEOIIIDGGGN.OEEIDKKMPHB.OKGEMMHELNF();
	}

	private void KLGMNLCDHFC(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		IDJNAGPNDMG();
	}

	void GEPNBLDKMLJ.ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in KLGMNLCDHFC
		this.KLGMNLCDHFC(ref BLBAOLKJKLI);
	}

	public override void Init()
	{
		KLIAGPINKJH.Add(128, 903564);
		KLIAGPINKJH.Add(64, 903547);
		KLIAGPINKJH.Add(16, 903546);
		KLIAGPINKJH.Add(KLJBHMPMJED, 903592);
		KLIAGPINKJH.Add(8, 903545);
		KLIAGPINKJH.Add(2, 903543);
		KLIAGPINKJH.Add(PFNDJPKKPCK, 903597);
		KLIAGPINKJH.Add(4, 903544);
		NCIKKELEGDG = HEOIIIDGGGN.OEEIDKKMPHB.HOIHHFNIMMC();
		OFGLFCHHDKD = HEOIIIDGGGN.OEEIDKKMPHB.KBIPFLACNFN();
		PDFHPCDFPDH = 0u;
		IFKMJJMKBFA = FPBFKNMHPJF.HJDOGMMOIGF.EDOBMDCJEDJ.KAHINPMCNNC();
		HFFHENADCCJ = false;
		KFKHEANLPNL = 0u;
		FPBFKNMHPJF.HJDOGMMOIGF.DBGOLOGCEBL.BKLNOBHICGJ(NIHDAEAFJCK.DzTemp, CLEPPJMLIJO);
		Singleton<MessageSystemEx>.Instance.AddListener(110022u, IPJKDBILANI);
		Singleton<MessageSystemEx>.Instance.AddListener(2000033u, PFMCNEGDDCP);
		Singleton<MessageSystemEx>.Instance.AddListener(2000034u, DFMKEFDJGDJ);
		Singleton<MessageSystemEx>.Instance.AddListener(2000035u, DPOPFHAEJPC);
		Singleton<MessageSystemEx>.Instance.AddListener(2000036u, FEMKFCMMLEA);
	}

	private void DCCFNNDANKD()
	{
		CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
		cHJKJFJFAFM.DMLAAAJAFLL = new object[3]
		{
			IDNKDAHDCBA.DarkCarNearEndPoint,
			903617,
			LKPKEOCIFAI.FNDKCHDODEH.IFIHINMGAEJ
		};
		CHJKJFJFAFM fCMKJABEDAA = cHJKJFJFAFM;
		DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
	}

	public bool PKDGPAJBEAC()
	{
		return ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RunningState);
	}

	private void IDJNAGPNDMG()
	{
		if (LFOBJDKHLDG != null)
		{
			DMAIBPDOCDD.DMCHGOPBECL.HMLIFCOFDKK<EIKDJNAMNMH>(HCALNIFMNNG.DzMainTips).NFHMFCAOMFA(LFOBJDKHLDG);
			LFOBJDKHLDG = null;
		}
	}

	private void DFMKEFDJGDJ(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState))
		{
			MGONKBNNMMF = (bool)DKMPBDOFJNA.PGLIFEADPLM;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000006u, this, false);
		}
	}

	public bool FJHODCGPEGC(out string LOFOELMBDBM)
	{
		if (KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.None))
		{
			LOFOELMBDBM = string.Empty;
			return false;
		}
		int num = -1;
		if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState))
		{
			num = 1;
			if (HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
			{
				LOFOELMBDBM = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(271078), FPBFKNMHPJF.HJDOGMMOIGF.EDOBMDCJEDJ.KAHINPMCNNC(), HEOIIIDGGGN.OEEIDKKMPHB.EKIPCDFANKM());
			}
			else
			{
				LOFOELMBDBM = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903565));
			}
		}
		else if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverState))
		{
			num = 128;
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(num));
		}
		else if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.ShortCircuitState))
		{
			num = 64;
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(num));
		}
		else if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverloadState))
		{
			num = 16;
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(num));
		}
		else if (HFFHENADCCJ)
		{
			num = 0;
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(903601);
		}
		else if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RunningState))
		{
			if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RevertState))
			{
				num = KLJBHMPMJED;
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(num));
			}
			else
			{
				num = 8;
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(num));
			}
		}
		else if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OffState))
		{
			num = 2;
			LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(2));
		}
		else
		{
			if (!ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.StandbyState))
			{
				LOFOELMBDBM = string.Empty;
				return false;
			}
			if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RevertState))
			{
				num = PFNDJPKKPCK;
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(PFNDJPKKPCK));
			}
			else
			{
				num = 4;
				LOFOELMBDBM = HOMJKCMHFCE.OEFJKLGKDEC(KLIAGPINKJH.get_Item(4));
			}
		}
		bool result = num != JCLMOEOALCA;
		JCLMOEOALCA = num;
		return result;
	}

	public void OEOLPJOPHHA()
	{
		if (HFFHENADCCJ && !HEOIIIDGGGN.LDLMOBIJIKJ.CBODKGGOJKB())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903594));
		}
		else if (!ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState) && !ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.None) && !ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.ShortCircuitState) && !ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverloadState) && !(ICDGPEAGNPD > 0f))
		{
			ICDGPEAGNPD = HLEJEJJEGOK;
			if (FCBMNDFOEKI())
			{
				HEOIIIDGGGN.LDLMOBIJIKJ.OIAEGPNOJFH(MAJJKGOBIAC.LCJGKPGCDHA.ILFKPOOPINP.MODGDJAJEMN.NGKODNBPAJG.Move);
			}
			else
			{
				HEOIIIDGGGN.LDLMOBIJIKJ.OIAEGPNOJFH(MAJJKGOBIAC.LCJGKPGCDHA.ILFKPOOPINP.MODGDJAJEMN.NGKODNBPAJG.Stop);
			}
		}
	}

	private void DPMCLLGAIFK(int DJGPPKFPDDP, int DFMFHDMNDHN)
	{
		BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL?.HJDKIFCBDPH.MKIPMDMJMJI(DJGPPKFPDDP);
		if (ECIONBNMFJI(DJGPPKFPDDP, CKGMLKHKBNH.OverloadState))
		{
			KNOHAFAPDHF.ILDEOKADAJG(JPABIPECNKA.CarOverloadBegin);
		}
		else if (ECIONBNMFJI(DFMFHDMNDHN, CKGMLKHKBNH.OverloadState))
		{
			KNOHAFAPDHF.ILDEOKADAJG(JPABIPECNKA.CarOverloadEnd);
		}
		if (ECIONBNMFJI(DJGPPKFPDDP, CKGMLKHKBNH.ShortCircuitState))
		{
			KNOHAFAPDHF.ILDEOKADAJG(JPABIPECNKA.CarShortCircuitBegin);
			KPCPLOGAHON = KNOHAFAPDHF.FHMALINMAKD(JPABIPECNKA.CarShortCircuitEnd);
		}
		else if (ECIONBNMFJI(DFMFHDMNDHN, CKGMLKHKBNH.ShortCircuitState) && KPCPLOGAHON != null)
		{
			DMAIBPDOCDD.DMCHGOPBECL.HMLIFCOFDKK<EIKDJNAMNMH>(HCALNIFMNNG.DzMainTips).NFHMFCAOMFA(KPCPLOGAHON);
			KPCPLOGAHON = null;
		}
		if (ECIONBNMFJI(DFMFHDMNDHN, CKGMLKHKBNH.UnactivatedState))
		{
			if (HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
			{
				bool flag = BCKMIFIDLKB();
				Singleton<MessageSystemEx>.Instance.SendMessage(1000016u, flag);
			}
		}
		else if (ECIONBNMFJI(DJGPPKFPDDP, CKGMLKHKBNH.UnactivatedState) && HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
		{
			uint num = HEOIIIDGGGN.OEEIDKKMPHB.EKIPCDFANKM();
			if (IFKMJJMKBFA >= num)
			{
				LLALMHDKBFO();
			}
		}
	}

	[CompilerGenerated]
	private void KOBGPDNOLND()
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)/*Error near IL_000e: Stack underflow*/;
		/*Error near IL_000e: Unknown opcode: 0xF2*/;
	}

	private void CLEPPJMLIJO(uint ODLGJBEFNKN, uint OKGKBFHAJIE)
	{
		bool flag = ODLGJBEFNKN > OKGKBFHAJIE;
		uint num = KKCHPBBACBE(ODLGJBEFNKN);
		bool flag2 = !ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverloadState);
		if (PDFHPCDFPDH != num)
		{
			PDFHPCDFPDH = num;
			if (flag2 | flag)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000020u, this);
			}
			EPGIPHKLAAP = false;
		}
		if ((flag != EPGIPHKLAAP) & flag2)
		{
			EPGIPHKLAAP = flag;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000023u, this);
		}
	}

	public override void Destroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000034u, DFMKEFDJGDJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000033u, PFMCNEGDDCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(110022u, IPJKDBILANI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000035u, DPOPFHAEJPC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(2000036u, FEMKFCMMLEA);
		FPBFKNMHPJF.HJDOGMMOIGF.DBGOLOGCEBL.MODICEEOPPK(NIHDAEAFJCK.DzTemp, CLEPPJMLIJO);
		IMNDNNKADHM.Clear();
	}

	private void MOCFNBJOLAJ()
	{
		if (!KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState))
		{
			return;
		}
		IDJNAGPNDMG();
		new OKJKJNMNNEL(() =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000d: Not a type handle*/;
		}).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		new MEJLAAEMNJB(887, HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		Singleton<MessageSystemEx>.Instance.SendMessage(2000010u, null);
		new OKJKJNMNNEL(() =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_000e: Stack underflow*/;
			/*Error near IL_000e: Unknown opcode: 0xF2*/;
		}).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
	}

	public bool LKDGODMBNEI()
	{
		if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState))
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903548));
			return false;
		}
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzGameSettle))
		{
			return false;
		}
		return true;
	}

	public bool FCBMNDFOEKI()
	{
		return ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OffState);
	}

	private void PFMCNEGDDCP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		if (flag != HFFHENADCCJ)
		{
			HFFHENADCCJ = flag;
			if (FJHODCGPEGC(out var LOFOELMBDBM))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(1000011u, LOFOELMBDBM, null);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(1000006u, this, false);
		}
	}

	public bool LICECAKDDNN()
	{
		return KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState);
	}

	private void LLALMHDKBFO()
	{
		if (LFOBJDKHLDG == null)
		{
			LFOBJDKHLDG = new CHJKJFJFAFM
			{
				DMLAAAJAFLL = new object[2]
				{
					IDNKDAHDCBA.LongDisplay,
					903567
				}
			};
			DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, LFOBJDKHLDG);
		}
	}

	private void KJMDGMOCEJC(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (LICECAKDDNN() && HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
		{
			uint num = HEOIIIDGGGN.OEEIDKKMPHB.EKIPCDFANKM();
			if (IFKMJJMKBFA >= num)
			{
				LLALMHDKBFO();
			}
		}
	}

	void GEPNBLDKMLJ.ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		//ILSpy generated this explicit interface implementation from .override directive in KJMDGMOCEJC
		this.KJMDGMOCEJC(ref BLBAOLKJKLI);
	}

	public bool KIBGGMPIOLI()
	{
		if (KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState) || KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.None))
		{
			return false;
		}
		return true;
	}

	public bool KONAICADDJK(int DCNCKLOKFJM, CKGMLKHKBNH PLLGHJIBPNG)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void IPJKDBILANI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = FPBFKNMHPJF.HJDOGMMOIGF.EDOBMDCJEDJ.KAHINPMCNNC();
		if (num == IFKMJJMKBFA)
		{
			return;
		}
		BADMHDJFNBB.NJDAHKKCOKB.AGKLHECLKBL.HJDKIFCBDPH.MAKOAMNJHFF(num);
		bool flag = LICECAKDDNN();
		if (flag && HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
		{
			uint num2 = HEOIIIDGGGN.OEEIDKKMPHB.EKIPCDFANKM();
			string sender = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(271078), FPBFKNMHPJF.HJDOGMMOIGF.EDOBMDCJEDJ.KAHINPMCNNC(), num2);
			uint num3 = num - IFKMJJMKBFA;
			Singleton<MessageSystemEx>.Instance.SendMessage(1000011u, sender, num3);
			if (IFKMJJMKBFA < num2 && num >= num2)
			{
				LLALMHDKBFO();
			}
		}
		IFKMJJMKBFA = num;
		if (!flag && HEOIIIDGGGN.OEEIDKKMPHB.LNJHENFOGNF)
		{
			bool flag2 = BCKMIFIDLKB();
			Singleton<MessageSystemEx>.Instance.SendMessage(1000016u, flag2);
		}
	}

	public void BPOKHCPJIOE()
	{
		if (!(GIABKGJAMAN > 0f))
		{
			GIABKGJAMAN = HLEJEJJEGOK;
			if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RevertState))
			{
				HEOIIIDGGGN.LDLMOBIJIKJ.OIAEGPNOJFH(MAJJKGOBIAC.LCJGKPGCDHA.ILFKPOOPINP.MODGDJAJEMN.NGKODNBPAJG.StopReverse);
			}
			else
			{
				HEOIIIDGGGN.LDLMOBIJIKJ.OIAEGPNOJFH(MAJJKGOBIAC.LCJGKPGCDHA.ILFKPOOPINP.MODGDJAJEMN.NGKODNBPAJG.Reverse);
			}
		}
	}

	public GDJPDILGEEJ(BDMBBEEBBJP AGFOOEIJDHF)
		: base(AGFOOEIJDHF)
	{
		HEOIIIDGGGN = AGFOOEIJDHF;
	}

	private void GGIGJGFFMEG(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		switch (IPGDKGJKDNO.FJLCJIEGCKC)
		{
		case GNGCBBDALLC.EventState:
		{
			int dCNCKLOKFJM = KBCCFPEPHBO.MEKONCAOKFG(IPGDKGJKDNO.BGHNGDJOPPC);
			AGKKFDNEBCL(dCNCKLOKFJM);
			break;
		}
		case GNGCBBDALLC.CarNearEndPoint:
			DCCFNNDANKD();
			break;
		}
	}

	void IAOOPEPOJDO.PMJGEMOPFGI(ref JHBBJCFBLBE IPGDKGJKDNO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GGIGJGFFMEG
		this.GGIGJGFFMEG(ref IPGDKGJKDNO);
	}

	public bool ECIONBNMFJI(int DCNCKLOKFJM, int PLLGHJIBPNG)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void NOMADOMNHNK()
	{
		if (!DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzEnterFinishPerform))
		{
			return;
		}
		new OKJKJNMNNEL(() =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_000d: Not a type handle*/;
		}).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		new MEJLAAEMNJB(2605, true).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
		new OKJKJNMNNEL(() =>
		{
			//IL_0005: Invalid comparison between Unknown and I4
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_000e: Stack underflow*/;
			/*Error near IL_000e: Unknown opcode: 0xF2*/;
		}).DKFGGMGIDHM(IHFBLBCKPEO.DzCameraState);
	}

	public uint NDFHBFHAJNP()
	{
		return PDFHPCDFPDH;
	}

	private void FEMKFCMMLEA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		KFKHEANLPNL = (uint)DKMPBDOFJNA.PGLIFEADPLM;
	}

	[CompilerGenerated]
	private void KONGHEHGKAF()
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Not a type handle*/;
	}

	public bool ICEMNAHEDJN()
	{
		if (HFFHENADCCJ)
		{
			return false;
		}
		if (MGONKBNNMMF)
		{
			return false;
		}
		bool flag = KONAICADDJK(JLEPJJLANJG, CKGMLKHKBNH.OffState);
		bool flag2 = ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RevertState) && (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.RunningState) || ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.StandbyState));
		if (flag | flag2)
		{
			return true;
		}
		return false;
	}

	public bool LOGIAOGLLHG()
	{
		return ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverloadState);
	}

	[CompilerGenerated]
	private void CCLGELDEHBI()
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (short)/*Error near IL_000e: Stack underflow*/;
		/*Error near IL_000e: Unknown opcode: 0xF2*/;
	}

	private void DPOPFHAEJPC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint num = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		if (num != DMAIBPDOCDD.JOFCDBFLMNO.CMDBLAMBGPC.AJPJMJOIHAN.KPNGOLPJMBL.BJHIGAPDGBP && !IMNDNNKADHM.Contains(num))
		{
			IMNDNNKADHM.Add(num);
			CHJKJFJFAFM cHJKJFJFAFM = new CHJKJFJFAFM();
			cHJKJFJFAFM.DMLAAAJAFLL = new object[2] { 12, 903609 };
			CHJKJFJFAFM fCMKJABEDAA = cHJKJFJFAFM;
			DMAIBPDOCDD.PGCECJFLBIG.KMNADPMNPJA(JMEPNBPMMML.DzMainTips, fCMKJABEDAA);
		}
	}

	public int BIMLNBKEJGO()
	{
		if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OffState) || ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.UnactivatedState))
		{
			return 0;
		}
		if (ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.OverloadState) || ECIONBNMFJI(JLEPJJLANJG, CKGMLKHKBNH.ShortCircuitState))
		{
			return 2;
		}
		return 1;
	}

	[CompilerGenerated]
	private void OLJHAIEFBIB()
	{
		//IL_0005: Invalid comparison between Unknown and I4
		//IL_0008: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ < (int)((sbyte[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0002: ldloc 182 (out-of-bounds)*/])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000d: Stack underflow*/ > 6)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000d: Not a type handle*/;
	}
}
