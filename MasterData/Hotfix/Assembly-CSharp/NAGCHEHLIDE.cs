using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;
using UnityEngine.Animations;

public class NAGCHEHLIDE : global::HBIALFADHHH<GAAJGCNDHEC>, GEOBAEMHBHB, DNCIBNMFBAA, HCEJBJJELAC, GBGKODMIKAO, ODNDGNACLCE, CIIEOGNMMGP, AANBDOODFMI
{
	public const string PNOBIAEOMMM = "ForShow_BeforeChange";

	public const string FBDGLMHLDLD = "ForShow_AfterChange";

	public const string DOLMNBMDGKF = "ForShow_AfterDestroy";

	public const string JFANDICBJHJ = "ForShow_DelayDestroy";

	public static Dictionary<OJPIHLKEBKA, string> EMJALFDNFKM = new Dictionary<OJPIHLKEBKA, string>
	{
		{
			OJPIHLKEBKA.BeforeChange,
			"ForShow_BeforeChange"
		},
		{
			OJPIHLKEBKA.AfterChange,
			"ForShow_AfterChange"
		},
		{
			OJPIHLKEBKA.AfterDestroy,
			"ForShow_AfterDestroy"
		},
		{
			OJPIHLKEBKA.DelayDestroy,
			"ForShow_DelayDestroy"
		}
	};

	private static readonly Dictionary<PHIKKEPADGA, int> PBKAKHCNNGF = new Dictionary<PHIKKEPADGA, int>
	{
		{
			PHIKKEPADGA.eDown,
			0
		},
		{
			PHIKKEPADGA.eLeft,
			90
		},
		{
			PHIKKEPADGA.eUp,
			180
		},
		{
			PHIKKEPADGA.eRight,
			270
		}
	};

	private static readonly Dictionary<PHIKKEPADGA, Vector3> DADIBFMKAOB = new Dictionary<PHIKKEPADGA, Vector3>
	{
		{
			PHIKKEPADGA.eDown,
			Vector3.back
		},
		{
			PHIKKEPADGA.eLeft,
			Vector3.left
		},
		{
			PHIKKEPADGA.eUp,
			Vector3.forward
		},
		{
			PHIKKEPADGA.eRight,
			Vector3.right
		}
	};

	private static readonly float IALLIBAEBPL = 1f;

	private Dictionary<uint, int> JPDPFCCOJID = new Dictionary<uint, int>();

	private Dictionary<long, CoverArtCtrl> DGIHLEIIEJL = new Dictionary<long, CoverArtCtrl>();

	private Dictionary<uint, int> HOFOGAHKHDI = new Dictionary<uint, int>();

	private Dictionary<long, CoverArtCtrl> JDNBHMCEAID = new Dictionary<long, CoverArtCtrl>();

	private Dictionary<uint, int> BNJOFNEPHIC = new Dictionary<uint, int>();

	private Dictionary<uint, List<LadderArtCtrl>> DLEJCMLALMI = new Dictionary<uint, List<LadderArtCtrl>>();

	private Dictionary<uint, float[]> PEAFGMHBEJP = new Dictionary<uint, float[]>();

	private IReadOnlyDictionary<uint, IReadOnlyList<double>> PCDAGLBOOCE;

	private Dictionary<int, DKBPLDGEEDE> MFFECDFCDHD = new Dictionary<int, DKBPLDGEEDE>();

	private Dictionary<long, DDGADDHNIDM> DEPAANDFFJB = new Dictionary<long, DDGADDHNIDM>();

	private readonly List<GameObject> JIJADIALOJD = new List<GameObject>();

	private readonly List<GameObject> MMAGJDMGPLK = new List<GameObject>();

	private readonly List<GameObject> DFNHPCAKHBL = new List<GameObject>();

	private readonly Dictionary<long, DDGADDHNIDM> AMMOEKLICGG = new Dictionary<long, DDGADDHNIDM>();

	private Dictionary<int, List<ACKAEOJBBJA>> LNDCJOKLFNL = new Dictionary<int, List<ACKAEOJBBJA>>();

	private MLGCBFDMNPA FDEGJDMPMEF;

	private Transform BLPDKDNLGBK;

	public Transform IMDMEINJMCO
	{
		get
		{
			if (BLPDKDNLGBK == null)
			{
				GameObject gameObject = GameObject.Find("CoverRoot");
				if (gameObject == null)
				{
					gameObject = new GameObject("CoverRoot");
				}
				BLPDKDNLGBK = gameObject.transform;
				BLPDKDNLGBK.position = Vector3.zero;
			}
			return BLPDKDNLGBK;
		}
	}

	private void KAJECDMOBLH(MLGCBFDMNPA LBAGFFMFJLC, FBOJCHMIDBN AELKCIIBIFL, FNKJIDMIGKP PJAEGCBHDPL, bool NCONIFMDEFN = true)
	{
		short area = Unique.MEKONCAOKFG(AELKCIIBIFL.GPNEDNDNELJ).Area;
		JIOLBPBKNIG nPFNKAPMIPK = FJFPBNGMIDK.FOMLKADCKCF(LBAGFFMFJLC.JINMJKMEGOE.HEKPCLACADD(area), PJAEGCBHDPL.PPGIAPCPFCP);
		GAAJGCNDHEC gAAJGCNDHEC = new GAAJGCNDHEC(LBAGFFMFJLC, AELKCIIBIFL.GPNEDNDNELJ, AELKCIIBIFL.LBCFDIGNBMD, nPFNKAPMIPK, PJAEGCBHDPL);
		KAJECDMOBLH(gAAJGCNDHEC, PJAEGCBHDPL.PPGIAPCPFCP, NCONIFMDEFN);
		JFFAHGNECNE(gAAJGCNDHEC);
	}

	public void HNFPCBAKEAC(MICJOAPKCJA EOIBBLGHGIA)
	{
		if (DMAIBPDOCDD.JOFCDBFLMNO.PLOMCILFBBK.BLKOEBLOPKK(EOIBBLGHGIA.IDCDOBMGOKG, out var FDDMBOMMIPI))
		{
			List<CoverArtCtrl> CHMFBNKLHPE = new List<CoverArtCtrl>();
			List<CoverObjectCtrl> CHMFBNKLHPE2 = new List<CoverObjectCtrl>();
			List<LadderArtCtrl> CHMFBNKLHPE3 = new List<LadderArtCtrl>();
			FDDMBOMMIPI.DKMBOOGOOGI.HCJPPENHAEK(ref CHMFBNKLHPE);
			FDDMBOMMIPI.DKMBOOGOOGI.OALEFBOGIDP(ref CHMFBNKLHPE2);
			FDDMBOMMIPI.DKMBOOGOOGI.HCJPPENHAEK(ref CHMFBNKLHPE3);
			AHBHBJIFDBI(CHMFBNKLHPE2, CHMFBNKLHPE, CHMFBNKLHPE3, 0);
		}
	}

	private void IGAFMPKBAFJ(MLGCBFDMNPA LBAGFFMFJLC, OACJHIJLPLI AELKCIIBIFL, HNFAGCEDGDB CJHBDLIHIOM)
	{
		DDGADDHNIDM dDGADDHNIDM = new DDGADDHNIDM(LBAGFFMFJLC, AELKCIIBIFL.GPNEDNDNELJ, CJHBDLIHIOM);
		if (JDNBHMCEAID.TryGetValue(DFLIBNICFPD(dDGADDHNIDM.BNFMIPDHKBK, CJHBDLIHIOM.JEPIDDBKLIN), out var value))
		{
			ACKAEOJBBJA aCKAEOJBBJA = new ACKAEOJBBJA(AELKCIIBIFL.GPNEDNDNELJ, value);
			aCKAEOJBBJA.LPGHBBNLIFA(KLFLCLAAAAC.eCover, value.gameObject, OBKPJFDACDL: false);
			dDGADDHNIDM.DPFICIBAILK(aCKAEOJBBJA);
			LJKBCEOCMCH(AELKCIIBIFL.GPNEDNDNELJ, AELKCIIBIFL.JEPIDDBKLIN, CJHBDLIHIOM.KCEAIEALGNN);
			DEPAANDFFJB.Add(AELKCIIBIFL.GPNEDNDNELJ, dDGADDHNIDM);
		}
	}

	private void AHBHBJIFDBI(ICollection<CoverObjectCtrl> INIIINPHHGN, ICollection<CoverArtCtrl> MIJECCINDGM, ICollection<LadderArtCtrl> KOMLPOBAOIA, int PFNPEEJGDCC)
	{
		if (INIIINPHHGN == null)
		{
			return;
		}
		Dictionary<int, uint> dictionary = new Dictionary<int, uint>(INIIINPHHGN.Count);
		Dictionary<int, uint> dictionary2 = new Dictionary<int, uint>(INIIINPHHGN.Count);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (CoverObjectCtrl item in INIIINPHHGN)
		{
			if (item.LogicArtConnectID <= 0)
			{
				continue;
			}
			if (item.IsHighLand)
			{
				if (dictionary2.ContainsKey(item.LogicArtConnectID))
				{
					NKPCJIMOOLG.CKHGCCLDHFA("添加了重复的美术掩体ID：" + item.LogicArtConnectID);
					continue;
				}
				float x = item.transform.position.x;
				float z = item.transform.position.z;
				if (pJMCJFAEDFP == null)
				{
					pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.HEKPCLACADD(fix64.MEKONCAOKFG(x), fix64.MEKONCAOKFG(z));
				}
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.HENIFNGPLIL(fix64.MEKONCAOKFG(x), fix64.MEKONCAOKFG(z));
				dictionary2.Add(item.LogicArtConnectID, nCNLJOAEJGK.GPNEDNDNELJ);
				HOFOGAHKHDI.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, item.LogicArtConnectID);
			}
			else if (dictionary.ContainsKey(item.LogicArtConnectID))
			{
				NKPCJIMOOLG.CKHGCCLDHFA("添加了重复的美术掩体ID：" + item.LogicArtConnectID);
			}
			else
			{
				dictionary.Add(item.LogicArtConnectID, item.guid);
				JPDPFCCOJID.set_Item(item.guid, item.LogicArtConnectID);
			}
		}
		if (MIJECCINDGM == null)
		{
			return;
		}
		foreach (CoverArtCtrl item2 in MIJECCINDGM)
		{
			uint value2;
			if (item2.IsHighLand)
			{
				if (!dictionary2.TryGetValue(item2.LogicArtConnectID, out var value))
				{
					Debug.LogError(string.Format("美术掩体LogicArtConnectID = {0}找不到对应的逻辑掩体! 关卡：{1}", item2.LogicArtConnectID, FDEGJDMPMEF?.EEJDOMEICDN?.GJPJLECLPHJ?.IHCHOJFOAAJ.ToString() ?? "未知"));
				}
				else
				{
					JDNBHMCEAID.set_Item(DFLIBNICFPD(PFNPEEJGDCC, value), item2);
				}
			}
			else if (!dictionary.TryGetValue(item2.LogicArtConnectID, out value2))
			{
				Debug.LogError(string.Format("美术掩体LogicArtConnectID = {0}找不到对应的逻辑掩体! 关卡：{1}", item2.LogicArtConnectID, FDEGJDMPMEF?.EEJDOMEICDN?.GJPJLECLPHJ?.IHCHOJFOAAJ.ToString() ?? "未知"));
			}
			else
			{
				DGIHLEIIEJL.set_Item(DFLIBNICFPD(PFNPEEJGDCC, value2), item2);
			}
		}
		if (KOMLPOBAOIA == null)
		{
			return;
		}
		foreach (LadderArtCtrl KOMLPOBAOIum in KOMLPOBAOIA)
		{
			float x2 = KOMLPOBAOIum.transform.position.x;
			float z2 = KOMLPOBAOIum.transform.position.z;
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.HEKPCLACADD(fix64.MEKONCAOKFG(x2), fix64.MEKONCAOKFG(z2));
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.HENIFNGPLIL(fix64.MEKONCAOKFG(x2), fix64.MEKONCAOKFG(z2));
			if (!DLEJCMLALMI.ContainsKey(nCNLJOAEJGK2.GPNEDNDNELJ))
			{
				DLEJCMLALMI.Add(nCNLJOAEJGK2.GPNEDNDNELJ, new List<LadderArtCtrl>());
			}
			DLEJCMLALMI.get_Item(nCNLJOAEJGK2.GPNEDNDNELJ).Add(KOMLPOBAOIum);
		}
	}

	[SpecialName]
	private IReadOnlyDictionary<uint, GAAJGCNDHEC> HBAGLCHNGNC()
	{
		return JDMLLGALGAL;
	}

	IReadOnlyDictionary<uint, GAAJGCNDHEC> GEOBAEMHBHB.DIOMDNPEDJM()
	{
		//ILSpy generated this explicit interface implementation from .override directive in HBAGLCHNGNC
		return this.HBAGLCHNGNC();
	}

	private void JAPJPLDABIF(uint ADGAEJOCILH, bool IDJOLHPECMD)
	{
		NBDNIINLDOG();
		NCNLJOAEJGK nCNLJOAEJGK = FDEGJDMPMEF.JINMJKMEGOE.EFNOKNLJFLE(ADGAEJOCILH);
		if (nCNLJOAEJGK == null || nCNLJOAEJGK.FELNGFMLFCE.Count <= 0)
		{
			return;
		}
		if (DLEJCMLALMI.TryGetValue(nCNLJOAEJGK.GPNEDNDNELJ, out var value))
		{
			foreach (LadderArtCtrl item in value)
			{
				if (IDJOLHPECMD != item.gameObject.activeSelf)
				{
					item.gameObject.SetActive(IDJOLHPECMD);
				}
			}
		}
		foreach (uint item2 in nCNLJOAEJGK.FELNGFMLFCE)
		{
			if (!DLEJCMLALMI.TryGetValue(item2, out var value2))
			{
				continue;
			}
			foreach (LadderArtCtrl item3 in value2)
			{
				if (IDJOLHPECMD != item3.gameObject.activeSelf)
				{
					item3.gameObject.SetActive(IDJOLHPECMD);
				}
			}
		}
	}

	public void AGOCBNJKFCJ()
	{
		MFFECDFCDHD.Clear();
		PEAFGMHBEJP.Clear();
		DEPAANDFFJB.Clear();
		JOEMAEMAPPI();
		foreach (GameObject item in MMAGJDMGPLK)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(221034u, item);
		}
		MMAGJDMGPLK.Clear();
		foreach (KeyValuePair<long, DDGADDHNIDM> item2 in AMMOEKLICGG)
		{
			BAGBGDKJKLI(item2.Key);
		}
		AMMOEKLICGG.Clear();
		foreach (GameObject item3 in JIJADIALOJD)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item3);
		}
		JIJADIALOJD.Clear();
		NIJCKENBIHJ();
	}

	public void GPIDCAHIEJN(LDIPIIIMMBJ NLBOJANHKON)
	{
		IABEHOBLGNN++;
		NLBOJANHKON.BBAGJIDGKCG(out JPLAEPGOBMC PJAEGCBHDPL);
		if (PJAEGCBHDPL != null)
		{
			PJMCJFAEDFP mCFCFONAKIL = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(PJAEGCBHDPL.JIOLBPBKNIG[0]);
			JIOLBPBKNIG jIOLBPBKNIG = new JIOLBPBKNIG(PJAEGCBHDPL.JIOLBPBKNIG[0], PJAEGCBHDPL.JIOLBPBKNIG[1]);
			JIOLBPBKNIG nPFNKAPMIPK = FJFPBNGMIDK.FOMLKADCKCF(mCFCFONAKIL, jIOLBPBKNIG);
			EMBKAAEGGLM pJAEGCBHDPL = new EMBKAAEGGLM
			{
				EINHMLNLKGM = PJAEGCBHDPL.GIHKAGKCKEL,
				JHFANBOIACB = (StageSide)PJAEGCBHDPL.ABJMHMEFHOE,
				EIBNFKHFBLA = (IHKGAMHKODE)PJAEGCBHDPL.MAGLNDLMBOE,
				GOBJCLDGALD = PJAEGCBHDPL.ONNJFJKGKBA,
				HJFGCDGCKBC = NLBOJANHKON.MCGAGLHLLPG,
				HLPJBHOJCFI = NLBOJANHKON.HLPJBHOJCFI,
				PPGIAPCPFCP = jIOLBPBKNIG
			};
			GAAJGCNDHEC gAAJGCNDHEC = new GAAJGCNDHEC(FDEGJDMPMEF, NLBOJANHKON.GPNEDNDNELJ, (uint)NLBOJANHKON.GPNEDNDNELJ, nPFNKAPMIPK, pJAEGCBHDPL, KMNEJIMKOFK: false);
			gAAJGCNDHEC.AAANCMEBDNI(NLBOJANHKON.JBAADMBMJJE);
			KAJECDMOBLH(gAAJGCNDHEC, jIOLBPBKNIG);
			DHOAJAENKCH(gAAJGCNDHEC, NLBOJANHKON.HLPJBHOJCFI);
			JGBONDGNDOO(FDEGJDMPMEF, gAAJGCNDHEC);
			return;
		}
		NLBOJANHKON.BBAGJIDGKCG(out FMCCBHMBKNL AHBFKFHOOEP);
		if (AHBFKFHOOEP != null)
		{
			PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(AHBFKFHOOEP.BMIIGAFHLBN);
			HNFAGCEDGDB hNFAGCEDGDB = new IPNEONGJMMN(3u, AHBFKFHOOEP.BMIIGAFHLBN, NLBOJANHKON.HLPJBHOJCFI, AHBFKFHOOEP.JMGIEEPBIBA);
			DDGADDHNIDM dDGADDHNIDM = new DDGADDHNIDM(FDEGJDMPMEF, NLBOJANHKON.GPNEDNDNELJ, hNFAGCEDGDB);
			OEOECJDKKGM.DNGPGEEHLBI(pJMCJFAEDFP, this, dDGADDHNIDM.BMIIGAFHLBN, dDGADDHNIDM.NOELFLHBEIF());
			GameObject gameObject = EHLCIFNJAEF(NLBOJANHKON.HLPJBHOJCFI, dDGADDHNIDM, AHBFKFHOOEP.BMIIGAFHLBN);
			LJKBCEOCMCH(NLBOJANHKON.GPNEDNDNELJ, AHBFKFHOOEP.BMIIGAFHLBN, hNFAGCEDGDB.KCEAIEALGNN);
			AMMOEKLICGG.Add(NLBOJANHKON.GPNEDNDNELJ, dDGADDHNIDM);
			IMCOPEBAJDK(AHBFKFHOOEP.BMIIGAFHLBN);
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			OEOECJDKKGM.EMBNHIHJOKE(AHBFKFHOOEP.BMIIGAFHLBN, list);
			foreach (uint item in list)
			{
				pJMCJFAEDFP.CHDGEDMLMOP(item, this);
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			Transform nMMILDIJDLE = ((gameObject != null) ? gameObject.transform : null);
			HFNONAOKLJE(AHBFKFHOOEP, dDGADDHNIDM, nMMILDIJDLE);
			if (gameObject != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221033u, gameObject);
			}
			return;
		}
		NLBOJANHKON.BBAGJIDGKCG(out IDDGBICOFFF JBHALDKIHPF);
		if (JBHALDKIHPF != null)
		{
			HHGIBGEOCNN jBHALDKIHPF = new HHGIBGEOCNN
			{
				EINHMLNLKGM = JBHALDKIHPF.GIHKAGKCKEL,
				JHFANBOIACB = (StageSide)JBHALDKIHPF.ABJMHMEFHOE,
				EIBNFKHFBLA = (IHKGAMHKODE)JBHALDKIHPF.MAGLNDLMBOE,
				GOBJCLDGALD = JBHALDKIHPF.ONNJFJKGKBA,
				JEPIDDBKLIN = JBHALDKIHPF.BMIIGAFHLBN,
				LLHCLCEKFBD = (PHIKKEPADGA)JBHALDKIHPF.EMFKGEAMNNG,
				HJFGCDGCKBC = NLBOJANHKON.MCGAGLHLLPG,
				HLPJBHOJCFI = NLBOJANHKON.HLPJBHOJCFI
			};
			GAAJGCNDHEC gAAJGCNDHEC2 = new GAAJGCNDHEC(FDEGJDMPMEF, NLBOJANHKON.GPNEDNDNELJ, (uint)NLBOJANHKON.GPNEDNDNELJ, jBHALDKIHPF, KMNEJIMKOFK: false);
			gAAJGCNDHEC2.AAANCMEBDNI(NLBOJANHKON.JBAADMBMJJE);
			NLOOBNJEODE(gAAJGCNDHEC2);
			DHOAJAENKCH(gAAJGCNDHEC2, NLBOJANHKON.HLPJBHOJCFI);
			JGBONDGNDOO(FDEGJDMPMEF, gAAJGCNDHEC2);
			List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			OEOECJDKKGM.EMBNHIHJOKE(JBHALDKIHPF.BMIIGAFHLBN, list2);
			PJMCJFAEDFP pJMCJFAEDFP2 = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(JBHALDKIHPF.BMIIGAFHLBN);
			foreach (uint item2 in list2)
			{
				pJMCJFAEDFP2.CHDGEDMLMOP(item2, this);
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
			return;
		}
		throw new Exception("预期外的掩体数据");
	}

	private static long DFLIBNICFPD(int PFNPEEJGDCC, uint FODFCDFMHCG)
	{
		return ((long)PFNPEEJGDCC << 32) | FODFCDFMHCG;
	}

	private bool BBGCBFHNHCE(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		return DPJAOOCAANP(JCMPGFFGENB, JHFANBOIACB, out ODGIBDIELGO);
	}

	bool GEOBAEMHBHB.DPJAOOCAANP(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in BBGCBFHNHCE
		return this.BBGCBFHNHCE(JCMPGFFGENB, JHFANBOIACB, out ODGIBDIELGO);
	}

	public void FDCHEKJPFDJ(IBNIPDLJNJP MJCKAFAFJCH)
	{
		LNDCJOKLFNL.Clear();
		uint eBOECFBDJOD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ;
		Dictionary<int, List<OACJHIJLPLI>> dictionary = new Dictionary<int, List<OACJHIJLPLI>>();
		foreach (HNLPGDOLHCK item in MJCKAFAFJCH.BDCPKEKDOPH)
		{
			if (!dictionary.TryGetValue(item.BNFMIPDHKBK, out var value))
			{
				value = new List<OACJHIJLPLI>();
				dictionary.Add(item.BNFMIPDHKBK, value);
			}
			value.Add(item.PPEDIIKHGLO);
		}
		Dictionary<int, List<FBOJCHMIDBN>> dictionary2 = new Dictionary<int, List<FBOJCHMIDBN>>();
		foreach (BFAOFMKEIIC item2 in MJCKAFAFJCH.NBEKOOOAADI)
		{
			switch (item2.BMNIEEOHEIA)
			{
			case BFAOFMKEIIC.JFKNEOANHNI.StageCover:
			{
				if (!dictionary2.TryGetValue(item2.BNFMIPDHKBK, out var value2))
				{
					value2 = new List<FBOJCHMIDBN>();
					dictionary2.Add(item2.BNFMIPDHKBK, value2);
				}
				value2.Add(item2.PGMIPCKPINK);
				break;
			}
			case BFAOFMKEIIC.JFKNEOANHNI.DynamicCover:
				GPIDCAHIEJN(item2.ENBBKGHCANM);
				break;
			}
		}
		for (int i = 0; i <= Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB.Count; i++)
		{
			if (!dictionary2.TryGetValue(i, out var value3))
			{
				value3 = new List<FBOJCHMIDBN>();
			}
			if (!dictionary.TryGetValue(i, out var value4))
			{
				value4 = new List<OACJHIJLPLI>();
			}
			DNDNFPPOBKL(FDEGJDMPMEF, eBOECFBDJOD, i, value3, value4);
		}
		foreach (HNLPGDOLHCK item3 in MJCKAFAFJCH.BDCPKEKDOPH)
		{
			NPPCGNGMNAL(item3);
		}
		foreach (HJHEGOOEAEJ item4 in MJCKAFAFJCH.GBKNDKOPJND)
		{
			DKBPLDGEEDE value5 = new DKBPLDGEEDE
			{
				HEBKLFPLAPI = item4.ODMLFBDBIEH,
				OJFGGMKFGMJ = (DDILEODAMJI)item4.DDILEODAMJI
			};
			MFFECDFCDHD.Add(item4.NIGNAOPNOIE, value5);
		}
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (BFAOFMKEIIC item5 in MJCKAFAFJCH.NBEKOOOAADI)
		{
			EKCFANBOHEA eKCFANBOHEA = null;
			switch (item5.BMNIEEOHEIA)
			{
			case BFAOFMKEIIC.JFKNEOANHNI.StageCover:
				eKCFANBOHEA = EBBJKAIHLHO(item5.PGMIPCKPINK.GPNEDNDNELJ);
				break;
			case BFAOFMKEIIC.JFKNEOANHNI.DynamicCover:
				eKCFANBOHEA = EBBJKAIHLHO(item5.ENBBKGHCANM.GPNEDNDNELJ);
				if (eKCFANBOHEA == null)
				{
					eKCFANBOHEA = DLCNBOCBMIJ(Unique.MEKONCAOKFG(item5.ENBBKGHCANM.GPNEDNDNELJ));
				}
				break;
			}
			if (eKCFANBOHEA == null)
			{
				continue;
			}
			if (!MFFECDFCDHD.TryGetValue(eKCFANBOHEA.MBKFGKEGDKO, out var value6))
			{
				value6 = new DKBPLDGEEDE
				{
					OJFGGMKFGMJ = DDILEODAMJI.ENone,
					HEBKLFPLAPI = 0
				};
			}
			if (eKCFANBOHEA is GAAJGCNDHEC { IJDBHIBMDGI: var flag } gAAJGCNDHEC)
			{
				gAAJGCNDHEC.FDCHEKJPFDJ(item5, value6);
				if (flag == gAAJGCNDHEC.IJDBHIBMDGI)
				{
					continue;
				}
				HNBPNAEGPEP[] array = gAAJGCNDHEC.LLKEKCFKIME;
				for (int j = 0; j < array.Length; j++)
				{
					HNBPNAEGPEP hNBPNAEGPEP = array[j];
					if (!list.Contains(hNBPNAEGPEP.BMIIGAFHLBN))
					{
						list.Add(hNBPNAEGPEP.BMIIGAFHLBN);
					}
				}
				FMNNBHLFLLL(gAAJGCNDHEC);
			}
			else if (eKCFANBOHEA is DDGADDHNIDM { BMIIGAFHLBN: var num } dDGADDHNIDM)
			{
				if (!list.Contains(num))
				{
					list.Add(num);
				}
				bool cGPCOKLPMBO = dDGADDHNIDM.NOELFLHBEIF();
				dDGADDHNIDM.FDCHEKJPFDJ(num, cGPCOKLPMBO);
			}
		}
		foreach (NMGOLDMJBAM item6 in MJCKAFAFJCH.BPIIHCOOJEN)
		{
			OABJBOFIMMC(item6);
		}
		foreach (HNLPGDOLHCK item7 in MJCKAFAFJCH.BDCPKEKDOPH)
		{
			DDGADDHNIDM dDGADDHNIDM2 = DLCNBOCBMIJ(Unique.MEKONCAOKFG(item7.PPEDIIKHGLO.GPNEDNDNELJ));
			if (dDGADDHNIDM2 != null)
			{
				if (!list.Contains(item7.PPEDIIKHGLO.JEPIDDBKLIN))
				{
					list.Add(item7.PPEDIIKHGLO.JEPIDDBKLIN);
				}
				dDGADDHNIDM2.FDCHEKJPFDJ(item7);
			}
		}
		OEOECJDKKGM.DKDHDOMDOJD(list, list);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item8 in list)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(item8);
			}
			pJMCJFAEDFP.CHDGEDMLMOP(item8, FDEGJDMPMEF.NAGCHEHLIDE);
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	public virtual void NDHFHPECJAE(int DOGCJFDKLOB)
	{
	}

	public void DNDNFPPOBKL(MLGCBFDMNPA LBAGFFMFJLC, uint EBOECFBDJOD, int PFNPEEJGDCC, IReadOnlyList<FBOJCHMIDBN> HILENKMNGAH, IReadOnlyList<OACJHIJLPLI> GIDPGEGOBID)
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(EBOECFBDJOD);
		IReadOnlyDictionary<uint, ABEJLANANON> OJOGFPJBHBF;
		IReadOnlyDictionary<uint, FNKJIDMIGKP> KCGMBNDFIFH;
		IReadOnlyDictionary<uint, HNFAGCEDGDB> DBJFIEDPGGE;
		IReadOnlyDictionary<uint, IReadOnlyList<double>> BKGAKCHNKIM;
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PEDGCHGFPEJ pEDGCHGFPEJ)
		{
			JOLNKPIFMMJ.EAMGOEHBCKG(pEDGCHGFPEJ.MICJOAPKCJA, out OJOGFPJBHBF, out KCGMBNDFIFH, out DBJFIEDPGGE, out BKGAKCHNKIM);
		}
		else
		{
			JOLNKPIFMMJ.HCNACLAIJAB(KCGPBIAJMAF(dataById, PFNPEEJGDCC), out OJOGFPJBHBF, out KCGMBNDFIFH, out DBJFIEDPGGE, out BKGAKCHNKIM);
		}
		foreach (FBOJCHMIDBN item in HILENKMNGAH)
		{
			if (OJOGFPJBHBF.TryGetValue(item.OEEJMMKLOLE, out var value))
			{
				GAAJGCNDHEC gAAJGCNDHEC = new GAAJGCNDHEC(LBAGFFMFJLC, item.GPNEDNDNELJ, item.LBCFDIGNBMD, value);
				NLOOBNJEODE(gAAJGCNDHEC, PFNPEEJGDCC == 0);
				JFFAHGNECNE(gAAJGCNDHEC);
				continue;
			}
			if (KCGMBNDFIFH.TryGetValue(item.OEEJMMKLOLE, out var value2))
			{
				KAJECDMOBLH(LBAGFFMFJLC, item, value2, PFNPEEJGDCC == 0);
				continue;
			}
			throw new Exception("预期外的掩体数据");
		}
		if (GIDPGEGOBID != null)
		{
			foreach (OACJHIJLPLI item2 in GIDPGEGOBID)
			{
				if (DBJFIEDPGGE.TryGetValue(item2.JEPIDDBKLIN, out var value3))
				{
					IGAFMPKBAFJ(LBAGFFMFJLC, item2, value3);
					IMCOPEBAJDK(item2.JEPIDDBKLIN);
				}
			}
		}
		PCDAGLBOOCE = BKGAKCHNKIM;
		LBAGFFMFJLC.JINMJKMEGOE.CPOBJFOOOEL.KDGOCAMCMAE(this);
		if (PFNPEEJGDCC > 0)
		{
			LBAGFFMFJLC.JINMJKMEGOE.HEKPCLACADD(PFNPEEJGDCC)?.KDGOCAMCMAE(this);
		}
	}

	private void OABJBOFIMMC(NMGOLDMJBAM FCFHCILDHPP)
	{
		if (FCFHCILDHPP != null && FCFHCILDHPP.PGMIPCKPINK != null)
		{
			int area = Unique.MEKONCAOKFG(FCFHCILDHPP.PGMIPCKPINK.GPNEDNDNELJ).Area;
			if (DGIHLEIIEJL.TryGetValue(DFLIBNICFPD(area, FCFHCILDHPP.PGMIPCKPINK.LBCFDIGNBMD), out var value))
			{
				ACKAEOJBBJA aCKAEOJBBJA = new ACKAEOJBBJA(FCFHCILDHPP.PGMIPCKPINK.GPNEDNDNELJ, value);
				aCKAEOJBBJA.LPGHBBNLIFA(KLFLCLAAAAC.eCover, value.gameObject, OBKPJFDACDL: false);
				BOKGBPANEEH oJMJPMAAIFO = (BOKGBPANEEH)FCFHCILDHPP.BOKGBPANEEH;
				aCKAEOJBBJA?.FDCHEKJPFDJ(oJMJPMAAIFO, AMCEBBACCPD.ERestore, DDILEODAMJI.ENone, JDJMLAFMMEG: false);
				ECAPGNKKDPM(area, aCKAEOJBBJA);
			}
		}
	}

	private void HJPHCPDCBMN(string IMNECNPIPOB, PHIKKEPADGA JHFANBOIACB, DDGADDHNIDM NMBLKPBDGMH, Transform NMMILDIJDLE)
	{
		GameObject gameObject = ((IMNECNPIPOB.IndexOf("Assets", StringComparison.Ordinal) >= 0) ? Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(IMNECNPIPOB, NMMILDIJDLE) : Singleton<JIHMNDGPNMF>.Instance.IOPIBFFJGGB(IMNECNPIPOB, NMMILDIJDLE));
		if (gameObject == null)
		{
			return;
		}
		gameObject.transform.SetParent(IMDMEINJMCO);
		DFNHPCAKHBL.Add(gameObject);
		gameObject.transform.position = NMBLKPBDGMH.BEGGJMADLDC + DADIBFMKAOB.get_Item(JHFANBOIACB) * IALLIBAEBPL;
		float y = PBKAKHCNNGF.get_Item(JHFANBOIACB);
		gameObject.transform.localEulerAngles = new Vector3(0f, y, 0f);
		LadderArtCtrl component = gameObject.GetComponent<LadderArtCtrl>();
		if (component != null)
		{
			uint key = NMBLKPBDGMH.BMIIGAFHLBN;
			if (!DLEJCMLALMI.TryGetValue(key, out var value))
			{
				value = new List<LadderArtCtrl>();
				DLEJCMLALMI.Add(key, value);
			}
			DLEJCMLALMI.get_Item(key).Add(component);
		}
	}

	private DDGADDHNIDM DLCNBOCBMIJ(Unique IHCHOJFOAAJ)
	{
		if (DEPAANDFFJB.ContainsKey(Unique.MEKONCAOKFG(IHCHOJFOAAJ)))
		{
			return DEPAANDFFJB.get_Item(Unique.MEKONCAOKFG(IHCHOJFOAAJ));
		}
		if (AMMOEKLICGG.TryGetValue(Unique.MEKONCAOKFG(IHCHOJFOAAJ), out var value))
		{
			return value;
		}
		return null;
	}

	public void KPLKOMLBBPE(List<long> LDDONCDKFMH)
	{
		if (LDDONCDKFMH == null)
		{
			return;
		}
		LDDONCDKFMH.Clear();
		Dictionary<long, GAAJGCNDHEC> dictionary = global::CBJBMMNFNCJ<Dictionary<long, GAAJGCNDHEC>>.BPNNBLKPKGL();
		MHMJAJLKLDI(dictionary);
		if (dictionary.Count != 0)
		{
			foreach (KeyValuePair<long, GAAJGCNDHEC> item in dictionary)
			{
				LDDONCDKFMH.Add(item.Value.GPNEDNDNELJ);
			}
		}
		global::CBJBMMNFNCJ<Dictionary<long, GAAJGCNDHEC>>.ReleaseGlobal(dictionary);
		Dictionary<long, DDGADDHNIDM> dictionary2 = global::CBJBMMNFNCJ<Dictionary<long, DDGADDHNIDM>>.BPNNBLKPKGL();
		FOMJBHFGKGM(dictionary2);
		if (dictionary2.Count != 0)
		{
			foreach (KeyValuePair<long, DDGADDHNIDM> item2 in dictionary2)
			{
				LDDONCDKFMH.Add(item2.Value.GPNEDNDNELJ);
			}
		}
		global::CBJBMMNFNCJ<Dictionary<long, DDGADDHNIDM>>.ReleaseGlobal(dictionary2);
	}

	public void KOLGOMADMEO()
	{
	}

	public void CAMKBEFAGKH(int PFNPEEJGDCC)
	{
		foreach (KeyValuePair<long, GAAJGCNDHEC> item in GHCPDDPBDKG)
		{
			if (item.Value.ACKAEOJBBJA != null)
			{
				item.Value.ACKAEOJBBJA.OGBAHCALEMB = item.Value.BNFMIPDHKBK != PFNPEEJGDCC;
			}
		}
		foreach (KeyValuePair<int, List<ACKAEOJBBJA>> item2 in LNDCJOKLFNL)
		{
			bool iMBDBDFDNLH = item2.Key != PFNPEEJGDCC;
			foreach (ACKAEOJBBJA item3 in item2.Value)
			{
				item3.OGBAHCALEMB = iMBDBDFDNLH;
			}
		}
		foreach (KeyValuePair<long, DDGADDHNIDM> item4 in DEPAANDFFJB)
		{
			if (item4.Value.AEMIODFJKKJ != null)
			{
				item4.Value.AEMIODFJKKJ.OGBAHCALEMB = item4.Value.BNFMIPDHKBK != PFNPEEJGDCC;
			}
		}
	}

	private void CNAMCCKPGPJ(GAAJGCNDHEC FGKOBABLIJG, bool DCNCKLOKFJM)
	{
		if (!JPDPFCCOJID.TryGetValue(FGKOBABLIJG.EGFEGPBOOPE, out var value))
		{
			Debug.LogError($"逻辑掩体GUID = {FGKOBABLIJG.EGFEGPBOOPE} 找不到对应的美术掩体！");
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(DCNCKLOKFJM ? 650u : 651u, value, FGKOBABLIJG);
		}
	}

	protected virtual ICollection<CoverObjectCtrl> IGLNNLFPGIL()
	{
		GameObject gameObject = GameObject.Find("_ObstacleRoot");
		if (gameObject == null)
		{
			return null;
		}
		CoverObjectCtrl[] componentsInChildren = gameObject.GetComponentsInChildren<CoverObjectCtrl>(includeInactive: true);
		List<CoverObjectCtrl> list = global::CBJBMMNFNCJ<List<CoverObjectCtrl>>.BPNNBLKPKGL();
		list.AddRange(componentsInChildren);
		GameObject gameObject2 = GameObject.Find("HighLands");
		if (gameObject2 != null)
		{
			CoverObjectCtrl[] componentsInChildren2 = gameObject2.GetComponentsInChildren<CoverObjectCtrl>(includeInactive: true);
			list.AddRange(componentsInChildren2);
		}
		return list;
	}

	private bool BOKPGDJBEMG(NCNLJOAEJGK PLBJLNMMDCI)
	{
		uint num = PLBJLNMMDCI.GPNEDNDNELJ;
		GEOBAEMHBHB gEOBAEMHBHB = FDEGJDMPMEF.NAGCHEHLIDE;
		if (gEOBAEMHBHB.IELDPCDONIK(num))
		{
			return false;
		}
		if (gEOBAEMHBHB.HEONOLNPPJC(num) != null)
		{
			return false;
		}
		if (PLBJLNMMDCI.LJENIPPOOHC || PLBJLNMMDCI.AFLEEEPAHJC)
		{
			return false;
		}
		PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(num);
		if (!pJMCJFAEDFP.NDINPIDCIKK(num) || !pJMCJFAEDFP.BJLHJLFKMMM(num))
		{
			return false;
		}
		return true;
	}

	public void NPMPMAKOCOH(long NPAJHEJFGMG)
	{
		EBBJKAIHLHO(NPAJHEJFGMG).LFLBPGBIHEP();
	}

	private bool GONOJJIPJGG(uint JCMPGFFGENB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		return GGAOIALFAJE(JCMPGFFGENB, out ODGIBDIELGO);
	}

	bool GEOBAEMHBHB.GGAOIALFAJE(uint JCMPGFFGENB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GONOJJIPJGG
		return this.GONOJJIPJGG(JCMPGFFGENB, out ODGIBDIELGO);
	}

	public void BAGBGDKJKLI(long NPAJHEJFGMG)
	{
		DDGADDHNIDM dDGADDHNIDM = DLCNBOCBMIJ(Unique.MEKONCAOKFG(NPAJHEJFGMG));
		if (dDGADDHNIDM == null)
		{
			return;
		}
		EKCFANBOHEA eKCFANBOHEA = HEONOLNPPJC(dDGADDHNIDM.BMIIGAFHLBN);
		if (eKCFANBOHEA == null)
		{
			return;
		}
		dDGADDHNIDM.BGEOHDGJPOC();
		PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(dDGADDHNIDM.BMIIGAFHLBN);
		if (!eKCFANBOHEA.DMLAAAJAFLL.PBNGIICBNAA)
		{
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(dDGADDHNIDM.BMIIGAFHLBN);
			if (nCNLJOAEJGK != null && nCNLJOAEJGK.LPJBPPPGLLP(fix64.MEKONCAOKFG(0.01f), pJMCJFAEDFP))
			{
				FLHKIEGHIBA(nCNLJOAEJGK, pJMCJFAEDFP);
				Singleton<MessageSystemEx>.Instance.SendMessage(713u, nCNLJOAEJGK.GPNEDNDNELJ, null);
			}
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			OEOECJDKKGM.EMBNHIHJOKE(eKCFANBOHEA.LLKEKCFKIME[0].BMIIGAFHLBN, list);
			foreach (uint item in list)
			{
				pJMCJFAEDFP.CHDGEDMLMOP(item, this);
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		}
		int value = 0;
		if (!HOFOGAHKHDI.TryGetValue(eKCFANBOHEA.EGFEGPBOOPE, out value))
		{
			Debug.LogError($"高地逻辑掩体GUID = {eKCFANBOHEA.EGFEGPBOOPE} 找不到对应的美术掩体！");
			return;
		}
		JAPJPLDABIF(dDGADDHNIDM.BMIIGAFHLBN, IDJOLHPECMD: false);
		OEOECJDKKGM.DNGPGEEHLBI(pJMCJFAEDFP, this, dDGADDHNIDM.BMIIGAFHLBN, dDGADDHNIDM.NOELFLHBEIF());
	}

	public void DAOFHPDEIBI(int DONIJOKCEHD, int GPDALCOLPCJ)
	{
		if (!MFFECDFCDHD.TryGetValue(DONIJOKCEHD, out var value))
		{
			Debug.LogError($"找不到groupId = {DONIJOKCEHD}的掩体变化警告数据！");
			return;
		}
		value.HEBKLFPLAPI = GPDALCOLPCJ;
		if (GPDALCOLPCJ > 0)
		{
			return;
		}
		foreach (EKCFANBOHEA item in ELKPGCCHDKL(DONIJOKCEHD))
		{
			if (item is GAAJGCNDHEC gAAJGCNDHEC)
			{
				gAAJGCNDHEC.ACKAEOJBBJA.CJHCEBGNFDD(value.OJFGGMKFGMJ, JMIBAFKJDJF: false);
			}
		}
	}

	private void DHOAJAENKCH(GAAJGCNDHEC HEEHBKEHNMA, string OIFEPBNPPJG)
	{
		if (HEEHBKEHNMA.EMECCNCGINA)
		{
			PHIKKEPADGA aBJMHMEFHOE = HEEHBKEHNMA.LLKEKCFKIME[0].ABJMHMEFHOE;
			HFLPGHKEIMJ(OIFEPBNPPJG, HEEHBKEHNMA, aBJMHMEFHOE);
		}
		else
		{
			HFLPGHKEIMJ(OIFEPBNPPJG, HEEHBKEHNMA, PHIKKEPADGA.eNum);
		}
	}

	private void IMCOPEBAJDK(uint ADGAEJOCILH)
	{
		PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(ADGAEJOCILH);
		NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE(ADGAEJOCILH);
		if (nCNLJOAEJGK == null)
		{
			return;
		}
		fix64 fHONLPNJDHA = OEOECJDKKGM.FHONLPNJDHA;
		JAPJPLDABIF(nCNLJOAEJGK.GPNEDNDNELJ, IDJOLHPECMD: true);
		if (nCNLJOAEJGK.LPJBPPPGLLP(fHONLPNJDHA))
		{
			FLHKIEGHIBA(nCNLJOAEJGK, pJMCJFAEDFP);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OPBKGIGJJMN(nCNLJOAEJGK) is HCMEGELGGDA hCMEGELGGDA)
		{
			hCMEGELGGDA.BHHDFGNPJGE.LPJBPPPGLLP(fHONLPNJDHA);
		}
		for (int i = 0; i < 4; i++)
		{
			if (!OEOECJDKKGM.AJEHBFBLHJI(nCNLJOAEJGK.GPNEDNDNELJ, (PHIKKEPADGA)i, out var IKAAJHFHNOF))
			{
				continue;
			}
			long num = FDEGJDMPMEF.PHOLBPNDNGM.HIHGMJKGBID(IKAAJHFHNOF);
			if (num > 0)
			{
				HCMEGELGGDA hCMEGELGGDA2 = FDEGJDMPMEF.DKOAFMOOAJI.EPNMLFLMPJF(num);
				if (hCMEGELGGDA2 != null && hCMEGELGGDA2.GLIINMBDFHA == null)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(693u, hCMEGELGGDA2);
				}
			}
		}
	}

	public void FOMJBHFGKGM(Dictionary<long, DDGADDHNIDM> LANBOBIIKDC)
	{
		if (LANBOBIIKDC == null)
		{
			return;
		}
		LANBOBIIKDC.Clear();
		foreach (KeyValuePair<long, DDGADDHNIDM> item in DEPAANDFFJB)
		{
			if (item.Value.JALEOFCGLJO)
			{
				LANBOBIIKDC.Add(item.Key, item.Value);
			}
		}
		foreach (KeyValuePair<long, DDGADDHNIDM> item2 in AMMOEKLICGG)
		{
			DDGADDHNIDM value = item2.Value;
			if (value.JALEOFCGLJO)
			{
				LANBOBIIKDC.Add(item2.Key, value);
			}
		}
	}

	public void JOLIBKNKANG(long DFPDKBMDPAK, bool LIGNEHLDCCF, Color DEMILDDLMBN)
	{
		IINLELPBAPI.TryGetValue(DFPDKBMDPAK, out var value);
		if (value != null && !value.CHMBFMFBKKB)
		{
			value.ACKAEOJBBJA?.JOLIBKNKANG(LIGNEHLDCCF, DEMILDDLMBN);
		}
		DEPAANDFFJB.TryGetValue(DFPDKBMDPAK, out var value2);
		value2?.AEMIODFJKKJ?.JOLIBKNKANG(LIGNEHLDCCF, DEMILDDLMBN);
		FDEGJDMPMEF.GIBOGLIBHNJ.IFKNBBDNGDC(DFPDKBMDPAK, LIGNEHLDCCF, DEMILDDLMBN);
	}

	private GameObject EHLCIFNJAEF(string IPHKEPIABKB, DDGADDHNIDM GEDGAEDKLDD, uint ADGAEJOCILH)
	{
		if (string.IsNullOrEmpty(IPHKEPIABKB))
		{
			NKPCJIMOOLG.NHADPLDNKPF($"UplandID = {GEDGAEDKLDD.GPNEDNDNELJ} PrefabPath is Null");
			return null;
		}
		GameObject gameObject = ((IPHKEPIABKB.IndexOf("Assets", StringComparison.Ordinal) >= 0) ? Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(IPHKEPIABKB) : Singleton<JIHMNDGPNMF>.Instance.IOPIBFFJGGB(IPHKEPIABKB));
		if (gameObject == null)
		{
			return null;
		}
		gameObject.transform.SetParent(IMDMEINJMCO);
		JIJADIALOJD.Add(gameObject);
		MMAGJDMGPLK.Add(gameObject);
		gameObject.transform.position = GEDGAEDKLDD.BEGGJMADLDC;
		CoverObjectCtrl component = gameObject.GetComponent<CoverObjectCtrl>();
		if (component != null)
		{
			component.guid = (uint)GEDGAEDKLDD.GPNEDNDNELJ;
			component.LogicArtConnectID = (int)OEOECJDKKGM.CBBODIGGCJG(gameObject.transform.position);
			CoverArtCtrl coverArtCtrl = gameObject.GetComponentInChildren<CoverArtCtrl>();
			if (coverArtCtrl == null)
			{
				coverArtCtrl = component.gameObject.AddComponent<CoverArtCtrl>();
				coverArtCtrl.LogicArtConnectID = component.LogicArtConnectID;
			}
			else
			{
				coverArtCtrl.LogicArtConnectID = component.LogicArtConnectID;
			}
			ACKAEOJBBJA aCKAEOJBBJA = new ACKAEOJBBJA(GEDGAEDKLDD.GPNEDNDNELJ, coverArtCtrl);
			aCKAEOJBBJA.LPGHBBNLIFA(KLFLCLAAAAC.eCover, coverArtCtrl.gameObject, OBKPJFDACDL: false);
			GEDGAEDKLDD.DPFICIBAILK(aCKAEOJBBJA);
			HOFOGAHKHDI.set_Item(ADGAEJOCILH, component.LogicArtConnectID);
		}
		PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(ADGAEJOCILH);
		CenterCoverDepths component2 = gameObject.GetComponent<CenterCoverDepths>();
		if (component2 != null)
		{
			BCMOLLNFFII[] array = new BCMOLLNFFII[4]
			{
				BCMOLLNFFII.Dir_Forward,
				BCMOLLNFFII.Dir_Right,
				BCMOLLNFFII.Dir_Back,
				BCMOLLNFFII.Dir_Left
			};
			NCNLJOAEJGK iEELGIJIDAL = pJMCJFAEDFP.HENIFNGPLIL(gameObject.transform.position);
			for (int i = 0; i < 4; i++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.BOGCIJHBKPK(iEELGIJIDAL, array[i]);
				if (!PEAFGMHBEJP.ContainsKey(nCNLJOAEJGK.GPNEDNDNELJ))
				{
					PEAFGMHBEJP.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, new float[8]);
				}
				PEAFGMHBEJP.get_Item(nCNLJOAEJGK.GPNEDNDNELJ)[(i * 2 + 4) % 8] = component2.CoverDepths[(i * 2 + 4) % 8];
				PEAFGMHBEJP.get_Item(nCNLJOAEJGK.GPNEDNDNELJ)[(i * 2 + 5) % 8] = component2.CoverDepths[(i * 2 + 5) % 8];
			}
		}
		return gameObject;
	}

	public void BHENDENNKBB()
	{
		JOEMAEMAPPI();
		foreach (GameObject item in MMAGJDMGPLK)
		{
			item.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		MMAGJDMGPLK.Clear();
	}

	public void MHMJAJLKLDI(Dictionary<long, GAAJGCNDHEC> DDEKIEHFDBN)
	{
		if (DDEKIEHFDBN == null)
		{
			return;
		}
		DDEKIEHFDBN.Clear();
		foreach (KeyValuePair<long, GAAJGCNDHEC> item in IINLELPBAPI)
		{
			if (item.Value.JALEOFCGLJO)
			{
				DDEKIEHFDBN.Add(item.Key, item.Value);
			}
		}
	}

	private void JFFAHGNECNE(GAAJGCNDHEC CABIMJFLJEG)
	{
		if (DGIHLEIIEJL.TryGetValue(DFLIBNICFPD(CABIMJFLJEG.BNFMIPDHKBK, CABIMJFLJEG.EGFEGPBOOPE), out var value))
		{
			ACKAEOJBBJA aCKAEOJBBJA = new ACKAEOJBBJA(CABIMJFLJEG.GPNEDNDNELJ, value);
			aCKAEOJBBJA.LPGHBBNLIFA(KLFLCLAAAAC.eCover, value.gameObject, OBKPJFDACDL: false);
			CABIMJFLJEG.DPFICIBAILK(aCKAEOJBBJA);
		}
	}

	private void NBDNIINLDOG()
	{
		List<uint> list = null;
		foreach (KeyValuePair<uint, List<LadderArtCtrl>> item in DLEJCMLALMI)
		{
			List<LadderArtCtrl> value = item.Value;
			if (value == null)
			{
				if (list == null)
				{
					list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				}
				list.Add(item.Key);
				continue;
			}
			for (int num = value.Count - 1; num >= 0; num--)
			{
				LadderArtCtrl ladderArtCtrl = value.get_Item(num);
				if (ladderArtCtrl == null || ladderArtCtrl.gameObject == null)
				{
					value.RemoveAt(num);
				}
			}
			if (value.Count == 0)
			{
				if (list == null)
				{
					list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				}
				list.Add(item.Key);
			}
		}
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (uint item2 in list)
		{
			DLEJCMLALMI.Remove(item2);
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	public void GHDMGGBBJAC()
	{
		ICollection<CoverObjectCtrl> iNIIINPHHGN = IGLNNLFPGIL();
		GameObject gameObject = GameObject.Find("_ArtNode");
		if (!(gameObject == null))
		{
			CoverArtCtrl[] componentsInChildren = gameObject.GetComponentsInChildren<CoverArtCtrl>(includeInactive: true);
			LadderArtCtrl[] componentsInChildren2 = gameObject.GetComponentsInChildren<LadderArtCtrl>(includeInactive: true);
			AHBHBJIFDBI(iNIIINPHHGN, componentsInChildren, componentsInChildren2, 0);
		}
	}

	private GAAJGCNDHEC AADBHKOKMKC(long IHCHOJFOAAJ)
	{
		return EBBJKAIHLHO(IHCHOJFOAAJ);
	}

	GAAJGCNDHEC GEOBAEMHBHB.EBBJKAIHLHO(long IHCHOJFOAAJ)
	{
		//ILSpy generated this explicit interface implementation from .override directive in AADBHKOKMKC
		return this.AADBHKOKMKC(IHCHOJFOAAJ);
	}

	private void NPPCGNGMNAL(HNLPGDOLHCK ODMFDDBMBBP)
	{
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(ODMFDDBMBBP.PPEDIIKHGLO.JEPIDDBKLIN);
		if (nCNLJOAEJGK == null)
		{
			return;
		}
		fix64 fix65 = fix64.MEKONCAOKFG(0f);
		if (ODMFDDBMBBP.JPOCOLJJIHD)
		{
			fix65 = fix64.MEKONCAOKFG(0.01f);
			JAPJPLDABIF(nCNLJOAEJGK.GPNEDNDNELJ, IDJOLHPECMD: false);
		}
		else
		{
			fix65 = OEOECJDKKGM.FHONLPNJDHA;
			JAPJPLDABIF(nCNLJOAEJGK.GPNEDNDNELJ, IDJOLHPECMD: true);
		}
		if (nCNLJOAEJGK.LPJBPPPGLLP(fix65))
		{
			PJMCJFAEDFP mCFCFONAKIL = FDEGJDMPMEF.JINMJKMEGOE.HEKPCLACADD(nCNLJOAEJGK);
			FLHKIEGHIBA(nCNLJOAEJGK, mCFCFONAKIL);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.OPBKGIGJJMN(nCNLJOAEJGK) is HCMEGELGGDA hCMEGELGGDA)
		{
			hCMEGELGGDA.BHHDFGNPJGE.LPJBPPPGLLP(fix65);
		}
		for (int i = 0; i < 4; i++)
		{
			if (!OEOECJDKKGM.AJEHBFBLHJI(nCNLJOAEJGK.GPNEDNDNELJ, (PHIKKEPADGA)i, out var IKAAJHFHNOF))
			{
				continue;
			}
			long num = FDEGJDMPMEF.PHOLBPNDNGM.HIHGMJKGBID(IKAAJHFHNOF);
			if (num <= 0)
			{
				continue;
			}
			HCMEGELGGDA hCMEGELGGDA2 = FDEGJDMPMEF.DKOAFMOOAJI.EPNMLFLMPJF(num);
			if (hCMEGELGGDA2 == null)
			{
				continue;
			}
			if (!ODMFDDBMBBP.JPOCOLJJIHD)
			{
				if (hCMEGELGGDA2.GLIINMBDFHA == null)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(693u, hCMEGELGGDA2);
				}
			}
			else if (hCMEGELGGDA2.GLIINMBDFHA != null && hCMEGELGGDA2.GLIINMBDFHA.IOFMEMLHHPC.GPNEDNDNELJ == nCNLJOAEJGK.GPNEDNDNELJ)
			{
				hCMEGELGGDA2.NHPOFICHDFB(null);
				Singleton<MessageSystemEx>.Instance.SendMessage(693u, hCMEGELGGDA2);
			}
		}
	}

	public void BJJOCMJJKBA(long NPAJHEJFGMG)
	{
		GAAJGCNDHEC gAAJGCNDHEC = EBBJKAIHLHO(NPAJHEJFGMG);
		if (gAAJGCNDHEC == null)
		{
			BAGBGDKJKLI(NPAJHEJFGMG);
			return;
		}
		if (gAAJGCNDHEC.AHAEDOHAKAD > 0)
		{
			HCMEGELGGDA hCMEGELGGDA = FDEGJDMPMEF.DKOAFMOOAJI.EPNMLFLMPJF(gAAJGCNDHEC.AHAEDOHAKAD);
			if (!hCMEGELGGDA.HHBLFBBBDOB)
			{
				Debug.LogError($"角色ID = {gAAJGCNDHEC.AHAEDOHAKAD}正常状态中，但是被设置了从掩体状态恢复!");
			}
			hCMEGELGGDA.BNHNMJNHEMO(KAFAJCPAFML: false);
		}
		gAAJGCNDHEC.BGEOHDGJPOC();
		ECAPGNKKDPM(gAAJGCNDHEC.BNFMIPDHKBK, gAAJGCNDHEC.ACKAEOJBBJA);
		switch (gAAJGCNDHEC.MIEDEBMLGDC)
		{
		case PPDNHDBFLLD.CenterCover:
			LNEDOPHCIOM(gAAJGCNDHEC);
			break;
		case PPDNHDBFLLD.EdgeCover:
			BIDHNPPLIHH(gAAJGCNDHEC);
			break;
		default:
			throw new ArgumentOutOfRangeException("DestroyCover Execute error, CoverType is invalid,coverType", gAAJGCNDHEC.MIEDEBMLGDC, null);
		}
		if (!gAAJGCNDHEC.DMLAAAJAFLL.PBNGIICBNAA)
		{
			List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
			OEOECJDKKGM.EMBNHIHJOKE(gAAJGCNDHEC.LLKEKCFKIME[0].BMIIGAFHLBN, list);
			PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.HEKPCLACADD(gAAJGCNDHEC.BNFMIPDHKBK);
			foreach (uint item in list)
			{
				pJMCJFAEDFP.CHDGEDMLMOP(item, this);
			}
			global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
		}
		int value = 0;
		if (gAAJGCNDHEC.FPLKIAJEPHG && !JPDPFCCOJID.TryGetValue(gAAJGCNDHEC.EGFEGPBOOPE, out value))
		{
			Debug.LogError($"逻辑掩体GUID = {gAAJGCNDHEC.EGFEGPBOOPE} 找不到对应的美术掩体！");
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(615u, value, gAAJGCNDHEC);
		}
	}

	private void HFNONAOKLJE(FMCCBHMBKNL AHBFKFHOOEP, DDGADDHNIDM NMBLKPBDGMH, Transform NMMILDIJDLE)
	{
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.ICELANLPIMM(AHBFKFHOOEP.BMIIGAFHLBN);
		string iMNECNPIPOB = AHBFKFHOOEP.JMGIEEPBIBA;
		uint iHCHOJFOAAJ = AHBFKFHOOEP.BMIIGAFHLBN;
		NCNLJOAEJGK iEELGIJIDAL = pJMCJFAEDFP.EFNOKNLJFLE(iHCHOJFOAAJ);
		for (int i = 0; i < 4; i++)
		{
			PHIKKEPADGA pHIKKEPADGA = (PHIKKEPADGA)i;
			NCNLJOAEJGK pLBJLNMMDCI = pJMCJFAEDFP.BOGCIJHBKPK(iEELGIJIDAL, pHIKKEPADGA);
			if (BOKPGDJBEMG(pLBJLNMMDCI))
			{
				HJPHCPDCBMN(iMNECNPIPOB, pHIKKEPADGA, NMBLKPBDGMH, NMMILDIJDLE);
			}
		}
	}

	public void HFLPGHKEIMJ(string IPHKEPIABKB, GAAJGCNDHEC PDDNCBMGJHJ, PHIKKEPADGA JHFANBOIACB, bool OJBNELLEDDA = false)
	{
		if (string.IsNullOrEmpty(IPHKEPIABKB))
		{
			NKPCJIMOOLG.NHADPLDNKPF($"CoverID = {PDDNCBMGJHJ.GPNEDNDNELJ} PrefabPath is Null");
			return;
		}
		GameObject gameObject = ((IPHKEPIABKB.IndexOf("Assets", StringComparison.Ordinal) >= 0) ? Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(IPHKEPIABKB) : Singleton<JIHMNDGPNMF>.Instance.IOPIBFFJGGB(IPHKEPIABKB));
		JIJADIALOJD.Add(gameObject);
		if (!(gameObject != null))
		{
			return;
		}
		gameObject.transform.SetParent(IMDMEINJMCO);
		Singleton<MessageSystemEx>.Instance.SendMessage(221033u, gameObject);
		CoverObjectCtrl component = gameObject.GetComponent<CoverObjectCtrl>();
		if (component != null)
		{
			component.guid = (uint)PDDNCBMGJHJ.GPNEDNDNELJ;
			gameObject.transform.position = FDEGJDMPMEF.NAGCHEHLIDE.EBBJKAIHLHO(PDDNCBMGJHJ.GPNEDNDNELJ).BEGGJMADLDC;
			component.LogicArtConnectID = (int)(OJBNELLEDDA ? PDDNCBMGJHJ.GPNEDNDNELJ : OEOECJDKKGM.CBBODIGGCJG(gameObject.transform.position));
			float num = 0f;
			num = ((JHFANBOIACB != PHIKKEPADGA.eNum) ? LAPHFPGPNCG.JNHIFKANEIE(JHFANBOIACB) : ((float)PDDNCBMGJHJ.JBAADMBMJJE));
			gameObject.transform.localEulerAngles = new Vector3(0f, num, 0f);
		}
		CenterCoverDepths component2 = gameObject.GetComponent<CenterCoverDepths>();
		if (component2 != null)
		{
			BCMOLLNFFII[] array = new BCMOLLNFFII[4]
			{
				BCMOLLNFFII.Dir_Forward,
				BCMOLLNFFII.Dir_Right,
				BCMOLLNFFII.Dir_Back,
				BCMOLLNFFII.Dir_Left
			};
			PJMCJFAEDFP pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.HEKPCLACADD(PDDNCBMGJHJ.BNFMIPDHKBK);
			NCNLJOAEJGK iEELGIJIDAL = pJMCJFAEDFP.HENIFNGPLIL(gameObject.transform.position);
			for (int i = 0; i < 4; i++)
			{
				NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.BOGCIJHBKPK(iEELGIJIDAL, array[i]);
				if (!PEAFGMHBEJP.ContainsKey(nCNLJOAEJGK.GPNEDNDNELJ))
				{
					PEAFGMHBEJP.set_Item(nCNLJOAEJGK.GPNEDNDNELJ, new float[8]);
				}
				PEAFGMHBEJP.get_Item(nCNLJOAEJGK.GPNEDNDNELJ)[(i * 2 + 4) % 8] = component2.CoverDepths[(i * 2 + 4) % 8];
				PEAFGMHBEJP.get_Item(nCNLJOAEJGK.GPNEDNDNELJ)[(i * 2 + 5) % 8] = component2.CoverDepths[(i * 2 + 5) % 8];
			}
		}
		CoverArtCtrl coverArtCtrl = gameObject.GetComponentInChildren<CoverArtCtrl>();
		if (coverArtCtrl == null)
		{
			coverArtCtrl = component.gameObject.AddComponent<CoverArtCtrl>();
			coverArtCtrl.LogicArtConnectID = component.LogicArtConnectID;
		}
		else
		{
			coverArtCtrl.LogicArtConnectID = component.LogicArtConnectID;
		}
		ACKAEOJBBJA aCKAEOJBBJA = new ACKAEOJBBJA(PDDNCBMGJHJ.GPNEDNDNELJ, coverArtCtrl);
		aCKAEOJBBJA.LPGHBBNLIFA(KLFLCLAAAAC.eCover, coverArtCtrl.gameObject, OBKPJFDACDL: false);
		PDDNCBMGJHJ.DPFICIBAILK(aCKAEOJBBJA);
		Singleton<MessageSystemEx>.Instance.SendMessage(652u, component);
	}

	private void JOEMAEMAPPI()
	{
		foreach (GameObject item in DFNHPCAKHBL)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
		}
		DFNHPCAKHBL.Clear();
	}

	private bool CEOKHGEDMMG(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		return EKCGLNHHPGD(JCMPGFFGENB, JHFANBOIACB, out ODGIBDIELGO);
	}

	bool GEOBAEMHBHB.EKCGLNHHPGD(uint JCMPGFFGENB, PHIKKEPADGA JHFANBOIACB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in CEOKHGEDMMG
		return this.CEOKHGEDMMG(JCMPGFFGENB, JHFANBOIACB, out ODGIBDIELGO);
	}

	private void ECAPGNKKDPM(int PFNPEEJGDCC, ACKAEOJBBJA ILJPLHNEGPH)
	{
		if (ILJPLHNEGPH != null)
		{
			if (!LNDCJOKLFNL.TryGetValue(PFNPEEJGDCC, out var value))
			{
				value = new List<ACKAEOJBBJA>();
				LNDCJOKLFNL.Add(PFNPEEJGDCC, value);
			}
			value.Add(ILJPLHNEGPH);
		}
	}

	[SpecialName]
	private IReadOnlyDictionary<long, GAAJGCNDHEC> HAGIEMEOLNB()
	{
		return IINLELPBAPI;
	}

	IReadOnlyDictionary<long, GAAJGCNDHEC> GEOBAEMHBHB.ONADNEHHLKP()
	{
		//ILSpy generated this explicit interface implementation from .override directive in HAGIEMEOLNB
		return this.HAGIEMEOLNB();
	}

	public void EAAHNCGCNHL(BNJHIMEKCFO CBJNHMPKKCN)
	{
		List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		foreach (MEBAPJKDDCG item in CBJNHMPKKCN.NBEKOOOAADI)
		{
			GAAJGCNDHEC gAAJGCNDHEC = EBBJKAIHLHO(item.GPNEDNDNELJ);
			gAAJGCNDHEC.GGKJCGLJEKO(item.IJDBHIBMDGI);
			NDMJLJJFNOI();
			CNAMCCKPGPJ(gAAJGCNDHEC, item.IJDBHIBMDGI);
			HNBPNAEGPEP[] array = gAAJGCNDHEC.LLKEKCFKIME;
			for (int i = 0; i < array.Length; i++)
			{
				HNBPNAEGPEP hNBPNAEGPEP = array[i];
				if (!list.Contains(hNBPNAEGPEP.BMIIGAFHLBN))
				{
					list.Add(hNBPNAEGPEP.BMIIGAFHLBN);
				}
			}
			FMNNBHLFLLL(gAAJGCNDHEC);
		}
		OEOECJDKKGM.DKDHDOMDOJD(list, list);
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (uint item2 in list)
		{
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = FDEGJDMPMEF.JINMJKMEGOE.ICELANLPIMM(item2);
			}
			pJMCJFAEDFP.CHDGEDMLMOP(item2, FDEGJDMPMEF.NAGCHEHLIDE);
		}
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
	}

	public override void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		base.Init(LBAGFFMFJLC);
		FDEGJDMPMEF = LBAGFFMFJLC as MLGCBFDMNPA;
	}

	private bool GNMPIDNJEPD(uint JCMPGFFGENB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		return PDBOGHDKNJB(JCMPGFFGENB, out ODGIBDIELGO);
	}

	bool GEOBAEMHBHB.PDBOGHDKNJB(uint JCMPGFFGENB, out GAAJGCNDHEC ODGIBDIELGO)
	{
		//ILSpy generated this explicit interface implementation from .override directive in GNMPIDNJEPD
		return this.GNMPIDNJEPD(JCMPGFFGENB, out ODGIBDIELGO);
	}

	public void NLPMNHCCKLN(HALDPJKKNMA HOJIHKPLLOB)
	{
		if (IINLELPBAPI.TryGetValue(HOJIHKPLLOB.GPNEDNDNELJ, out var value))
		{
			value.PLBLCIBOAML(HOJIHKPLLOB.CHMBFMFBKKB);
		}
	}

	public override void Release()
	{
		if (FDEGJDMPMEF == null)
		{
			return;
		}
		foreach (KeyValuePair<long, GAAJGCNDHEC> item in IINLELPBAPI)
		{
			item.Value.GCOIBHGFMOC();
		}
		JOEMAEMAPPI();
		MMAGJDMGPLK.Clear();
		foreach (GameObject item2 in JIJADIALOJD)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item2);
		}
		JIJADIALOJD.Clear();
		base.Release();
		if (PEAFGMHBEJP != null)
		{
			PEAFGMHBEJP.Clear();
			PEAFGMHBEJP = null;
		}
		PCDAGLBOOCE = null;
		JPDPFCCOJID.Clear();
		DGIHLEIIEJL.Clear();
		HOFOGAHKHDI.Clear();
		JDNBHMCEAID.Clear();
		DLEJCMLALMI.Clear();
		MFFECDFCDHD.Clear();
		FDEGJDMPMEF = null;
	}

	public void OKBIPFIDCPB(int DONIJOKCEHD, DDILEODAMJI LDAAMIJPECN, int GPDALCOLPCJ)
	{
		if (!MFFECDFCDHD.TryGetValue(DONIJOKCEHD, out var value))
		{
			value = new DKBPLDGEEDE();
			MFFECDFCDHD.Add(DONIJOKCEHD, value);
		}
		value.HEBKLFPLAPI = GPDALCOLPCJ;
		value.OJFGGMKFGMJ = LDAAMIJPECN;
		foreach (EKCFANBOHEA item in ELKPGCCHDKL(DONIJOKCEHD))
		{
			if (item is GAAJGCNDHEC gAAJGCNDHEC)
			{
				gAAJGCNDHEC.ACKAEOJBBJA.CJHCEBGNFDD(LDAAMIJPECN, GPDALCOLPCJ > 0);
			}
		}
	}

	private void JGBONDGNDOO(MLGCBFDMNPA LBAGFFMFJLC, GAAJGCNDHEC FGKOBABLIJG)
	{
		if (FGKOBABLIJG.AHAEDOHAKAD <= 0)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = LBAGFFMFJLC.DKOAFMOOAJI.EPNMLFLMPJF(FGKOBABLIJG.AHAEDOHAKAD);
		if (hCMEGELGGDA != null)
		{
			if (hCMEGELGGDA.HHBLFBBBDOB)
			{
				Debug.LogError($"角色ID = {FGKOBABLIJG.AHAEDOHAKAD}被重复设置了掩体状态!");
			}
			hCMEGELGGDA.BNHNMJNHEMO(KAFAJCPAFML: true);
			GameObject gameObject = hCMEGELGGDA.JEMOHMDKCNI.JLJJLHALGAD as GameObject;
			GameObject gameObject2 = FGKOBABLIJG.ACKAEOJBBJA.JLJJLHALGAD as GameObject;
			ConstraintSource source = new ConstraintSource
			{
				sourceTransform = gameObject.transform,
				weight = 1f
			};
			PositionConstraint positionConstraint = gameObject2.GetComponent<PositionConstraint>();
			if (positionConstraint == null)
			{
				positionConstraint = gameObject2.AddComponent<PositionConstraint>();
				positionConstraint.AddSource(source);
			}
			else
			{
				positionConstraint.SetSource(0, source);
			}
			positionConstraint.transform.position = gameObject.transform.position;
			positionConstraint.constraintActive = true;
		}
	}

	public void KIFJIBLCFAD(INJECGNEEJI PNDKJHMHAAC)
	{
		IINLELPBAPI.TryGetValue(PNDKJHMHAAC.GPNEDNDNELJ, out var value);
		if (value != null)
		{
			value.MDAPKAJNEAM = PNDKJHMHAAC.PLOJGEPEHHL;
		}
	}

	private static uint KCGPBIAJMAF(HNOIJIAPLAD PLIAKPIMEOB, int PFNPEEJGDCC)
	{
		uint num = PLIAKPIMEOB.EBIJGBFLIBJ;
		if (PFNPEEJGDCC > 0)
		{
			if (PFNPEEJGDCC > PLIAKPIMEOB.FEFGJIJLBMB.Count)
			{
				NKPCJIMOOLG.HCACLDKOOCC($"stage {PLIAKPIMEOB.BJHIGAPDGBP} has no sub battlefield index {PFNPEEJGDCC}, fallback to main map");
			}
			else
			{
				num = LKPKEOCIFAI.NOOIBMODHPA.GetDataById(PLIAKPIMEOB.FEFGJIJLBMB[PFNPEEJGDCC - 1]).ADDOPAKGHMM;
			}
		}
		return LKPKEOCIFAI.EKAILJAPOFG.GetDataById(num).OBABGIKACIM;
	}

	public float IANLOEEHLAD(uint HBHJPAJAFIH, int JFDBEBMJNEE)
	{
		float num = 0f;
		if (PEAFGMHBEJP.TryGetValue(HBHJPAJAFIH, out var value))
		{
			num = value[JFDBEBMJNEE];
		}
		if (PCDAGLBOOCE.TryGetValue(HBHJPAJAFIH, out var value2))
		{
			num = (float)value2.get_Item(JFDBEBMJNEE);
		}
		if (num == 0f)
		{
			num = OEOECJDKKGM.LCHIKOHPDMJ.AEGDKGKFIEC();
		}
		return num;
	}
}
