using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.Timeline;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GKKOCPAFCKM : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class INIOCEJEDFD
	{
		public bool MLLNOBKOFHD;

		public INIOCEJEDFD()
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

	private enum NHJBMMFNJOL
	{
		Idle,
		LongIdle,
		HappyStartEnd,
		HappyLoop
	}

	[CompilerGenerated]
	private sealed class MLMIBGOOKHI
	{
		public GKKOCPAFCKM _003C_003E4__this;

		public EOICOPLMKAL gunCmdData;

		public GPDCPOHFKPD o;

		internal void KANJEJMILBK(object callback)
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
			_003C_003E4__this.AGKEKGMAPCA(gunCmdData);
			_003C_003E4__this.BDMJNEDNEBM(o.LLJMDMEOLKJ);
		}

		public MLMIBGOOKHI()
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

	private INIOCEJEDFD PMPAIBDPJIO;

	public uint IFGCLKNILOB;

	public static string DPMFMNAJCAH = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/DailyBuff/{0}.prefab";

	public static string AFDMBIDHIII = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_scene/{0}.prefab";

	public static string BAKPOHPPIMM = "Assets/ArtsResource/Scene/InteractItem/Aimo_room/Replacement/Materials/{0}.mat";

	private const string AIMAJCNPJJC = "UIRes/Atlas/Lobby/Buff/{0}";

	private DIMFGJPIBCM HLCFNAKMLKF;

	private bool KPIIBPNOJAO;

	private bool ICFAHDKFIFG;

	private GameObject ILNMBLPKAJM;

	private GameObject MBDDHAANEFH;

	private Dictionary<uint, DIMFGJPIBCM> JOIFMIDIKBK = new Dictionary<uint, DIMFGJPIBCM>();

	private LMHDAELCOLA GDPPECEHBMN;

	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private bool MLCHHCIHEHC;

	private LuaBindingNew EBPOFLJGDIC;

	private Text OMMBMAJFKKG;

	private Text PFMDCPNBHGC;

	private Button AKFJEOKOAJA;

	private GFButton OBMMDOBMIOD;

	private Button JJAEMBMHNPE;

	private Button CDNEIIBEJKE;

	private Button PPNBOHPCCAA;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private RectTransform IJJFFJNHIJO;

	private ScrollListChild OKIBLGDAMAJ;

	private ScrollListChild JKGDHKAEBEM;

	private Image GDMHFAMJHKP;

	private RectTransform MFCIHCDJOAA;

	private ScrollListChild BPMHELLEJBC;

	private RectTransform LNHNILCGBDH;

	private RectTransform GDOPHAOAIAL;

	private RectTransform LFFAGCJAPAO;

	private Text EDMEAFDNLGA;

	private ScrollListChild HEHBAIOONEI;

	private GFButton DGGBDAEHOKD;

	private Animator KNLOEPNJDIK;

	private RectTransform OCHMCIIPGBK;

	private GameObject PBDKLOGAKMD;

	private Volume MJOAENIOJFG;

	private DepthOfField NMDLEDMEEMD;

	private GameObject CJNIBMDGFFP;

	private string NKAFKBIKOHD = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_touch/lobby_coffee_camera.prefab";

	private GameObject KHEOLCLNOAL;

	private readonly string GIFCBPJGECN = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/CookBuff/Lobby_CaffeBuff.prefab";

	private readonly string JAHMMDFJDKO = "Assets/ConfigPrefab/Nonbattle_Timeline/Lobby_Timeline/CookBuff/Lobby_CaffeBuffEnter.prefab";

	private PlayableDirector JHDEHPFCAOK;

	private GameObject DNGNDOMECLN;

	private PlayableDirector KNPGBEBCLGF;

	private GameObject FNCDHOLBGOH;

	private GPDCPOHFKPD BMKGOAOMBFG;

	private readonly Vector3 LEBFLFAPPAA = new Vector3(-35.826f, 18.8491f, -59.964f);

	private readonly Vector3 MKCMOPBHFIP = new Vector3(-35.826f, 18.75f, -59.964f);

	private readonly Vector3 AMMJFKBIMLK = new Vector3(-35.826f, 18.7f, -59.964f);

	private readonly Vector3 KMOEOFEBOJP = new Vector3(-35.826f, 18.66f, -59.964f);

	private static readonly int EKPALGJNNIE = Animator.StringToHash("FadeIn");

	private string CLFLEMODDJA = "CharacterIdle";

	private string GEFHMKHDKEK = "CharacterEnter";

	private string DBBFIKAEJKM = "CharacterLongIdle";

	private string BDOMEBIDFKG = "CharacterHappy";

	private string OGEEMLDMACE = "CharacterHappyLoop";

	private static uint COEKDGKIKHA = 99992000u;

	private readonly string EHLCOBOCBAN = "Lobby_{0}_Idle_0_Loop";

	private uint FLPKJPNDMDB
	{
		get
		{
			if (Singleton<ELCLECKEIGP>.Instance.NIHEDHBBFOA == 0)
			{
				return 1u;
			}
			return Singleton<ELCLECKEIGP>.Instance.NIHEDHBBFOA;
		}
	}

	public DepthOfField CNJOFLLGABE
	{
		get
		{
			if (NMDLEDMEEMD == null)
			{
				if (MJOAENIOJFG == null)
				{
					PBDKLOGAKMD = GameObject.Find("_LightSetting/_PostEffect");
					if (PBDKLOGAKMD == null)
					{
						return null;
					}
					MJOAENIOJFG = PBDKLOGAKMD.GetComponent<Volume>();
					if (MJOAENIOJFG == null)
					{
						return null;
					}
				}
				VolumeProfile profile = MJOAENIOJFG.profile;
				if (!profile.TryGet<DepthOfField>(out NMDLEDMEEMD))
				{
					NMDLEDMEEMD = profile.Add<DepthOfField>();
				}
			}
			return NMDLEDMEEMD;
		}
	}

	private void HBACGGGLJHI()
	{
		NLHEFBAELJH.ABKMCKCGHPF(() =>
		{
			KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
			KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(40044, OJMOIPJBCCA: true, CIMKLHIOGBO: true);
		});
		OBMMDOBMIOD.ABKMCKCGHPF(NLCGDGMKMIG);
		JJAEMBMHNPE.ABKMCKCGHPF(MKCOGHHFMNJ);
		AKFJEOKOAJA.ABKMCKCGHPF(AKEIPKAKAAD);
		CDNEIIBEJKE.ABKMCKCGHPF(OKGOLEKAIIP);
		PPNBOHPCCAA.ABKMCKCGHPF(MKDOJBOKIPH);
		DGGBDAEHOKD.ABKMCKCGHPF(NOPIHDBNAJF);
	}

	private void FPDGKFAJDAB()
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(GIFCBPJGECN, AOAOLMJNPGJ);
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(JAHMMDFJDKO, FAGBHHJCIKI);
	}

	private void HMPNAMKNDFK()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCafeCompleteDialog, new KILLACJDFLF.LGGFCEPJGDE
		{
			JACLDJBGGFG = GDPPECEHBMN
		});
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<JBMPEAODOLC>();
	}

	private void NLCGDGMKMIG()
	{
		MCMNDPNFANL.PHJNGHMBJGM lCHDHKPOFMB = new MCMNDPNFANL.PHJNGHMBJGM
		{
			FKCKMFIFDGD = MCMNDPNFANL.MBPGKFOEANC.BuffLevelUp
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCafeBuffInfoDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private void BLECIKOCMLP(object BPNAMLNEDMJ)
	{
		KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
		KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			BFHJFJAJPAC();
		});
	}

	private void JPMHBHMCNGF(Transform OFMMBJAKPIN)
	{
		List<LMHDAELCOLA> nAMHIFFPFHK = Singleton<ELCLECKEIGP>.Instance.NAMHIFFPFHK;
		LuaBindingNew component = OFMMBJAKPIN.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(800729);
		ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		scrollListChild.PNIJEOPHBEE();
		foreach (LMHDAELCOLA item in nAMHIFFPFHK)
		{
			if (!JOIFMIDIKBK.TryGetValue(item.NFFKJPBFJEF, out var value))
			{
				value = new DIMFGJPIBCM(scrollListChild.JBJILGPFMHJ());
				JOIFMIDIKBK.Add(item.NFFKJPBFJEF, value);
				value.HFOOMHIHAEC(item, KKOMHDGELDF);
			}
			value.IIOABMACGMK.SetAsLastSibling();
			if (value.LMHDAELCOLA.NFFKJPBFJEF == IFGCLKNILOB)
			{
				HLCFNAKMLKF = value;
				KKOMHDGELDF(HLCFNAKMLKF);
			}
		}
	}

	private void GNHCHMBLKJA()
	{
		if (!(CNJOFLLGABE == null))
		{
			CNJOFLLGABE.active = true;
			CNJOFLLGABE.mode.overrideState = true;
			CNJOFLLGABE.mode.value = DepthOfFieldMode.Bokeh;
			CNJOFLLGABE.focusDistance.overrideState = true;
			CNJOFLLGABE.focusDistance.value = 1.1f;
			CNJOFLLGABE.focalLength.overrideState = true;
			CNJOFLLGABE.focalLength.value = 110f;
			CNJOFLLGABE.aperture.overrideState = true;
			CNJOFLLGABE.aperture.value = 32f;
		}
	}

	private void IGDPBHJEGFK()
	{
		if (!(CNJOFLLGABE == null))
		{
			CNJOFLLGABE.active = false;
		}
	}

	private void BDMJNEDNEBM(GameObject LLJMDMEOLKJ)
	{
		OEDINEKNEDO oEDINEKNEDO = Singleton<ELCLECKEIGP>.Instance.FMIDLLOIGAK(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		if (oEDINEKNEDO != null)
		{
			CGBMGEDJEOK.NKKGDLBIJJL((int)oEDINEKNEDO.LOLIDEKCGIB, LLJMDMEOLKJ);
		}
	}

	public unsafe static void MINEFPCCJGG()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(0.5f, () =>
		{
			Singleton<ELCLECKEIGP>.Instance.PMDAJNFLJKP((int o) =>
			{
				if (/*Error near IL_0005: Stack underflow*/ != /*Error near IL_0005: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(ushort*)(nint)/*Error near IL_0005: ldloca 34 (out-of-bounds)*/;
				/*Error near IL_0008: Unknown opcode: 0xEE*/;
			});
		});
	}

	public override void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
	{
		base.KOEBHNEGABE(CALAGKJPPDG, LCHDHKPOFMB, CEHPAIFMFEJ, HCBGDFJMKCK);
		KNLOEPNJDIK.SetTrigger(GGKJCGLJEKO);
		KNLOEPNJDIK.KJKHOEOBEPE(JLDANEKNAAH: true);
		LEEPIPFOIMN();
	}

	private void NOPIHDBNAJF()
	{
		Singleton<ELCLECKEIGP>.Instance.AJPOBLLAJHO(HLCFNAKMLKF.LMHDAELCOLA, (int BPHHALPPCME) =>
		{
			DGGBDAEHOKD.GetComponent<Animator>().SetBool(DKLDMOIJKBG, !HLCFNAKMLKF.LMHDAELCOLA.PMJDMEGEPDK);
			HLCFNAKMLKF.IDPAPNOBNPH();
		});
	}

	private void IFAOJOJJCFO()
	{
		uint num = BMKGOAOMBFG.LCGJGHODNLB;
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
		Animator component = BMKGOAOMBFG.PPJGFEAOAKE.GetComponent<Animator>();
		IBONCMGCFDM(component, CLFLEMODDJA, KNPGBEBCLGF, dataById.HACANAMJBIG);
		IJMCODNCNGP(CLFLEMODDJA, CDAAFPJNHEM: false, KNPGBEBCLGF);
		IJMCODNCNGP(DBBFIKAEJKM, CDAAFPJNHEM: true, KNPGBEBCLGF);
		IJMCODNCNGP(BDOMEBIDFKG, CDAAFPJNHEM: true, KNPGBEBCLGF);
		IJMCODNCNGP(OGEEMLDMACE, CDAAFPJNHEM: true, KNPGBEBCLGF);
		KNPGBEBCLGF.RebuildGraph();
		KNPGBEBCLGF.Play();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		IGDPBHJEGFK();
		HNENPLKLOCN();
		JOIFMIDIKBK.Clear();
		Object.Destroy(KHEOLCLNOAL);
		if (CJNIBMDGFFP != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CJNIBMDGFFP);
		}
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: true);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, FCJIGBHDPJO);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.MMPMNJPNLMI(PBGNLEHEPMN: false);
	}

	private void LODNKPAEEKB()
	{
		if (HLCFNAKMLKF != null)
		{
			LMHDAELCOLA lMHDAELCOLA = HLCFNAKMLKF.LMHDAELCOLA;
			MFCIHCDJOAA.KJKHOEOBEPE(lMHDAELCOLA.IDGJGFOCDPD && !lMHDAELCOLA.MKMCIDGAHED);
			JJAEMBMHNPE.transform.parent.KJKHOEOBEPE(!lMHDAELCOLA.IDGJGFOCDPD && !lMHDAELCOLA.MKMCIDGAHED);
			PPNBOHPCCAA.transform.parent.KJKHOEOBEPE(lMHDAELCOLA.MKMCIDGAHED && lMHDAELCOLA.CJDBGAAANPA);
			LFFAGCJAPAO.KJKHOEOBEPE(lMHDAELCOLA.MKMCIDGAHED && !lMHDAELCOLA.CJDBGAAANPA);
			CDNEIIBEJKE.transform.parent.KJKHOEOBEPE(!lMHDAELCOLA.CJDBGAAANPA && Singleton<ELCLECKEIGP>.Instance.HNAFFGBDBGK);
			GDOPHAOAIAL.KJKHOEOBEPE(!lMHDAELCOLA.CJDBGAAANPA && !Singleton<ELCLECKEIGP>.Instance.HNAFFGBDBGK);
			if (ICFAHDKFIFG)
			{
				GDOPHAOAIAL.KJKHOEOBEPE(JLDANEKNAAH: false);
				CDNEIIBEJKE.transform.parent.KJKHOEOBEPE(!lMHDAELCOLA.CJDBGAAANPA);
			}
			LNHNILCGBDH.KJKHOEOBEPE(lMHDAELCOLA.CJDBGAAANPA);
			Transform aAKDAINNPBB = PPNBOHPCCAA.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_RedPoint");
			if (lMHDAELCOLA.MKMCIDGAHED && lMHDAELCOLA.CJDBGAAANPA)
			{
				uint hKFDNEOLLAE = lMHDAELCOLA.HKFDNEOLLAE;
				uint cBHMMBFJCDA = lMHDAELCOLA.CBHMMBFJCDA;
				int num = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(hKFDNEOLLAE, 0L);
				aAKDAINNPBB.KJKHOEOBEPE(cBHMMBFJCDA <= num);
			}
			else
			{
				aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		bool flag = Singleton<ELCLECKEIGP>.Instance.OHOIJMOCHMP;
		uint num2 = Singleton<KCCEOAPFOEH>.Instance.CBPPKGOOKKL;
		uint num3 = Singleton<ELCLECKEIGP>.Instance.NIHEDHBBFOA;
		if (!flag)
		{
			uint num4 = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(num3 + 1).OGCAPAPBEFE;
			IJJFFJNHIJO.KJKHOEOBEPE(num2 >= num4);
			AKFJEOKOAJA.transform.parent.KJKHOEOBEPE(num2 < num4);
			OBMMDOBMIOD.transform.parent.KJKHOEOBEPE(num2 >= num4);
		}
		else
		{
			IJJFFJNHIJO.KJKHOEOBEPE(JLDANEKNAAH: false);
			AKFJEOKOAJA.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			OBMMDOBMIOD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		LEEPIPFOIMN();
	}

	public static GameObject EHGNCCBMMME(LMHDAELCOLA JACLDJBGGFG, Transform NMMILDIJDLE, out GameObject OKJOFAHIAKN)
	{
		string lJOKKHADJFE = string.Format(DPMFMNAJCAH, JACLDJBGGFG.MAJJBIDGNCH);
		GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE, NMMILDIJDLE);
		if (gameObject != null)
		{
			string lJOKKHADJFE2 = string.Format(BAKPOHPPIMM, JACLDJBGGFG.FODLHMGCBFK);
			Material material = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<Material>(lJOKKHADJFE2);
			if ((bool)material)
			{
				Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].material = material;
				}
			}
			string lJOKKHADJFE3 = string.Format(AFDMBIDHIII, JACLDJBGGFG.JLJBOIJEHOF);
			Transform nMMILDIJDLE = gameObject.GetComponentsInChildren<Transform>().FirstOrDefault((Transform t) => t.name == "Cup")?.gameObject.transform;
			GameObject gameObject2 = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(lJOKKHADJFE3, nMMILDIJDLE, DEOFNMNBAKN: true);
			if ((bool)gameObject2)
			{
				gameObject2.KJKHOEOBEPE(JLDANEKNAAH: true);
				gameObject2.transform.localPosition = Vector3.zero;
				gameObject2.transform.localRotation = Quaternion.identity;
				gameObject2.transform.localScale = Vector3.one;
				OKJOFAHIAKN = gameObject2;
			}
			else
			{
				OKJOFAHIAKN = new GameObject();
			}
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			gameObject.name = "Cafe";
			if (JACLDJBGGFG.MAJJBIDGNCH.Contains("Drink"))
			{
				Vector3 position = new Vector3(-0.627f, 1.7f, -3.47f);
				gameObject.transform.position = position;
			}
			else
			{
				Vector3 position2 = new Vector3(-0.645f, 1.7f, -3.51f);
				gameObject.transform.position = position2;
			}
			return gameObject;
		}
		ICGIBJMKKJL.HCACLDKOOCC("没有找到杯子资源{0}", JACLDJBGGFG.MAJJBIDGNCH);
		OKJOFAHIAKN = new GameObject();
		return new GameObject();
	}

	private void KKOMHDGELDF(DIMFGJPIBCM OIAPNLFMIFI)
	{
		HLCFNAKMLKF?.EBHBPDBLFNE(GFDABLKFBKG: false);
		HLCFNAKMLKF = OIAPNLFMIFI;
		IFGCLKNILOB = HLCFNAKMLKF.LMHDAELCOLA.NFFKJPBFJEF;
		OIAPNLFMIFI.EBHBPDBLFNE(GFDABLKFBKG: true);
		LHAHLHPAFPK(OIAPNLFMIFI);
		LODNKPAEEKB();
		DGGBDAEHOKD.KJKHOEOBEPE(!OIAPNLFMIFI.LMHDAELCOLA.CJDBGAAANPA);
		OCHMCIIPGBK.KJKHOEOBEPE(!OIAPNLFMIFI.LMHDAELCOLA.CJDBGAAANPA);
		DGGBDAEHOKD.GetComponent<Animator>().SetBool(DKLDMOIJKBG, !OIAPNLFMIFI.LMHDAELCOLA.PMJDMEGEPDK);
	}

	private void AKEIPKAKAAD()
	{
		MCMNDPNFANL.PHJNGHMBJGM lCHDHKPOFMB = new MCMNDPNFANL.PHJNGHMBJGM
		{
			FKCKMFIFDGD = MCMNDPNFANL.MBPGKFOEANC.BuffEffect
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UILobbyCafeBuffInfoDialog, lCHDHKPOFMB);
	}

	private void IHLDELEEGNP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		INLAKKOIMAP iNLAKKOIMAP = (INLAKKOIMAP)DKMPBDOFJNA.NGKDJOAJPGD;
		if (iNLAKKOIMAP == null || !(iNLAKKOIMAP.FOPAOAMGKIC == "CafeBuff"))
		{
			return;
		}
		HNENPLKLOCN();
		foreach (int item in iNLAKKOIMAP.CDNHHGCEBPD)
		{
			Singleton<ELCLECKEIGP>.Instance.NLBKFMGNEHK(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD, (uint)(item + 1));
		}
		BMKGOAOMBFG.PPJGFEAOAKE.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ILNMBLPKAJM);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(MBDDHAANEFH);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: true);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.AEFKHIBNIHM.OBOONDNMPED<HDOBCHJAKAO>();
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: true);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CJNIBMDGFFP);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
		IGDPBHJEGFK();
		MLCHHCIHEHC = true;
	}

	[CompilerGenerated]
	private void CKJKAKCKKPD(int BPHHALPPCME)
	{
		DGGBDAEHOKD.GetComponent<Animator>().SetBool(DKLDMOIJKBG, !HLCFNAKMLKF.LMHDAELCOLA.PMJDMEGEPDK);
		HLCFNAKMLKF.IDPAPNOBNPH();
	}

	private void GIHGGCIHBLK()
	{
		GFAnimationEvent component = KNLOEPNJDIK.GetComponent<GFAnimationEvent>();
		if (component != null)
		{
			component.PlayCommonAudio(1020030);
		}
	}

	private void LEEPIPFOIMN()
	{
		foreach (LMHDAELCOLA item in Singleton<ELCLECKEIGP>.Instance.HFGCHFIAHLA)
		{
			if (JOIFMIDIKBK.TryGetValue(item.NFFKJPBFJEF, out var value))
			{
				value.IIOABMACGMK.SetAsLastSibling();
				value.HFOOMHIHAEC(item, KKOMHDGELDF);
			}
		}
		foreach (LMHDAELCOLA item2 in Singleton<ELCLECKEIGP>.Instance.NAMHIFFPFHK)
		{
			if (JOIFMIDIKBK.TryGetValue(item2.NFFKJPBFJEF, out var value2))
			{
				value2.IIOABMACGMK.SetAsLastSibling();
				value2.HFOOMHIHAEC(item2, KKOMHDGELDF);
			}
		}
		if (HLCFNAKMLKF != null)
		{
			KKOMHDGELDF(HLCFNAKMLKF);
		}
	}

	private void OKGOLEKAIIP()
	{
		string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(800738), HLCFNAKMLKF.LMHDAELCOLA.OCOOAOBGNGM, 1);
		MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, (object BPNAMLNEDMJ) =>
		{
			KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
			KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				BFHJFJAJPAC();
			});
		});
	}

	private void FAGBHHJCIKI(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		DNGNDOMECLN = (GameObject)BPHHALPPCME;
		JHDEHPFCAOK = DNGNDOMECLN.GetComponent<PlayableDirector>();
		PDNJDHNIIGA();
	}

	private unsafe void MKCOGHHFMNJ()
	{
		_ = *(byte*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (KPIIBPNOJAO)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.DMEFFBKPJNO(KGLHBNLBMMA: false);
		}
		KPIIBPNOJAO = false;
	}

	private void AEDIJPONENF(BIMHIAPDNGO OCOBNKEAJOB)
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		for (int i = 0; i < LKPKEOCIFAI.IHMIGPPBMCB.HAPMJEDONAC.Count; i++)
		{
			if (i == HLCFNAKMLKF.LMHDAELCOLA.BLKGLLMPNKO)
			{
				list.Add(LKPKEOCIFAI.IHMIGPPBMCB.HAPMJEDONAC[i]);
			}
			else
			{
				list2.Add(LKPKEOCIFAI.IHMIGPPBMCB.HAPMJEDONAC[i]);
			}
		}
		OCOBNKEAJOB.ADFJFDHHEMA(list, list2);
	}

	[CompilerGenerated]
	private void HPDGEEFMCLP(int BPHHALPPCME)
	{
		DLODMMBEMDK(NGADOECMJMP: true);
		if (BPHHALPPCME == -1000001)
		{
			HMPNAMKNDFK();
		}
	}

	private unsafe void MKDOJBOKIPH()
	{
		_ = *(byte*)(nint)/*Error near IL_0001: Stack underflow*/;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void PDNJDHNIIGA()
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.FJAPGKIPHLB(BMBAMAFMGMP.Caffe, Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD, KHEOLCLNOAL.transform, 0u, EBJJJMIADAP: NILFJEBFDDF, OPADFCOKLIM: HJFMEKNFHOF(), LLKOLAIIBDB: default, FGGOFDJBDKM: COEKDGKIKHA, IBGDHGAEIGC: false, OGDLOCNGFKM: true, GLMELCHINHI: 0u, FHGMPJGHKJF: null, IICBFEDAKPH: false, OMMCDCHEIBA: false, BDLNFNCOEOI: false, CPAOMMBKNGN: MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.ACOJLKFKNIB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		PMPAIBDPJIO = (INIOCEJEDFD)MMCIMBBDCPD.CEGOMBCLFEM;
		if (PMPAIBDPJIO != null)
		{
			ICFAHDKFIFG = PMPAIBDPJIO.MLLNOBKOFHD;
		}
		CABFAEFNFJI();
		PFHBGIGJKNO();
		HBACGGGLJHI();
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEnd, IHLDELEEGNP);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DStart, LLHJIAMAHKO);
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, FCJIGBHDPJO);
		FPDGKFAJDAB();
		KPIIBPNOJAO = true;
		MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: true);
		GNHCHMBLKJA();
		DHNOLMEFLKO();
		KHEOLCLNOAL = new GameObject();
		KHEOLCLNOAL.layer = DHEOCPONLHG.PPOMFPJJPFJ("Friend");
		KNLOEPNJDIK.KJKHOEOBEPE(JLDANEKNAAH: false);
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: false);
	}

	public static void GJMKAIIMBJG(uint HJIEKEMOAPE, KeyValuePair<uint, uint> AGIAEBKPEIM, KeyValuePair<uint, uint> PCCIBGMCJEE, Text GJDBJAFAMKH, Text JFHDDHGKOJI, Text KAKMILJGLMD, Image HJANMMINPGN)
	{
		string format = HOMJKCMHFCE.OEFJKLGKDEC(800747);
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(AGIAEBKPEIM.Key);
		HJANMMINPGN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(AGIAEBKPEIM.Key));
		GJDBJAFAMKH.text = string.Format(format, dataById.LOFOELMBDBM.EFBNCCHMFCE);
		string format2 = HOMJKCMHFCE.OEFJKLGKDEC(800748);
		JFHDDHGKOJI.text = string.Format(format2, AGIAEBKPEIM.Value, HJIEKEMOAPE);
		KAKMILJGLMD.text = string.Format(format2, PCCIBGMCJEE.Value, HJIEKEMOAPE);
	}

	private void NILFJEBFDDF(GPDCPOHFKPD BPHHALPPCME)
	{
		MLMIBGOOKHI CS_0024_003C_003E8__locals12 = new MLMIBGOOKHI();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.o = BPHHALPPCME;
		CS_0024_003C_003E8__locals12.gunCmdData = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		if (CS_0024_003C_003E8__locals12.gunCmdData == null)
		{
			CS_0024_003C_003E8__locals12.gunCmdData = new EOICOPLMKAL();
			CS_0024_003C_003E8__locals12.gunCmdData.BLOJHAHFPEI(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.8f, (object callback) =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.2f);
			CS_0024_003C_003E8__locals12._003C_003E4__this.AGKEKGMAPCA(CS_0024_003C_003E8__locals12.gunCmdData);
			CS_0024_003C_003E8__locals12._003C_003E4__this.BDMJNEDNEBM(CS_0024_003C_003E8__locals12.o.LLJMDMEOLKJ);
		});
		BMKGOAOMBFG = CS_0024_003C_003E8__locals12.o;
		KBJKNDFOAPD(CS_0024_003C_003E8__locals12.gunCmdData);
	}

	private void LLHJIAMAHKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.AGHPPJKMKIN(HAMJCPFIONN: false);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object BPHHALPPCME) =>
		{
			IFAOJOJJCFO();
		});
	}

	private void FCJIGBHDPJO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!MLCHHCIHEHC)
		{
			return;
		}
		MLCHHCIHEHC = false;
		if (ICFAHDKFIFG)
		{
			HMPNAMKNDFK();
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		Singleton<ELCLECKEIGP>.Instance.GBEEEOABEFH(HLCFNAKMLKF.LMHDAELCOLA.NFFKJPBFJEF, (int BPHHALPPCME) =>
		{
			DLODMMBEMDK(NGADOECMJMP: true);
			if (BPHHALPPCME == -1000001)
			{
				HMPNAMKNDFK();
			}
		});
	}

	private void KBJKNDFOAPD(EOICOPLMKAL HFFBNOLPGEK)
	{
		uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
		CLHFHGJABNF dataById2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN);
		OOEDOMCFFAM dataById3 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BMKGOAOMBFG.LCGJGHODNLB);
		OEDINEKNEDO oEDINEKNEDO = Singleton<ELCLECKEIGP>.Instance.FMIDLLOIGAK(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		Animator component = BMKGOAOMBFG.PPJGFEAOAKE.GetComponent<Animator>();
		IJMCODNCNGP(CLFLEMODDJA, CDAAFPJNHEM: true, KNPGBEBCLGF);
		IJMCODNCNGP(DBBFIKAEJKM, CDAAFPJNHEM: true, KNPGBEBCLGF);
		IJMCODNCNGP(BDOMEBIDFKG, CDAAFPJNHEM: true, KNPGBEBCLGF);
		IJMCODNCNGP(OGEEMLDMACE, CDAAFPJNHEM: true, KNPGBEBCLGF);
		switch ((NHJBMMFNJOL)oEDINEKNEDO.EJIDHNJOCNN)
		{
		case NHJBMMFNJOL.Idle:
			IJMCODNCNGP(CLFLEMODDJA, CDAAFPJNHEM: false, KNPGBEBCLGF);
			IBONCMGCFDM(component, CLFLEMODDJA, KNPGBEBCLGF, dataById3.HACANAMJBIG);
			break;
		case NHJBMMFNJOL.LongIdle:
			IJMCODNCNGP(DBBFIKAEJKM, CDAAFPJNHEM: false, KNPGBEBCLGF);
			IBONCMGCFDM(component, DBBFIKAEJKM, KNPGBEBCLGF, dataById3.HACANAMJBIG);
			break;
		case NHJBMMFNJOL.HappyStartEnd:
			IJMCODNCNGP(BDOMEBIDFKG, CDAAFPJNHEM: false, KNPGBEBCLGF);
			IBONCMGCFDM(component, BDOMEBIDFKG, KNPGBEBCLGF, dataById3.HACANAMJBIG);
			break;
		case NHJBMMFNJOL.HappyLoop:
			IJMCODNCNGP(OGEEMLDMACE, CDAAFPJNHEM: false, KNPGBEBCLGF);
			IBONCMGCFDM(component, OGEEMLDMACE, KNPGBEBCLGF, dataById3.HACANAMJBIG);
			break;
		}
		if (dataById2.JMEMMDFNENH == 1)
		{
			BMKGOAOMBFG.PPJGFEAOAKE.position = LEBFLFAPPAA;
		}
		else if (dataById2.JMEMMDFNENH == 2)
		{
			BMKGOAOMBFG.PPJGFEAOAKE.position = MKCMOPBHFIP;
		}
		else if (dataById2.JMEMMDFNENH == 3)
		{
			BMKGOAOMBFG.PPJGFEAOAKE.position = AMMJFKBIMLK;
		}
		else
		{
			BMKGOAOMBFG.PPJGFEAOAKE.position = KMOEOFEBOJP;
		}
		BMKGOAOMBFG.PPJGFEAOAKE.localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f));
		BMKGOAOMBFG.FJCKNDEFDKB(KGLHBNLBMMA: true);
		string mCIGEDGMPKK = "Lobby_" + dataById3.HACANAMJBIG + "_Cafe_Enter";
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(dataById3.HACANAMJBIG, mCIGEDGMPKK);
		KNPGBEBCLGF.RebuildGraph();
		if (animationClip != null)
		{
			IBONCMGCFDM(component, GEFHMKHDKEK, JHDEHPFCAOK, dataById3.HACANAMJBIG, PBGNLEHEPMN: true);
			JHDEHPFCAOK.RebuildGraph();
			JHDEHPFCAOK.Play();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)JHDEHPFCAOK.duration, (object BPHHALPPCME) =>
			{
				if (JHDEHPFCAOK != null)
				{
					JHDEHPFCAOK.KJKHOEOBEPE(JLDANEKNAAH: false);
					JHDEHPFCAOK.Stop();
				}
				if (KNPGBEBCLGF != null)
				{
					KNPGBEBCLGF.Play();
				}
			});
		}
		else
		{
			KNPGBEBCLGF.Play();
		}
	}

	private void PFHBGIGJKNO()
	{
		IFGCLKNILOB = (Singleton<ELCLECKEIGP>.Instance.JHPDBPGDENA(out var NIANKGLFHDK) ? NIANKGLFHDK : Singleton<ELCLECKEIGP>.Instance.HFGCHFIAHLA.First().NFFKJPBFJEF);
		OKIBLGDAMAJ.PNIJEOPHBEE();
		ScrollListChild scrollListChild = OKIBLGDAMAJ.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		scrollListChild.PNIJEOPHBEE();
		MDPJDDEHFHL(scrollListChild.JBJILGPFMHJ());
		JPMHBHMCNGF(scrollListChild.JBJILGPFMHJ());
	}

	[CompilerGenerated]
	private void JOPKBFLAKBH(object BPHHALPPCME)
	{
		BFHJFJAJPAC();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		LEEPIPFOIMN();
		GIHGGCIHBLK();
	}

	private Vector3 HJFMEKNFHOF()
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		CLHFHGJABNF dataById2 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN);
		if (dataById2.JMEMMDFNENH == 1)
		{
			return LEBFLFAPPAA;
		}
		if (dataById2.JMEMMDFNENH == 2)
		{
			return MKCMOPBHFIP;
		}
		if (dataById2.JMEMMDFNENH == 3)
		{
			return AMMJFKBIMLK;
		}
		return KMOEOFEBOJP;
	}

	private void AGKEKGMAPCA(EOICOPLMKAL HFFBNOLPGEK)
	{
		OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(BMKGOAOMBFG.LCGJGHODNLB);
		string mCIGEDGMPKK = "Lobby_" + dataById.HACANAMJBIG + "_Cafe_Enter";
		AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(dataById.HACANAMJBIG, mCIGEDGMPKK);
		uint num = ((animationClip != null) ? LKPKEOCIFAI.IHMIGPPBMCB.IBPMPLBDEGF : 0u);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(animationClip);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)num / 1000f, (object JJKNCOLEFOO) =>
		{
			KNLOEPNJDIK.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNLOEPNJDIK.enabled = true;
			KNLOEPNJDIK.Rebind();
			KNLOEPNJDIK.SetTrigger(EKPALGJNNIE);
			if (HLCFNAKMLKF != null)
			{
				DGGBDAEHOKD.GetComponent<Animator>().SetBool(DKLDMOIJKBG, !HLCFNAKMLKF.LMHDAELCOLA.PMJDMEGEPDK);
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMMBMAJFKKG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameCafe");
		PFMDCPNBHGC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvCafe");
		AKFJEOKOAJA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BarDetail");
		OBMMDOBMIOD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BarLevelUp");
		JJAEMBMHNPE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCafeLvUp");
		CDNEIIBEJKE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCafeCreat");
		PPNBOHPCCAA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCafeUnLock");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		IJJFFJNHIJO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_BarLevelUpRedPoint");
		OKIBLGDAMAJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_CaffeList");
		JKGDHKAEBEM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Attribute");
		GDMHFAMJHKP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_CaffeIcon");
		MFCIHCDJOAA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CafeMaxLevel");
		BPMHELLEJBC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_BarAttribute");
		LNHNILCGBDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CafeLock");
		GDOPHAOAIAL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TodayNoCafe");
		LFFAGCJAPAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CafeHave");
		EDMEAFDNLGA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CafeDes");
		HEHBAIOONEI = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChildGrpCurrency");
		DGGBDAEHOKD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Focus");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OCHMCIIPGBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Focus");
	}

	[CompilerGenerated]
	private void MOPLEBDBIFE()
	{
		KNLOEPNJDIK.ResetTrigger(EKPALGJNNIE);
		KNLOEPNJDIK.SetTrigger(JFDGPGHLCKL);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(40044, OJMOIPJBCCA: true, CIMKLHIOGBO: true);
	}

	private void IBONCMGCFDM(Animator DPKKOIOBJKH, string OAKGPOKEIEF, PlayableDirector ACFBODIHAAH, string EEOJANDGDGI, bool PBGNLEHEPMN = false)
	{
		TimelineAsset timelineAsset = ACFBODIHAAH.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		foreach (AnimationTrack item in timelineAsset.GetOutputTracks().OfType<AnimationTrack>())
		{
			if (item.name != OAKGPOKEIEF)
			{
				continue;
			}
			ACFBODIHAAH.SetGenericBinding(item, DPKKOIOBJKH);
			if (EEOJANDGDGI == null)
			{
				continue;
			}
			double num = 0.0;
			foreach (TimelineClip clip in item.GetClips())
			{
				string displayName = clip.displayName;
				bool flag = displayName.Equals(EHLCOBOCBAN);
				string mCIGEDGMPKK = string.Format(displayName, EEOJANDGDGI);
				AnimationPlayableAsset animationPlayableAsset = (AnimationPlayableAsset)clip.asset;
				AnimationClip animationClip = Singleton<JIHMNDGPNMF>.Instance.DMGDHINPKAL(EEOJANDGDGI, mCIGEDGMPKK);
				if (animationClip != null)
				{
					animationPlayableAsset.ResetOffsets();
					animationPlayableAsset.matchTargetFields = MatchTargetFields.PositionX | MatchTargetFields.PositionY | MatchTargetFields.PositionZ | MatchTargetFields.RotationX | MatchTargetFields.RotationY | MatchTargetFields.RotationZ;
					animationPlayableAsset.clip = animationClip;
				}
				clip.start = num;
				if (!flag)
				{
					clip.duration = animationPlayableAsset.clip.length;
				}
				else if (PBGNLEHEPMN)
				{
					clip.duration = animationPlayableAsset.clip.length;
				}
				else if (num == 0.0)
				{
					clip.duration = animationPlayableAsset.clip.length * 2f;
				}
				else
				{
					clip.duration = animationPlayableAsset.clip.length * 3f;
				}
				num = clip.end - 0.20000000298023224;
			}
		}
	}

	private void HNENPLKLOCN()
	{
		if (FNCDHOLBGOH != null)
		{
			KNPGBEBCLGF.Stop();
			KNPGBEBCLGF.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FNCDHOLBGOH);
			FNCDHOLBGOH = null;
			JHDEHPFCAOK.Stop();
			JHDEHPFCAOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(DNGNDOMECLN);
			DNGNDOMECLN = null;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.JNCJOOKMONO(COEKDGKIKHA, BMKGOAOMBFG.GHOANJEJADK);
		}
	}

	private void LHAHLHPAFPK(DIMFGJPIBCM OIAPNLFMIFI)
	{
		KIKJDCOFFCL dataById = LKPKEOCIFAI.LKIOOPGAHFC.GetDataById(FLPKJPNDMDB);
		BPMHELLEJBC.PNIJEOPHBEE();
		new FMPMCGNJNPB(BPMHELLEJBC.JBJILGPFMHJ()).MPHJAACACAG(dataById.HJIEKEMOAPE, dataById.AGIAEBKPEIM.First());
		if (OIAPNLFMIFI.LMHDAELCOLA.MKMCIDGAHED)
		{
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(OIAPNLFMIFI.LMHDAELCOLA.OMPKIALFHKL);
			string format = HOMJKCMHFCE.OEFJKLGKDEC(800749);
			if (dataById2 != null)
			{
				string arg = dataById2.MOLMKCBPIAH.EFBNCCHMFCE;
				PFMDCPNBHGC.text = string.Format(format, arg);
			}
		}
		else
		{
			PFMDCPNBHGC.text = LKPKEOCIFAI.FJHELPGOLFH(55).NHIJNFCHPLL.EFBNCCHMFCE + OIAPNLFMIFI.LMHDAELCOLA.CBLHHMLLKCE;
		}
		EDMEAFDNLGA.text = OIAPNLFMIFI.LMHDAELCOLA.OLBGJPCAMCP;
		OMMBMAJFKKG.text = OIAPNLFMIFI.LMHDAELCOLA.OCOOAOBGNGM;
		GDMHFAMJHKP.NOKAKOLECDM(APCFNMEIDEM.CBCCOEEJCOB($"UIRes/Atlas/Lobby/Buff/{OIAPNLFMIFI.LMHDAELCOLA.JBIEBLGOLKF}"));
		JKGDHKAEBEM.PNIJEOPHBEE();
		new FMPMCGNJNPB(JKGDHKAEBEM.JBJILGPFMHJ()).BGHBFEPJFGG(OIAPNLFMIFI.LMHDAELCOLA);
	}

	[CompilerGenerated]
	private void CCOFIOKFAFI(object BPHHALPPCME)
	{
		IFAOJOJJCFO();
	}

	[CompilerGenerated]
	private void EFKJANOHIJF(object JJKNCOLEFOO)
	{
		KNLOEPNJDIK.KJKHOEOBEPE(JLDANEKNAAH: true);
		KNLOEPNJDIK.enabled = true;
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetTrigger(EKPALGJNNIE);
		if (HLCFNAKMLKF != null)
		{
			DGGBDAEHOKD.GetComponent<Animator>().SetBool(DKLDMOIJKBG, !HLCFNAKMLKF.LMHDAELCOLA.PMJDMEGEPDK);
		}
	}

	public GKKOCPAFCKM(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		NGHOELNANMG = true;
	}

	[CompilerGenerated]
	private void IIMDEIPJOLC()
	{
		CinemachineVirtualCamera componentInChildren = KNPGBEBCLGF.GetComponentInChildren<CinemachineVirtualCamera>();
		if (componentInChildren != null)
		{
			componentInChildren.enabled = false;
		}
	}

	private void DHNOLMEFLKO()
	{
		if (!(Camera.main == null))
		{
			Transform transform = Camera.main.transform.Find("MainCameraEffectRoot");
			if (transform != null)
			{
				CJNIBMDGFFP = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(NKAFKBIKOHD, transform);
			}
		}
	}

	private void AOAOLMJNPGJ(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		FNCDHOLBGOH = (GameObject)BPHHALPPCME;
		KNPGBEBCLGF = FNCDHOLBGOH.GetComponent<PlayableDirector>();
	}

	public static void GJMKAIIMBJG(uint HJIEKEMOAPE, KeyValuePair<uint, uint> AGIAEBKPEIM, Text JFHDDHGKOJI, Image HJANMMINPGN)
	{
		HJANMMINPGN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(AGIAEBKPEIM.Key));
		string format = HOMJKCMHFCE.OEFJKLGKDEC(800759);
		JFHDDHGKOJI.text = string.Format(format, HJIEKEMOAPE, AGIAEBKPEIM.Value);
	}

	private void BFHJFJAJPAC()
	{
		OEDINEKNEDO oEDINEKNEDO = Singleton<ELCLECKEIGP>.Instance.FMIDLLOIGAK(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD);
		if (oEDINEKNEDO != null)
		{
			uint num = oEDINEKNEDO.JOBKBDLDKJM;
			if (num != 0)
			{
				BIMHIAPDNGO bIMHIAPDNGO = new BIMHIAPDNGO(num);
				bIMHIAPDNGO.FOPAOAMGKIC = "CafeBuff";
				bIMHIAPDNGO.CFHGBHAACBC(new List<BIMHIAPDNGO.NKPEAEEOLKI>
				{
					new BIMHIAPDNGO.NKPEAEEOLKI(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD, BMKGOAOMBFG)
				});
				AEDIJPONENF(bIMHIAPDNGO);
				ILNMBLPKAJM = EHGNCCBMMME(HLCFNAKMLKF.LMHDAELCOLA, KHEOLCLNOAL.transform, out var OKJOFAHIAKN);
				MBDDHAANEFH = OKJOFAHIAKN;
				ILNMBLPKAJM.KJKHOEOBEPE(JLDANEKNAAH: true);
				if (Singleton<ELCLECKEIGP>.Instance.IBNDAPLPPCE.ContainsKey(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD))
				{
					bIMHIAPDNGO.MNIMGAGOEHJ(Singleton<ELCLECKEIGP>.Instance.IBNDAPLPPCE.get_Item(Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD));
				}
				if (PBDKLOGAKMD == null)
				{
					PBDKLOGAKMD = GameObject.Find("_LightSetting/_PostEffect");
				}
				bIMHIAPDNGO.GKAKGENMOGH(new List<BIMHIAPDNGO.GMIDAFLJADB>
				{
					new BIMHIAPDNGO.GMIDAFLJADB("CoffeeCup", ILNMBLPKAJM, EBJEDACDLJL: true),
					new BIMHIAPDNGO.GMIDAFLJADB("CoffeeVFX", OKJOFAHIAKN, EBJEDACDLJL: false),
					new BIMHIAPDNGO.GMIDAFLJADB("PostEffect", PBDKLOGAKMD, EBJEDACDLJL: false)
				});
				bool flag = HLCFNAKMLKF.LMHDAELCOLA.MKMCIDGAHED && HLCFNAKMLKF.LMHDAELCOLA.OMPKIALFHKL == Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD;
				bIMHIAPDNGO.MBKJGMGHPEE(flag ? 6u : 5u);
				bIMHIAPDNGO.AOGMLPPEDNC(() =>
				{
					CinemachineVirtualCamera componentInChildren = KNPGBEBCLGF.GetComponentInChildren<CinemachineVirtualCamera>();
					if (componentInChildren != null)
					{
						componentInChildren.enabled = false;
					}
				});
				AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
				MLLNNPOCEDM.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		GDPPECEHBMN = HLCFNAKMLKF.LMHDAELCOLA;
	}

	[CompilerGenerated]
	private void HJMDENEDEEK(object BPHHALPPCME)
	{
		if (JHDEHPFCAOK != null)
		{
			JHDEHPFCAOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			JHDEHPFCAOK.Stop();
		}
		if (KNPGBEBCLGF != null)
		{
			KNPGBEBCLGF.Play();
		}
	}

	private void MDPJDDEHFHL(Transform OFMMBJAKPIN)
	{
		List<LMHDAELCOLA> hFGCHFIAHLA = Singleton<ELCLECKEIGP>.Instance.HFGCHFIAHLA;
		LuaBindingNew component = OFMMBJAKPIN.GetComponent<LuaBindingNew>();
		component.GMBACJEEACH<Text>("mText_Name").text = HOMJKCMHFCE.OEFJKLGKDEC(800728);
		ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpItemList");
		scrollListChild.PNIJEOPHBEE();
		foreach (LMHDAELCOLA item in hFGCHFIAHLA)
		{
			if (!JOIFMIDIKBK.TryGetValue(item.NFFKJPBFJEF, out var value))
			{
				value = new DIMFGJPIBCM(scrollListChild.JBJILGPFMHJ());
				JOIFMIDIKBK.Add(item.NFFKJPBFJEF, value);
				value.HFOOMHIHAEC(item, KKOMHDGELDF);
			}
			value.IIOABMACGMK.transform.SetAsLastSibling();
			if (value.LMHDAELCOLA.NFFKJPBFJEF == IFGCLKNILOB)
			{
				HLCFNAKMLKF = value;
				KKOMHDGELDF(HLCFNAKMLKF);
			}
		}
	}

	private void IJMCODNCNGP(string JANFKIIFBHG, bool CDAAFPJNHEM, PlayableDirector ACFBODIHAAH)
	{
		TimelineAsset timelineAsset = ACFBODIHAAH.playableAsset as TimelineAsset;
		if (timelineAsset == null)
		{
			return;
		}
		foreach (TrackAsset rootTrack in timelineAsset.GetRootTracks())
		{
			if (rootTrack.name == JANFKIIFBHG)
			{
				rootTrack.muted = CDAAFPJNHEM;
			}
			foreach (TrackAsset childTrack in rootTrack.GetChildTracks())
			{
				if (childTrack.name == JANFKIIFBHG)
				{
					childTrack.muted = CDAAFPJNHEM;
				}
			}
		}
	}
}
