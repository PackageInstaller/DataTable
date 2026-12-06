using System;
using System.Collections.Generic;
using System.Text;
using GF.DarKov.Cutscene;
using UnityEngine;

internal sealed class OFKOAKFOKKD : DAINPIIEMKD
{
	private readonly MADPHEKFNMM PJJNOGMNMOP;

	private readonly List<KNOADMABPCE> FMEAGGDIJHL = new List<KNOADMABPCE>(32);

	private readonly List<KNOADMABPCE> CIAKIKCNICB = new List<KNOADMABPCE>(8);

	private readonly Dictionary<int, ONCCJEMAPMK> BFGKEMILACB = new Dictionary<int, ONCCJEMAPMK>(8);

	private readonly StringBuilder FIMGJFKPPOO = new StringBuilder(160);

	private readonly HashSet<NOIBENINIII> CLEDIDCEBFK = new HashSet<NOIBENINIII>();

	private DarKovCutsceneData NEEBPPIPBBP;

	private IHONKHPGNMB BFALFNLKLDL;

	private string NIEOIMGCECF;

	private Action<KAJAAOODPAK> JFNKGDFEKJB;

	private DOLPLGFOGFK AGJGCDIDOIH;

	private bool DOLLNPBBJIE;

	private bool JKLMEIBFOCK;

	private bool FEKGKFDGHOF;

	private bool AIFJNOBEFDL;

	private bool FIPECMOBOLD;

	private bool FFOEKJHAGNC;

	private GKJPHLPDMDH HHLNMEJHFIF;

	private float IIBPEAFKMAJ;

	private readonly HashSet<string> ENOGEBAKPDD = new HashSet<string>();

	internal Func<float> ABDKMBFBGFP;

	internal Func<bool, FBEDOLCPBAC> DHJIEBCJFFJ;

	private float HBJDNGCBCEG;

	private float DAJCDMAMFBD;

	private float IEBKGLLFIAK;

	private float GCABFDPKPHK = -1f;

	private string KGKMPPENDHP = string.Empty;

	private int NFEJOLFLLBE;

	private int PCPCGGNAGHL;

	private readonly FNOMLKBAKLA EOOMNCKCGFA = new FNOMLKBAKLA();

	private bool JDFFHAPOANO;

	private readonly CDLHMDKHJHI BNNFLLHOEBA;

	internal Action<string> IMDJBPKMPID;

	public float LBFPCANCNKH
	{
		get
		{
			if (ABDKMBFBGFP == null)
			{
				return Time.realtimeSinceStartup;
			}
			return ABDKMBFBGFP();
		}
	}

	public DOLPLGFOGFK BFNMHCFDELN => AGJGCDIDOIH;

	public uint BBMEMCDLKCO
	{
		get
		{
			if (NEEBPPIPBBP == null)
			{
				return 0u;
			}
			return NEEBPPIPBBP.id;
		}
	}

	public bool GCKEKIHDCJN
	{
		get
		{
			if (AGJGCDIDOIH != DOLPLGFOGFK.Playing)
			{
				return AGJGCDIDOIH == DOLPLGFOGFK.Skipping;
			}
			return true;
		}
	}

	public bool DGFNHEKFACP => DOLLNPBBJIE;

	public bool GBIFBBCJBII => EOOMNCKCGFA.DFLBOCKNPIH;

	public bool GABIINNFGKN => FEKGKFDGHOF;

	public bool OPJKMJMELKB
	{
		get
		{
			if (AGJGCDIDOIH == DOLPLGFOGFK.Playing)
			{
				return EFNLOHHNKDA();
			}
			return false;
		}
	}

	public float EIFCJHCHMBO => DAJCDMAMFBD;

	public float BEECOFBHHJL
	{
		get
		{
			if (NEEBPPIPBBP == null || NEEBPPIPBBP.duration <= 0f)
			{
				return 0f;
			}
			return Mathf.Clamp01(DAJCDMAMFBD / NEEBPPIPBBP.duration);
		}
	}

	public IHONKHPGNMB IMGJCKONECM => BFALFNLKLDL;

	public string GAOCGIAIMNH => NIEOIMGCECF;

	public FADFKMOAJAG LFNEJHCPPCK
	{
		get
		{
			if (PJJNOGMNMOP == null)
			{
				return null;
			}
			return PJJNOGMNMOP.LFNEJHCPPCK;
		}
	}

	public NACICFNIJMH PEGMPOECNFA
	{
		get
		{
			if (PJJNOGMNMOP == null)
			{
				return null;
			}
			return PJJNOGMNMOP.PEGMPOECNFA;
		}
	}

	public FMKJNONMHDE MDKNMPBIGMI
	{
		get
		{
			if (PJJNOGMNMOP == null)
			{
				return FMKJNONMHDE.None;
			}
			return PJJNOGMNMOP.MDKNMPBIGMI;
		}
	}

	public void DNGKFEIIPPF(float GBCDHGCNHLD)
	{
		if (FEKGKFDGHOF && !(GBCDHGCNHLD <= 0f))
		{
			FEKGKFDGHOF = false;
			Update(GBCDHGCNHLD);
			if (AGJGCDIDOIH == DOLPLGFOGFK.Preparing || AGJGCDIDOIH == DOLPLGFOGFK.Playing)
			{
				FEKGKFDGHOF = true;
			}
		}
	}

	public FBEDOLCPBAC KKOFCNIFBON(bool KGLHBNLBMMA, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (PJJNOGMNMOP != null)
		{
			FBEDOLCPBAC fBEDOLCPBAC = PJJNOGMNMOP.KKOFCNIFBON(this, KGLHBNLBMMA, out PGJKIKKCAPJ);
			if (KGLHBNLBMMA && fBEDOLCPBAC == FBEDOLCPBAC.Succeeded)
			{
				foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
				{
					OIGDDKFNLFK(item.Value.GCOIBHGFMOC, "exitActorRelease");
				}
				BFGKEMILACB.Clear();
				EOOMNCKCGFA.BGEOHDGJPOC();
			}
			return fBEDOLCPBAC;
		}
		PGJKIKKCAPJ = "Battle visibility service is unavailable";
		return FBEDOLCPBAC.Failed;
	}

	public void BECDHHLDAPL()
	{
		if (FEKGKFDGHOF || (AGJGCDIDOIH != DOLPLGFOGFK.Playing && AGJGCDIDOIH != DOLPLGFOGFK.Preparing))
		{
			return;
		}
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			if (item.Value is FPGKNCIGKNG fPGKNCIGKNG)
			{
				fPGKNCIGKNG.BECDHHLDAPL();
			}
		}
		if (!AIFJNOBEFDL || (AGJGCDIDOIH == DOLPLGFOGFK.Playing && ANONFFFAHIH.CEAMMALAAJH(CBDAOOCJGCJ.Cutscene)))
		{
			EOOMNCKCGFA.IEKODBFPEEM(DAJCDMAMFBD);
		}
	}

	private unsafe static Transform MIODOJBEPON()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0015: Invalid comparison between Unknown and F8
		//IL_001c: Invalid comparison between Unknown and I4
		//IL_0038: Invalid comparison between Unknown and I4
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040->IL0040: Incompatible stack heights: 2 vs 0
		if ((int)/*Error near IL_0006: Stack underflow*/ != *(short*)(nint)/*Error near IL_0001: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0008: Stack underflow*/)
		{
			if ((int)/*Error near IL_000c: Stack underflow*/ > ~8)
			{
				if (/*Error near IL_0011: Stack underflow*/ >= /*Error near IL_0011: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0013: Stack underflow*/ != /*Error near IL_0013: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				double num = *(double*)(nint)/*Error near IL_0014: Stack underflow*/;
				if ((double)/*Error near IL_0017: Stack underflow*/ != num)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_001e: Stack underflow*/ >= 943310110)
				{
					if (/*Error near IL_0023: Stack underflow*/ < /*Error near IL_0023: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0025: Stack underflow*/ <= /*Error near IL_0025: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = /*Error near IL_0026: Stack underflow*/& /*Error near IL_0026: Stack underflow*/;
					/*Error near IL_0026: Unknown opcode: 0xFB*/;
				}
				if ((int)/*Error near IL_003a: Stack underflow*/ >= 2)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_003d: Stack underflow*/ < 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(ushort*)(nint)/*Error near IL_003e: Stack underflow*/;
				/*Error near IL_003e: ldarga 58 (out-of-bounds)*/;
			}
			if (/*Error near IL_0045: Stack underflow*/ >= /*Error near IL_0045: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0046: Stack underflow*/ == /*Error near IL_0046: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 7;
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_002e: Stack underflow*/ < /*Error near IL_002e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_0031: Stack underflow*/ <= /*Error near IL_0031: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0031: Unknown opcode: 0x24*/;
	}

	private static int OAAFFBADGAH(KNOADMABPCE ACCGGGPIHAM, KNOADMABPCE FMDHHEJLPML)
	{
		if (ACCGGGPIHAM == FMDHHEJLPML)
		{
			return 0;
		}
		if (ACCGGGPIHAM == null)
		{
			return -1;
		}
		if (FMDHHEJLPML == null)
		{
			return 1;
		}
		int num = ACCGGGPIHAM.OLFFCCHBKAN.CompareTo(FMDHHEJLPML.OLFFCCHBKAN);
		if (num != 0)
		{
			return num;
		}
		return ACCGGGPIHAM.ENLPMAKHGPN.CompareTo(FMDHHEJLPML.ENLPMAKHGPN);
	}

	private void LDGJLANHGPH(KNOADMABPCE FJNMJHHEEME)
	{
		if (!FJNMJHHEEME.OMFAIJLCOGE && FJNMJHHEEME.MAEDKNLCAAH && FJNMJHHEEME.OLHCEDOOEKK > DAJCDMAMFBD)
		{
			DAJCDMAMFBD = FJNMJHHEEME.OLHCEDOOEKK;
		}
	}

	private void IAACAPIHPGH()
	{
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			if (item.Value != null)
			{
				OIGDDKFNLFK(item.Value.OOAKAOGIKNM, "actorForceSettle");
			}
		}
	}

	public void Update(float PHLIBECGKMO)
	{
		for (int num = CIAKIKCNICB.Count - 1; num >= 0; num--)
		{
			if (num < CIAKIKCNICB.Count)
			{
				CIAKIKCNICB.get_Item(num).KIJGMHHLIDP();
			}
		}
		if (AIFJNOBEFDL && AGJGCDIDOIH == DOLPLGFOGFK.Preparing && LBFPCANCNKH >= IIBPEAFKMAJ)
		{
			HKJMBHGKHNA("Battle cutscene actor preparation timed out");
		}
		else if (FEKGKFDGHOF)
		{
			IEBKGLLFIAK = Time.realtimeSinceStartup - HBJDNGCBCEG;
		}
		else if (AGJGCDIDOIH == DOLPLGFOGFK.Preparing)
		{
			ACDBJNKKBAC();
		}
		else
		{
			if (AGJGCDIDOIH != DOLPLGFOGFK.Playing)
			{
				return;
			}
			PHLIBECGKMO = Mathf.Min(PHLIBECGKMO, 0.1f);
			if (EFNLOHHNKDA())
			{
				if (GCABFDPKPHK < 0f)
				{
					GCABFDPKPHK = Time.realtimeSinceStartup;
				}
			}
			else
			{
				FPEBIOOKPJD();
				float num2 = DAJCDMAMFBD + PHLIBECGKMO;
				if (AIFJNOBEFDL)
				{
					for (int i = 0; i < FMEAGGDIJHL.Count; i++)
					{
						KNOADMABPCE kNOADMABPCE = FMEAGGDIJHL.get_Item(i);
						if (!kNOADMABPCE.FGODCDDKECC && kNOADMABPCE.OMFAIJLCOGE && kNOADMABPCE.OLFFCCHBKAN <= num2)
						{
							num2 = Mathf.Max(DAJCDMAMFBD, kNOADMABPCE.OLFFCCHBKAN);
							break;
						}
					}
				}
				DAJCDMAMFBD = num2;
			}
			if (OGMHIJMMLHB())
			{
				return;
			}
			NCCCHGDOJNB();
			if (AGJGCDIDOIH != DOLPLGFOGFK.Playing)
			{
				return;
			}
			FKAFMCEJCGM(PHLIBECGKMO);
			foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
			{
				item.Value.LLKPMNHPHGD?.OKLKJLAPMGP(PHLIBECGKMO);
			}
			APCNLMCIHJK(PHLIBECGKMO);
			if (AGJGCDIDOIH == DOLPLGFOGFK.Playing)
			{
				DHNIOJOJAHK();
			}
		}
	}

	private void FKAFMCEJCGM(float PHLIBECGKMO)
	{
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			AGDKHDHOEDJ.OKLKJLAPMGP(item.Value, PHLIBECGKMO);
		}
	}

	public void HKJMBHGKHNA(string PGJKIKKCAPJ)
	{
		if (AIFJNOBEFDL && AGJGCDIDOIH != DOLPLGFOGFK.Finished && AGJGCDIDOIH != DOLPLGFOGFK.Idle)
		{
			KGKMPPENDHP = PGJKIKKCAPJ;
			PCPCGGNAGHL++;
			HJHNNCMCBGH(IHNJFIOKOIH.Error);
		}
	}

	private bool EFNLOHHNKDA()
	{
		for (int i = 0; i < CIAKIKCNICB.Count; i++)
		{
			KNOADMABPCE kNOADMABPCE = CIAKIKCNICB.get_Item(i);
			if (kNOADMABPCE != null && kNOADMABPCE.ANMHJIPAFKN)
			{
				return true;
			}
		}
		return false;
	}

	private void HJHNNCMCBGH(IHNJFIOKOIH MOCNOCHBIGD)
	{
		if (AGJGCDIDOIH == DOLPLGFOGFK.Finished)
		{
			return;
		}
		AGJGCDIDOIH = DOLPLGFOGFK.Finished;
		FEKGKFDGHOF = false;
		KAJAAOODPAK obj = new KAJAAOODPAK
		{
			BBMEMCDLKCO = BBMEMCDLKCO,
			MAAHNFPPCKM = MOCNOCHBIGD,
			EIDGGGEBAME = Time.realtimeSinceStartup - IEBKGLLFIAK,
			HCACLDKOOCC = KGKMPPENDHP,
			CPHCLHMGLEO = NFEJOLFLLBE,
			KMJOAHBFNNE = PCPCGGNAGHL,
			MHCNIKCPIEN = JDFFHAPOANO,
			MBMLJOOEFPO = FFOEKJHAGNC
		};
		Action<KAJAAOODPAK> jFNKGDFEKJB = JFNKGDFEKJB;
		JFNKGDFEKJB = null;
		if (jFNKGDFEKJB == null)
		{
			return;
		}
		try
		{
			jFNKGDFEKJB(obj);
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] end callback failed id={BBMEMCDLKCO}: {arg}");
		}
	}

	public void GAHMCNPJAPG()
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.GAHMCNPJAPG();
		}
	}

	public void CMDIPCEEPHO(HPJBDJAJMHL IMJEPJKHLDA)
	{
		if (AGJGCDIDOIH != DOLPLGFOGFK.Idle && AGJGCDIDOIH != DOLPLGFOGFK.Finished)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[Cutscene] abort id={BBMEMCDLKCO} source={IMJEPJKHLDA}");
			CIAKIKCNICB.Clear();
			if (!AIFJNOBEFDL)
			{
				IAACAPIHPGH();
			}
			HJHNNCMCBGH(IHNJFIOKOIH.Aborted);
		}
	}

	private static void OIGDDKFNLFK(Action EKKHGACDHMG, string FGFDEEDIBAO)
	{
		if (EKKHGACDHMG == null)
		{
			return;
		}
		try
		{
			EKKHGACDHMG();
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] director {FGFDEEDIBAO} failed: {arg}");
		}
	}

	private void FPEBIOOKPJD()
	{
		if (!(GCABFDPKPHK < 0f))
		{
			IEBKGLLFIAK += Time.realtimeSinceStartup - GCABFDPKPHK;
			GCABFDPKPHK = -1f;
		}
	}

	private void ACDBJNKKBAC()
	{
		bool flag = true;
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			if (item.Value != null && item.Value.CBMHAIPELEG && !item.Value.BFKBGKHGFCM)
			{
				flag = false;
				break;
			}
		}
		if (!flag)
		{
			if (AIFJNOBEFDL ? (LBFPCANCNKH < IIBPEAFKMAJ) : (Time.realtimeSinceStartup - IEBKGLLFIAK <= 5f))
			{
				return;
			}
			if (AIFJNOBEFDL)
			{
				HKJMBHGKHNA("Battle cutscene actor preparation timed out");
				return;
			}
			ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] prepare timeout id={BBMEMCDLKCO}, play anyway");
		}
		if (!AIFJNOBEFDL || FPOGAFFFDEG())
		{
			AGJGCDIDOIH = DOLPLGFOGFK.Playing;
			Update(0f);
			if (JKLMEIBFOCK)
			{
				JKLMEIBFOCK = false;
				IMCEAAIMCFL();
			}
		}
	}

	public bool ADMIOIOAMBO(KNOADMABPCE FJNMJHHEEME)
	{
		for (int i = 0; i < CIAKIKCNICB.Count; i++)
		{
			KNOADMABPCE kNOADMABPCE = CIAKIKCNICB.get_Item(i);
			if (kNOADMABPCE != null && kNOADMABPCE != FJNMJHHEEME)
			{
				return false;
			}
		}
		for (int j = 0; j < FMEAGGDIJHL.Count; j++)
		{
			KNOADMABPCE kNOADMABPCE2 = FMEAGGDIJHL.get_Item(j);
			if (kNOADMABPCE2 != null && kNOADMABPCE2 != FJNMJHHEEME && kNOADMABPCE2.OLFFCCHBKAN <= FJNMJHHEEME.OLFFCCHBKAN && !kNOADMABPCE2.FGODCDDKECC)
			{
				return false;
			}
		}
		return true;
	}

	public void IMCEAAIMCFL()
	{
		if (AIFJNOBEFDL && DOLLNPBBJIE && !FIPECMOBOLD && (AGJGCDIDOIH == DOLPLGFOGFK.Preparing || AGJGCDIDOIH == DOLPLGFOGFK.Playing))
		{
			IDFDDFIMIBP();
		}
		else
		{
			if (AIFJNOBEFDL)
			{
				return;
			}
			if (DOLLNPBBJIE && AGJGCDIDOIH == DOLPLGFOGFK.Preparing)
			{
				JKLMEIBFOCK = true;
			}
			else
			{
				if (!DOLLNPBBJIE || AGJGCDIDOIH != DOLPLGFOGFK.Playing)
				{
					return;
				}
				AGJGCDIDOIH = DOLPLGFOGFK.Skipping;
				for (int i = 0; i < FMEAGGDIJHL.Count; i++)
				{
					KNOADMABPCE kNOADMABPCE = FMEAGGDIJHL.get_Item(i);
					if (kNOADMABPCE != null && !kNOADMABPCE.CHBHOPHEGHL)
					{
						kNOADMABPCE.OOAKAOGIKNM();
					}
				}
				CIAKIKCNICB.Clear();
				IAACAPIHPGH();
				EOOMNCKCGFA.IEKODBFPEEM((NEEBPPIPBBP != null) ? NEEBPPIPBBP.duration : DAJCDMAMFBD);
				HJHNNCMCBGH(IHNJFIOKOIH.Skipped);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		OIGDDKFNLFK(EOOMNCKCGFA.BGEOHDGJPOC, "presentationDestroy");
		for (int i = 0; i < FMEAGGDIJHL.Count; i++)
		{
			if (FMEAGGDIJHL.get_Item(i) != null)
			{
				FMEAGGDIJHL.get_Item(i).GCOIBHGFMOC();
			}
		}
		FMEAGGDIJHL.Clear();
		CIAKIKCNICB.Clear();
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			if (item.Value != null)
			{
				OIGDDKFNLFK(item.Value.GCOIBHGFMOC, "actorRelease");
			}
		}
		BFGKEMILACB.Clear();
		NEEBPPIPBBP = null;
		BFALFNLKLDL = null;
		NIEOIMGCECF = null;
		HHLNMEJHFIF = null;
		JFNKGDFEKJB = null;
		FEKGKFDGHOF = false;
		AGJGCDIDOIH = DOLPLGFOGFK.Idle;
	}

	public void NEALGGMHEGI(string LLBCNNLMBAH)
	{
		Action<string> iMDJBPKMPID = IMDJBPKMPID;
		if (iMDJBPKMPID == null)
		{
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
		}
		else
		{
			iMDJBPKMPID(LLBCNNLMBAH);
		}
	}

	public OFKOAKFOKKD(MADPHEKFNMM HLIPHBIPNJE)
	{
		PJJNOGMNMOP = HLIPHBIPNJE;
		BNNFLLHOEBA = ((HLIPHBIPNJE != null) ? HLIPHBIPNJE.BMBPHIMICFM : new CDLHMDKHJHI());
		if (HLIPHBIPNJE != null)
		{
			IMDJBPKMPID = HLIPHBIPNJE.NEALGGMHEGI;
		}
	}

	public void HODFOHABHAM(float NCAKKBGLALN, float GBCDHGCNHLD)
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.HODFOHABHAM(NCAKKBGLALN, GBCDHGCNHLD);
		}
	}

	public void APFLKGPIMOB()
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.APFLKGPIMOB();
		}
	}

	public void JMFEDLNECDO(FMKJNONMHDE BIHOOBHOMMJ)
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.JMFEDLNECDO(BIHOOBHOMMJ);
		}
	}

	public void EKELMLFAEFL()
	{
		if (!FEKGKFDGHOF)
		{
			return;
		}
		FEKGKFDGHOF = false;
		if (AIFJNOBEFDL)
		{
			EOOMNCKCGFA.CHBLGEFAGEE(LFPOKKAEMHH: false);
		}
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			item.Value.LLKPMNHPHGD?.CHBLGEFAGEE(LFPOKKAEMHH: false);
		}
		IEBKGLLFIAK = Time.realtimeSinceStartup - HBJDNGCBCEG;
	}

	private void APCNLMCIHJK(float PHLIBECGKMO)
	{
		int num = CIAKIKCNICB.Count - 1;
		while (num >= 0 && AGJGCDIDOIH == DOLPLGFOGFK.Playing)
		{
			if (num < CIAKIKCNICB.Count)
			{
				KNOADMABPCE kNOADMABPCE = CIAKIKCNICB.get_Item(num);
				if (kNOADMABPCE == null)
				{
					CIAKIKCNICB.RemoveAt(num);
				}
				else
				{
					kNOADMABPCE.Update(PHLIBECGKMO);
					if (AGJGCDIDOIH != DOLPLGFOGFK.Playing)
					{
						break;
					}
					if (kNOADMABPCE.CHBHOPHEGHL)
					{
						CIAKIKCNICB.Remove(kNOADMABPCE);
						LDGJLANHGPH(kNOADMABPCE);
					}
				}
			}
			num--;
		}
	}

	public void DEKDPDMLLGF(float NCAKKBGLALN)
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.DEKDPDMLLGF(NCAKKBGLALN);
		}
	}

	private bool FPOGAFFFDEG()
	{
		foreach (DarKovCutsceneTrackData track in NEEBPPIPBBP.tracks)
		{
			if (track == null || track.marks == null)
			{
				continue;
			}
			foreach (DarKovCutsceneMarkData mark in track.marks)
			{
				if (mark.taskKey == "Battle.Encounter" && HHLNMEJHFIF == null)
				{
					HKJMBHGKHNA("Battle encounter service is unavailable");
					return false;
				}
				if (mark.taskKey != "Actor.Shoot" && mark.taskKey != "Actor.PlayAnim")
				{
					continue;
				}
				LOPOFCPMEJA lOPOFCPMEJA = PJOPLFMLOPC(track.castId) as LOPOFCPMEJA;
				DarKovCutsceneMarkParam param = mark.param;
				if (lOPOFCPMEJA == null || !lOPOFCPMEJA.PMEANKAEGJI(param.clipName, param.layerIndex))
				{
					HKJMBHGKHNA("Required actor animation is missing: " + mark.markName);
					return false;
				}
				if (mark.taskKey == "Actor.Shoot")
				{
					if (lOPOFCPMEJA.LLKPMNHPHGD == null || !lOPOFCPMEJA.LLKPMNHPHGD.CJMIODAMPAK)
					{
						HKJMBHGKHNA("Required actor muzzle is missing: " + mark.markName);
						return false;
					}
					if (!string.IsNullOrEmpty(param.reactionClip) && (!(PJOPLFMLOPC(param.targetCastId) is LOPOFCPMEJA lOPOFCPMEJA2) || !lOPOFCPMEJA2.PMEANKAEGJI(param.reactionClip, param.reactionLayer)))
					{
						HKJMBHGKHNA("Required reaction animation is missing: " + mark.markName);
						return false;
					}
				}
			}
		}
		return true;
	}

	private bool IHGLLDMHHII()
	{
		if (NEEBPPIPBBP == null)
		{
			return false;
		}
		if (!JDFFHAPOANO && !string.IsNullOrEmpty(NEEBPPIPBBP.nativePrefabPath))
		{
			return true;
		}
		if (NEEBPPIPBBP.tracks == null)
		{
			return false;
		}
		for (int i = 0; i < NEEBPPIPBBP.tracks.Count; i++)
		{
			DarKovCutsceneTrackData darKovCutsceneTrackData = NEEBPPIPBBP.tracks.get_Item(i);
			if (darKovCutsceneTrackData == null || darKovCutsceneTrackData.marks == null)
			{
				continue;
			}
			for (int j = 0; j < darKovCutsceneTrackData.marks.Count; j++)
			{
				DarKovCutsceneMarkData darKovCutsceneMarkData = darKovCutsceneTrackData.marks.get_Item(j);
				if (darKovCutsceneMarkData != null && darKovCutsceneMarkData.taskKey == "Camera.Activate")
				{
					return true;
				}
			}
		}
		return false;
	}

	private void AGCECEHAIJD()
	{
		if (NEEBPPIPBBP == null || NEEBPPIPBBP.tracks == null)
		{
			return;
		}
		for (int i = 0; i < NEEBPPIPBBP.tracks.Count; i++)
		{
			DarKovCutsceneTrackData darKovCutsceneTrackData = NEEBPPIPBBP.tracks.get_Item(i);
			if (darKovCutsceneTrackData == null || darKovCutsceneTrackData.marks == null)
			{
				continue;
			}
			for (int j = 0; j < darKovCutsceneTrackData.marks.Count; j++)
			{
				DarKovCutsceneMarkData darKovCutsceneMarkData = darKovCutsceneTrackData.marks.get_Item(j);
				if (darKovCutsceneMarkData != null)
				{
					KNOADMABPCE kNOADMABPCE = BNNFLLHOEBA.CPHAJOBJLKL(darKovCutsceneMarkData.taskKey);
					if (kNOADMABPCE == null)
					{
						ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] unknown mark key={darKovCutsceneMarkData.taskKey} id={BBMEMCDLKCO}");
						PCPCGGNAGHL++;
					}
					else
					{
						kNOADMABPCE.LPGHBBNLIFA(darKovCutsceneMarkData, darKovCutsceneTrackData.castId, this);
						FMEAGGDIJHL.Add(kNOADMABPCE);
					}
				}
			}
		}
		FMEAGGDIJHL.Sort(OAAFFBADGAH);
	}

	public FBEDOLCPBAC IEJBFGDOLPC(bool BLABJCPABPH, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (DHJIEBCJFFJ != null)
		{
			return DHJIEBCJFFJ(BLABJCPABPH);
		}
		if (PJJNOGMNMOP != null)
		{
			return PJJNOGMNMOP.IEJBFGDOLPC(this, BLABJCPABPH, out PGJKIKKCAPJ);
		}
		PGJKIKKCAPJ = "Battle freeze service is unavailable";
		return FBEDOLCPBAC.Failed;
	}

	private void DHNIOJOJAHK()
	{
		if (CIAKIKCNICB.Count > 0)
		{
			return;
		}
		for (int i = 0; i < FMEAGGDIJHL.Count; i++)
		{
			if (FMEAGGDIJHL.get_Item(i) != null && !FMEAGGDIJHL.get_Item(i).FGODCDDKECC)
			{
				return;
			}
		}
		if (NEEBPPIPBBP == null || !(DAJCDMAMFBD < NEEBPPIPBBP.duration))
		{
			HJHNNCMCBGH(FIPECMOBOLD ? IHNJFIOKOIH.Skipped : IHNJFIOKOIH.Completed);
		}
	}

	public void PHDHDIIJPDM(List<ONCCJEMAPMK> EJAPKFKLGAL)
	{
		if (EJAPKFKLGAL == null)
		{
			return;
		}
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			if (item.Value != null)
			{
				EJAPKFKLGAL.Add(item.Value);
			}
		}
	}

	private void OFJAFAEOEKF()
	{
		if (NEEBPPIPBBP == null || NEEBPPIPBBP.cast == null)
		{
			return;
		}
		for (int i = 0; i < NEEBPPIPBBP.cast.Count; i++)
		{
			DarKovCutsceneCastData darKovCutsceneCastData = NEEBPPIPBBP.cast.get_Item(i);
			if (darKovCutsceneCastData == null)
			{
				continue;
			}
			if (BFGKEMILACB.ContainsKey(darKovCutsceneCastData.castId))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] duplicated castId={darKovCutsceneCastData.castId} id={BBMEMCDLKCO}");
				NFEJOLFLLBE++;
				continue;
			}
			ONCCJEMAPMK oNCCJEMAPMK = AGDKHDHOEDJ.CPHAJOBJLKL(darKovCutsceneCastData);
			if (oNCCJEMAPMK == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] create actor failed castId={darKovCutsceneCastData.castId} layer={darKovCutsceneCastData.layer}");
				NFEJOLFLLBE++;
				continue;
			}
			if (oNCCJEMAPMK is LOPOFCPMEJA lOPOFCPMEJA)
			{
				lOPOFCPMEJA.HDKDHBPMIDN = AIFJNOBEFDL;
			}
			BFGKEMILACB.Add(darKovCutsceneCastData.castId, oNCCJEMAPMK);
			try
			{
				if (!oNCCJEMAPMK.EFOFNHDAKPN(BFALFNLKLDL, darKovCutsceneCastData, out var PGJKIKKCAPJ))
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] actor prepare failed castId={darKovCutsceneCastData.castId} err={PGJKIKKCAPJ}");
					NFEJOLFLLBE++;
					continue;
				}
				if (AIFJNOBEFDL)
				{
					oNCCJEMAPMK.FCHGPGONDMM(KGLHBNLBMMA: false);
				}
				if (!oNCCJEMAPMK.JLMICOGNMBA(BFALFNLKLDL, darKovCutsceneCastData, out PGJKIKKCAPJ))
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] actor resolve failed castId={darKovCutsceneCastData.castId} err={PGJKIKKCAPJ}");
					NFEJOLFLLBE++;
				}
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] actor prepare threw castId={darKovCutsceneCastData.castId}: {arg}");
				NFEJOLFLLBE++;
			}
		}
	}

	private bool OGMHIJMMLHB()
	{
		float num = ((GCABFDPKPHK >= 0f) ? (Time.realtimeSinceStartup - GCABFDPKPHK) : 0f);
		if (Time.realtimeSinceStartup - IEBKGLLFIAK - num <= 300f)
		{
			return false;
		}
		if (AIFJNOBEFDL)
		{
			KGKMPPENDHP = "hard timeout";
			HJHNNCMCBGH(IHNJFIOKOIH.Timeout);
			return true;
		}
		KGKMPPENDHP = "hard timeout";
		ICGIBJMKKJL.HCACLDKOOCC($"[Cutscene] hard timeout id={BBMEMCDLKCO} held={300f}s");
		for (int i = 0; i < FMEAGGDIJHL.Count; i++)
		{
			KNOADMABPCE kNOADMABPCE = FMEAGGDIJHL.get_Item(i);
			if (kNOADMABPCE != null && !kNOADMABPCE.CHBHOPHEGHL)
			{
				kNOADMABPCE.OOAKAOGIKNM();
			}
		}
		CIAKIKCNICB.Clear();
		IAACAPIHPGH();
		EOOMNCKCGFA.IEKODBFPEEM((NEEBPPIPBBP != null) ? NEEBPPIPBBP.duration : DAJCDMAMFBD);
		HJHNNCMCBGH(IHNJFIOKOIH.Timeout);
		return true;
	}

	public void PADJHECFOCO(DarKovCutsceneData DMLAAAJAFLL, in MNEBNGBPJIN FJOHFBDLKDH, Action<KAJAAOODPAK> AAFICHJBFAP)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		BFALFNLKLDL = FJOHFBDLKDH.IMGJCKONECM;
		NIEOIMGCECF = FJOHFBDLKDH.GAOCGIAIMNH;
		HHLNMEJHFIF = ((BFALFNLKLDL != null) ? BFALFNLKLDL.BHNCBFAMHMH : null);
		DOLLNPBBJIE = FJOHFBDLKDH.DGFNHEKFACP;
		JFNKGDFEKJB = AAFICHJBFAP;
		DAJCDMAMFBD = 0f;
		IEBKGLLFIAK = Time.realtimeSinceStartup;
		IIBPEAFKMAJ = LBFPCANCNKH + 5f;
		GCABFDPKPHK = -1f;
		KGKMPPENDHP = string.Empty;
		NFEJOLFLLBE = 0;
		PCPCGGNAGHL = 0;
		AGJGCDIDOIH = DOLPLGFOGFK.Preparing;
		AIFJNOBEFDL = BMMOFAPKDPB.OMIMMIPHJMO(DMLAAAJAFLL);
		string text = BMMOFAPKDPB.DPDOMOFBFAB(DMLAAAJAFLL);
		if (text != null)
		{
			HKJMBHGKHNA(text);
			return;
		}
		OFJAFAEOEKF();
		AGCECEHAIJD();
		if (AIFJNOBEFDL && (NFEJOLFLLBE != 0 || PCPCGGNAGHL != 0))
		{
			HKJMBHGKHNA("Battle cutscene content preparation failed");
			return;
		}
		JDFFHAPOANO = false;
		if (!string.IsNullOrEmpty(DMLAAAJAFLL.nativePrefabPath))
		{
			JDFFHAPOANO = !EOOMNCKCGFA.HLCMLHODOEA(DMLAAAJAFLL.nativePrefabPath, MIODOJBEPON(), AIFJNOBEFDL);
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
			{
				ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] presentation created id={BBMEMCDLKCO} ok={!JDFFHAPOANO} path={DMLAAAJAFLL.nativePrefabPath}");
			}
		}
		else if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] presentation skipped id={BBMEMCDLKCO}, no native prefab path");
		}
		if (AIFJNOBEFDL && JDFFHAPOANO)
		{
			HKJMBHGKHNA("Battle cutscene presentation prefab failed");
			return;
		}
		HMFLIBPAAIG();
		ACDBJNKKBAC();
	}

	public ONCCJEMAPMK PJOPLFMLOPC(int PPOBNPLCMNF)
	{
		if (!BFGKEMILACB.TryGetValue(PPOBNPLCMNF, out var value))
		{
			return null;
		}
		return value;
	}

	public void FANBMNGPLKC()
	{
		if (FEKGKFDGHOF || (AGJGCDIDOIH != DOLPLGFOGFK.Preparing && AGJGCDIDOIH != DOLPLGFOGFK.Playing))
		{
			return;
		}
		FEKGKFDGHOF = true;
		if (AIFJNOBEFDL)
		{
			EOOMNCKCGFA.CHBLGEFAGEE(LFPOKKAEMHH: true);
		}
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			item.Value.LLKPMNHPHGD?.CHBLGEFAGEE(LFPOKKAEMHH: true);
		}
		FPEBIOOKPJD();
		HBJDNGCBCEG = Time.realtimeSinceStartup - IEBKGLLFIAK;
	}

	private void NCCCHGDOJNB()
	{
		if (AIFJNOBEFDL && CIAKIKCNICB.Exists((KNOADMABPCE mark) => mark.OMFAIJLCOGE && !mark.CHBHOPHEGHL))
		{
			return;
		}
		for (int num = 0; num < FMEAGGDIJHL.Count; num++)
		{
			KNOADMABPCE kNOADMABPCE = FMEAGGDIJHL.get_Item(num);
			if (kNOADMABPCE != null && !kNOADMABPCE.FGODCDDKECC && !(DAJCDMAMFBD < kNOADMABPCE.OLFFCCHBKAN))
			{
				bool flag = kNOADMABPCE.IOGKIIDMBLJ;
				if (flag)
				{
					CIAKIKCNICB.Add(kNOADMABPCE);
				}
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.CutsceneProbe))
				{
					ICGIBJMKKJL.JDBICMFCDPD($"[CutsceneProbe] mark start id={BBMEMCDLKCO} t={DAJCDMAMFBD:F2}" + $" name={kNOADMABPCE.PEHDKKBCOOH} type={kNOADMABPCE.GetType().Name} castId={kNOADMABPCE.MNKMFFOAJKA} needUpdate={flag}");
				}
				kNOADMABPCE.Start();
				if (AGJGCDIDOIH != DOLPLGFOGFK.Playing || (kNOADMABPCE.OMFAIJLCOGE && !kNOADMABPCE.CHBHOPHEGHL))
				{
					break;
				}
				if (flag && kNOADMABPCE.CHBHOPHEGHL)
				{
					CIAKIKCNICB.Remove(kNOADMABPCE);
					LDGJLANHGPH(kNOADMABPCE);
				}
			}
		}
	}

	public void OOJNFIDNMJJ(float GBCDHGCNHLD)
	{
		IEBKGLLFIAK -= GBCDHGCNHLD;
		HBJDNGCBCEG += GBCDHGCNHLD;
	}

	public void LBMEHMLLPGF(Vector3 PLBJLNMMDCI)
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.LBMEHMLLPGF(PLBJLNMMDCI);
		}
	}

	private void HMFLIBPAAIG()
	{
		if (NEEBPPIPBBP == null || PJJNOGMNMOP == null)
		{
			return;
		}
		CLEDIDCEBFK.Clear();
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			ONCCJEMAPMK value = item.Value;
			if (value != null)
			{
				NOIBENINIII nOIBENINIII = value.AIFIAHFDKEC;
				if (nOIBENINIII != null)
				{
					CLEDIDCEBFK.Add(nOIBENINIII);
				}
			}
		}
		PJJNOGMNMOP.HMFLIBPAAIG(CLEDIDCEBFK, NEEBPPIPBBP.hideOthersMode, IHGLLDMHHII());
	}

	public string KBDOGMLBANG()
	{
		FIMGJFKPPOO.Clear();
		FIMGJFKPPOO.Append("id=").Append(BBMEMCDLKCO);
		FIMGJFKPPOO.Append(" state=").Append(AGJGCDIDOIH);
		if (FEKGKFDGHOF)
		{
			FIMGJFKPPOO.Append("(paused)");
		}
		FIMGJFKPPOO.Append(" t=").Append(DAJCDMAMFBD.ToString("F2"));
		FIMGJFKPPOO.Append("/").Append((NEEBPPIPBBP != null) ? NEEBPPIPBBP.duration.ToString("F2") : "0");
		FIMGJFKPPOO.Append(" marks=").Append(FMEAGGDIJHL.Count);
		FIMGJFKPPOO.Append(" running=").Append(CIAKIKCNICB.Count);
		FIMGJFKPPOO.Append(" actors=").Append(BFGKEMILACB.Count);
		if (!string.IsNullOrEmpty(KGKMPPENDHP))
		{
			FIMGJFKPPOO.Append(" err=").Append(KGKMPPENDHP);
		}
		return FIMGJFKPPOO.ToString();
	}

	public void DLBFDMLBJEC(KNOADMABPCE JKFKNACPHGC)
	{
		if (HHLNMEJHFIF != null)
		{
			HHLNMEJHFIF.FLKHFKCODLD(JKFKNACPHGC);
		}
	}

	public FBEDOLCPBAC NKECBFFHFDB(KNOADMABPCE JKFKNACPHGC, uint OPBNHNAMNBI, PNFDOFDIPHL EKKHGACDHMG, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		string item = OPBNHNAMNBI + ":" + (int)EKKHGACDHMG;
		if (ENOGEBAKPDD.Contains(item))
		{
			return FBEDOLCPBAC.Succeeded;
		}
		if (HHLNMEJHFIF == null)
		{
			PGJKIKKCAPJ = "Battle encounter service is unavailable";
			return FBEDOLCPBAC.Failed;
		}
		if (PJJNOGMNMOP != null)
		{
			FBEDOLCPBAC fBEDOLCPBAC = PJJNOGMNMOP.AMADCKAGDCM(out PGJKIKKCAPJ);
			if (fBEDOLCPBAC != FBEDOLCPBAC.Succeeded)
			{
				return fBEDOLCPBAC;
			}
		}
		FBEDOLCPBAC fBEDOLCPBAC2 = HHLNMEJHFIF.Update(JKFKNACPHGC, OPBNHNAMNBI, EKKHGACDHMG, out PGJKIKKCAPJ);
		if (fBEDOLCPBAC2 == FBEDOLCPBAC.Succeeded)
		{
			ENOGEBAKPDD.Add(item);
			if (EKKHGACDHMG == PNFDOFDIPHL.Activate)
			{
				FFOEKJHAGNC = true;
			}
		}
		return fBEDOLCPBAC2;
	}

	private void IDFDDFIMIBP()
	{
		int num = FMEAGGDIJHL.FindIndex((KNOADMABPCE mark) => mark.EEPJOCELCGF);
		if (num < 0)
		{
			HKJMBHGKHNA("Battle cutscene skip exit is missing");
			return;
		}
		if (FMEAGGDIJHL.get_Item(num).FGODCDDKECC)
		{
			FIPECMOBOLD = true;
			FEKGKFDGHOF = false;
			return;
		}
		DEKDPDMLLGF(1f);
		EOOMNCKCGFA.BGEOHDGJPOC();
		FIPECMOBOLD = true;
		FEKGKFDGHOF = false;
		for (int num2 = 0; num2 < num; num2++)
		{
			FMEAGGDIJHL.get_Item(num2).FLKHFKCODLD();
		}
		CIAKIKCNICB.RemoveAll((KNOADMABPCE mark) => mark.CHBHOPHEGHL);
		foreach (KeyValuePair<int, ONCCJEMAPMK> item in BFGKEMILACB)
		{
			OIGDDKFNLFK(item.Value.GCOIBHGFMOC, "skipActorRelease");
		}
		BFGKEMILACB.Clear();
		AGJGCDIDOIH = DOLPLGFOGFK.Playing;
		DAJCDMAMFBD = Mathf.Max(DAJCDMAMFBD, FMEAGGDIJHL.get_Item(num).OLFFCCHBKAN);
		FPEBIOOKPJD();
		Update(0f);
	}

	public void GCMBALLGABB(FMKJNONMHDE BIHOOBHOMMJ)
	{
		if (PJJNOGMNMOP != null)
		{
			PJJNOGMNMOP.GCMBALLGABB(BIHOOBHOMMJ);
		}
	}
}
