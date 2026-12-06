using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using LogEngine;
using UnityEngine;

public class AHIHNDPHAFC : HGNAHHMJPDP, GBGKODMIKAO, KFINOEEEPJJ, JPEBDMFAOOD, ODNDGNACLCE
{
	public class KBLADFCAACJ : FHEHGENJBOA
	{
		private AHIHNDPHAFC CLCBECBANLP;

		public void FANGKENIJCK()
		{
			CLCBECBANLP.FANGKENIJCK();
		}

		public void NJKDEGHNFEJ(COGIONIMADL GMGPMCNGMBJ)
		{
			CLCBECBANLP.NJKDEGHNFEJ(GMGPMCNGMBJ);
		}

		public void PADJHECFOCO(bool BBFPEDOOKGC = false)
		{
			CLCBECBANLP.PADJHECFOCO(BBFPEDOOKGC);
		}

		public KBLADFCAACJ(AHIHNDPHAFC DGHDEHALJAN)
		{
			CLCBECBANLP = DGHDEHALJAN;
		}
	}

	public static class ONGEBMFMDIK
	{
		private static Dictionary<string, object> NBOBFLJMHIK;

		private static Action<LogPrintData> KJNKMLDJEHH;

		static ONGEBMFMDIK()
		{
			NBOBFLJMHIK = new Dictionary<string, object> { { "GF2Module", "BattleDirector" } };
			KJNKMLDJEHH = (Action<LogPrintData>)Assembly.Load("LogEngine").GetType("LogEngine.LogCore").GetMethod("Log", BindingFlags.Static | BindingFlags.NonPublic)
				.CreateDelegate(typeof(Action<LogPrintData>));
		}

		[Conditional("ENABLE_LOG")]
		public static void JELKCACAHAC(bool HOICMADKGIK, string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 0;
			/*Error near IL_0005: Unknown opcode: 0xC5*/;
		}

		public static void BNPBOAHPEJA(bool HOICMADKGIK, string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
		{
			GFDPMJHMOGA(eLogLevel.eLOG_WARNING, string.Format(BBKGLKJHKAJ, FJOHFBDLKDH), HOICMADKGIK);
		}

		[Conditional("ENABLE_LOG")]
		public static void MLMGJKIELBH(bool HOICMADKGIK, string DKMPBDOFJNA)
		{
			GFDPMJHMOGA(eLogLevel.eLOG_ERROR, DKMPBDOFJNA, HOICMADKGIK);
		}

		[Conditional("ENABLE_LOG")]
		public static void GADIAEJDECJ(bool HOICMADKGIK, string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
		{
			GFDPMJHMOGA(eLogLevel.eLOG_DEBUG, string.Format(BBKGLKJHKAJ, FJOHFBDLKDH), HOICMADKGIK);
		}

		[Conditional("ENABLE_LOG")]
		public static void HAJCHPBDPMN(bool HOICMADKGIK, string DKMPBDOFJNA)
		{
			GFDPMJHMOGA(eLogLevel.eLOG_WARNING, DKMPBDOFJNA, HOICMADKGIK);
		}

		private static void GFDPMJHMOGA(eLogLevel JJDBINEHHEK, string DKMPBDOFJNA, bool HOICMADKGIK)
		{
			KJNKMLDJEHH(LogPrintData.Create(JJDBINEHHEK, DKMPBDOFJNA, HOICMADKGIK, NBOBFLJMHIK));
		}

		[Conditional("ENABLE_LOG")]
		public static void KDFNNHKMLCE(bool HOICMADKGIK, string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
		{
			GFDPMJHMOGA(eLogLevel.eLOG_ERROR, string.Format(BBKGLKJHKAJ, FJOHFBDLKDH), HOICMADKGIK);
		}

		[Conditional("ENABLE_LOG")]
		public static void CMHFCBLMKEL(bool HOICMADKGIK, string DKMPBDOFJNA)
		{
			GFDPMJHMOGA(eLogLevel.eLOG_DEBUG, DKMPBDOFJNA, HOICMADKGIK);
		}

		public static void KOLHMGDCHKJ(bool HOICMADKGIK, string BBKGLKJHKAJ, params object[] FJOHFBDLKDH)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 0;
			/*Error near IL_0005: Unknown opcode: 0xC5*/;
		}
	}

	public class HEIECMBNFMH : AFBEHBPOGDI
	{
		private readonly MLGCBFDMNPA PEIMNEINELE;

		private bool KFMMHPHBDDJ;

		private Queue<GCENHIFKCIF> HCKMOPPOPHP;

		private NAJPGFAPCFK PFKFOKNHOFA;

		public bool AMOAPPGEFKK => KFMMHPHBDDJ;

		public void OOJFDJIKOOG()
		{
			KFMMHPHBDDJ = false;
		}

		public void OGGDPLAGMOK(GCENHIFKCIF NNLOBACGEEC)
		{
			if (KFMMHPHBDDJ)
			{
				lock (HCKMOPPOPHP)
				{
					HCKMOPPOPHP.Enqueue(NNLOBACGEEC);
				}
			}
		}

		public void NIJCKENBIHJ()
		{
			KFMMHPHBDDJ = false;
			PFKFOKNHOFA = null;
			HCKMOPPOPHP?.Clear();
			HCKMOPPOPHP = null;
		}

		public bool Update()
		{
			if (KFMMHPHBDDJ)
			{
				return false;
			}
			do
			{
				if (PFKFOKNHOFA == null || PFKFOKNHOFA.CHBHOPHEGHL())
				{
					if (HCKMOPPOPHP == null || HCKMOPPOPHP.Count == 0)
					{
						return true;
					}
					lock (HCKMOPPOPHP)
					{
						GCENHIFKCIF gCENHIFKCIF = HCKMOPPOPHP.Dequeue();
						PFKFOKNHOFA = MKDAMDOJOKF(gCENHIFKCIF);
						PFKFOKNHOFA?.Start(PEIMNEINELE, gCENHIFKCIF);
					}
				}
				PFKFOKNHOFA?.Update();
			}
			while (PFKFOKNHOFA == null || PFKFOKNHOFA.CHBHOPHEGHL());
			return false;
		}

		public HEIECMBNFMH(MLGCBFDMNPA LBAGFFMFJLC)
		{
			PEIMNEINELE = LBAGFFMFJLC;
			HCKMOPPOPHP = new Queue<GCENHIFKCIF>();
			KFMMHPHBDDJ = true;
		}

		private NAJPGFAPCFK MKDAMDOJOKF(GCENHIFKCIF DMLAAAJAFLL)
		{
			GCENHIFKCIF.LOMKAGNKDEP lOMKAGNKDEP = DMLAAAJAFLL.BMNIEEOHEIA;
			if ((uint)(lOMKAGNKDEP - 202) <= 2u || lOMKAGNKDEP == GCENHIFKCIF.LOMKAGNKDEP.TriggerBuff)
			{
				return new NAKHAENFFFN();
			}
			return null;
		}
	}

	public class HBLHOPPDFNN : DLIPCCNEHIC
	{
		private readonly MLGCBFDMNPA PEIMNEINELE;

		private readonly List<DBDLPOGKNHK> CPCBCOLKMOB = new List<DBDLPOGKNHK>();

		private readonly Dictionary<long, COGIONIMADL> APHOFEKEAJO = new Dictionary<long, COGIONIMADL>();

		private List<COGIONIMADL> AGPDCGKCDEK = new List<COGIONIMADL>(16);

		private COGIONIMADL GLBOFIHNKFA()
		{
			COGIONIMADL cOGIONIMADL = null;
			if (AGPDCGKCDEK.Count > 0)
			{
				cOGIONIMADL = AGPDCGKCDEK.get_Item(AGPDCGKCDEK.Count - 1);
				AGPDCGKCDEK.RemoveAt(AGPDCGKCDEK.Count - 1);
			}
			if (cOGIONIMADL == null)
			{
				cOGIONIMADL = new COGIONIMADL
				{
					AKPMNLANADA = new JBFGOCFCIDC()
				};
			}
			return cOGIONIMADL;
		}

		public void NIJCKENBIHJ()
		{
			lock (CPCBCOLKMOB)
			{
				CPCBCOLKMOB.Clear();
			}
			lock (APHOFEKEAJO)
			{
				APHOFEKEAJO.Clear();
			}
		}

		public void Update()
		{
			lock (CPCBCOLKMOB)
			{
				for (int num = CPCBCOLKMOB.Count - 1; num >= 0; num--)
				{
					if (CPCBCOLKMOB.get_Item(num).Update())
					{
						CPCBCOLKMOB.RemoveAt(num);
					}
				}
			}
		}

		public bool KHIPMAOJHBP(long IHCHOJFOAAJ, out COGIONIMADL HNOBBGPDBPK)
		{
			lock (APHOFEKEAJO)
			{
				return APHOFEKEAJO.TryGetValue(IHCHOJFOAAJ, out HNOBBGPDBPK);
			}
		}

		public void HHPIHDBMGDE(COGIONIMADL HNOBBGPDBPK)
		{
			if (HNOBBGPDBPK == null)
			{
				NKPCJIMOOLG.HCACLDKOOCC("RecycleEventPreload keyframe == null");
			}
			else
			{
				AGPDCGKCDEK.Add(HNOBBGPDBPK);
			}
		}

		public HBLHOPPDFNN(MLGCBFDMNPA LBAGFFMFJLC)
		{
			PEIMNEINELE = LBAGFFMFJLC;
		}

		private COGIONIMADL ONPCPMBBAPP(DBDLPOGKNHK PKIDNMFEDKI, GAPFLBNHGHO PADGDNLDBBF)
		{
			COGIONIMADL cOGIONIMADL = GLBOFIHNKFA();
			PKIDNMFEDKI.LPGHBBNLIFA(PEIMNEINELE, PADGDNLDBBF, cOGIONIMADL.AKPMNLANADA);
			lock (CPCBCOLKMOB)
			{
				CPCBCOLKMOB.Add(PKIDNMFEDKI);
				return cOGIONIMADL;
			}
		}

		public void GKJJPNHFPEI(GAPFLBNHGHO PADGDNLDBBF, COGIONIMADL IMJEPJKHLDA, AHIHNDPHAFC DGHDEHALJAN)
		{
			foreach (GCENHIFKCIF item in IMJEPJKHLDA.IHFKPLBOKOJ())
			{
				switch (item.BMNIEEOHEIA)
				{
				case GCENHIFKCIF.LOMKAGNKDEP.EnemyBorn:
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new EEFDJKFCOKH(item.GNGPGLNOPKE), PADGDNLDBBF));
					switch (item.GNGPGLNOPKE.BMNIEEOHEIA)
					{
					case CMDBCCHBLFP.MMKODLMOEAC.MultiPartRole:
						DGHDEHALJAN.ICDGOHLHPMB.PPIMAFIACAA(item.GNGPGLNOPKE.JLHMKBPLDGB.JEIHABHDHOH.EMELMHEJHPF.GPNEDNDNELJ, IMJEPJKHLDA);
						break;
					case CMDBCCHBLFP.MMKODLMOEAC.NpcFigureRole:
						DGHDEHALJAN.ICDGOHLHPMB.PPIMAFIACAA(item.GNGPGLNOPKE.NCHPJCAHFPK.JEIHABHDHOH.EMELMHEJHPF.GPNEDNDNELJ, IMJEPJKHLDA);
						break;
					}
					break;
				case GCENHIFKCIF.LOMKAGNKDEP.PlayerRoleBorn:
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new NJBPPDNPNBI(item.MICOFEJBJJJ), PADGDNLDBBF));
					DGHDEHALJAN.ICDGOHLHPMB.PPIMAFIACAA(item.MICOFEJBJJJ.EMELMHEJHPF.GPNEDNDNELJ, IMJEPJKHLDA);
					break;
				case GCENHIFKCIF.LOMKAGNKDEP.AddSummonedRole:
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new LHIPJEGMNKJ(item.EPILMNNGJLF), PADGDNLDBBF));
					DGHDEHALJAN.ICDGOHLHPMB.PPIMAFIACAA(item.EPILMNNGJLF.EMELMHEJHPF.GPNEDNDNELJ, IMJEPJKHLDA);
					break;
				case GCENHIFKCIF.LOMKAGNKDEP.AddMirageObject:
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new CIGBLLDBNFK(item.DAJFPLCKBGP), PADGDNLDBBF));
					DGHDEHALJAN.ICDGOHLHPMB.PPIMAFIACAA(item.DAJFPLCKBGP.EMELMHEJHPF.GPNEDNDNELJ, IMJEPJKHLDA);
					break;
				case GCENHIFKCIF.LOMKAGNKDEP.Support:
					DGHDEHALJAN.ICDGOHLHPMB.PPIMAFIACAA(item.NPEBCGMOLHB.BJHIGAPDGBP, IMJEPJKHLDA);
					break;
				}
			}
			if (IMJEPJKHLDA.BMNIEEOHEIA == COGIONIMADL.BDFOENPGMKI.EventRoleUseSkill)
			{
				if (Unique.OJIMMBOMDAN(IMJEPJKHLDA.CMGGLHPABHK.GGCNAAFDMME) != FEEBKCEFLHH.eGod)
				{
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new PLDLCIAFJHN(IMJEPJKHLDA), PADGDNLDBBF));
				}
			}
			else if (IMJEPJKHLDA.BMNIEEOHEIA == COGIONIMADL.BDFOENPGMKI.TriggerEvent)
			{
				if (IMJEPJKHLDA.CCCILKMGBBF.BMNIEEOHEIA == JPMCKLGCGJI.HABAEPBOPBM.EventSpawnWarning)
				{
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new ECOPOMKNFDH(IMJEPJKHLDA.CCCILKMGBBF), PADGDNLDBBF));
				}
				else if (IMJEPJKHLDA.CCCILKMGBBF.BMNIEEOHEIA == JPMCKLGCGJI.HABAEPBOPBM.EventSub2MainSpawnWarning)
				{
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new ECOPOMKNFDH(IMJEPJKHLDA.CCCILKMGBBF), PADGDNLDBBF));
				}
				else if (IMJEPJKHLDA.CCCILKMGBBF.BMNIEEOHEIA == JPMCKLGCGJI.HABAEPBOPBM.EventCutSceneShow)
				{
					DGHDEHALJAN.DMHLPMNBDEC(ONPCPMBBAPP(new LCAKNKEJAML(IMJEPJKHLDA.CCCILKMGBBF), PADGDNLDBBF));
				}
			}
		}

		public void PPIMAFIACAA(long IHCHOJFOAAJ, COGIONIMADL HNOBBGPDBPK)
		{
			lock (APHOFEKEAJO)
			{
				if (!APHOFEKEAJO.ContainsKey(IHCHOJFOAAJ))
				{
					APHOFEKEAJO.Add(IHCHOJFOAAJ, HNOBBGPDBPK);
					return;
				}
				throw new NotImplementedException($"预加载单位{new Unique(IHCHOJFOAAJ)}被重复加载多次");
			}
		}
	}

	private global::CBJBMMNFNCJ<GAPFLBNHGHO> LOOPGIBJKIM = new global::CBJBMMNFNCJ<GAPFLBNHGHO>(16, 32);

	private readonly Queue<GAPFLBNHGHO> HBLCLACCNDB = new Queue<GAPFLBNHGHO>();

	private GAPFLBNHGHO IMFMCFPBEEH;

	private GAPFLBNHGHO JALMJKKMLOH;

	private MLGCBFDMNPA PEIMNEINELE;

	private ONGPJFMEBNA PPAIOKLNFDF;

	private HBLHOPPDFNN EDBDIPNIJCI;

	private HEIECMBNFMH FPCHLCAGJCI;

	[CompilerGenerated]
	private CGCCHFPOPNE BCGJJDEEEKF__BackingField;

	[CompilerGenerated]
	private bool IHHLPBEJJEJ__BackingField;

	[CompilerGenerated]
	private bool BAOLGBMOBCK__BackingField;

	[CompilerGenerated]
	private bool HBFMIKLJELA__BackingField;

	private bool JECBEJMAHFD;

	private uint HFMLDNEDJFE;

	public AFBEHBPOGDI PHLIFCFAGCH => FPCHLCAGJCI;

	public DLIPCCNEHIC ICDGOHLHPMB => EDBDIPNIJCI;

	public CGCCHFPOPNE CGCCHFPOPNE
	{
		[CompilerGenerated]
		get
		{
			return BCGJJDEEEKF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BCGJJDEEEKF__BackingField = value;
		}
	}

	public bool DANJGMEIHGI
	{
		[CompilerGenerated]
		get
		{
			return IHHLPBEJJEJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IHHLPBEJJEJ__BackingField = value;
		}
	}

	public bool LEGBLLBBMDP
	{
		[CompilerGenerated]
		get
		{
			return BAOLGBMOBCK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BAOLGBMOBCK__BackingField = value;
		}
	}

	public bool GABIINNFGKN
	{
		[CompilerGenerated]
		get
		{
			return HBFMIKLJELA__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HBFMIKLJELA__BackingField = value;
		}
	}

	public NKHLABCOKNA NLOHPJAKHBI(COGIONIMADL KMAIIBOHJAM)
	{
		return JALMJKKMLOH?.NLOHPJAKHBI(KMAIIBOHJAM);
	}

	public void IFJDKEPBAPK(bool IMBDBDFDNLH)
	{
		JECBEJMAHFD = IMBDBDFDNLH;
	}

	public AHIHNDPHAFC()
	{
		PPAIOKLNFDF = new ONGPJFMEBNA(null, this);
	}

	public void FANGKENIJCK()
	{
		HFMLDNEDJFE = 0u;
		if (IMFMCFPBEEH != null)
		{
			IMFMCFPBEEH.FANGKENIJCK();
		}
		if (JALMJKKMLOH != null)
		{
			JALMJKKMLOH.FANGKENIJCK();
		}
		JALMJKKMLOH = null;
		lock (HBLCLACCNDB)
		{
			while (HBLCLACCNDB.Count != 0)
			{
				HBLCLACCNDB.Dequeue().FANGKENIJCK();
			}
		}
	}

	public void EGGFCMAOKOK(List<FGDOJGLHJJA> PLDNADKNAIA)
	{
		if (JALMJKKMLOH != null)
		{
			PPAIOKLNFDF.EGGFCMAOKOK(PLDNADKNAIA);
		}
		foreach (GAPFLBNHGHO item in HBLCLACCNDB)
		{
			item.EGGFCMAOKOK(PLDNADKNAIA);
		}
		if (IMFMCFPBEEH != null)
		{
			IMFMCFPBEEH.EGGFCMAOKOK(PLDNADKNAIA);
		}
	}

	private void DMHLPMNBDEC(COGIONIMADL GMGPMCNGMBJ)
	{
		if (IMFMCFPBEEH == null)
		{
			return;
		}
		GMGPMCNGMBJ.CNMNOFMOAHG = HFMLDNEDJFE++;
		GMGPMCNGMBJ.MHBILKBFIJM = IMFMCFPBEEH.PLOJGEPEHHL;
		BNJBLGPNGIH(GMGPMCNGMBJ);
		IMFMCFPBEEH.LDLOOKIHCMO(GMGPMCNGMBJ);
		COGIONIMADL cOGIONIMADL = IMFMCFPBEEH.OMHFAOBNNBJ.GIDBJMBCCAL(GMGPMCNGMBJ);
		if (cOGIONIMADL != null)
		{
			cOGIONIMADL.CNMNOFMOAHG = HFMLDNEDJFE++;
			cOGIONIMADL.MHBILKBFIJM = IMFMCFPBEEH.PLOJGEPEHHL;
			IMFMCFPBEEH.LDLOOKIHCMO(cOGIONIMADL);
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog))
			{
				ONGEBMFMDIK.BNPBOAHPEJA(false, "[BattleDirector] Append SalvoFireExecute id = {0}", cOGIONIMADL.CNMNOFMOAHG);
			}
		}
	}

	public override string ToString()
	{
		if (JALMJKKMLOH != null)
		{
			return $"######## <color=#FF5B0F>BattleDirector</color> ########\n{JALMJKKMLOH}";
		}
		return "######## <color=#FF5B0F>BattleDirector</color> ########\nPlayingSection.count = 0";
	}

	private void NJKDEGHNFEJ(COGIONIMADL GMGPMCNGMBJ)
	{
		EDBDIPNIJCI.GKJJPNHFPEI(IMFMCFPBEEH, GMGPMCNGMBJ, this);
		DMHLPMNBDEC(GMGPMCNGMBJ);
	}

	public void AGOCBNJKFCJ()
	{
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog);
		HFMLDNEDJFE = 0u;
		LEGBLLBBMDP = true;
		DANJGMEIHGI = false;
		CGCCHFPOPNE.NIJCKENBIHJ();
		PPAIOKLNFDF.GCOIBHGFMOC();
		EDBDIPNIJCI.NIJCKENBIHJ();
		FPCHLCAGJCI.NIJCKENBIHJ();
		IMFMCFPBEEH.Clear();
		IMFMCFPBEEH.ELOIOHGEOKB(PPAIOKLNFDF);
		lock (HBLCLACCNDB)
		{
			while (HBLCLACCNDB.Count != 0)
			{
				GAPFLBNHGHO bPNAMLNEDMJ = HBLCLACCNDB.Dequeue();
				LOOPGIBJKIM.GCOIBHGFMOC(bPNAMLNEDMJ);
			}
		}
		if (JALMJKKMLOH != null)
		{
			LOOPGIBJKIM.GCOIBHGFMOC(JALMJKKMLOH);
		}
		JALMJKKMLOH = null;
	}

	public void Update()
	{
		EDBDIPNIJCI.Update();
		FPCHLCAGJCI.Update();
		if (JALMJKKMLOH == null)
		{
			lock (HBLCLACCNDB)
			{
				if (HBLCLACCNDB.Count > 0 && !GABIINNFGKN)
				{
					JALMJKKMLOH = HBLCLACCNDB.Dequeue();
					JALMJKKMLOH.Start();
				}
			}
		}
		if (JALMJKKMLOH != null)
		{
			JALMJKKMLOH.Update();
			if (JALMJKKMLOH.CHBHOPHEGHL())
			{
				LOOPGIBJKIM.GCOIBHGFMOC(JALMJKKMLOH);
				JALMJKKMLOH = null;
			}
		}
		if (!DANJGMEIHGI && JECBEJMAHFD)
		{
			CGCCHFPOPNE?.Update();
		}
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC as MLGCBFDMNPA;
		PPAIOKLNFDF = new ONGPJFMEBNA(PEIMNEINELE, this);
		EDBDIPNIJCI = new HBLHOPPDFNN(PEIMNEINELE);
		IMFMCFPBEEH = LOOPGIBJKIM.KIOMHMGBHLJ();
		IMFMCFPBEEH.ELOIOHGEOKB(PPAIOKLNFDF);
		CGCCHFPOPNE = new CGCCHFPOPNE();
		CGCCHFPOPNE.LPGHBBNLIFA(LBAGFFMFJLC);
		FPCHLCAGJCI = new HEIECMBNFMH(PEIMNEINELE);
	}

	private void PADJHECFOCO(bool BBFPEDOOKGC = false)
	{
		if (IMFMCFPBEEH.PLOJGEPEHHL != 0)
		{
			IMFMCFPBEEH.OMHFAOBNNBJ.DAEDLODJOIK();
			IMFMCFPBEEH.BCEKCAJLEKH = BBFPEDOOKGC;
			lock (HBLCLACCNDB)
			{
				HBLCLACCNDB.Enqueue(IMFMCFPBEEH);
			}
			IMFMCFPBEEH = LOOPGIBJKIM.KIOMHMGBHLJ();
			IMFMCFPBEEH.ELOIOHGEOKB(PPAIOKLNFDF);
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog);
		}
	}

	public bool GFBLGMMDMMB(uint IKBNCMCILJP)
	{
		if (HBLCLACCNDB != null)
		{
			lock (HBLCLACCNDB)
			{
				foreach (GAPFLBNHGHO item in HBLCLACCNDB)
				{
					if (item.ECFBFKKDBDK<JMMDJNPBBBM>(IKBNCMCILJP))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private void BNJBLGPNGIH(COGIONIMADL GMGPMCNGMBJ)
	{
		DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableDirectorLog);
	}

	public void PPBPGJPKPJB()
	{
		LEGBLLBBMDP = true;
		Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.IKNFNDBELAF();
	}

	public void Release()
	{
		UnityEngine.Debug.LogError("Release");
		HFMLDNEDJFE = 0u;
		if (IMFMCFPBEEH != null)
		{
			LOOPGIBJKIM.GCOIBHGFMOC(IMFMCFPBEEH);
		}
		IMFMCFPBEEH = null;
		if (JALMJKKMLOH != null)
		{
			LOOPGIBJKIM.GCOIBHGFMOC(JALMJKKMLOH);
		}
		JALMJKKMLOH = null;
		lock (HBLCLACCNDB)
		{
			while (HBLCLACCNDB.Count != 0)
			{
				GAPFLBNHGHO bPNAMLNEDMJ = HBLCLACCNDB.Dequeue();
				LOOPGIBJKIM.GCOIBHGFMOC(bPNAMLNEDMJ);
			}
		}
		LEGBLLBBMDP = false;
		DANJGMEIHGI = false;
		if (PPAIOKLNFDF != null)
		{
			PPAIOKLNFDF.GCOIBHGFMOC();
			PPAIOKLNFDF = null;
		}
		if (EDBDIPNIJCI != null)
		{
			EDBDIPNIJCI.NIJCKENBIHJ();
			EDBDIPNIJCI = null;
		}
		if (FPCHLCAGJCI != null)
		{
			FPCHLCAGJCI.NIJCKENBIHJ();
			FPCHLCAGJCI = null;
		}
		if (CGCCHFPOPNE != null)
		{
			CGCCHFPOPNE.NIJCKENBIHJ();
			CGCCHFPOPNE = null;
		}
		JECBEJMAHFD = false;
	}

	public void HJDIOOGMHAB()
	{
		DANJGMEIHGI = true;
		if (CGCCHFPOPNE != null)
		{
			CGCCHFPOPNE.NIJCKENBIHJ();
		}
	}
}
