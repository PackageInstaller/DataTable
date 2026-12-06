using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class OPECCPMHBLH
{
	public static readonly CFBHFDKHMPL[] NENOKHIELJB = new CFBHFDKHMPL[7]
	{
		CFBHFDKHMPL.InteractTimeline,
		CFBHFDKHMPL.InteractAnimClip,
		CFBHFDKHMPL.DormTimeline,
		CFBHFDKHMPL.AimoTimeline,
		CFBHFDKHMPL.NonBattleTimeline,
		CFBHFDKHMPL.UltraSkillTimeline,
		CFBHFDKHMPL.PreUltraSkillTimeline
	};

	[CompilerGenerated]
	private static OPECCPMHBLH DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private uint GJEBKDCFHKN__BackingField;

	[CompilerGenerated]
	private CFBHFDKHMPL OLBDAFDHFBE__BackingField = CFBHFDKHMPL.None;

	[CompilerGenerated]
	private OMHMDBKIOKA OJIHIBEGOHI__BackingField;

	[CompilerGenerated]
	private string LOKEGKCMCOB__BackingField;

	[CompilerGenerated]
	private string KNDPCJIOLNC__BackingField;

	public static OPECCPMHBLH IMEHFOJFKKB
	{
		[CompilerGenerated]
		get
		{
			return DHBKPJJECND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DHBKPJJECND__BackingField = value;
		}
	}

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public uint HOHEFNPLCLH
	{
		[CompilerGenerated]
		get
		{
			return GJEBKDCFHKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GJEBKDCFHKN__BackingField = value;
		}
	}

	public CFBHFDKHMPL DEJHKFNMLIE
	{
		[CompilerGenerated]
		get
		{
			return OLBDAFDHFBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLBDAFDHFBE__BackingField = value;
		}
	}

	public OMHMDBKIOKA CHDAKFFBBOA
	{
		[CompilerGenerated]
		get
		{
			return OJIHIBEGOHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OJIHIBEGOHI__BackingField = value;
		}
	}

	public string HKFLNOIDNCB
	{
		[CompilerGenerated]
		get
		{
			return LOKEGKCMCOB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LOKEGKCMCOB__BackingField = value;
		}
	}

	public string ECKIOIOPFIB
	{
		[CompilerGenerated]
		get
		{
			return KNDPCJIOLNC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KNDPCJIOLNC__BackingField = value;
		}
	}

	public bool HKIAHPPIIPP
	{
		get
		{
			RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
			if (runtimeCharacterTimelineTestManager != null)
			{
				return runtimeCharacterTimelineTestManager.HKIAHPPIIPP;
			}
			return false;
		}
	}

	public double PGFMICFPANN
	{
		get
		{
			RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
			if (!(runtimeCharacterTimelineTestManager != null))
			{
				return 0.0;
			}
			return runtimeCharacterTimelineTestManager.FHGFCABIMMN;
		}
	}

	public double PHIOLEJNDGP
	{
		get
		{
			RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
			if (!(runtimeCharacterTimelineTestManager != null))
			{
				return 0.0;
			}
			return runtimeCharacterTimelineTestManager.FJGEBJEBPJG;
		}
	}

	public bool GCBMJAOPNKP
	{
		get
		{
			RuntimeCharacterTimelineTestInputManager runtimeCharacterTimelineTestInputManager = RuntimeCharacterTimelineTestInputManager.IMEHFOJFKKB;
			if (runtimeCharacterTimelineTestInputManager != null)
			{
				return runtimeCharacterTimelineTestInputManager.GCBMJAOPNKP;
			}
			return false;
		}
	}

	public bool DLKPIMNGCPO
	{
		get
		{
			RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
			if (!(runtimeCharacterTimelineTestCameraManager == null))
			{
				return runtimeCharacterTimelineTestCameraManager.DLKPIMNGCPO;
			}
			return true;
		}
	}

	public bool HEFPNHOCGAE
	{
		get
		{
			RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
			if (!(runtimeCharacterTimelineTestActorManager == null))
			{
				return runtimeCharacterTimelineTestActorManager.HEFPNHOCGAE;
			}
			return true;
		}
	}

	public void PADJHECFOCO()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.PADJHECFOCO();
		}
	}

	public void JLJAFMHDDHE(uint GIGHFGPKOEH, uint DONIJOKCEHD)
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.JLJAFMHDDHE(OMPKIALFHKL, GIGHFGPKOEH, DONIJOKCEHD);
		}
	}

	public string EGPGBJAHEAH(uint EICKOKPLAJM)
	{
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
		if (dataById == null || string.IsNullOrEmpty(JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM)))
		{
			return EICKOKPLAJM.ToString();
		}
		return JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM);
	}

	public void OFCHJEBIIKP()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.OFCHJEBIIKP();
		}
	}

	public Sprite FBGBPFJPGBD(uint EICKOKPLAJM)
	{
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
		if (dataById == null || string.IsNullOrEmpty(dataById.NOAHFPNCGBI))
		{
			return null;
		}
		return APCFNMEIDEM.DJPIJMGCPPB("Icon/Weapon/" + dataById.NOAHFPNCGBI + "_256");
	}

	public static string BNNBEABCPGC(CFBHFDKHMPL PAPJDGEPNMB)
	{
		return PAPJDGEPNMB switch
		{
			CFBHFDKHMPL.InteractTimeline => "整备室交互", 
			CFBHFDKHMPL.InteractAnimClip => "整备室交互 AnimationClip", 
			CFBHFDKHMPL.NonBattleTimeline => "整备室打靶", 
			CFBHFDKHMPL.DormTimeline => "休息室", 
			CFBHFDKHMPL.UltraSkillTimeline => "大招", 
			CFBHFDKHMPL.PreUltraSkillTimeline => "大招前置", 
			CFBHFDKHMPL.AimoTimeline => "艾莫号大休息室", 
			_ => "未选择", 
		};
	}

	public void HKJGFPBNLAN(uint GLMHFKJLMDP)
	{
		if (OMPKIALFHKL != GLMHFKJLMDP)
		{
			OMPKIALFHKL = GLMHFKJLMDP;
			HOHEFNPLCLH = 0u;
			ECKIOIOPFIB = null;
			BHAEOCEKPLG();
		}
	}

	public uint IIKAEJBDDOB(uint GIGHFGPKOEH)
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (!(runtimeCharacterTimelineTestManager != null))
		{
			return 0u;
		}
		return runtimeCharacterTimelineTestManager.IIKAEJBDDOB(GIGHFGPKOEH);
	}

	public static string HAFPEGMONKF(uint GLMHFKJLMDP, CFBHFDKHMPL PAPJDGEPNMB)
	{
		OOEDOMCFFAM oOEDOMCFFAM = RuntimeCharacterTimelineTestActorManager.NHKEPGJFGMD(GLMHFKJLMDP);
		if (oOEDOMCFFAM == null)
		{
			return null;
		}
		switch (PAPJDGEPNMB)
		{
		case CFBHFDKHMPL.InteractAnimClip:
			return oOEDOMCFFAM.HACANAMJBIG;
		case CFBHFDKHMPL.DormTimeline:
			return FFHMEDHDOCG.BPEHGDCOJGL(oOEDOMCFFAM.KLDKNABOGDF) + "Dorm";
		case CFBHFDKHMPL.AimoTimeline:
			return FFHMEDHDOCG.BPEHGDCOJGL(oOEDOMCFFAM.KLDKNABOGDF) + "Lobby";
		case CFBHFDKHMPL.UltraSkillTimeline:
		case CFBHFDKHMPL.PreUltraSkillTimeline:
			if (!string.IsNullOrEmpty(oOEDOMCFFAM.BNFPNHFLGDP))
			{
				return oOEDOMCFFAM.BNFPNHFLGDP;
			}
			return oOEDOMCFFAM.KLDKNABOGDF;
		default:
			return oOEDOMCFFAM.KLDKNABOGDF;
		}
	}

	public void BHAEOCEKPLG()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.NIJCKENBIHJ();
		}
		DEJHKFNMLIE = CFBHFDKHMPL.None;
		HKFLNOIDNCB = null;
		ECKIOIOPFIB = null;
	}

	public void PFPGPLBIKCB(double LMPKNNDBFFF)
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.CAHHANAPPPC(LMPKNNDBFFF);
		}
	}

	public static string OPPEDEJLOLG(CFBHFDKHMPL PAPJDGEPNMB)
	{
		return "没有找到合适的" + BNNBEABCPGC(PAPJDGEPNMB) + "哦";
	}

	private void NCICKHMMJKO()
	{
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestActorManager != null && OMPKIALFHKL != 0)
		{
			runtimeCharacterTimelineTestActorManager.FJCKNDEFDKB(OMPKIALFHKL, HOHEFNPLCLH);
		}
	}

	public Sprite JPCAGGHMNCH(uint GLMHFKJLMDP)
	{
		return APCFNMEIDEM.IAMPENGEAFP(GLMHFKJLMDP);
	}

	public List<RuntimeCharacterTimelineTestManager.NDGMGOPFKMM> AMEDBELIKIM()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (!(runtimeCharacterTimelineTestManager != null))
		{
			return null;
		}
		return runtimeCharacterTimelineTestManager.AMEDBELIKIM(OMPKIALFHKL);
	}

	public List<RuntimeCharacterTimelineTestManager.HIOLNBLNGHO> PBDKONFCJEO()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager == null)
		{
			return null;
		}
		OOEDOMCFFAM oOEDOMCFFAM = RuntimeCharacterTimelineTestActorManager.NHKEPGJFGMD(OMPKIALFHKL);
		if (oOEDOMCFFAM == null)
		{
			return null;
		}
		return runtimeCharacterTimelineTestManager.PBDKONFCJEO(oOEDOMCFFAM.IHCHOJFOAAJ);
	}

	public void PHLDHOCJFFL(bool KBOGMOEDEGL)
	{
		RuntimeCharacterTimelineTestInputManager runtimeCharacterTimelineTestInputManager = RuntimeCharacterTimelineTestInputManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestInputManager != null)
		{
			runtimeCharacterTimelineTestInputManager.PHLDHOCJFFL(KBOGMOEDEGL);
		}
	}

	private string JBICBOGLNCJ(CFBHFDKHMPL PAPJDGEPNMB)
	{
		if (!string.IsNullOrEmpty(ECKIOIOPFIB))
		{
			return ECKIOIOPFIB;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OMPKIALFHKL);
		if (dataById == null)
		{
			return null;
		}
		uint num = 0u;
		if (dataById.AAJCEDDLHAD != null)
		{
			using IEnumerator<uint> enumerator = dataById.AAJCEDDLHAD.GetEnumerator();
			if (enumerator.MoveNext())
			{
				num = enumerator.Current;
			}
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
		if (dataById2 == null)
		{
			return null;
		}
		if (PAPJDGEPNMB != CFBHFDKHMPL.InteractAnimClip)
		{
			return dataById2.KLDKNABOGDF;
		}
		return dataById2.HACANAMJBIG;
	}

	public string HILFIDHIIPI(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null || dataById.LOFOELMBDBM == null || string.IsNullOrEmpty(dataById.LOFOELMBDBM.EFBNCCHMFCE))
		{
			return GLMHFKJLMDP.ToString();
		}
		return dataById.LOFOELMBDBM.EFBNCCHMFCE;
	}

	public void FANBMNGPLKC()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.FANBMNGPLKC();
		}
	}

	private void GGMBBFPLMHH()
	{
		BHAEOCEKPLG();
		OMPKIALFHKL = 0u;
		HOHEFNPLCLH = 0u;
	}

	public void MHOIIHCOJJF(uint EICKOKPLAJM)
	{
		if (HOHEFNPLCLH != EICKOKPLAJM)
		{
			HOHEFNPLCLH = EICKOKPLAJM;
			BHAEOCEKPLG();
			NCICKHMMJKO();
		}
	}

	public void HIJBMGLOGNG()
	{
		if (OMPKIALFHKL == 0)
		{
			List<uint> list = AHAEHOALGKI();
			if (list.Count > 0)
			{
				OMPKIALFHKL = list.get_Item(0);
			}
		}
	}

	public bool HCNACLAIJAB(CFBHFDKHMPL PAPJDGEPNMB, string AIAFJJENNMK)
	{
		BHAEOCEKPLG();
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			LoggerHelper.Error($"[TimelineViewer] 资产路径为空（type={PAPJDGEPNMB}）");
			return false;
		}
		string text = JBICBOGLNCJ(PAPJDGEPNMB);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error($"[TimelineViewer] 取不到 characterName（type={PAPJDGEPNMB}, gunId={OMPKIALFHKL}）");
			return false;
		}
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager == null || !runtimeCharacterTimelineTestManager.FJCKNDEFDKB(OMPKIALFHKL, HOHEFNPLCLH, PAPJDGEPNMB, AIAFJJENNMK, text))
		{
			return false;
		}
		DEJHKFNMLIE = PAPJDGEPNMB;
		HKFLNOIDNCB = AIAFJJENNMK;
		ECKIOIOPFIB = text;
		return true;
	}

	public static OPECCPMHBLH PALIFCKHMGC()
	{
		if (IMEHFOJFKKB == null)
		{
			IMEHFOJFKKB = new OPECCPMHBLH();
		}
		return IMEHFOJFKKB;
	}

	public void MJGJGDAANGO()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.MJGJGDAANGO(OMPKIALFHKL);
		}
	}

	public List<uint> OHGHIELHHMM()
	{
		List<uint> list = new List<uint>();
		try
		{
			StcTableDataMap<EJNIMGOPKGL> stcTableDataMap = LKPKEOCIFAI.DGINJBPBGEM;
			if (stcTableDataMap == null)
			{
				return list;
			}
			stcTableDataMap.ForcePreLoadAll();
			for (int i = 0; i < stcTableDataMap.Count; i++)
			{
				EJNIMGOPKGL eJNIMGOPKGL = stcTableDataMap[i];
				if (eJNIMGOPKGL != null && eJNIMGOPKGL.IHCHOJFOAAJ != 0)
				{
					list.Add(eJNIMGOPKGL.IHCHOJFOAAJ);
				}
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[CharacterTestViewer] 取 GunWeaponData 表失败：{arg}");
		}
		LoggerHelper.Info($"[CharacterTestViewer] 武器候选 {list.Count} 把（整张 GunWeaponData 表）");
		return list;
	}

	public void FCOGFBDDCND(bool KGLHBNLBMMA)
	{
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestActorManager != null)
		{
			runtimeCharacterTimelineTestActorManager.FCOGFBDDCND(KGLHBNLBMMA);
		}
	}

	public List<uint> AHAEHOALGKI()
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		StcTableDataMap<PCODPEIDJAH> stcTableDataMap = LKPKEOCIFAI.PEDBKAPFHAB;
		if (stcTableDataMap == null)
		{
			return list;
		}
		try
		{
			stcTableDataMap.ForcePreLoadAll();
			for (int i = 0; i < stcTableDataMap.Count; i++)
			{
				PCODPEIDJAH pCODPEIDJAH = stcTableDataMap[i];
				if (pCODPEIDJAH != null && (pCODPEIDJAH.HFEHAIICHFN != 3 || !(pCODPEIDJAH.NFOGIEGKJFN != "凛锋")) && !list2.Contains(pCODPEIDJAH.HFEHAIICHFN))
				{
					list2.Add(pCODPEIDJAH.HFEHAIICHFN);
					list.Add(pCODPEIDJAH.IHCHOJFOAAJ);
				}
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[TimelineViewer] listGunDatas 遍历失败：{arg}");
		}
		list.Sort();
		return list;
	}

	public uint AIDEPHLOFEN()
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (!(runtimeCharacterTimelineTestManager != null))
		{
			return 0u;
		}
		return runtimeCharacterTimelineTestManager.ELNHKBBDOPJ(OMPKIALFHKL);
	}

	public static void NOINKNDKHDI()
	{
		if (IMEHFOJFKKB != null)
		{
			IMEHFOJFKKB.GGMBBFPLMHH();
		}
		IMEHFOJFKKB = null;
	}

	public void HPDFOIGFEEO(bool NBAGLKOAJLE)
	{
		RuntimeCharacterTimelineTestCameraManager runtimeCharacterTimelineTestCameraManager = RuntimeCharacterTimelineTestCameraManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestCameraManager != null)
		{
			runtimeCharacterTimelineTestCameraManager.HPDFOIGFEEO(NBAGLKOAJLE);
		}
	}

	public List<string> NKKAEACPOKF(CFBHFDKHMPL PAPJDGEPNMB)
	{
		TimelineCatalog timelineCatalog = TimelineCatalog.HCNACLAIJAB();
		if (timelineCatalog == null)
		{
			return new List<string>();
		}
		List<string> list = timelineCatalog.KMIKDJKANAO(PAPJDGEPNMB.ToString(), HAFPEGMONKF(OMPKIALFHKL, PAPJDGEPNMB));
		if (PAPJDGEPNMB != CFBHFDKHMPL.InteractAnimClip)
		{
			return list;
		}
		List<string> list2 = new List<string>();
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).EndsWith(".anim", StringComparison.Ordinal))
			{
				list2.Add(list.get_Item(i));
			}
		}
		return list2;
	}

	public void DGIFGLINIKG(uint JACONMNICNN)
	{
		RuntimeCharacterTimelineTestManager runtimeCharacterTimelineTestManager = RuntimeCharacterTimelineTestManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestManager != null)
		{
			runtimeCharacterTimelineTestManager.DGIFGLINIKG(OMPKIALFHKL, JACONMNICNN);
		}
	}
}
