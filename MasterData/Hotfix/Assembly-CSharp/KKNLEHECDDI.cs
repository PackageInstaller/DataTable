using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Google.Protobuf.Collections;
using UnityEngine;

public class KKNLEHECDDI : KCDEOJMLMNC
{
	[CompilerGenerated]
	private uint IPGPJLCGHGC__BackingField;

	private uint[] HPINOKENCEG;

	private int FHBICIIOLPI = -1;

	[CompilerGenerated]
	private uint LODKKMHEAHI__BackingField;

	[CompilerGenerated]
	private Vector3 DMHCGPLFIPH__BackingField;

	[CompilerGenerated]
	private bool BMOMHMANGGB__BackingField;

	public List<NOIBENINIII> CPKAEMIMMKK = new List<NOIBENINIII>();

	[CompilerGenerated]
	private bool DEIDJCJCJDC__BackingField = true;

	[CompilerGenerated]
	private Predicate<NOIBENINIII> EILBOHJJFMA__BackingField;

	[CompilerGenerated]
	private int JPEEELABOAJ__BackingField = 1000;

	public readonly List<BKLKBBMDOEK> BNNBFGFAFLE = new List<BKLKBBMDOEK>(2);

	private List<BKLKBBMDOEK> GFPLMLFFHIJ;

	public readonly KCDEOJMLMNC KGECGKIMEPF;

	[CompilerGenerated]
	private NOIBENINIII HCKHGAAOBON__BackingField;

	[CompilerGenerated]
	private NOIBENINIII GIFDOAMANDM__BackingField;

	[CompilerGenerated]
	private uint CPAFBKNIEII__BackingField;

	private readonly AIDEPNELMKP BLFOEJILJML;

	private EPLGJIDJJDI FPFKDNMKOED;

	private EPLGJIDJJDI GKBKLEKEING;

	private BPEKNADFHBE FIKEIFLLLJO;

	private BPEKNADFHBE DEHIKBNCELB;

	private readonly Dictionary<uint, HashSet<uint>> CDDKLENFBFO;

	private readonly Dictionary<uint, NOIBENINIII> DBEKBECBHCG = new Dictionary<uint, NOIBENINIII>(8);

	private readonly Dictionary<uint, List<uint>> ABAGDEAPEJF = new Dictionary<uint, List<uint>>(8);

	private readonly HashSet<uint> FBEGFKEANLJ = new HashSet<uint>();

	private readonly List<uint> EIJGANJKJOP = new List<uint>(8);

	private List<NOIBENINIII> IHHLFEFLNHK = new List<NOIBENINIII>(8);

	private bool HBEMINHNHFF;

	private bool LOPIAIPFIMD;

	private bool IDBAILIINGH;

	private bool OJLGNBMMGMO;

	private bool JOKOFJMKJFD;

	private uint FECKCKGDJIF;

	private uint OHHPBPMPBFK;

	private bool NIJIFMKCDEC;

	private HFNJHOFFADK FKDJICIDLCB;

	private bool FKMBPFLALKE;

	private bool FGAPEIJOAGE;

	private uint ACKJBMFBEEG;

	private readonly Dictionary<uint, List<APKDFHKGHHC.MJJODNNGDNI>> DKEGICBIOEG = new Dictionary<uint, List<APKDFHKGHHC.MJJODNNGDNI>>(2);

	private uint JIMMANJNOFM;

	private bool GKOPMLAEFJL;

	private List<DHBILMGKDOF> JEINHDKDEHH = new List<DHBILMGKDOF>(8);

	private Dictionary<uint, NLNOBANFGHG> HENMKMKPHBA = new Dictionary<uint, NLNOBANFGHG>(8);

	private Action DHDEMNEDOBG;

	private List<(NOIBENINIII entity, uint effectId)> IGFOFPADFLP = new List<(NOIBENINIII, uint)>(8);

	private PEKJCKICBOP AFMKDCDOCCH = PEKJCKICBOP.FMGDOJANIPK;

	private OBJPLDHNDKJ NHBKGCIIEJI;

	private bool GMBIGPIMJJN;

	public uint BOEJKPDMCBH => BLFOEJILJML?.IHCHOJFOAAJ ?? 0;

	public uint FBBDFIPODGI => BLFOEJILJML?.HJIEKEMOAPE ?? 0;

	public uint ENGEDMIMLPD
	{
		[CompilerGenerated]
		get
		{
			return IPGPJLCGHGC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IPGPJLCGHGC__BackingField = value;
		}
	}

	public uint GNFLAKLOADJ
	{
		get
		{
			uint[] array = JBIAGHLMJBH();
			if (array == null)
			{
				return 0u;
			}
			return array[0];
		}
	}

	public JJHIGFGHGMP FJCBFOMKDEH
	{
		get
		{
			if (BLFOEJILJML == null)
			{
				return JJHIGFGHGMP.Sphere;
			}
			return (JJHIGFGHGMP)BLFOEJILJML.PMKMILMMOMK;
		}
	}

	public int[] ECFDAMBKJJE => BLFOEJILJML?.EHDADJBOCCK.ToArray();

	public DPKLNJOEOHC OHPDLAHCJOC
	{
		get
		{
			if (BLFOEJILJML == null)
			{
				return DPKLNJOEOHC.Point;
			}
			return (DPKLNJOEOHC)BLFOEJILJML.GMBNJEDFJDC;
		}
	}

	public DPKLNJOEOHC OJCCLPHJJGB
	{
		get
		{
			if (BLFOEJILJML == null)
			{
				return DPKLNJOEOHC.Point;
			}
			return (DPKLNJOEOHC)BLFOEJILJML.MJFDHLHKEGI;
		}
	}

	public float LIIHMMNNPPK
	{
		get
		{
			if (BLFOEJILJML == null)
			{
				return 0f;
			}
			return (float)BLFOEJILJML.DJDIEELCCBG / 1000f;
		}
	}

	public float HGAEJCKCOMH => (float)(ACICDLHOIDK.CBMMNJHIOLH(FECKCKGDJIF, OHHPBPMPBFK) * ACICDLHOIDK.IAHMBKEDGPN) / 1000f;

	public float ALAGCNFOOPC
	{
		get
		{
			if (LIIHMMNNPPK <= 0f)
			{
				return 0f;
			}
			return Mathf.Clamp01(HGAEJCKCOMH / LIIHMMNNPPK);
		}
	}

	public bool IFDBIBKJBHM
	{
		get
		{
			if (OHHPBPMPBFK != 0)
			{
				return ACICDLHOIDK.MGKENBOMABJ(FECKCKGDJIF, OHHPBPMPBFK);
			}
			return false;
		}
	}

	public bool GECDKJDHLEN
	{
		get
		{
			if (BLFOEJILJML != null)
			{
				return BLFOEJILJML.PAPJDGEPNMB == 2;
			}
			return false;
		}
	}

	public bool JMPMDLNJKKJ
	{
		get
		{
			if (BLFOEJILJML != null)
			{
				return BLFOEJILJML.PAPJDGEPNMB == 1;
			}
			return false;
		}
	}

	public uint AMJHCLECJOJ
	{
		get
		{
			if (FHBICIIOLPI == -1)
			{
				FHBICIIOLPI = 0;
				if (!string.IsNullOrEmpty(BLFOEJILJML.CPPNONBNFGD))
				{
					uint result3;
					if (BLFOEJILJML.CPPNONBNFGD.Contains(':'))
					{
						string[] array = BLFOEJILJML.CPPNONBNFGD.Split(':');
						if (array.Length == 2)
						{
							if (uint.TryParse(array[0], out var result))
							{
								FHBICIIOLPI = (int)result;
							}
							if (uint.TryParse(array[1], out var result2))
							{
								ELPFEECGDKB = result2;
							}
						}
					}
					else if (uint.TryParse(BLFOEJILJML.CPPNONBNFGD, out result3))
					{
						FHBICIIOLPI = (int)result3;
					}
				}
			}
			return (uint)FHBICIIOLPI;
		}
	}

	public uint ELPFEECGDKB
	{
		[CompilerGenerated]
		get
		{
			return LODKKMHEAHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LODKKMHEAHI__BackingField = value;
		}
	}

	public bool DHFPODDKFAC => (BLFOEJILJML?.FKKCMNECPOM ?? 0) == 1;

	public bool GCMBFEMJNCI
	{
		get
		{
			if (NIJIFMKCDEC)
			{
				return !FKMBPFLALKE;
			}
			return false;
		}
	}

	public bool ANCLLGMIGPE => FKMBPFLALKE;

	public IBALDOEDCEJ APDEAGJFCDI => FKDJICIDLCB?.APDEAGJFCDI ?? IBALDOEDCEJ.None;

	public bool OCPCPAPOHFG
	{
		get
		{
			if (FKDJICIDLCB != null)
			{
				return FKDJICIDLCB.OCPCPAPOHFG;
			}
			return false;
		}
	}

	public Vector3 JBHCKKDDAOO
	{
		[CompilerGenerated]
		get
		{
			return DMHCGPLFIPH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DMHCGPLFIPH__BackingField = value;
		}
	}

	public bool JFJAPIMNGKA
	{
		[CompilerGenerated]
		get
		{
			return BMOMHMANGGB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BMOMHMANGGB__BackingField = value;
		}
	}

	public bool EIHMECEACGB
	{
		[CompilerGenerated]
		get
		{
			return DEIDJCJCJDC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DEIDJCJCJDC__BackingField = value;
		}
	}

	internal Predicate<NOIBENINIII> DBCDIDNBNIJ
	{
		[CompilerGenerated]
		get
		{
			return EILBOHJJFMA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EILBOHJJFMA__BackingField = value;
		}
	}

	internal int LOENHMKNFFL
	{
		[CompilerGenerated]
		get
		{
			return JPEEELABOAJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JPEEELABOAJ__BackingField = value;
		}
	}

	private BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG KBGPAHOPIFN
	{
		get
		{
			if (BNNBFGFAFLE.Count <= 1)
			{
				return BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity;
			}
			return BNNBFGFAFLE.get_Item(BNNBFGFAFLE.Count - 2).DIFODMKJDCG;
		}
	}

	public NOIBENINIII FOGGPDJOKBP
	{
		[CompilerGenerated]
		get
		{
			return HCKHGAAOBON__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HCKHGAAOBON__BackingField = value;
		}
	}

	public NOIBENINIII MFNJDMDKFLP
	{
		[CompilerGenerated]
		get
		{
			return GIFDOAMANDM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GIFDOAMANDM__BackingField = value;
		}
	}

	public uint LJNLMMGPPOK
	{
		[CompilerGenerated]
		get
		{
			return CPAFBKNIEII__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CPAFBKNIEII__BackingField = value;
		}
	}

	private uint JEJOMMEGDON
	{
		get
		{
			uint num = MFNJDMDKFLP?.EJNJEKKMDMC ?? 0;
			if (num == 0)
			{
				return FOGGPDJOKBP?.EJNJEKKMDMC ?? 0;
			}
			return num;
		}
	}

	private NOIBENINIII KDPDJDAHFND => MFNJDMDKFLP;

	private List<NOIBENINIII> AADKEGBDHBJ => CPKAEMIMMKK;

	internal bool CCLNFHBHAFC => LOPIAIPFIMD;

	internal bool GOJEOEPMLJK
	{
		get
		{
			if (KGECGKIMEPF is HMNNDEOKFCD hMNNDEOKFCD)
			{
				return hMNNDEOKFCD.GOJEOEPMLJK;
			}
			if (KGECGKIMEPF is KKNLEHECDDI kKNLEHECDDI)
			{
				return kKNLEHECDDI.GOJEOEPMLJK;
			}
			return false;
		}
	}

	private bool MLFAJMKBBDB => OJCCLPHJJGB == DPKLNJOEOHC.Self_Allies;

	public bool IAJPHFKGEEG
	{
		get
		{
			if (BLFOEJILJML != null)
			{
				return BLFOEJILJML.PAPJDGEPNMB == 4;
			}
			return false;
		}
	}

	internal NOIBENINIII KHNNGAEFLKC
	{
		get
		{
			if (IHHLFEFLNHK != null && IHHLFEFLNHK.Count != 0)
			{
				return IHHLFEFLNHK.get_Item(0);
			}
			return null;
		}
	}

	public void CFODEFMKDIB()
	{
		if (GOJEOEPMLJK || !IAJPHFKGEEG)
		{
			return;
		}
		RepeatedField<uint> repeatedField = BLFOEJILJML.ILHLMKPPLNA;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = MFNJDMDKFLP;
		if (nOIBENINIII == null)
		{
			return;
		}
		JBHCKKDDAOO = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
		HLMIEOOCCGO(JBHCKKDDAOO, OKLEGBDCMAB: true);
		FBEGFKEANLJ.Clear();
		int num = 0;
		for (int i = 0; i < CPKAEMIMMKK.Count; i++)
		{
			NOIBENINIII nOIBENINIII2 = CPKAEMIMMKK.get_Item(i);
			if (nOIBENINIII2 != null && nOIBENINIII2.NPNJFEFMCEN != null && (MLFAJMKBBDB || nOIBENINIII2 != nOIBENINIII))
			{
				if (num >= LKPKEOCIFAI.PBKDJDIEMAG.OOOBLEGCBMP)
				{
					break;
				}
				FBEGFKEANLJ.Add(nOIBENINIII2.DECAHODEMEC);
				if (!DBEKBECBHCG.ContainsKey(nOIBENINIII2.DECAHODEMEC))
				{
					DBEKBECBHCG.Add(nOIBENINIII2.DECAHODEMEC, nOIBENINIII2);
					EPJBDBBHDPE(nOIBENINIII2);
				}
				num++;
			}
		}
		EIJGANJKJOP.Clear();
		foreach (KeyValuePair<uint, NOIBENINIII> item in DBEKBECBHCG)
		{
			if (!FBEGFKEANLJ.Contains(item.Key))
			{
				EIJGANJKJOP.Add(item.Key);
			}
		}
		for (int j = 0; j < EIJGANJKJOP.Count; j++)
		{
			uint key = EIJGANJKJOP.get_Item(j);
			if (DBEKBECBHCG.TryGetValue(key, out var value))
			{
				MMMLCKOCIGP(value);
			}
			DBEKBECBHCG.Remove(key);
		}
	}

	private void NMCOLFMBCMG()
	{
		if (GECDKJDHLEN)
		{
			return;
		}
		if (JEINHDKDEHH.Count == 0)
		{
			GGLJNGLELPC();
			return;
		}
		if (!BKPHNLFHOFJ())
		{
			if (!JOKOFJMKJFD)
			{
				JOKOFJMKJFD = true;
				Debug.LogWarning($"[DarKovSkill] SyncSkillHit 技能{BOEJKPDMCBH} 来源链含 id=0 的记录（{GKPAIPKEFMH()}），可能未正确设置衍生/召唤来源、根实体无服务端 id 或本地GM命令生成的单位，不做服务器同步。");
			}
			JEINHDKDEHH.Clear();
			GGLJNGLELPC();
			return;
		}
		OIAHPOGOEDP oIAHPOGOEDP = IFDFPIGHBAG.LBNEBCGOFEG<OIAHPOGOEDP>();
		if (oIAHPOGOEDP == null)
		{
			GGLJNGLELPC();
		}
		else
		{
			oIAHPOGOEDP.FEFCMDCNIAL(JEJOMMEGDON, BOEJKPDMCBH, JBHCKKDDAOO, MFNJDMDKFLP.COAJIAIFHLN.GKNDENADGJN, JEINHDKDEHH, BNNBFGFAFLE, null, HENMKMKPHBA);
			GGLJNGLELPC(BJCDOJOJFDD: false);
			oIAHPOGOEDP.KACFPBGMEPG();
		}
		GPBBPPJKCEH.DLEDHIDIKFL(MFNJDMDKFLP, FOGGPDJOKBP, JEINHDKDEHH.Select((DHBILMGKDOF hit) => hit.PMHNEKNPFGC).Distinct().Count());
		JEINHDKDEHH.Clear();
	}

	public void GLOELPLOALC(uint FGMPPBKKGJE)
	{
		DEOLKPJOOIJ();
		if (FGMPPBKKGJE != 0)
		{
			ALEKCAELCAI aLEKCAELCAI = MFNJDMDKFLP?.GPOLBJDHLIF;
			if (aLEKCAELCAI == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[DarKovSkill] Derived skill caster unavailable, skillId={BOEJKPDMCBH}");
			}
			else
			{
				aLEKCAELCAI.DBDGIIGBAFJ(this, FGMPPBKKGJE);
			}
		}
	}

	public KHMCKKAAMOF JAKPOCMOAMG(Vector3 PLBJLNMMDCI, NOIBENINIII IEELGIJIDAL, Action NBMEINEPCOJ = null)
	{
		return LLCFHNLCHIG(IEELGIJIDAL, PLBJLNMMDCI, NBMEINEPCOJ);
	}

	public void LIMIAENPJNA(uint EMLAKINIGDA, HIJEKOINHIL NIBPJNFAFLJ, uint FKOKEAEMJJB)
	{
		MOMJLIHALGJ(EMLAKINIGDA, NIBPJNFAFLJ, new uint[1] { FKOKEAEMJJB });
	}

	public void IAOBCONEMAA(float PHLIBECGKMO)
	{
		if (GOJEOEPMLJK)
		{
			LDMECGJELCA();
		}
		else if (!FKMBPFLALKE)
		{
			FKDJICIDLCB?.Update(PHLIBECGKMO);
		}
	}

	private static bool HHKJPAGHBIP(NOIBENINIII DKCCIKDMMLJ)
	{
		return DKCCIKDMMLJ?.OOKDOHDEFMC ?? false;
	}

	private void IFNIILPHBFJ(string KJAHIEGPLKH)
	{
		if (!GMBIGPIMJJN && (HENMKMKPHBA.Count != 0 || JEINHDKDEHH.Count != 0))
		{
			GMBIGPIMJJN = true;
			Debug.LogError($"[DarKovSkill] Unsynced hit results outside apply batch at {KJAHIEGPLKH}, skillId={BOEJKPDMCBH} hpRecords={HENMKMKPHBA.Count} hitEntries={JEINHDKDEHH.Count}");
		}
	}

	private void PDNJDHNIIGA(Action<MIMOBPMHLHO> LBMGENDDBAI = null)
	{
		KIBJEACOMBK aPPPNBFMJHG = new KIBJEACOMBK
		{
			BOEJKPDMCBH = BLFOEJILJML.BJHIGAPDGBP,
			MFNJDMDKFLP = MFNJDMDKFLP,
			CAPOIBMIJAF = this
		};
		if (!DMAIBPDOCDD.PFHNHIIOKBJ.DGNOIAMIIEE<CJFAHKDPJII>().OALLDBIMHFK(BLFOEJILJML.HKPFCJPBJHF, out var FHPFEEENPGG))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[DarKovSkill] 技能 Timeline 数据加载失败，timelineId={0}", BLFOEJILJML.HKPFCJPBJHF);
			LBMGENDDBAI?.Invoke(MIMOBPMHLHO.PlayFailed);
			return;
		}
		FKMBPFLALKE = false;
		FKDJICIDLCB = new HFNJHOFFADK(aPPPNBFMJHG, FHPFEEENPGG);
		if (!FHPFEEENPGG.HasReadyClip)
		{
			MGFBHDMHDPO();
		}
		else
		{
			FKDJICIDLCB.IIAAPHFIELP(MGFBHDMHDPO);
		}
		FKDJICIDLCB.PADJHECFOCO(LBMGENDDBAI);
	}

	internal void CCGIKHHALOL(NOIBENINIII IMJEPJKHLDA, NOIBENINIII JKNJPNHNFMA)
	{
		FOGGPDJOKBP = IMJEPJKHLDA;
		MFNJDMDKFLP = JKNJPNHNFMA;
		LJNLMMGPPOK = IMJEPJKHLDA?.EJNJEKKMDMC ?? 0;
	}

	private void HLMIEOOCCGO(Vector3 PLBJLNMMDCI, bool OKLEGBDCMAB)
	{
		CPKAEMIMMKK.Clear();
		if (LOPIAIPFIMD || MFNJDMDKFLP == null || MFNJDMDKFLP.PCEENLDJAOB)
		{
			return;
		}
		if (!EIHMECEACGB)
		{
			foreach (NOIBENINIII item in IHHLFEFLNHK)
			{
				if (BJGABPPODCH(item))
				{
					CPKAEMIMMKK.Add(item);
				}
			}
			return;
		}
		if (OJCCLPHJJGB == DPKLNJOEOHC.Self)
		{
			if (!HHKJPAGHBIP(MFNJDMDKFLP))
			{
				CPKAEMIMMKK.Add(MFNJDMDKFLP);
			}
			return;
		}
		NMDCNJCELEC();
		EPLGJIDJJDI ePLGJIDJJDI = (OKLEGBDCMAB ? GKBKLEKEING : FPFKDNMKOED);
		BPEKNADFHBE bPEKNADFHBE = (OKLEGBDCMAB ? DEHIKBNCELB : FIKEIFLLLJO);
		if (ePLGJIDJJDI != null)
		{
			ePLGJIDJJDI.FMGBEOFMIDM = PLBJLNMMDCI;
			ePLGJIDJJDI.MBBACMGANGM = MFNJDMDKFLP.COAJIAIFHLN.GKNDENADGJN;
			ePLGJIDJJDI.MHDPHDKEMPK(JBIAGHLMJBH());
		}
		bool flag = OJCCLPHJJGB == DPKLNJOEOHC.Ally || OJCCLPHJJGB == DPKLNJOEOHC.Allies || OJCCLPHJJGB == DPKLNJOEOHC.Self_Allies;
		bool flag2 = OJCCLPHJJGB == DPKLNJOEOHC.Enemy || OJCCLPHJJGB == DPKLNJOEOHC.Enemies;
		if (!flag && !flag2 && OJCCLPHJJGB != DPKLNJOEOHC.Any)
		{
			return;
		}
		bPEKNADFHBE.APPDBAJLLFG = ((!flag) ? GKLICMGGPHN.Hostile : GKLICMGGPHN.Friendly);
		bool flag3 = OJCCLPHJJGB == DPKLNJOEOHC.Ally || OJCCLPHJJGB == DPKLNJOEOHC.Enemy;
		if (flag3 && IHHLFEFLNHK.Count != 0)
		{
			foreach (NOIBENINIII item2 in IHHLFEFLNHK)
			{
				if (!MDHCGOBMEAG(item2) && !HHKJPAGHBIP(item2) && (!flag2 || item2 != MFNJDMDKFLP) && bPEKNADFHBE.IFFPPDILBLP(item2) && (ePLGJIDJJDI == null || ePLGJIDJJDI.IFFPPDILBLP(item2)))
				{
					CPKAEMIMMKK.Add(item2);
				}
			}
			return;
		}
		GMHPHGGHCAL gMHPHGGHCAL = DMAIBPDOCDD.DDIEJIKCEEN;
		if (gMHPHGGHCAL == null)
		{
			return;
		}
		if (OJCCLPHJJGB == DPKLNJOEOHC.Any)
		{
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.UnitCharacter, ref CPKAEMIMMKK, ePLGJIDJJDI);
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref CPKAEMIMMKK, ePLGJIDJJDI);
			if (BLFOEJILJML.PPCCBKDAAMG == 0)
			{
				gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref CPKAEMIMMKK, ePLGJIDJJDI);
				gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.CoverEntity, ref CPKAEMIMMKK, ePLGJIDJJDI);
			}
		}
		else
		{
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.UnitCharacter, ref CPKAEMIMMKK, ePLGJIDJJDI, bPEKNADFHBE);
			gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.EnemyEntity, ref CPKAEMIMMKK, ePLGJIDJJDI, bPEKNADFHBE);
			if (OJCCLPHJJGB == DPKLNJOEOHC.Enemies && BLFOEJILJML.PPCCBKDAAMG == 0)
			{
				gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.InterationEntity, ref CPKAEMIMMKK, ePLGJIDJJDI, bPEKNADFHBE);
				gMHPHGGHCAL.LKOGPJGLDIF(GAOIAFMJJNA.CoverEntity, ref CPKAEMIMMKK, ePLGJIDJJDI, bPEKNADFHBE);
			}
		}
		CPKAEMIMMKK.RemoveAll(MDHCGOBMEAG);
		CPKAEMIMMKK.RemoveAll(HHKJPAGHBIP);
		if (OJCCLPHJJGB == DPKLNJOEOHC.Allies)
		{
			CPKAEMIMMKK.Remove(MFNJDMDKFLP);
		}
		if (!flag)
		{
			CPKAEMIMMKK.Remove(MFNJDMDKFLP);
		}
		if (flag3)
		{
			BBKICHFFAMD(PLBJLNMMDCI);
		}
	}

	public KHMCKKAAMOF JAKPOCMOAMG(Action NBMEINEPCOJ = null)
	{
		if (MFNJDMDKFLP == null || (OHPDLAHCJOC != DPKLNJOEOHC.Self && OHPDLAHCJOC != DPKLNJOEOHC.Allies && OHPDLAHCJOC != DPKLNJOEOHC.Self_Allies))
		{
			return KHMCKKAAMOF.Error;
		}
		return LLCFHNLCHIG(null, MFNJDMDKFLP.COAJIAIFHLN.NNIKPDKALCI, NBMEINEPCOJ);
	}

	private void KGMMCOPECNL()
	{
		if (!LOPIAIPFIMD && !GOJEOEPMLJK && (NHBKGCIIEJI == null || NHBKGCIIEJI.NNANHFAGKBI(MFNJDMDKFLP)))
		{
			if (AFMKDCDOCCH.EHCMMOLACNH is CGLACFECBLB { DBIJHAGHLNH: not null } cGLACFECBLB)
			{
				JAKPOCMOAMG(cGLACFECBLB.DBIJHAGHLNH);
			}
			else
			{
				JAKPOCMOAMG();
			}
		}
	}

	private void MDJBBPFBAEI(BKLKBBMDOEK GFJFGEMKNBF)
	{
		if (GFJFGEMKNBF.DIFODMKJDCG == BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff)
		{
			BNNBFGFAFLE.Clear();
		}
		BNNBFGFAFLE.Add(GFJFGEMKNBF.Clone());
	}

	private static Vector3 NPBAJLNNPCI(NOIBENINIII LHNLBNABPBD)
	{
		return LHNLBNABPBD.COAJIAIFHLN.NNIKPDKALCI + Vector3.up * LHNLBNABPBD.KDNGOJBGBPC.GFDLNOHIOOF;
	}

	private void MMMLCKOCIGP(NOIBENINIII IEELGIJIDAL)
	{
		if (IEELGIJIDAL == null || !ABAGDEAPEJF.TryGetValue(IEELGIJIDAL.DECAHODEMEC, out var value))
		{
			return;
		}
		ABAGDEAPEJF.Remove(IEELGIJIDAL.DECAHODEMEC);
		if (IEELGIJIDAL.NPNJFEFMCEN != null)
		{
			for (int i = 0; i < value.Count; i++)
			{
				IEELGIJIDAL.NPNJFEFMCEN.LLKMDLBHLIO(value.get_Item(i), 1, BOEJKPDMCBH, FOGGPDJOKBP);
			}
		}
	}

	internal void FNEJCNMKLII(uint EAIDALAKIFB)
	{
		DKEGICBIOEG.Remove(EAIDALAKIFB);
	}

	public void GONMDIAFIKN()
	{
		DEOLKPJOOIJ();
		IHHLFEFLNHK.Clear();
		JFJAPIMNGKA = false;
		CPKAEMIMMKK.Clear();
		OHHPBPMPBFK = 0u;
		FGAPEIJOAGE = false;
		GKOPMLAEFJL = false;
		JEINHDKDEHH.Clear();
	}

	private void BBKICHFFAMD(Vector3 PLBJLNMMDCI)
	{
		NOIBENINIII nOIBENINIII = null;
		float num = float.MaxValue;
		foreach (NOIBENINIII item in CPKAEMIMMKK)
		{
			if (!MDHCGOBMEAG(item))
			{
				float sqrMagnitude = (item.COAJIAIFHLN.NNIKPDKALCI - PLBJLNMMDCI).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					nOIBENINIII = item;
					num = sqrMagnitude;
				}
			}
		}
		CPKAEMIMMKK.Clear();
		if (nOIBENINIII != null)
		{
			CPKAEMIMMKK.Add(nOIBENINIII);
		}
	}

	private bool BJGABPPODCH(NOIBENINIII IEELGIJIDAL)
	{
		if (!LOPIAIPFIMD && !MDHCGOBMEAG(IEELGIJIDAL) && IHHLFEFLNHK.Contains(IEELGIJIDAL))
		{
			if (DBCDIDNBNIJ != null)
			{
				return DBCDIDNBNIJ(IEELGIJIDAL);
			}
			return true;
		}
		return false;
	}

	private bool BKPHNLFHOFJ()
	{
		if (BNNBFGFAFLE.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < BNNBFGFAFLE.Count; i++)
		{
			if (BNNBFGFAFLE.get_Item(i).PMFHNCIIDAG == 0)
			{
				return false;
			}
		}
		return true;
	}

	private void NMDCNJCELEC()
	{
		uint num = MFNJDMDKFLP?.GMFACDDDBBA?.PMNKNAAFMAO ?? 0;
		if (FIKEIFLLLJO == null || FIKEIFLLLJO.EHAIHBKAKML != num)
		{
			FIKEIFLLLJO = new BPEKNADFHBE(num);
			DEHIKBNCELB = new BPEKNADFHBE(num, OKLEGBDCMAB: true);
		}
	}

	public float MGCDKJCIBDD()
	{
		NOIBENINIII nOIBENINIII = FOGGPDJOKBP;
		return 1f + ((nOIBENINIII != null) ? nOIBENINIII.EMNDFIBKDBE(KPNIDJECOML.SkillRangeBoostRatio) : 0f);
	}

	private void EPJBDBBHDPE(NOIBENINIII IEELGIJIDAL)
	{
		RepeatedField<uint> repeatedField = BLFOEJILJML.ILHLMKPPLNA;
		List<uint> list = new List<uint>(repeatedField.Count);
		ABAGDEAPEJF.set_Item(IEELGIJIDAL.DECAHODEMEC, list);
		for (int i = 0; i < repeatedField.Count; i++)
		{
			uint num = repeatedField[i];
			List<BKLKBBMDOEK> list2 = BNNBFGFAFLE.ConvertAll((BKLKBBMDOEK record) => record.Clone());
			list2.Add(new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff,
				PMFHNCIIDAG = num
			});
			if (IEELGIJIDAL.NPNJFEFMCEN.MGENFCLAJHM(new JHKKLBHNJEL
			{
				MCECGOJNAPA = num,
				PLOJGEPEHHL = 1,
				DIFODMKJDCG = KKIBAKJBOII.Skill,
				PMFHNCIIDAG = BOEJKPDMCBH,
				LOHJAGBDEKK = FOGGPDJOKBP,
				GADJKCPBAOA = new JMIOBPHMOIF(FOGGPDJOKBP),
				BNNBFGFAFLE = list2
			}) != null)
			{
				list.Add(repeatedField[i]);
			}
		}
	}

	public void EHGJGCALHOI()
	{
		if (!GECDKJDHLEN && !FGAPEIJOAGE)
		{
			FGAPEIJOAGE = true;
			if (ACICDLHOIDK.EOIDOHOJADJ(out var OKCEHEAJJHK))
			{
				FECKCKGDJIF = OKCEHEAJJHK;
			}
			OHHPBPMPBFK = FECKCKGDJIF + ACICDLHOIDK.DILHPBGPPMH(BLFOEJILJML.DJDIEELCCBG);
			FBOGLAGMCNK();
		}
	}

	public KHMCKKAAMOF JAKPOCMOAMG(NOIBENINIII IEELGIJIDAL, Action NBMEINEPCOJ = null)
	{
		if (OHPDLAHCJOC == DPKLNJOEOHC.Self)
		{
			return JAKPOCMOAMG(NBMEINEPCOJ);
		}
		if (IEELGIJIDAL == null || IEELGIJIDAL.PCEENLDJAOB)
		{
			return KHMCKKAAMOF.Error;
		}
		if (OHPDLAHCJOC == DPKLNJOEOHC.Point)
		{
			return JAKPOCMOAMG(IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI, NBMEINEPCOJ);
		}
		NMDCNJCELEC();
		if (OHPDLAHCJOC == DPKLNJOEOHC.Enemy || OHPDLAHCJOC == DPKLNJOEOHC.Ally || OHPDLAHCJOC == DPKLNJOEOHC.Allies || OHPDLAHCJOC == DPKLNJOEOHC.Self_Allies)
		{
			FIKEIFLLLJO.APPDBAJLLFG = ((OHPDLAHCJOC == DPKLNJOEOHC.Enemy) ? GKLICMGGPHN.Hostile : GKLICMGGPHN.Friendly);
			if (!FIKEIFLLLJO.IFFPPDILBLP(IEELGIJIDAL) || HHKJPAGHBIP(IEELGIJIDAL))
			{
				return KHMCKKAAMOF.Error;
			}
			return LLCFHNLCHIG(IEELGIJIDAL, IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI, NBMEINEPCOJ);
		}
		return KHMCKKAAMOF.Error;
	}

	public void EEHEMNOJPBA()
	{
		if (DBEKBECBHCG.Count > 0)
		{
			List<NOIBENINIII> list = new List<NOIBENINIII>(DBEKBECBHCG.Values);
			DBEKBECBHCG.Clear();
			foreach (NOIBENINIII item in list)
			{
				MMMLCKOCIGP(item);
			}
		}
		ABAGDEAPEJF.Clear();
		FBEGFKEANLJ.Clear();
	}

	public void DEOLKPJOOIJ()
	{
		NIJIFMKCDEC = false;
		FKDJICIDLCB?.DEOLKPJOOIJ();
		FKMBPFLALKE = true;
		EEHEMNOJPBA();
	}

	private void CDFOJOBPEHL()
	{
		for (int i = 0; i < IGFOFPADFLP.Count; i++)
		{
			(NOIBENINIII, uint) tuple = IGFOFPADFLP.get_Item(i);
			if (tuple.Item1 != null)
			{
				OCPKMAPNEAI dMLAAAJAFLL = new OCPKMAPNEAI(tuple.Item2);
				dMLAAAJAFLL.MDPBGFOBOOG = true;
				tuple.Item1.DBNCPILBMEF?.KPOBJBNKLJP(dMLAAAJAFLL);
			}
		}
	}

	private static bool DLLFJHOBNPB(uint FKOKEAEMJJB)
	{
		NPJOBKMCFKI dataById = LKPKEOCIFAI.KCPLIFAHOFF.GetDataById(FKOKEAEMJJB);
		if (dataById == null)
		{
			return false;
		}
		if (dataById.PAPJDGEPNMB != 12)
		{
			return dataById.PAPJDGEPNMB == 13;
		}
		return true;
	}

	public void FPKGAHKNAFO(NOIBENINIII DKCCIKDMMLJ, uint NDJODELPCEN)
	{
		if (DKCCIKDMMLJ != null && NDJODELPCEN != 0)
		{
			IGFOFPADFLP.Add((DKCCIKDMMLJ, NDJODELPCEN));
		}
	}

	private void BJBDEKKJOAM(APKDFHKGHHC.MJJODNNGDNI IAJDEGIHEDP)
	{
		if (IAJDEGIHEDP != null)
		{
			List<APKDFHKGHHC.MJJODNNGDNI> value;
			if (ACKJBMFBEEG == JIMMANJNOFM)
			{
				IAJDEGIHEDP.FLKHFKCODLD();
			}
			else if (DKEGICBIOEG.TryGetValue(ACKJBMFBEEG, out value))
			{
				value.Add(IAJDEGIHEDP);
			}
		}
	}

	private DHBILMGKDOF KEBJAMJIJOI(uint MKCJOCBBDMM, uint FKOKEAEMJJB)
	{
		DHBILMGKDOF dHBILMGKDOF = new DHBILMGKDOF();
		dHBILMGKDOF.PMHNEKNPFGC = MKCJOCBBDMM;
		dHBILMGKDOF.GDCJCGOHAHK = FKOKEAEMJJB;
		JEINHDKDEHH.Add(dHBILMGKDOF);
		return dHBILMGKDOF;
	}

	private void GCFFONBOPGK()
	{
		HPINOKENCEG = BLFOEJILJML.CAKKDCGAPOG.ToArray();
		if (HPINOKENCEG.Length == 0)
		{
			FPFKDNMKOED = null;
			GKBKLEKEING = null;
		}
		else
		{
			FPFKDNMKOED = new EPLGJIDJJDI(FJCBFOMKDEH, BLFOEJILJML.EHDADJBOCCK.DABFGEAIMIC(), HPINOKENCEG);
			GKBKLEKEING = FPFKDNMKOED.ABAMIBKLAKG();
		}
	}

	private void MOMJLIHALGJ(uint EMLAKINIGDA, HIJEKOINHIL NIBPJNFAFLJ, IEnumerable<uint> JNPKKNPHAOK)
	{
		if (GECDKJDHLEN)
		{
			return;
		}
		bool flag = OJCCLPHJJGB != DPKLNJOEOHC.Self;
		bool flag2 = !EIHMECEACGB & flag;
		HashSet<NOIBENINIII> hashSet = NIBPJNFAFLJ switch
		{
			HIJEKOINHIL.Source => new HashSet<NOIBENINIII> { FOGGPDJOKBP }, 
			HIJEKOINHIL.Releaser => new HashSet<NOIBENINIII> { MFNJDMDKFLP }, 
			_ => new HashSet<NOIBENINIII>(CPKAEMIMMKK), 
		};
		bool oJLGNBMMGMO = OJLGNBMMGMO;
		OJLGNBMMGMO = true;
		bool flag3 = false;
		try
		{
			int num = 0;
			foreach (NOIBENINIII item in hashSet)
			{
				if (MDHCGOBMEAG(item) || FOBNCHDLOHB(item) || HHKJPAGHBIP(item))
				{
					continue;
				}
				if (num >= LKPKEOCIFAI.PBKDJDIEMAG.OOOBLEGCBMP)
				{
					break;
				}
				foreach (uint item2 in JNPKKNPHAOK)
				{
					if (flag2 && !BJGABPPODCH(item))
					{
						break;
					}
					OGFBEBOOCPD(item, item2, EMLAKINIGDA, flag);
				}
				num++;
			}
			flag3 = true;
		}
		finally
		{
			OJLGNBMMGMO = oJLGNBMMGMO;
			if (!oJLGNBMMGMO && (JEINHDKDEHH.Count > 0 || HENMKMKPHBA.Count > 0))
			{
				try
				{
					NMCOLFMBCMG();
				}
				catch (Exception arg)
				{
					Debug.LogError($"[DarKovSkill] SyncSkillHit failed at batch end, skillId={BOEJKPDMCBH}\n{arg}");
					if (flag3)
					{
						throw;
					}
				}
			}
		}
	}

	private void BOLECEPJBJH(Vector3 PLBJLNMMDCI, Action NBMEINEPCOJ = null)
	{
		NIJIFMKCDEC = true;
		ACKJBMFBEEG++;
		if (ACKJBMFBEEG == 0)
		{
			ACKJBMFBEEG = 1u;
		}
		IFNIILPHBFJ("RunSkill");
		JEINHDKDEHH.Clear();
		IGFOFPADFLP.Clear();
		FGAPEIJOAGE = false;
		GKOPMLAEFJL = false;
		JBHCKKDDAOO = PLBJLNMMDCI;
		EEAEFIGLLLH(JBHCKKDDAOO);
		if (CDDKLENFBFO != null)
		{
			EHGJGCALHOI();
			foreach (KeyValuePair<uint, HashSet<uint>> item in CDDKLENFBFO)
			{
				LIMIAENPJNA((HIJEKOINHIL)item.Key, item.Value);
			}
		}
		if (BLFOEJILJML.HKPFCJPBJHF != 0)
		{
			FKMBPFLALKE = false;
			DHDEMNEDOBG = NBMEINEPCOJ;
			PDNJDHNIIGA(GNFDAFBGKAH);
		}
		else
		{
			NIJIFMKCDEC = false;
			FKMBPFLALKE = true;
			EHGJGCALHOI();
			NMCOLFMBCMG();
			NBMEINEPCOJ?.Invoke();
		}
	}

	public void DLDABCPFCBK(List<BKLKBBMDOEK> NMMILDIJDLE, BKLKBBMDOEK GFJFGEMKNBF = null)
	{
		JPJKPKIEMAD(NMMILDIJDLE);
		if (GFJFGEMKNBF != null)
		{
			bool num = GFJFGEMKNBF.DIFODMKJDCG == BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity && GFJFGEMKNBF.PMFHNCIIDAG == 0;
			BKLKBBMDOEK bKLKBBMDOEK = BNNBFGFAFLE.get_Item(BNNBFGFAFLE.Count - 1);
			if (!num && (bKLKBBMDOEK.DIFODMKJDCG != GFJFGEMKNBF.DIFODMKJDCG || bKLKBBMDOEK.PMFHNCIIDAG != GFJFGEMKNBF.PMFHNCIIDAG || bKLKBBMDOEK.ALPBFMIOKNP != GFJFGEMKNBF.ALPBFMIOKNP))
			{
				MDJBBPFBAEI(GFJFGEMKNBF);
			}
		}
		MDJBBPFBAEI(new BKLKBBMDOEK
		{
			DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceSkill,
			PMFHNCIIDAG = BOEJKPDMCBH
		});
	}

	public KHMCKKAAMOF JAKPOCMOAMG(Vector3 PLBJLNMMDCI, Action NBMEINEPCOJ = null)
	{
		if (OHPDLAHCJOC != DPKLNJOEOHC.Point && OHPDLAHCJOC != DPKLNJOEOHC.Enemy)
		{
			return KHMCKKAAMOF.Error;
		}
		return LLCFHNLCHIG(null, PLBJLNMMDCI, NBMEINEPCOJ, CJOOKGPNCOD: true);
	}

	private void OGFBEBOOCPD(NOIBENINIII IEELGIJIDAL, uint FKOKEAEMJJB, uint EMLAKINIGDA, bool PNDLCHIEGID)
	{
		if (MDHCGOBMEAG(IEELGIJIDAL) || IEELGIJIDAL.EDOGJFBNOGG == null)
		{
			Debug.LogWarning($"[DarKovSkill] Result receiver unavailable, skillId={BOEJKPDMCBH}, resultId={FKOKEAEMJJB}");
			return;
		}
		CCHFMCOLAPB cCHFMCOLAPB = CCHFMCOLAPB.CPHAJOBJLKL<CCHFMCOLAPB>(FKOKEAEMJJB, FOGGPDJOKBP, MFNJDMDKFLP);
		if (((cCHFMCOLAPB is MLDPBOHJMLB || cCHFMCOLAPB is AFKKICGAFAP || cCHFMCOLAPB is MCPEELBLKEB || cCHFMCOLAPB.NLCEOGLCJCH == GDNJENJKMKP.Attribute) && (IEELGIJIDAL.MFIOGNJJLCB == null || IEELGIJIDAL.CCGEDCMGLCK == null)) || (cCHFMCOLAPB is CNKLDCAFJMN && (IEELGIJIDAL.MFIOGNJJLCB == null || IEELGIJIDAL.HPMHAMDGPII == null || IEELGIJIDAL.FLOFFJEJKGL == null)) || (cCHFMCOLAPB is AFPBJONDMJC && IEELGIJIDAL.GPOLBJDHLIF == null) || (cCHFMCOLAPB is GFIOOGOKLAM && IEELGIJIDAL.NPNJFEFMCEN == null) || (cCHFMCOLAPB is DHHEDBHLFDN && IEELGIJIDAL.NPNJFEFMCEN == null) || (cCHFMCOLAPB is ECAFJPHADNO && IEELGIJIDAL.NPNJFEFMCEN == null))
		{
			Debug.LogWarning($"[DarKovSkill] Result receiver lacks required components, skillId={BOEJKPDMCBH}, resultId={FKOKEAEMJJB}");
		}
		else
		{
			if (cCHFMCOLAPB.AKFBEGIDEHG(IEELGIJIDAL))
			{
				return;
			}
			if (cCHFMCOLAPB is DNJGAPCPMNI dNJGAPCPMNI)
			{
				dNJGAPCPMNI.BCAPDAOGDPO(JBHCKKDDAOO);
				return;
			}
			cCHFMCOLAPB.OIMIECKMMCB(IEELGIJIDAL, BNNBFGFAFLE);
			if (KBGPAHOPIFN == BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceBuff)
			{
				cCHFMCOLAPB.APOCOPNJILB(FNAHDLGOLEJ.Buff);
			}
			else
			{
				cCHFMCOLAPB.APOCOPNJILB(FNAHDLGOLEJ.Skill);
			}
			cCHFMCOLAPB.ODAMGPMCGJD(FLKLDBNECAC.SourceId, (int)BOEJKPDMCBH);
			uint fKOKEAEMJJB = ((cCHFMCOLAPB.NLCEOGLCJCH <= GDNJENJKMKP.KnockUp) ? FKOKEAEMJJB : 0u);
			if (cCHFMCOLAPB is CNKLDCAFJMN cNKLDCAFJMN)
			{
				if (IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(8013) <= 0)
				{
					cNKLDCAFJMN.JEMOFFGIFJH(MFNJDMDKFLP.COAJIAIFHLN.NNIKPDKALCI, IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI);
					IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(cNKLDCAFJMN);
					if (PNDLCHIEGID && cNKLDCAFJMN.LNINDIMKMJM != null && cNKLDCAFJMN.LNINDIMKMJM.Count != 0)
					{
						DHBILMGKDOF dHBILMGKDOF = KEBJAMJIJOI(IEELGIJIDAL.EJNJEKKMDMC, fKOKEAEMJJB);
						dHBILMGKDOF.FMAEDOJIBLA = EMLAKINIGDA;
						List<Vector3> list = cNKLDCAFJMN.LNINDIMKMJM;
						dHBILMGKDOF.IIJCMIJDBFC = ((list != null && list.Count > 0) ? cNKLDCAFJMN.LNINDIMKMJM.get_Item(cNKLDCAFJMN.LNINDIMKMJM.Count - 1) : IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI).AEMJODJAIPA();
					}
				}
				return;
			}
			if (cCHFMCOLAPB is MLDPBOHJMLB mLDPBOHJMLB)
			{
				if (IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(8013) > 0)
				{
					return;
				}
				bool flag = GONANILNPOH.CFJMANHJABA(FOGGPDJOKBP, IEELGIJIDAL);
				bool flag2 = BLFOEJILJML.LHONLGLADFD == 0 || GONANILNPOH.KKLHIMPPNKP(FOGGPDJOKBP, IEELGIJIDAL);
				mLDPBOHJMLB.ODAMGPMCGJD(FLKLDBNECAC.Crit, flag ? 1 : 0);
				mLDPBOHJMLB.ODAMGPMCGJD(FLKLDBNECAC.Penetrated, flag2 ? 1 : 0);
				if (LOENHMKNFFL != 1000)
				{
					mLDPBOHJMLB.ODAMGPMCGJD(FLKLDBNECAC.DamageDecayRate, LOENHMKNFFL);
				}
				Vector3 mAFGBGEHLBJ = IEELGIJIDAL.COAJIAIFHLN.NNIKPDKALCI - MFNJDMDKFLP.COAJIAIFHLN.NNIKPDKALCI;
				mLDPBOHJMLB.JANPNHLNOEB(mAFGBGEHLBJ.BEEPFIMPCAO());
				FOGGPDJOKBP?.GPOLBJDHLIF?.BBKIDIAFHBL.KPOBJBNKLJP(IEELGIJIDAL);
				if (PNDLCHIEGID)
				{
					int jMICAHDKNCE = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(1001);
					NLNOBANFGHG nLNOBANFGHG = AHIGCOCGGNB(IEELGIJIDAL.EJNJEKKMDMC);
					using (nLNOBANFGHG.IOBDFCLDKGL(IEELGIJIDAL))
					{
						IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(mLDPBOHJMLB);
					}
					if (nLNOBANFGHG.JMICAHDKNCE == 0)
					{
						nLNOBANFGHG.JMICAHDKNCE = jMICAHDKNCE;
					}
					nLNOBANFGHG.NLFABMFOEDH = -mLDPBOHJMLB.NBDLGELMEMF;
					nLNOBANFGHG.FMJHLHDGAPD = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(1001);
					DHBILMGKDOF dHBILMGKDOF2 = KEBJAMJIJOI(IEELGIJIDAL.EJNJEKKMDMC, fKOKEAEMJJB);
					dHBILMGKDOF2.FMAEDOJIBLA = EMLAKINIGDA;
					dHBILMGKDOF2.DOIKNOJGGDL += mLDPBOHJMLB.NBDLGELMEMF;
					dHBILMGKDOF2.FBNGPDLOGJI = mLDPBOHJMLB.FBNGPDLOGJI;
					if (mLDPBOHJMLB.KLJLNAIAMID)
					{
						dHBILMGKDOF2.MIOJKMECLEO |= 1u;
					}
					if (mLDPBOHJMLB.NDJFMKDGOBL)
					{
						dHBILMGKDOF2.GCBNNBNEIDI = IEELGIJIDAL.COAJIAIFHLN.AEMJODJAIPA();
					}
					if (mLDPBOHJMLB.KDJCJGALJNF > 0)
					{
						dHBILMGKDOF2.DMLLCKODJPJ.Add(new FCCBPBKGKCN
						{
							BJHIGAPDGBP = mLDPBOHJMLB.KDJCJGALJNF,
							DNKINNAGKKE = mLDPBOHJMLB.GFECJPONBFP
						});
					}
				}
				else
				{
					IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(mLDPBOHJMLB);
				}
				IEELGIJIDAL.AFGLMGILDHD?.OKLHLDMNEHJ(FOGGPDJOKBP, mLDPBOHJMLB.FBNGPDLOGJI);
				return;
			}
			if (cCHFMCOLAPB is AFKKICGAFAP aFKKICGAFAP)
			{
				int jMICAHDKNCE2 = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(1001);
				NLNOBANFGHG nLNOBANFGHG2 = (PNDLCHIEGID ? AHIGCOCGGNB(IEELGIJIDAL.EJNJEKKMDMC) : null);
				using (nLNOBANFGHG2?.IOBDFCLDKGL(IEELGIJIDAL))
				{
					IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(aFKKICGAFAP);
				}
				if (PNDLCHIEGID)
				{
					DHBILMGKDOF dHBILMGKDOF3 = KEBJAMJIJOI(IEELGIJIDAL.EJNJEKKMDMC, fKOKEAEMJJB);
					dHBILMGKDOF3.FMAEDOJIBLA = EMLAKINIGDA;
					dHBILMGKDOF3.PMHNEKNPFGC = IEELGIJIDAL.EJNJEKKMDMC;
					dHBILMGKDOF3.DOIKNOJGGDL += aFKKICGAFAP.GFECJPONBFP;
				}
				IEELGIJIDAL.GPOLBJDHLIF?.LKAALDGDPAI(this, aFKKICGAFAP);
				if (PNDLCHIEGID)
				{
					if (nLNOBANFGHG2.JMICAHDKNCE == 0)
					{
						nLNOBANFGHG2.JMICAHDKNCE = jMICAHDKNCE2;
					}
					nLNOBANFGHG2.NLFABMFOEDH += aFKKICGAFAP.GFECJPONBFP;
					nLNOBANFGHG2.FMJHLHDGAPD = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(1001);
				}
				return;
			}
			if (cCHFMCOLAPB is FNLIGMFLKDH fNLIGMFLKDH)
			{
				IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(fNLIGMFLKDH);
				DHBILMGKDOF dHBILMGKDOF4 = KEBJAMJIJOI(IEELGIJIDAL.EJNJEKKMDMC, fKOKEAEMJJB);
				dHBILMGKDOF4.FMAEDOJIBLA = EMLAKINIGDA;
				dHBILMGKDOF4.DOIKNOJGGDL += fNLIGMFLKDH.NBDLGELMEMF;
				return;
			}
			if (PNDLCHIEGID && cCHFMCOLAPB.HGAKLGHLBCI == 1001)
			{
				int jMICAHDKNCE3 = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(1001);
				NLNOBANFGHG nLNOBANFGHG3 = AHIGCOCGGNB(IEELGIJIDAL.EJNJEKKMDMC);
				using (nLNOBANFGHG3.IOBDFCLDKGL(IEELGIJIDAL))
				{
					IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(cCHFMCOLAPB);
				}
				if (nLNOBANFGHG3.JMICAHDKNCE == 0)
				{
					nLNOBANFGHG3.JMICAHDKNCE = jMICAHDKNCE3;
				}
				nLNOBANFGHG3.NLFABMFOEDH += cCHFMCOLAPB.GFECJPONBFP;
				nLNOBANFGHG3.FMJHLHDGAPD = IEELGIJIDAL.MFIOGNJJLCB.JOKJKBCBJAG(1001);
			}
			else
			{
				IEELGIJIDAL.EDOGJFBNOGG.AAOCAHJEGFH(cCHFMCOLAPB);
			}
			if (cCHFMCOLAPB is GFIOOGOKLAM gFIOOGOKLAM)
			{
				BJBDEKKJOAM(gFIOOGOKLAM.HMELHDLLHPE);
			}
			if (cCHFMCOLAPB.NLCEOGLCJCH > GDNJENJKMKP.KnockUp)
			{
				return;
			}
			if (PNDLCHIEGID)
			{
				DHBILMGKDOF dHBILMGKDOF5 = KEBJAMJIJOI(IEELGIJIDAL.EJNJEKKMDMC, fKOKEAEMJJB);
				dHBILMGKDOF5.FMAEDOJIBLA = EMLAKINIGDA;
				if (cCHFMCOLAPB.NLCEOGLCJCH == GDNJENJKMKP.Attribute)
				{
					dHBILMGKDOF5.DMLLCKODJPJ.Add(new FCCBPBKGKCN
					{
						BJHIGAPDGBP = cCHFMCOLAPB.KDJCJGALJNF,
						DNKINNAGKKE = cCHFMCOLAPB.GFECJPONBFP
					});
				}
			}
			if (cCHFMCOLAPB.NLCEOGLCJCH == GDNJENJKMKP.Attribute)
			{
				IEELGIJIDAL.GPOLBJDHLIF?.LKAALDGDPAI(this, cCHFMCOLAPB);
			}
		}
	}

	public void LDMECGJELCA()
	{
		FKDJICIDLCB?.FANBMNGPLKC();
	}

	public void GBEFJFIPPFH()
	{
		if (GOJEOEPMLJK || ANONFFFAHIH.EJCBMNDMHIE)
		{
			LDMECGJELCA();
		}
		else
		{
			FKDJICIDLCB?.EKELMLFAEFL();
		}
	}

	public void DJNPKDPJLEC()
	{
		if (JFJAPIMNGKA || !EIHMECEACGB)
		{
			return;
		}
		if (IHHLFEFLNHK.Count > 0)
		{
			HashSet<NOIBENINIII> hashSet = new HashSet<NOIBENINIII>();
			foreach (NOIBENINIII item in IHHLFEFLNHK)
			{
				if (item.PCEENLDJAOB || HHKJPAGHBIP(item))
				{
					hashSet.Add(item);
				}
			}
			foreach (NOIBENINIII item2 in hashSet)
			{
				IHHLFEFLNHK.Remove(item2);
			}
		}
		if (OHPDLAHCJOC == DPKLNJOEOHC.Self && MFNJDMDKFLP != null && !MFNJDMDKFLP.PCEENLDJAOB)
		{
			JBHCKKDDAOO = MFNJDMDKFLP.COAJIAIFHLN.NNIKPDKALCI;
		}
		else if (OHPDLAHCJOC != DPKLNJOEOHC.Point && KHNNGAEFLKC != null && !KHNNGAEFLKC.PCEENLDJAOB && !HHKJPAGHBIP(KHNNGAEFLKC))
		{
			JBHCKKDDAOO = KHNNGAEFLKC.COAJIAIFHLN.NNIKPDKALCI;
		}
	}

	private static bool MDHCGOBMEAG(NOIBENINIII DKCCIKDMMLJ)
	{
		return DKCCIKDMMLJ?.PCEENLDJAOB ?? true;
	}

	private void JIKIHKKONPL(MIMOBPMHLHO LFNLGJMPDLO)
	{
		if (MFNJDMDKFLP?.GPOLBJDHLIF == null || !MFNJDMDKFLP.GPOLBJDHLIF.IFPBLCMDPOM(this))
		{
			return;
		}
		IKGIAKKDHIC iKGIAKKDHIC = MFNJDMDKFLP?.HPMHAMDGPII?.JMPFMEIHELG;
		if (iKGIAKKDHIC != null)
		{
			if (KFMBCIJBFOD.ONLBIICELFL(BOEJKPDMCBH))
			{
				iKGIAKKDHIC.HOFNHGOGACB("IsHalfSkill", IMBDBDFDNLH: false);
			}
			else if (LFNLGJMPDLO != MIMOBPMHLHO.Complete)
			{
				iKGIAKKDHIC.HOFNHGOGACB("IsSkill", IMBDBDFDNLH: false);
			}
		}
	}

	private void LIMIAENPJNA(HIJEKOINHIL NIBPJNFAFLJ, HashSet<uint> JNPKKNPHAOK)
	{
		MOMJLIHALGJ(0u, NIBPJNFAFLJ, JNPKKNPHAOK);
	}

	private bool FOBNCHDLOHB(NOIBENINIII IEELGIJIDAL)
	{
		if (BLFOEJILJML.JEJDCLJJKHC == 1)
		{
			return false;
		}
		if (IEELGIJIDAL == null)
		{
			return false;
		}
		if (IEELGIJIDAL.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter && IEELGIJIDAL.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity)
		{
			return false;
		}
		NOIBENINIII nOIBENINIII = MFNJDMDKFLP;
		if (nOIBENINIII == null || IEELGIJIDAL == nOIBENINIII)
		{
			return false;
		}
		if (nOIBENINIII.EOOGFICNNAN != GAOIAFMJJNA.UnitCharacter && nOIBENINIII.EOOGFICNNAN != GAOIAFMJJNA.EnemyEntity)
		{
			return false;
		}
		if (nOIBENINIII.GMFACDDDBBA == null || IEELGIJIDAL.GMFACDDDBBA == null)
		{
			return false;
		}
		if (DMAIBPDOCDD.GAFFGBIKDFN.KJEDELDAEMA(nOIBENINIII.GMFACDDDBBA.PMNKNAAFMAO, IEELGIJIDAL.GMFACDDDBBA.PMNKNAAFMAO) != GKLICMGGPHN.Hostile)
		{
			return false;
		}
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (gBKHGKCNLLH == null)
		{
			return false;
		}
		Vector3 cONEILLICCH = NPBAJLNNPCI(nOIBENINIII);
		Vector3 jCECOLIPJCB = NPBAJLNNPCI(IEELGIJIDAL);
		if (!gBKHGKCNLLH.OOFLOPLDCIP(cONEILLICCH, jCECOLIPJCB, nOIBENINIII, GBKHGKCNLLH.GBDAALGKOJP.Throw, out var _))
		{
			return false;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Combat);
		return true;
	}

	internal void NIKLCGEOCFO()
	{
		DHDEMNEDOBG = null;
		NIJIFMKCDEC = false;
		FKDJICIDLCB?.DEOLKPJOOIJ();
		FKMBPFLALKE = true;
		FKDJICIDLCB?.GCOIBHGFMOC();
		FKDJICIDLCB = null;
		CDFOJOBPEHL();
		IGFOFPADFLP.Clear();
		IHHLFEFLNHK.Clear();
		CPKAEMIMMKK.Clear();
		JBHCKKDDAOO = Vector3.zero;
		JFJAPIMNGKA = false;
		FGAPEIJOAGE = false;
		GKOPMLAEFJL = false;
		JEINHDKDEHH.Clear();
		GGLJNGLELPC();
	}

	public KKNLEHECDDI(KCDEOJMLMNC PIBAHPMFPBB, AIDEPNELMKP OHOBGIGFMNL)
	{
		KGECGKIMEPF = PIBAHPMFPBB;
		CCGIKHHALOL(PIBAHPMFPBB?.FOGGPDJOKBP, PIBAHPMFPBB?.LLEBAHNICNA);
		BLFOEJILJML = OHOBGIGFMNL;
		if (BLFOEJILJML.IKFLDCFLDDP == 1 && BLFOEJILJML.HNGKLIKDLNK.Count > 0)
		{
			ENGEDMIMLPD = BLFOEJILJML.HNGKLIKDLNK[0];
		}
		NMDCNJCELEC();
		if (string.IsNullOrEmpty(BLFOEJILJML.KIIOFBGKMPB))
		{
			return;
		}
		CDDKLENFBFO = new Dictionary<uint, HashSet<uint>>();
		string[] array = BLFOEJILJML.KIIOFBGKMPB.Split(',');
		foreach (string text in array)
		{
			if (string.IsNullOrEmpty(text))
			{
				continue;
			}
			string[] array2 = text.Split(':');
			if (array2.Length != 2)
			{
				Debug.LogError($"技能{BOEJKPDMCBH} add_result配置错误:{BLFOEJILJML.KIIOFBGKMPB}");
				continue;
			}
			uint key = uint.Parse(array2[0]);
			uint item = uint.Parse(array2[1]);
			if (!CDDKLENFBFO.TryGetValue(key, out var value))
			{
				value = new HashSet<uint>();
				CDDKLENFBFO.Add(key, value);
			}
			value.Add(item);
		}
	}

	private void FBOGLAGMCNK()
	{
		LJGJMOIJNAI lJGJMOIJNAI = IFDFPIGHBAG.LBNEBCGOFEG<LJGJMOIJNAI>()?.FEFCMDCNIAL(JEJOMMEGDON, BOEJKPDMCBH, JBHCKKDDAOO, MFNJDMDKFLP.COAJIAIFHLN.GKNDENADGJN);
		if (lJGJMOIJNAI != null)
		{
			DKEGICBIOEG.set_Item(ACKJBMFBEEG, new List<APKDFHKGHHC.MJJODNNGDNI>(1));
			lJGJMOIJNAI.JBLPBJHFJMP(this, ACKJBMFBEEG);
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.SkillPosProbe) && MFNJDMDKFLP.GPOLBJDHLIF != null && MFNJDMDKFLP.GPOLBJDHLIF.PAPPOMOKMJB())
			{
				lJGJMOIJNAI.DIHELCKGLOJ($"releaser={MFNJDMDKFLP.EJNJEKKMDMC}/{MFNJDMDKFLP.EOOGFICNNAN} releaserPos={MFNJDMDKFLP.COAJIAIFHLN.NNIKPDKALCI} " + string.Format("source={0} sourcePos={1} ", FOGGPDJOKBP?.EJNJEKKMDMC ?? 0, (FOGGPDJOKBP != null) ? FOGGPDJOKBP.COAJIAIFHLN.NNIKPDKALCI.ToString() : "none") + $"choose={OHPDLAHCJOC} frame={Time.frameCount}");
			}
			lJGJMOIJNAI.KACFPBGMEPG();
		}
	}

	public void EEAEFIGLLLH(Vector3 PLBJLNMMDCI)
	{
		HLMIEOOCCGO(PLBJLNMMDCI, OKLEGBDCMAB: false);
	}

	public void GKGDMNDJEBD()
	{
		JPJKPKIEMAD(GFPLMLFFHIJ);
	}

	public void LPGHBBNLIFA()
	{
		if (!HBEMINHNHFF)
		{
			HBEMINHNHFF = true;
			if (BNNBFGFAFLE.Count == 0)
			{
				DLDABCPFCBK(null);
			}
			GFPLMLFFHIJ = BNNBFGFAFLE.ConvertAll((BKLKBBMDOEK record) => record.Clone());
			GCFFONBOPGK();
			if (BLFOEJILJML.EOBLJFLGHID != 0)
			{
				AFMKDCDOCCH = MFNJDMDKFLP?.IMDADOEHFMG?.BKLNOBHICGJ(BLFOEJILJML.EOBLJFLGHID, KGMMCOPECNL, this) ?? PEKJCKICBOP.FMGDOJANIPK;
			}
			if (BLFOEJILJML.NEABPMHAOLG != 0)
			{
				NHBKGCIIEJI = GMDAAAIJAEB.MCJIKJFDIIN(BLFOEJILJML.NEABPMHAOLG.ToString());
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		if (!LOPIAIPFIMD)
		{
			LOPIAIPFIMD = true;
			DBCDIDNBNIJ = null;
			DEOLKPJOOIJ();
			FKDJICIDLCB?.GCOIBHGFMOC();
			FKDJICIDLCB = null;
			CPKAEMIMMKK.Clear();
			IHHLFEFLNHK.Clear();
			IFNIILPHBFJ("Release");
			if (AFMKDCDOCCH.AFFJPPPMDLD)
			{
				MFNJDMDKFLP?.IMDADOEHFMG?.MODICEEOPPK(AFMKDCDOCCH);
				AFMKDCDOCCH = PEKJCKICBOP.FMGDOJANIPK;
			}
		}
	}

	private void GNFDAFBGKAH(MIMOBPMHLHO BHIBGDKJLNB)
	{
		NIJIFMKCDEC = false;
		FKMBPFLALKE = true;
		if (BHIBGDKJLNB == MIMOBPMHLHO.Complete)
		{
			if (!FGAPEIJOAGE)
			{
				EHGJGCALHOI();
			}
			NMCOLFMBCMG();
		}
		else
		{
			CDFOJOBPEHL();
		}
		IGFOFPADFLP.Clear();
		JIKIHKKONPL(BHIBGDKJLNB);
		Action dHDEMNEDOBG = DHDEMNEDOBG;
		DHDEMNEDOBG = null;
		dHDEMNEDOBG?.Invoke();
	}

	private void MGFBHDMHDPO()
	{
		if (!GKOPMLAEFJL)
		{
			GKOPMLAEFJL = true;
			EHGJGCALHOI();
			if (FBBDFIPODGI != 0 && FOGGPDJOKBP?.CCGEDCMGLCK != null && FOGGPDJOKBP.MFIOGNJJLCB != null && FOGGPDJOKBP.MFIOGNJJLCB.JOKJKBCBJAG(8022) <= 0)
			{
				FOGGPDJOKBP.CCGEDCMGLCK.GMPELDMCFJO(KPNIDJECOML.Energy, (int)(0 - FBBDFIPODGI));
			}
		}
	}

	internal void MNHHGIJABFP(uint EAIDALAKIFB)
	{
		JIMMANJNOFM = EAIDALAKIFB;
		if (!DKEGICBIOEG.TryGetValue(EAIDALAKIFB, out var value))
		{
			return;
		}
		DKEGICBIOEG.Remove(EAIDALAKIFB);
		foreach (APKDFHKGHHC.MJJODNNGDNI item in value)
		{
			try
			{
				item.FLKHFKCODLD();
			}
			catch (Exception arg)
			{
				Debug.LogError($"[DarKovSkill] Cancel predicted buff failed, skillId={BOEJKPDMCBH} buffId={item.JECALPKCGAH.MCECGOJNAPA}\n{arg}");
			}
		}
	}

	public KHMCKKAAMOF JAKPOCMOAMG(Vector3 PLBJLNMMDCI, List<NOIBENINIII> IEELGIJIDAL, Action NBMEINEPCOJ = null)
	{
		return LLCFHNLCHIG(null, PLBJLNMMDCI, NBMEINEPCOJ, CJOOKGPNCOD: false, IEELGIJIDAL);
	}

	private string GKPAIPKEFMH()
	{
		StringBuilder stringBuilder = new StringBuilder(64);
		for (int i = 0; i < BNNBFGFAFLE.Count; i++)
		{
			if (i > 0)
			{
				stringBuilder.Append(" > ");
			}
			stringBuilder.Append(BNNBFGFAFLE.get_Item(i).DIFODMKJDCG).Append(':').Append(BNNBFGFAFLE.get_Item(i).PMFHNCIIDAG);
		}
		return stringBuilder.ToString();
	}

	public void AICGDHBOOMO(uint OHIEAEDCIGB)
	{
		FECKCKGDJIF = OHIEAEDCIGB;
		if (OHHPBPMPBFK != 0 && ACICDLHOIDK.NKPPALFJDKH(OHIEAEDCIGB, OHHPBPMPBFK))
		{
			OHHPBPMPBFK = 0u;
		}
	}

	public uint[] JBIAGHLMJBH()
	{
		if (BLFOEJILJML.COLHNMDMKLP != 0)
		{
			NOIBENINIII nOIBENINIII = FOGGPDJOKBP;
			if (nOIBENINIII == null || nOIBENINIII.OOCOIBFDPPE(KPNIDJECOML.SkillRangeBoostRatio) != 0)
			{
				float num = MGCDKJCIBDD();
				uint[] array = new uint[3];
				for (int i = 0; i < HPINOKENCEG.Length; i++)
				{
					if ((FJCBFOMKDEH != JJHIGFGHGMP.Sector || i != 2) && (FJCBFOMKDEH != JJHIGFGHGMP.Pyramid || i >= 2))
					{
						array[i] = (uint)((float)HPINOKENCEG[i] * num);
					}
				}
				return array;
			}
		}
		return HPINOKENCEG;
	}

	private void JPJKPKIEMAD(List<BKLKBBMDOEK> NMMILDIJDLE)
	{
		if (NMMILDIJDLE == null || NMMILDIJDLE.Count == 0)
		{
			NMMILDIJDLE = ((KGECGKIMEPF is HMNNDEOKFCD hMNNDEOKFCD) ? hMNNDEOKFCD.BNNBFGFAFLE : MFNJDMDKFLP?.DDNBHKNHDBN?.BNNBFGFAFLE);
		}
		if (NMMILDIJDLE == BNNBFGFAFLE)
		{
			NMMILDIJDLE = new List<BKLKBBMDOEK>(BNNBFGFAFLE);
		}
		BNNBFGFAFLE.Clear();
		if (NMMILDIJDLE == null || NMMILDIJDLE.Count == 0 || NMMILDIJDLE.get_Item(0).DIFODMKJDCG != BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity)
		{
			MDJBBPFBAEI(new BKLKBBMDOEK
			{
				DIFODMKJDCG = BKLKBBMDOEK.JLFOCBLDIBC.NNLHPEIIBAG.SourceEntity,
				PMFHNCIIDAG = LJNLMMGPPOK
			});
		}
		if (NMMILDIJDLE != null)
		{
			for (int i = 0; i < NMMILDIJDLE.Count; i++)
			{
				MDJBBPFBAEI(NMMILDIJDLE.get_Item(i));
			}
		}
	}

	private KHMCKKAAMOF LLCFHNLCHIG(NOIBENINIII IEELGIJIDAL, Vector3 PLBJLNMMDCI, Action NBMEINEPCOJ, bool CJOOKGPNCOD = false, List<NOIBENINIII> FCCLKAPJDNH = null)
	{
		if (GOJEOEPMLJK)
		{
			return KHMCKKAAMOF.Forbidden;
		}
		if (LOPIAIPFIMD || BLFOEJILJML == null || MFNJDMDKFLP == null || MFNJDMDKFLP.PCEENLDJAOB)
		{
			return KHMCKKAAMOF.Error;
		}
		if (IDBAILIINGH || OJLGNBMMGMO)
		{
			return KHMCKKAAMOF.Running;
		}
		IDBAILIINGH = true;
		try
		{
			HFNJHOFFADK fKDJICIDLCB = FKDJICIDLCB;
			FKDJICIDLCB = null;
			fKDJICIDLCB?.DEOLKPJOOIJ();
			fKDJICIDLCB?.GCOIBHGFMOC();
			DHDEMNEDOBG = null;
			if (LOPIAIPFIMD || MFNJDMDKFLP.PCEENLDJAOB)
			{
				return KHMCKKAAMOF.Error;
			}
			JFJAPIMNGKA = CJOOKGPNCOD;
			IHHLFEFLNHK.Clear();
			if (FCCLKAPJDNH != null)
			{
				IHHLFEFLNHK.AddRange(FCCLKAPJDNH);
			}
			else if (IEELGIJIDAL != null)
			{
				IHHLFEFLNHK.Add(IEELGIJIDAL);
			}
			BOLECEPJBJH(PLBJLNMMDCI, NBMEINEPCOJ);
			return KHMCKKAAMOF.Success;
		}
		finally
		{
			IDBAILIINGH = false;
		}
	}

	private NLNOBANFGHG AHIGCOCGGNB(uint MKCJOCBBDMM)
	{
		if (!HENMKMKPHBA.TryGetValue(MKCJOCBBDMM, out var value))
		{
			value = new NLNOBANFGHG();
			value.ACIBPBNJPFD = MKCJOCBBDMM;
			value.AHJPDMPGKDO = 1001u;
			HENMKMKPHBA.Add(MKCJOCBBDMM, value);
		}
		return value;
	}

	internal NOIBENINIII IPBLHFDFKBG(HIJEKOINHIL NIBPJNFAFLJ, NOIBENINIII NAEMNHBEEAM)
	{
		return NIBPJNFAFLJ switch
		{
			HIJEKOINHIL.Source => FOGGPDJOKBP, 
			HIJEKOINHIL.Releaser => MFNJDMDKFLP, 
			HIJEKOINHIL.Receiver => NAEMNHBEEAM, 
			_ => null, 
		};
	}

	private void GGLJNGLELPC(bool BJCDOJOJFDD = true)
	{
		if (BJCDOJOJFDD && HENMKMKPHBA.Count > 0)
		{
			List<NLNOBANFGHG> list = new List<NLNOBANFGHG>(HENMKMKPHBA.Values);
			HENMKMKPHBA.Clear();
			{
				foreach (NLNOBANFGHG item in list)
				{
					item.BGJFACBBMNN(OBLPGKNMAGO: true);
				}
				return;
			}
		}
		HENMKMKPHBA.Clear();
	}
}
