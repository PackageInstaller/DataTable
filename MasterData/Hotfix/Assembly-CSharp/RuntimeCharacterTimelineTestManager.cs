using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using GF2.Timeline;
using LogEngine;
using TimelineTools.MiscellaneousParts;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

public class RuntimeCharacterTimelineTestManager : MonoBehaviour
{
	public class FGDCLPMKHNC
	{
		public int ONFNOIMIPFP;

		public string MJLOJFKOEED;

		public bool AMMPLFAJLPB;

		public FGDCLPMKHNC()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public class MKOOLENMJEK
	{
		public uint NIGNAOPNOIE;

		public string MJLOJFKOEED;

		public Sprite GPCAEFFCAME;

		public MKOOLENMJEK()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public class HIOLNBLNGHO
	{
		public uint KEMMIJMOFMM;

		public string HEAKDELLBPK;

		public uint HNHBPJEEHON;

		public List<MKOOLENMJEK> NNJELAHPNIH = new List<MKOOLENMJEK>();
	}

	public class NDGMGOPFKMM
	{
		public uint LCGJGHODNLB;

		public string MJLOJFKOEED;

		public Sprite GPCAEFFCAME;

		public NDGMGOPFKMM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestManager DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private PlayableDirector KEFDOOOJLNO__BackingField;

	private GameObject KJDNOBKAIBG;

	private string IBMKKCFPMAA;

	private CFBHFDKHMPL DPHKIJKNJMH = CFBHFDKHMPL.None;

	private OMHMDBKIOKA ELEFKMKHLJM;

	private string MOECLEOJEHG;

	private TimelineAsset AHACLBIDPGA;

	[CompilerGenerated]
	private bool? KFAHAKPCEBD__BackingField;

	[CompilerGenerated]
	private bool OLECINCLHND__BackingField = true;

	private readonly Dictionary<uint, uint> OPHNDCIONOJ = new Dictionary<uint, uint>();

	private List<HIOLNBLNGHO> ECCKMPJJPII;

	private uint DOANHJPDBJN;

	public static RuntimeCharacterTimelineTestManager IMEHFOJFKKB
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

	public PlayableDirector EPMGGJIIBHF
	{
		[CompilerGenerated]
		get
		{
			return KEFDOOOJLNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KEFDOOOJLNO__BackingField = value;
		}
	}

	public bool HKIAHPPIIPP
	{
		get
		{
			if (EPMGGJIIBHF != null)
			{
				return EPMGGJIIBHF.playableAsset != null;
			}
			return false;
		}
	}

	public bool? INIPEOFELHJ
	{
		[CompilerGenerated]
		get
		{
			return KFAHAKPCEBD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KFAHAKPCEBD__BackingField = value;
		}
	}

	public bool MICLDABGNEL
	{
		[CompilerGenerated]
		get
		{
			return OLECINCLHND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLECINCLHND__BackingField = value;
		}
	}

	public bool DOOJEEHMCAA
	{
		get
		{
			if (EPMGGJIIBHF != null)
			{
				return EPMGGJIIBHF.extrapolationMode == DirectorWrapMode.Loop;
			}
			return false;
		}
	}

	public double FHGFCABIMMN
	{
		get
		{
			if (!(EPMGGJIIBHF != null) || !(EPMGGJIIBHF.playableAsset != null))
			{
				return 0.0;
			}
			return EPMGGJIIBHF.duration;
		}
	}

	public double FJGEBJEBPJG
	{
		get
		{
			if (!(EPMGGJIIBHF != null))
			{
				return 0.0;
			}
			return EPMGGJIIBHF.time;
		}
	}

	public bool OPAIGPOMIJL
	{
		get
		{
			if (KJDNOBKAIBG != null)
			{
				return KJDNOBKAIBG.GetComponent<MiscellaneousPartsLoader>() != null;
			}
			return false;
		}
	}

	public void AHGGNDBKNKI(uint GLMHFKJLMDP)
	{
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		GameObject gameObject = ((runtimeCharacterTimelineTestActorManager != null) ? runtimeCharacterTimelineTestActorManager.FGHIOHCPJCF : null);
		if (gameObject == null)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 还没加载角色，皮肤配件无从装配");
			return;
		}
		OOEDOMCFFAM oOEDOMCFFAM = RuntimeCharacterTimelineTestActorManager.NHKEPGJFGMD(GLMHFKJLMDP);
		if (oOEDOMCFFAM == null)
		{
			LoggerHelper.Info($"[CharacterTestTimeline] 取不到人形 {GLMHFKJLMDP} 的衣服，皮肤配件无从装配");
			return;
		}
		if (oOEDOMCFFAM.JAIEIHPFGKG == 0)
		{
			LoggerHelper.Info($"[CharacterTestTimeline] 皮肤 {oOEDOMCFFAM.IHCHOJFOAAJ} 不支持部件替换（is_replace_parts=0）");
			return;
		}
		ReplaceableModel component = gameObject.GetComponent<ReplaceableModel>();
		if (component == null)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 角色身上没有 ReplaceableModel 组件，皮肤配件无从装配");
			return;
		}
		List<HIOLNBLNGHO> list = PBDKONFCJEO(oOEDOMCFFAM.IHCHOJFOAAJ);
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		for (int i = 0; i < list.Count; i++)
		{
			HIOLNBLNGHO hIOLNBLNGHO = list.get_Item(i);
			if (OPHNDCIONOJ.TryGetValue(hIOLNBLNGHO.KEMMIJMOFMM, out var value) && value != 0)
			{
				dictionary.set_Item(hIOLNBLNGHO.KEMMIJMOFMM, value);
			}
			else if (hIOLNBLNGHO.HNHBPJEEHON != 0)
			{
				dictionary.set_Item(hIOLNBLNGHO.KEMMIJMOFMM, hIOLNBLNGHO.HNHBPJEEHON);
			}
		}
		bool flag = DPHKIJKNJMH == CFBHFDKHMPL.DormTimeline || DPHKIJKNJMH == CFBHFDKHMPL.AimoTimeline;
		try
		{
			ReplaceableModel.LAKPKEMEBFP lBBODALDDDM = new ReplaceableModel.LAKPKEMEBFP
			{
				IBDCOGICIAG = "lod0",
				KLFLCLAAAAC = (flag ? ReplaceableModel.NCAMMDGGFNF.Dorm : ReplaceableModel.NCAMMDGGFNF.Fight),
				HNGFJEBBPGP = oOEDOMCFFAM,
				ILEPCKBCHFL = dictionary,
				PKADNNLDGKN = !flag
			};
			component.FBLDCGFOKLD(lBBODALDDDM);
			component.HEKHOHAOAGJ();
			component.MGPNMGOELHC(!flag);
			component.BDOHFNHGIAF();
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 装配皮肤配件失败：{arg}");
			return;
		}
		LoggerHelper.Info(string.Format("[CharacterTestTimeline] 皮肤配件已装配：skin={0} 形态={1} ", oOEDOMCFFAM.IHCHOJFOAAJ, flag ? "Dorm(不穿鞋)" : "Fight(穿鞋)") + $"类别 {dictionary.Count} 个，覆盖 {OPHNDCIONOJ.Count} 个");
	}

	private void PMADICHAJFF()
	{
		if (!(EPMGGJIIBHF == null))
		{
			if (INIPEOFELHJ.HasValue)
			{
				EPMGGJIIBHF.extrapolationMode = (INIPEOFELHJ.Value ? DirectorWrapMode.Loop : DirectorWrapMode.Hold);
			}
			else
			{
				EPMGGJIIBHF.extrapolationMode = MJPJGBMNALA(DPHKIJKNJMH);
			}
		}
	}

	private static AnimationClip EMHGAMJHKME(string AIAFJJENNMK)
	{
		int num = AIAFJJENNMK.IndexOf("/Barrack_Anim/", StringComparison.Ordinal);
		if (num < 0)
		{
			LoggerHelper.Error("[CharacterTestTimeline] 路径里没有 /Barrack_Anim/：" + AIAFJJENNMK);
			return null;
		}
		string text = AIAFJJENNMK.Substring(num + "/Barrack_Anim/".Length);
		int num2 = text.IndexOf('/');
		if (num2 <= 0)
		{
			LoggerHelper.Error("[CharacterTestTimeline] 路径结构不对：" + AIAFJJENNMK);
			return null;
		}
		string text2 = text.Substring(0, num2);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text.Substring(num2 + 1));
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.PHPLBPIHNEF(text2, fileNameWithoutExtension);
		if (animationClip == null)
		{
			LoggerHelper.Error("[CharacterTestTimeline] 取不到 AnimationClip：" + text2 + "/" + fileNameWithoutExtension);
		}
		return animationClip;
	}

	public void OFCHJEBIIKP()
	{
		if (EPMGGJIIBHF != null)
		{
			EPMGGJIIBHF.Stop();
		}
	}

	public uint ELNHKBBDOPJ(uint GLMHFKJLMDP)
	{
		return RuntimeCharacterTimelineTestActorManager.NHKEPGJFGMD(GLMHFKJLMDP)?.IHCHOJFOAAJ ?? 0;
	}

	public List<FGDCLPMKHNC> JDMNKGOAGCL()
	{
		MiscellaneousPartsLoader miscellaneousPartsLoader = null;
		if (KJDNOBKAIBG != null)
		{
			miscellaneousPartsLoader = KJDNOBKAIBG.GetComponent<MiscellaneousPartsLoader>();
		}
		List<FGDCLPMKHNC> list = DPPDFOIOGDB(miscellaneousPartsLoader);
		if (list != null && list.Count > 0)
		{
			list.Sort((FGDCLPMKHNC a, FGDCLPMKHNC b) =>
			{
				//IL_0004: Invalid comparison between Unknown and I8
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((long)/*Error near IL_0006: Stack underflow*/ != (long)checked((ulong)unchecked((byte)/*Error near IL_0003: Stack underflow*/)))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0008: Invalid branch target*/;
			});
			LoggerHelper.Info($"[CharacterTestTimeline] 杂项部件候选 {list.Count} 条（读的是这条 timeline 自己的配置）");
			return list;
		}
		List<FGDCLPMKHNC> list2 = new List<FGDCLPMKHNC>();
		HashSet<uint> hashSet = new HashSet<uint>();
		try
		{
			StcTableDataMap<HPFJCIFGOAF> stcTableDataMap = LKPKEOCIFAI.BBIJIEEAMLI;
			if (stcTableDataMap == null)
			{
				return list2;
			}
			stcTableDataMap.ForcePreLoadAll();
			for (int num = 0; num < stcTableDataMap.Count; num++)
			{
				HPFJCIFGOAF hPFJCIFGOAF = stcTableDataMap[num];
				if (hPFJCIFGOAF != null && hPFJCIFGOAF.HPCJHAGGGNI == 2)
				{
					uint num2 = hPFJCIFGOAF.NLAPNGKEJNJ;
					if (num2 != 0 && hashSet.Add(num2))
					{
						list2.Add(new FGDCLPMKHNC
						{
							ONFNOIMIPFP = (int)num2,
							MJLOJFKOEED = $"#{num2}（组 {hPFJCIFGOAF.KMCKMINCOFJ}）",
							AMMPLFAJLPB = (miscellaneousPartsLoader != null && miscellaneousPartsLoader.JIDCKDNOFBM((int)num2))
						});
					}
				}
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 取 listPartsListDatas 失败：{arg}");
		}
		list2.Sort((FGDCLPMKHNC a, FGDCLPMKHNC b) =>
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ != (long)checked((ulong)unchecked((byte)/*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ < /*Error near IL_0008: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0008: Invalid branch target*/;
		});
		int num3 = 0;
		for (int num4 = 0; num4 < list2.Count; num4++)
		{
			if (list2.get_Item(num4).AMMPLFAJLPB)
			{
				num3++;
			}
		}
		LoggerHelper.Info($"[CharacterTestTimeline] 杂项部件候选 {list2.Count} 条（回退到全表），其中这条 timeline 支持 {num3} 条" + ((miscellaneousPartsLoader == null) ? "（还没加载 timeline，ContainsConfig 无从判断）" : string.Empty));
		return list2;
	}

	public void CAHHANAPPPC(double LMPKNNDBFFF)
	{
		if (EPMGGJIIBHF == null || Mathf.Abs((float)(EPMGGJIIBHF.time - LMPKNNDBFFF)) < 0.001f)
		{
			return;
		}
		double num = FHGFCABIMMN;
		if (num > 0.0)
		{
			if (LMPKNNDBFFF < 0.0)
			{
				LMPKNNDBFFF = 0.0;
			}
			else if (LMPKNNDBFFF > num)
			{
				LMPKNNDBFFF = num;
			}
		}
		EPMGGJIIBHF.time = LMPKNNDBFFF;
		EPMGGJIIBHF.Evaluate();
	}

	public void NIJCKENBIHJ()
	{
		if (EPMGGJIIBHF != null && !string.IsNullOrEmpty(MOECLEOJEHG) && DPHKIJKNJMH != CFBHFDKHMPL.None && DPHKIJKNJMH != CFBHFDKHMPL.InteractAnimClip)
		{
			FEBFGMODJPK.KCEFBHCGMEK(EPMGGJIIBHF, MOECLEOJEHG, DPHKIJKNJMH, ELEFKMKHLJM);
		}
		if (KJDNOBKAIBG != null)
		{
			if (AHACLBIDPGA != null)
			{
				UnityEngine.Object.Destroy(KJDNOBKAIBG);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(KJDNOBKAIBG);
			}
			KJDNOBKAIBG = null;
		}
		if (AHACLBIDPGA != null)
		{
			UnityEngine.Object.Destroy(AHACLBIDPGA);
			AHACLBIDPGA = null;
		}
		EPMGGJIIBHF = null;
		IBMKKCFPMAA = null;
		MOECLEOJEHG = null;
		DPHKIJKNJMH = CFBHFDKHMPL.None;
	}

	public void MJGJGDAANGO(uint GLMHFKJLMDP)
	{
		OPHNDCIONOJ.Clear();
		AHGGNDBKNKI(GLMHFKJLMDP);
	}

	private static DirectorWrapMode MJPJGBMNALA(CFBHFDKHMPL PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case CFBHFDKHMPL.DormTimeline:
		case CFBHFDKHMPL.AimoTimeline:
			return DirectorWrapMode.Loop;
		case CFBHFDKHMPL.UltraSkillTimeline:
		case CFBHFDKHMPL.PreUltraSkillTimeline:
			return DirectorWrapMode.None;
		default:
			return DirectorWrapMode.Hold;
		}
	}

	private static string HEICBGIEMLO(uint GLMHFKJLMDP, CFBHFDKHMPL PAPJDGEPNMB)
	{
		OOEDOMCFFAM oOEDOMCFFAM = RuntimeCharacterTimelineTestActorManager.NHKEPGJFGMD(GLMHFKJLMDP);
		if (oOEDOMCFFAM == null)
		{
			return null;
		}
		if (PAPJDGEPNMB == CFBHFDKHMPL.DormTimeline)
		{
			if (oOEDOMCFFAM.FLDHOOJKOOH == 2)
			{
				return oOEDOMCFFAM.NCLOICABMBP;
			}
			return FFHMEDHDOCG.BPEHGDCOJGL(oOEDOMCFFAM.KLDKNABOGDF) + "Dorm";
		}
		return oOEDOMCFFAM.HACANAMJBIG;
	}

	private static Sprite GGJEDONJMFJ(HPFJCIFGOAF NKOPOFFBDOO)
	{
		if (NKOPOFFBDOO.CICBJAGANKJ == 0)
		{
			return null;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(NKOPOFFBDOO.CICBJAGANKJ);
		if (dataById == null)
		{
			return null;
		}
		return APCFNMEIDEM.JDOODAFMHIC((int)dataById.IHCHOJFOAAJ);
	}

	public bool FJCKNDEFDKB(uint GLMHFKJLMDP, uint EICKOKPLAJM, CFBHFDKHMPL PAPJDGEPNMB, string AIAFJJENNMK, string EEOJANDGDGI)
	{
		NIJCKENBIHJ();
		if (string.IsNullOrEmpty(AIAFJJENNMK))
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 资产路径为空（type={PAPJDGEPNMB}）");
			return false;
		}
		if (string.IsNullOrEmpty(EEOJANDGDGI))
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 取不到 characterName（type={PAPJDGEPNMB}, gunId={GLMHFKJLMDP}）");
			return false;
		}
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		GameObject gameObject = ((runtimeCharacterTimelineTestActorManager != null) ? runtimeCharacterTimelineTestActorManager.FJCKNDEFDKB(GLMHFKJLMDP, EICKOKPLAJM) : null);
		if (gameObject == null)
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 建不出模型，gunId={GLMHFKJLMDP}");
			return false;
		}
		string text = HEICBGIEMLO(GLMHFKJLMDP, PAPJDGEPNMB);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 取不到动画 code（type={PAPJDGEPNMB}, gunId={GLMHFKJLMDP}）");
			return false;
		}
		KJDNOBKAIBG = FPDGKFAJDAB(PAPJDGEPNMB, AIAFJJENNMK, EEOJANDGDGI, gameObject, GLMHFKJLMDP);
		if (KJDNOBKAIBG == null)
		{
			LoggerHelper.Error("[CharacterTestTimeline] ResSys 取不到 timeline：" + AIAFJJENNMK);
			return false;
		}
		KJDNOBKAIBG.transform.SetParent(RuntimeCharacterTimelineTestOriginManager.DAEJCPIIMEE(transform), worldPositionStays: false);
		BILNIAFOJML(KJDNOBKAIBG.transform);
		EPMGGJIIBHF = KJDNOBKAIBG.GetComponent<PlayableDirector>();
		if (EPMGGJIIBHF == null)
		{
			EPMGGJIIBHF = KJDNOBKAIBG.GetComponentInChildren<PlayableDirector>();
		}
		if (EPMGGJIIBHF == null)
		{
			LoggerHelper.Error("[CharacterTestTimeline] " + AIAFJJENNMK + " 上没有 PlayableDirector");
			NIJCKENBIHJ();
			return false;
		}
		IBMKKCFPMAA = EEOJANDGDGI;
		MOECLEOJEHG = text;
		DPHKIJKNJMH = PAPJDGEPNMB;
		PMADICHAJFF();
		if (PAPJDGEPNMB != CFBHFDKHMPL.InteractAnimClip)
		{
			IHLEMOBHMDM(gameObject);
			FEBFGMODJPK.BGELHLAHDAK(EPMGGJIIBHF, text, PAPJDGEPNMB, ELEFKMKHLJM);
			FEBFGMODJPK.MBAGHKDEMIK(EPMGGJIIBHF, gameObject);
			FEBFGMODJPK.MGKBIIJEBHN(EPMGGJIIBHF, gameObject);
		}
		MICLDABGNEL = true;
		EPMGGJIIBHF.Play();
		LoggerHelper.Info($"[CharacterTestTimeline] show {PAPJDGEPNMB} character={EEOJANDGDGI} asset={AIAFJJENNMK}");
		return true;
	}

	public void DGIFGLINIKG(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = RuntimeCharacterTimelineTestActorManager.IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestActorManager == null)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 没有模型管理器，换皮肤无从谈起");
			return;
		}
		runtimeCharacterTimelineTestActorManager.FENEIGCNMMP(GLMHFKJLMDP, JACONMNICNN);
		OPHNDCIONOJ.Clear();
		ECCKMPJJPII = null;
		DOANHJPDBJN = 0u;
		AHGGNDBKNKI(GLMHFKJLMDP);
		LoggerHelper.Info($"[CharacterTestTimeline] 换皮肤 → {JACONMNICNN}");
	}

	public void PADJHECFOCO()
	{
		MICLDABGNEL = true;
		if (EPMGGJIIBHF != null)
		{
			EPMGGJIIBHF.Play();
		}
	}

	private static string EAFDBBKJPPI(BEKIHEFNAOA KHCCKHAJNEM)
	{
		if (KHCCKHAJNEM.NHAMKOLJALB != null && !string.IsNullOrEmpty(KHCCKHAJNEM.NHAMKOLJALB.EFBNCCHMFCE))
		{
			return KHCCKHAJNEM.NHAMKOLJALB.EFBNCCHMFCE;
		}
		return $"部件 {KHCCKHAJNEM.IHCHOJFOAAJ}";
	}

	private static string FOOBNEKMGOP(Type PAPJDGEPNMB, object BJNGHCLFJAL, string CPHCEFHNNBM, BindingFlags BIHOOBHOMMJ)
	{
		FieldInfo field = PAPJDGEPNMB.GetField(CPHCEFHNNBM, BIHOOBHOMMJ);
		if (field == null)
		{
			return null;
		}
		return field.GetValue(BJNGHCLFJAL) as string;
	}

	private static string MIDOJLBLPCA(HPFJCIFGOAF NKOPOFFBDOO)
	{
		string text = null;
		if (NKOPOFFBDOO.LMCOACNPLMM != null)
		{
			foreach (uint item in NKOPOFFBDOO.LMCOACNPLMM)
			{
				CMHGNNOBABP dataById = LKPKEOCIFAI.BGIJKKNANEN.GetDataById(item, ignoreEmpty: true);
				if (dataById != null && !string.IsNullOrEmpty(dataById.OFPNKNNLKLM))
				{
					text = dataById.OFPNKNNLKLM;
					break;
				}
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			text = NKOPOFFBDOO.NLAPNGKEJNJ.ToString();
		}
		if (NKOPOFFBDOO.BGCNNINBNOJ != 1)
		{
			return text;
		}
		return text + " (默认)";
	}

	public void FANBMNGPLKC()
	{
		MICLDABGNEL = false;
		if (EPMGGJIIBHF != null)
		{
			EPMGGJIIBHF.Pause();
		}
	}

	public void JLJAFMHDDHE(uint GLMHFKJLMDP, uint GIGHFGPKOEH, uint DONIJOKCEHD)
	{
		OPHNDCIONOJ.set_Item(GIGHFGPKOEH, DONIJOKCEHD);
		AHGGNDBKNKI(GLMHFKJLMDP);
	}

	private void IHLEMOBHMDM(GameObject HLENOEFFOKD)
	{
		if (EPMGGJIIBHF == null || EPMGGJIIBHF.playableAsset == null)
		{
			return;
		}
		ModelLgpBehaviour modelLgpBehaviour = HLENOEFFOKD.GetComponent<ModelLgpBehaviour>();
		if (modelLgpBehaviour == null)
		{
			modelLgpBehaviour = HLENOEFFOKD.GetComponentInChildren<ModelLgpBehaviour>(includeInactive: true);
			if (modelLgpBehaviour != null)
			{
				LoggerHelper.Info("[CharacterTestTimeline] ModelLgpBehaviour 不在 " + HLENOEFFOKD.name + " 根节点上，用的子节点 " + modelLgpBehaviour.name);
			}
			else
			{
				LoggerHelper.Error("[CharacterTestTimeline] " + HLENOEFFOKD.name + " 上没有 ModelLgpBehaviour，特效轨没得绑");
			}
		}
		int num = 0;
		int num2 = 0;
		foreach (PlayableBinding output in EPMGGJIIBHF.playableAsset.outputs)
		{
			string text = output.streamName ?? string.Empty;
			if (text.Contains("Load Effect Track") || text.Contains("PlayerCostumeEffect") || text.Contains("BulletDropEffect") || output.outputTargetType == typeof(ModelLgpBehaviour))
			{
				if (!(modelLgpBehaviour == null))
				{
					EPMGGJIIBHF.SetGenericBinding(output.sourceObject, modelLgpBehaviour);
					num2++;
				}
			}
			else if (text.Contains("Character"))
			{
				EPMGGJIIBHF.SetGenericBinding(output.sourceObject, HLENOEFFOKD);
				num++;
			}
		}
		LoggerHelper.Info($"[CharacterTestTimeline] 绑定 Character 轨 {num} 条、特效轨 {num2} 条");
	}

	public List<NDGMGOPFKMM> AMEDBELIKIM(uint GLMHFKJLMDP)
	{
		List<NDGMGOPFKMM> list = new List<NDGMGOPFKMM>();
		try
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
			if (dataById == null || dataById.AAJCEDDLHAD == null)
			{
				return list;
			}
			foreach (uint item in dataById.AAJCEDDLHAD)
			{
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(item);
				if (dataById2 != null)
				{
					string text = ((dataById2.LOFOELMBDBM != null) ? dataById2.LOFOELMBDBM.EFBNCCHMFCE : null);
					list.Add(new NDGMGOPFKMM
					{
						LCGJGHODNLB = item,
						MJLOJFKOEED = (string.IsNullOrEmpty(text) ? $"皮肤 {item}" : $"{text}  #{item}"),
						GPCAEFFCAME = ((!string.IsNullOrEmpty(dataById2.CLPIBAHMDDP)) ? APCFNMEIDEM.ICELCMNAENC("Avatar_Head_" + dataById2.CLPIBAHMDDP) : null)
					});
				}
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 取人形皮肤清单失败：{arg}");
		}
		return list;
	}

	private static FieldInfo EBBLIKIEPJD(Type IFGGBELKNDP)
	{
		FieldInfo[] fields = IFGGBELKNDP.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		for (int i = 0; i < fields.Length; i++)
		{
			Type fieldType = fields[i].FieldType;
			if (fieldType.IsGenericType)
			{
				Type[] genericArguments = fieldType.GetGenericArguments();
				if (genericArguments.Length == 1 && !(genericArguments[0].GetField("MiscId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) == null))
				{
					return fields[i];
				}
			}
		}
		return null;
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
		BILNIAFOJML(transform);
	}

	public void HGDABOJMMMG(bool? IMBDBDFDNLH)
	{
		INIPEOFELHJ = IMBDBDFDNLH;
		PMADICHAJFF();
	}

	private static void CLFFMICPJNB(uint JCLIANGLPBP)
	{
		try
		{
			StcTableDataMap<OOEDOMCFFAM> stcTableDataMap = LKPKEOCIFAI.CJPJOENAHLN;
			if (stcTableDataMap == null)
			{
				return;
			}
			stcTableDataMap.ForcePreLoadAll();
			OOEDOMCFFAM dataById = stcTableDataMap.GetDataById(JCLIANGLPBP);
			if (dataById == null)
			{
				LoggerHelper.Info($"[CharacterTestTimeline] 衣服表里没有 {JCLIANGLPBP}");
				return;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < stcTableDataMap.Count; i++)
			{
				OOEDOMCFFAM oOEDOMCFFAM = stcTableDataMap[i];
				if (oOEDOMCFFAM != null && oOEDOMCFFAM.AHIMLLJCLLP == dataById.AHIMLLJCLLP && oOEDOMCFFAM.JAIEIHPFGKG != 0)
				{
					string text = ((oOEDOMCFFAM.LOFOELMBDBM != null) ? oOEDOMCFFAM.LOFOELMBDBM.EFBNCCHMFCE : null);
					list.Add(string.Format("{0}{1}", oOEDOMCFFAM.IHCHOJFOAAJ, string.IsNullOrEmpty(text) ? string.Empty : (" " + text)));
				}
			}
			LoggerHelper.Info($"[CharacterTestTimeline] 皮肤 {JCLIANGLPBP} 属于人形 {dataById.AHIMLLJCLLP}，is_replace_parts={dataById.JAIEIHPFGKG}；" + string.Format("该人形支持换部件的皮肤共 {0} 套：{1}", list.Count, (list.Count == 0) ? "（没有——这个人形就是没有皮肤配件）" : string.Join("、", list.ToArray())));
		}
		catch (Exception ex)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 扫可换部件皮肤失败：" + ex.Message);
		}
	}

	public void GJPDAFHJOCD(int GBIBGBLNKHN)
	{
		if (KJDNOBKAIBG == null)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 还没加载 timeline，杂项部件无从应用");
			return;
		}
		MiscellaneousPartsLoader component = KJDNOBKAIBG.GetComponent<MiscellaneousPartsLoader>();
		if (component == null)
		{
			LoggerHelper.Info("[CharacterTestTimeline] " + IBMKKCFPMAA + " 这条 timeline 上没有 MiscellaneousPartsLoader，杂项部件无从应用");
			return;
		}
		bool flag = false;
		if (GBIBGBLNKHN > 0 && component.JIDCKDNOFBM(GBIBGBLNKHN))
		{
			component.JJGCEIJEIPI(GBIBGBLNKHN);
			flag = true;
		}
		else if (GBIBGBLNKHN > 0)
		{
			LoggerHelper.Info($"[CharacterTestTimeline] 这条 timeline 没配 miscId={GBIBGBLNKHN}，只做了清空（先看 ContainsConfig 那份配置）");
		}
		flag |= EPMAEKABEAC(GBIBGBLNKHN);
		if (flag)
		{
			PlayableDirector component2 = KJDNOBKAIBG.GetComponent<PlayableDirector>();
			if (component2 != null)
			{
				component2.RebuildGraph();
			}
		}
		LoggerHelper.Info($"[CharacterTestTimeline] 杂项部件 miscId={GBIBGBLNKHN} 应用到 {IBMKKCFPMAA}（changed={flag}）");
	}

	private static List<FGDCLPMKHNC> DPPDFOIOGDB(MiscellaneousPartsLoader PKIDNMFEDKI)
	{
		if (PKIDNMFEDKI == null)
		{
			return null;
		}
		try
		{
			Type type = PKIDNMFEDKI.GetType();
			FieldInfo fieldInfo = type.GetField("partConfigs", BindingFlags.Instance | BindingFlags.NonPublic);
			if (fieldInfo == null)
			{
				fieldInfo = EBBLIKIEPJD(type);
				if (fieldInfo != null)
				{
					LoggerHelper.Info("[CharacterTestTimeline] partConfigs 没找到，按类型扫到字段 `" + fieldInfo.Name + "` 顶上");
				}
			}
			if (fieldInfo == null)
			{
				LoggerHelper.Info("[CharacterTestTimeline] 反射没找到杂项配置字段（改名 / 结构变了？），回退到全表");
				return null;
			}
			if (!(fieldInfo.GetValue(PKIDNMFEDKI) is IEnumerable enumerable))
			{
				return null;
			}
			List<FGDCLPMKHNC> list = new List<FGDCLPMKHNC>();
			foreach (object item in enumerable)
			{
				if (item == null)
				{
					continue;
				}
				Type type2 = item.GetType();
				FieldInfo field = type2.GetField("MiscId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
				if (!(field == null))
				{
					int num = Convert.ToInt32(field.GetValue(item));
					if (num > 0)
					{
						string text = IGPBIBMGEJM(type2, item, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
						list.Add(new FGDCLPMKHNC
						{
							ONFNOIMIPFP = num,
							MJLOJFKOEED = (string.IsNullOrEmpty(text) ? $"#{num}" : $"{text}  #{num}"),
							AMMPLFAJLPB = true
						});
					}
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 反射读 partConfigs 失败（" + ex.Message + "），回退到全表");
			return null;
		}
	}

	private static string IGPBIBMGEJM(Type GJGAFAIKJLF, object OHOBGIGFMNL, BindingFlags BIHOOBHOMMJ)
	{
		FieldInfo field = GJGAFAIKJLF.GetField("Entries", BIHOOBHOMMJ);
		if (field == null)
		{
			return null;
		}
		if (!(field.GetValue(OHOBGIGFMNL) is IEnumerable enumerable))
		{
			return null;
		}
		foreach (object item in enumerable)
		{
			if (item != null)
			{
				Type type = item.GetType();
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(FOOBNEKMGOP(type, item, "PrefabPath", BIHOOBHOMMJ));
				if (!string.IsNullOrEmpty(fileNameWithoutExtension))
				{
					return fileNameWithoutExtension;
				}
				fileNameWithoutExtension = Path.GetFileNameWithoutExtension(FOOBNEKMGOP(type, item, "AnimationPath", BIHOOBHOMMJ));
				if (!string.IsNullOrEmpty(fileNameWithoutExtension))
				{
					return fileNameWithoutExtension;
				}
			}
		}
		return null;
	}

	public uint IIKAEJBDDOB(uint GIGHFGPKOEH)
	{
		if (OPHNDCIONOJ.TryGetValue(GIGHFGPKOEH, out var value))
		{
			return value;
		}
		List<HIOLNBLNGHO> eCCKMPJJPII = ECCKMPJJPII;
		if (eCCKMPJJPII != null)
		{
			for (int i = 0; i < eCCKMPJJPII.Count; i++)
			{
				if (eCCKMPJJPII.get_Item(i).KEMMIJMOFMM == GIGHFGPKOEH)
				{
					return eCCKMPJJPII.get_Item(i).HNHBPJEEHON;
				}
			}
		}
		return 0u;
	}

	private bool EPMAEKABEAC(int GBIBGBLNKHN)
	{
		PlayableDirector component = KJDNOBKAIBG.GetComponent<PlayableDirector>();
		if (component == null || component.playableAsset == null)
		{
			return false;
		}
		bool result = false;
		List<int> list = new List<int>();
		foreach (PlayableBinding output in component.playableAsset.outputs)
		{
			TrackAsset trackAsset = output.sourceObject as TrackAsset;
			if (trackAsset == null)
			{
				continue;
			}
			foreach (TimelineClip clip in trackAsset.GetClips())
			{
				LoadMiscEffectClip loadMiscEffectClip = clip.asset as LoadMiscEffectClip;
				if (!(loadMiscEffectClip == null))
				{
					if (!list.Contains(loadMiscEffectClip.CurrentMiscId))
					{
						list.Add(loadMiscEffectClip.CurrentMiscId);
					}
					if (loadMiscEffectClip.CurrentMiscId != GBIBGBLNKHN)
					{
						loadMiscEffectClip.NHDGEAMENKG(GBIBGBLNKHN);
						result = true;
					}
				}
			}
		}
		if (list.Count > 0)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 这条 timeline 的 LoadMiscEffectClip 原 miscId：" + string.Join(",", list.ConvertAll((int v) => v.ToString()).ToArray()));
		}
		return result;
	}

	private void OnDestroy()
	{
		NIJCKENBIHJ();
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
	}

	private GameObject HPHLHIACADP(CFBHFDKHMPL PAPJDGEPNMB, string AIAFJJENNMK, uint GLMHFKJLMDP)
	{
		OOEDOMCFFAM oOEDOMCFFAM = RuntimeCharacterTimelineTestActorManager.NHKEPGJFGMD(GLMHFKJLMDP);
		if (oOEDOMCFFAM == null)
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 取不到默认皮肤，gunId={GLMHFKJLMDP}");
			return null;
		}
		bool jNICACFKOOD = PAPJDGEPNMB == CFBHFDKHMPL.PreUltraSkillTimeline;
		HAFCFMEDFKB fJOHFBDLKDH = new HAFCFMEDFKB
		{
			NLCJHAFHLMG = oOEDOMCFFAM.IHCHOJFOAAJ
		};
		string text = JIHMNDGPNMF.GBEENGDMMIA(fJOHFBDLKDH, jNICACFKOOD);
		if (!string.Equals(text, AIAFJJENNMK, StringComparison.Ordinal))
		{
			LoggerHelper.Info("[CharacterTestTimeline] 表推出 " + text + "，目录这条 " + AIAFJJENNMK + "，按表走");
		}
		GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.OBNCHEPPIOE(fJOHFBDLKDH, jNICACFKOOD);
		if (gameObject == null)
		{
			LoggerHelper.Error("[CharacterTestTimeline] 大招 timeline 取不到：" + text);
		}
		return gameObject;
	}

	private static string FHLIMNGNDKD(string AIAFJJENNMK, string DOBECFGDNCH)
	{
		if (string.IsNullOrEmpty(AIAFJJENNMK) || !AIAFJJENNMK.StartsWith(DOBECFGDNCH, StringComparison.Ordinal))
		{
			return null;
		}
		string text = AIAFJJENNMK.Substring(DOBECFGDNCH.Length);
		if (text.EndsWith(".prefab", StringComparison.Ordinal))
		{
			text = text.Substring(0, text.Length - ".prefab".Length);
		}
		return text;
	}

	public void GHMOHHJFBJC(uint GLMHFKJLMDP, string NLKBODBBEIM)
	{
		if (KJDNOBKAIBG == null)
		{
			LoggerHelper.Info("[CharacterTestTimeline] 还没加载 timeline，杂项部件无从应用");
			return;
		}
		if (!uint.TryParse(NLKBODBBEIM, out var result))
		{
			LoggerHelper.Info("[CharacterTestTimeline] 杂项部件ID 解析失败：" + NLKBODBBEIM);
			return;
		}
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(GLMHFKJLMDP);
		if (eOICOPLMKAL == null)
		{
			eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.JDDCMJIBDFD(GLMHFKJLMDP);
		}
		if (eOICOPLMKAL != null)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(eOICOPLMKAL.BOHJCMEPBHO);
			if (dataById != null)
			{
				BMMDFPOMILL.EAFKFOIONPD(KJDNOBKAIBG, dataById.IHCHOJFOAAJ, result);
				LoggerHelper.Info($"[CharacterTestTimeline] 杂项部件 {result} 应用到 {IBMKKCFPMAA}");
			}
		}
	}

	private GameObject NGCFGEHCPAH(string AIAFJJENNMK, GameObject HLENOEFFOKD)
	{
		AnimationClip animationClip = EMHGAMJHKME(AIAFJJENNMK);
		if (animationClip == null)
		{
			return null;
		}
		Animator componentInChildren = HLENOEFFOKD.GetComponentInChildren<Animator>();
		if (componentInChildren == null)
		{
			LoggerHelper.Error("[CharacterTestTimeline] 模型上没有 Animator，AnimationClip 没处绑");
			return null;
		}
		GameObject gameObject = new GameObject("AnimClipPreview");
		PlayableDirector playableDirector = gameObject.AddComponent<PlayableDirector>();
		playableDirector.playOnAwake = false;
		TimelineAsset timelineAsset = ScriptableObject.CreateInstance<TimelineAsset>();
		AnimationTrack animationTrack = timelineAsset.CreateTrack<AnimationTrack>("Character");
		TimelineClip timelineClip = animationTrack.CreateDefaultClip();
		timelineClip.duration = animationClip.length;
		((AnimationPlayableAsset)timelineClip.asset).clip = animationClip;
		playableDirector.playableAsset = timelineAsset;
		playableDirector.SetGenericBinding(animationTrack, componentInChildren);
		AHACLBIDPGA = timelineAsset;
		LoggerHelper.Info($"[CharacterTestTimeline] AnimClip={animationClip.name} 长度={animationClip.length:0.##}s");
		return gameObject;
	}

	public void FEOOCJGCIKJ(bool BNOPMGHLOHL)
	{
		MICLDABGNEL = BNOPMGHLOHL;
		if (!(EPMGGJIIBHF == null))
		{
			if (BNOPMGHLOHL)
			{
				EPMGGJIIBHF.Play();
			}
			else
			{
				EPMGGJIIBHF.Pause();
			}
		}
	}

	private GameObject FPDGKFAJDAB(CFBHFDKHMPL PAPJDGEPNMB, string AIAFJJENNMK, string EEOJANDGDGI, GameObject HLENOEFFOKD, uint GLMHFKJLMDP)
	{
		switch (PAPJDGEPNMB)
		{
		case CFBHFDKHMPL.InteractTimeline:
		case CFBHFDKHMPL.NonBattleTimeline:
			return Singleton<JIHMNDGPNMF>.Instance.JLBDBEKGABD(FHLIMNGNDKD(AIAFJJENNMK, "Assets/ConfigPrefab/Nonbattle_Timeline/Barrack_Timeline/"));
		case CFBHFDKHMPL.DormTimeline:
			return Singleton<JIHMNDGPNMF>.Instance.HCNPLIFFIEA(FHLIMNGNDKD(AIAFJJENNMK, "Assets/ConfigPrefab/Nonbattle_Timeline/Dorm_Timeline/"));
		case CFBHFDKHMPL.AimoTimeline:
			return Singleton<JIHMNDGPNMF>.Instance.PABFNFAAMEK(EEOJANDGDGI, Path.GetFileNameWithoutExtension(AIAFJJENNMK));
		case CFBHFDKHMPL.InteractAnimClip:
			return NGCFGEHCPAH(AIAFJJENNMK, HLENOEFFOKD);
		case CFBHFDKHMPL.UltraSkillTimeline:
		case CFBHFDKHMPL.PreUltraSkillTimeline:
			return HPHLHIACADP(PAPJDGEPNMB, AIAFJJENNMK, GLMHFKJLMDP);
		default:
			LoggerHelper.Error($"[CharacterTestTimeline] {PAPJDGEPNMB} 的加载入口还没接，先留空");
			return null;
		}
	}

	public List<HIOLNBLNGHO> PBDKONFCJEO(uint JCLIANGLPBP)
	{
		if (ECCKMPJJPII != null && DOANHJPDBJN == JCLIANGLPBP)
		{
			return ECCKMPJJPII;
		}
		DOANHJPDBJN = JCLIANGLPBP;
		ECCKMPJJPII = new List<HIOLNBLNGHO>();
		try
		{
			EHNKCJFKNHE dataById = LKPKEOCIFAI.GDBEAAGJCAJ.GetDataById(JCLIANGLPBP);
			if (dataById == null || dataById.LGEEEPBGCFA == null)
			{
				return ECCKMPJJPII;
			}
			foreach (uint item in dataById.LGEEEPBGCFA)
			{
				BEKIHEFNAOA dataById2 = LKPKEOCIFAI.DCCJMOKCKND.GetDataById(item, ignoreEmpty: true);
				if (dataById2 == null || dataById2.IHGOFJFEELA == null)
				{
					continue;
				}
				HIOLNBLNGHO hIOLNBLNGHO = new HIOLNBLNGHO
				{
					KEMMIJMOFMM = item,
					HEAKDELLBPK = EAFDBBKJPPI(dataById2)
				};
				foreach (uint item2 in dataById2.IHGOFJFEELA)
				{
					HPFJCIFGOAF dataById3 = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(item2, ignoreEmpty: true);
					if (dataById3 != null)
					{
						if (dataById3.BGCNNINBNOJ == 1)
						{
							hIOLNBLNGHO.HNHBPJEEHON = item2;
						}
						if (dataById3.HPCJHAGGGNI == 0)
						{
							hIOLNBLNGHO.NNJELAHPNIH.Add(new MKOOLENMJEK
							{
								NIGNAOPNOIE = item2,
								MJLOJFKOEED = MIDOJLBLPCA(dataById3),
								GPCAEFFCAME = GGJEDONJMFJ(dataById3)
							});
						}
					}
				}
				if (hIOLNBLNGHO.NNJELAHPNIH.Count != 0)
				{
					ECCKMPJJPII.Add(hIOLNBLNGHO);
				}
			}
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[CharacterTestTimeline] 取皮肤配件表失败：{arg}");
		}
		LoggerHelper.Info($"[CharacterTestTimeline] 皮肤 {JCLIANGLPBP} 的部件类别 {ECCKMPJJPII.Count} 类");
		if (ECCKMPJJPII.Count == 0)
		{
			CLFFMICPJNB(JCLIANGLPBP);
		}
		return ECCKMPJJPII;
	}

	public static void BILNIAFOJML(Transform IEELGIJIDAL)
	{
		if (!(IEELGIJIDAL == null))
		{
			IEELGIJIDAL.localPosition = Vector3.zero;
			IEELGIJIDAL.localRotation = Quaternion.identity;
		}
	}
}
