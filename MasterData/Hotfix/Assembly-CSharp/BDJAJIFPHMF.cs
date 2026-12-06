using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3DSystem;
using Cinemachine;
using CommonFrameWork;
using CriWare;
using DG.Tweening;
using DynamicWorld;
using GF2.Message;
using Lobby.World;
using Lobby.World.Cameras;
using LogEngine;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

public class BDJAJIFPHMF : NNKPNGPMLDC
{
	public struct KDMCIOMGICE
	{
		public UnityEngine.Object LDODPLIDHMB;
	}

	[CompilerGenerated]
	private sealed class EKDEHLCDEKC
	{
		public BDJAJIFPHMF _003C_003E4__this;

		public Action callback;

		public EKDEHLCDEKC()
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
	private sealed class CGCBHLNDKBI
	{
		public IMDMKIDNBDE door;

		public EKDEHLCDEKC CS_0024_003C_003E8__locals1;

		internal void PLCFBCMPCLH(GameObject doorGo)
		{
			if (doorGo != null)
			{
				CS_0024_003C_003E8__locals1._003C_003E4__this.MPPIFKLFJIM.Add(doorGo);
				doorGo.transform.SetParent(CS_0024_003C_003E8__locals1._003C_003E4__this.LIAKIONNBNJ.transform);
				doorGo.transform.position = door.FKJCIEMPALK;
				doorGo.transform.localEulerAngles = door.NNIBKKIJDIO;
				doorGo.gameObject.name += $"_{door.ONFNKGIOIAH}";
				doorGo.GGIKAPJFCNL<RegressSceneDoor>().ENGADFKMDHK();
			}
			CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI = CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI + 1;
			LoggerHelper.Info(string.Format("[Regress AVG] 门加载进度 {0}/{1} ({2})", CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI, CS_0024_003C_003E8__locals1._003C_003E4__this.GNECAONMOOF, (doorGo != null) ? "成功" : "失败"));
			if (CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI >= CS_0024_003C_003E8__locals1._003C_003E4__this.GNECAONMOOF)
			{
				CS_0024_003C_003E8__locals1.callback?.Invoke();
			}
		}

		public CGCBHLNDKBI()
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
	private sealed class FBMBLEGKIGM
	{
		public string path;

		internal void DNFJGMMCKGL(string _, UnityEngine.Object asset, object __)
		{
			LoggerHelper.Info("[Regress AVG] 房间 SubSceneData 预加载完成: " + path);
			if (OAGAIHHCNLB)
			{
				LoggerHelper.Info("[Regress AVG] 已超时，销毁房间");
				if (asset != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(asset);
				}
			}
			else
			{
				HHPPEODEABI++;
				PCLKPAIDJNN(Singleton<FBMILMFLJFI>.Instance?.FCEJBCNIDFE<BDJAJIFPHMF>());
			}
		}

		public FBMBLEGKIGM()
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
	private sealed class KNBOEAJPBGB
	{
		public BDJAJIFPHMF instance;

		internal void ACIOFCBMALF()
		{
			OAGAIHHCNLB = true;
			instance.MCNOPOMPJKO();
		}

		public KNBOEAJPBGB()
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
	private sealed class HGJINHFKLGJ
	{
		public BDJAJIFPHMF _003C_003E4__this;

		public Action callback;

		public Action _003C_003E9__0;

		internal void LKLHJPALPPI()
		{
			_003C_003E4__this.FDBMJGCLJFC--;
			if (_003C_003E4__this.FDBMJGCLJFC <= 0)
			{
				callback?.Invoke();
			}
		}

		public HGJINHFKLGJ()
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

	public const string GJFLABJGBLE = "Regress";

	[CompilerGenerated]
	private static bool BOJDINHONBE__BackingField;

	private static AJKNCHEJGEA DBEKNKDOBDJ;

	private bool ABBENELCIPH;

	private AJKNCHEJGEA LAJMIAEHMFJ;

	private GameObject MOFOKIHEAKP;

	public static uint NJEJKMFHLHO;

	private static KDMCIOMGICE? NPFOKPDOPPD;

	private GameObject BKDLKLDPAIJ;

	private BBBAAHIGCHN KALKOCPNEMK;

	private LobbyCameraNode KCIGGCJCDOG;

	private bool JFCDPHJDAMM;

	private RotationConstraint IBCOPGINJLI;

	[CompilerGenerated]
	private Camera CGIJCPNBKGK__BackingField;

	private int GNECAONMOOF;

	private int EJPHNGDIIEI;

	private GameObject LIAKIONNBNJ;

	private List<GameObject> MPPIFKLFJIM = new List<GameObject>();

	private const uint DCBFBLCIHFM = 101u;

	private const uint OBMNKBJPFCK = 201u;

	private static int HHPPEODEABI;

	private const int FKBFFDIAPLE = 2;

	private JLJFLDJLIGF AEKLNPFDNME;

	private int FDBMJGCLJFC;

	private const string BEADCDIHLIA = "Assets/ArtsResource/Scene/Aimo/01Aimo";

	private const string KMGIJGIHFJL = "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running{0}.unity";

	private const string KCPKELIGOIK = "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby_Night/01Aimo_Combination_Night/01Aimo_Lobby_Night_Running{0}.unity";

	private const int KFILPKPEFAG = 15;

	private static bool OAGAIHHCNLB;

	private static BIMHIAPDNGO EGKEPKBDCOC;

	[CompilerGenerated]
	private bool HGDNKENPPHI__BackingField;

	[CompilerGenerated]
	private Scene AFFFFNJLBNO__BackingField;

	private float GINLKGPGIEG;

	private GameObject MKNEBOECPAG;

	private GameObject PBDKLOGAKMD;

	private GameObject LKIBLGCHIHI;

	private Light MACEAGDBDHK;

	private Light FBOHHOIFOGD;

	private Light OGKAGOAALEL;

	private Transform LIKHBKNCKHP;

	public static bool HHDJOJPDFDL
	{
		[CompilerGenerated]
		get
		{
			return BOJDINHONBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BOJDINHONBE__BackingField = value;
		}
	}

	private static uint JNOJJIFEPHI => Singleton<MKEEOCNKMMM>.Instance.AIEHPJKAKNJ();

	public Camera IDIFDAKBCOE
	{
		[CompilerGenerated]
		get
		{
			return CGIJCPNBKGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CGIJCPNBKGK__BackingField = value;
		}
	}

	public bool JCCEIMNHPDO => JFCDPHJDAMM;

	public bool ENJLOFIHEHG => EJPHNGDIIEI >= GNECAONMOOF;

	public JLJFLDJLIGF ECMGFKMDJDM => AEKLNPFDNME;

	public bool JLCJEDKIIDK => FDBMJGCLJFC <= 0;

	public bool NFPCBJLKFBL
	{
		[CompilerGenerated]
		get
		{
			return HGDNKENPPHI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HGDNKENPPHI__BackingField = value;
		}
	}

	public Scene GAIJCGKOOKH
	{
		[CompilerGenerated]
		get
		{
			return AFFFFNJLBNO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AFFFFNJLBNO__BackingField = value;
		}
	}

	protected static string IHMBLKGLKKE()
	{
		string arg = IPLBBEFEDIP.CJFACLOEAON();
		return $"Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby/01Aimo_Combination/01Aimo_Lobby_Running{arg}.unity";
	}

	protected void HKJJIFJHBKK()
	{
		HLDMIIECHOE();
		IPKIOHLCEFI(IOHNJECGPLF);
	}

	private void IFKMLEGMFOB(Action JJKNCOLEFOO, Action DAHPFBAFNNB)
	{
		HGJINHFKLGJ CS_0024_003C_003E8__locals6 = new HGJINHFKLGJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.callback = JJKNCOLEFOO;
		LoggerHelper.Info("[Regress AVG] 房间初始化");
		AEKLNPFDNME = new JLJFLDJLIGF();
		List<AimoDynamicWorldSubSceneParams> list = new List<AimoDynamicWorldSubSceneParams>();
		uint[] array = new uint[2] { 101u, 201u };
		foreach (uint num in array)
		{
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
			if (dataById != null)
			{
				string text = DNPKJMCPNGM(dataById);
				if (string.IsNullOrEmpty(text) || !Singleton<AHLDGDCHIPA>.Instance.AJNDINDCNLL(text))
				{
					LoggerHelper.Error($"[Regress AVG] Room {num} SubSceneData not found: {text}");
					DAHPFBAFNNB?.Invoke();
					return;
				}
				list.Add(new AimoDynamicWorldSubSceneParams
				{
					path = text,
					roomId = num
				});
			}
		}
		FDBMJGCLJFC = list.Count;
		HHPPEODEABI = 0;
		PFGFDCINJIC eABKAOABJKM = new PFGFDCINJIC
		{
			INAOKBCHBJF = list.ToArray(),
			NKAPEHMHMDB = IDIFDAKBCOE,
			GCMJDPMOHGA = MKNEBOECPAG
		};
		AEKLNPFDNME.JMBKNGKJEBM(eABKAOABJKM);
		array = new uint[2] { 101u, 201u };
		foreach (uint fGGOFDJBDKM in array)
		{
			AEKLNPFDNME.AIEDLIEOKEG(fGGOFDJBDKM, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.FDBMJGCLJFC = CS_0024_003C_003E8__locals6._003C_003E4__this.FDBMJGCLJFC - 1;
				if (CS_0024_003C_003E8__locals6._003C_003E4__this.FDBMJGCLJFC <= 0)
				{
					CS_0024_003C_003E8__locals6.callback?.Invoke();
				}
			});
			AEKLNPFDNME.BKGMJLNGGBO(fGGOFDJBDKM, IMBDBDFDNLH: true);
		}
	}

	public static void EJJEANEGLFD(BDJAJIFPHMF BJNGHCLFJAL)
	{
		if (BJNGHCLFJAL != null && NPFOKPDOPPD.HasValue)
		{
			LoggerHelper.Info("[Regress AVG] 开始初始化相机");
			KDMCIOMGICE? nPFOKPDOPPD = NPFOKPDOPPD;
			NPFOKPDOPPD = null;
			BJNGHCLFJAL.HMGDGNMJAMG(nPFOKPDOPPD.Value.LDODPLIDHMB);
			if (BJNGHCLFJAL.BKDLKLDPAIJ != null)
			{
				PCLKPAIDJNN(BJNGHCLFJAL);
				return;
			}
			OAGAIHHCNLB = true;
			BJNGHCLFJAL.MCNOPOMPJKO();
		}
	}

	private void OIPILAFOFDF()
	{
		if (ABBENELCIPH)
		{
			return;
		}
		ABBENELCIPH = true;
		if (LAJMIAEHMFJ != null)
		{
			LAJMIAEHMFJ.OFCHJEBIIKP();
			LAJMIAEHMFJ = null;
		}
		LoggerHelper.Info("[Regress AVG] 开始播放回流AVG");
		uint num = JNOJJIFEPHI;
		if (num == 0)
		{
			LoggerHelper.Error("[Regress AVG] avg id = 0!");
			OAGAIHHCNLB = true;
			MCNOPOMPJKO();
			return;
		}
		BIMHIAPDNGO bIMHIAPDNGO;
		if (EGKEPKBDCOC != null)
		{
			bIMHIAPDNGO = EGKEPKBDCOC;
			EGKEPKBDCOC = null;
		}
		else
		{
			bIMHIAPDNGO = NKKFJJOOFGE(num);
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(bIMHIAPDNGO.BPOBEPCMNIC))
		{
			LoggerHelper.Error("[Regress AVG] avg3DMetaData 初始化失败");
			OAGAIHHCNLB = true;
			MCNOPOMPJKO();
			return;
		}
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DJumpLabelRegistered, KLDAKIKDNHD);
		bIMHIAPDNGO.JAGIHOMJNHF(() =>
		{
			if (!Singleton<MKEEOCNKMMM>.Instance.MHNMMGIKFPC())
			{
				Singleton<MKEEOCNKMMM>.Instance.OKCJFIMIHAK();
			}
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
			{
				MCNOPOMPJKO();
			});
		});
		AVG3DMainSystem.IMEHFOJFKKB.PLHHPCEHPML(bIMHIAPDNGO);
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		GINLKGPGIEG = 0f;
		NIHJDIGDGKH();
		KDENMMEOIAG();
		DBJNMBICHIC();
		LLDKHAGPILO();
	}

	public static bool OACHACLCCJF()
	{
		if (EGKEPKBDCOC == null)
		{
			return true;
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(EGKEPKBDCOC.BPOBEPCMNIC))
		{
			return true;
		}
		EGKEPKBDCOC.NHLOFGMLCAL();
		if (EGKEPKBDCOC.DDBBDMFGOFN)
		{
			return EGKEPKBDCOC.HLNEKAGKFFF();
		}
		return false;
	}

	public static void PCLKPAIDJNN(BDJAJIFPHMF BJNGHCLFJAL)
	{
		KNBOEAJPBGB CS_0024_003C_003E8__locals7 = new KNBOEAJPBGB();
		CS_0024_003C_003E8__locals7.instance = BJNGHCLFJAL;
		if (CS_0024_003C_003E8__locals7.instance == null)
		{
			LoggerHelper.Info("[Regress AVG] 房间未初始化：场景未就绪");
			return;
		}
		if (CS_0024_003C_003E8__locals7.instance.IDIFDAKBCOE == null)
		{
			LoggerHelper.Info("[Regress AVG] 房间未初始化：相机未就绪");
			return;
		}
		if (HHPPEODEABI < 2)
		{
			LoggerHelper.Info("[Regress AVG] 房间预加载 SubScene 资源尚未完成");
			return;
		}
		if (CS_0024_003C_003E8__locals7.instance.AEKLNPFDNME != null)
		{
			LoggerHelper.Info("[Regress AVG] 房间已初始化，跳过");
			return;
		}
		CS_0024_003C_003E8__locals7.instance.IFKMLEGMFOB(CS_0024_003C_003E8__locals7.instance.IOHNJECGPLF, () =>
		{
			OAGAIHHCNLB = true;
			CS_0024_003C_003E8__locals7.instance.MCNOPOMPJKO();
		});
	}

	private void GFELBHHACOC(Action JJKNCOLEFOO)
	{
		List<CPCHHGOFGPK.DFADGOHHMJC> list = new List<CPCHHGOFGPK.DFADGOHHMJC>();
		(uint, int, int)[] array = new (uint, int, int)[1] { (2u, 10, 2) };
		for (int i = 0; i < array.Length; i++)
		{
			var (iMBDBDFDNLH, iMBDBDFDNLH2, oCIDOHDCKOC) = array[i];
			list.Add(new CPCHHGOFGPK.DFADGOHHMJC
			{
				FFHELMIJJNE = new PGCEMCDNEJI
				{
					HFECNFHCGGM = iMBDBDFDNLH,
					MBDABOECGJH = (uint)iMBDBDFDNLH2,
					DADPFNOEOJC = 0uL
				},
				PGCIBMAGMCI = CIPNJNHFNCC.AALEKPINFDK.MLFOOCIKFAD.Coin,
				OCIDOHDCKOC = oCIDOHDCKOC
			});
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(JJKNCOLEFOO)
		{
			NBGJBKAKGMN = list
		};
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public static void PBIMHPPOJLK()
	{
		uint num = JNOJJIFEPHI;
		if (num == 0)
		{
			LoggerHelper.Info("[Regress AVG] Current Avg id = 0!");
		}
		else
		{
			if (EGKEPKBDCOC != null)
			{
				return;
			}
			EGKEPKBDCOC = NKKFJJOOFGE(num);
			EGKEPKBDCOC.KEJBAKJOBOF();
			LoggerHelper.Info($"[Regress AVG] 设置预加载超时时间: {15}s");
			DBEKNKDOBDJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(15f, (object _) =>
			{
				if (EGKEPKBDCOC != null)
				{
					LoggerHelper.Info("[Regress AVG] AVG 预加载超时，放弃");
					EGKEPKBDCOC.NIJCKENBIHJ();
					EGKEPKBDCOC = null;
				}
			});
		}
	}

	private void LDOEDDJNFNE()
	{
		GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
		foreach (GameObject gameObject in rootGameObjects)
		{
			switch (gameObject.name)
			{
			case "_ArtNode":
			{
				MKNEBOECPAG = gameObject;
				Transform lIKHBKNCKHP = MKNEBOECPAG.transform.Find("_SceneEffect_GFPC") ?? MKNEBOECPAG.transform.Find("_SceneEffect_GFMB");
				LIKHBKNCKHP = lIKHBKNCKHP;
				break;
			}
			case "_PostEffect":
				PBDKLOGAKMD = gameObject;
				break;
			case "_LightSetting":
				LKIBLGCHIHI = gameObject;
				MACEAGDBDHK = LKIBLGCHIHI.transform.Find("main_light")?.GetComponent<Light>();
				FBOHHOIFOGD = LKIBLGCHIHI.transform.Find("main_light_fillface")?.GetComponent<Light>();
				OGKAGOAALEL = LKIBLGCHIHI.transform.Find("main_light_insideCH")?.GetComponent<Light>();
				if (FBOHHOIFOGD != null)
				{
					IBCOPGINJLI = FBOHHOIFOGD.transform.GGIKAPJFCNL<RotationConstraint>();
					IBCOPGINJLI.constraintActive = false;
				}
				break;
			}
		}
	}

	private void LLDKHAGPILO()
	{
		KALKOCPNEMK?.KPKDEOOEDBK(LHAKAMMMCHM: true);
		KALKOCPNEMK?.DBACAELENFL();
		KALKOCPNEMK = null;
		KCIGGCJCDOG = null;
		if (BKDLKLDPAIJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BKDLKLDPAIJ);
			BKDLKLDPAIJ = null;
		}
		if (NPFOKPDOPPD.HasValue)
		{
			GameObject gameObject = NPFOKPDOPPD.Value.LDODPLIDHMB as GameObject;
			if (gameObject != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			}
			NPFOKPDOPPD = null;
		}
		IDIFDAKBCOE = null;
		JFCDPHJDAMM = false;
	}

	private void OAMHONOHFFG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK?.NGKDJOAJPGD is Marker marker) || !marker.name.StartsWith("Door"))
		{
			return;
		}
		LoggerHelper.Info("[Regress AVG] _OnOpenDoor!");
		RegressSceneDoor regressSceneDoor = null;
		float num = float.MaxValue;
		Vector3 position = IDIFDAKBCOE.transform.position;
		foreach (GameObject item in MPPIFKLFJIM)
		{
			if (!(item == null))
			{
				float sqrMagnitude = (item.transform.position - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					regressSceneDoor = item.GetComponent<RegressSceneDoor>();
				}
			}
		}
		regressSceneDoor?.PGGIPMNNIKI();
	}

	private void KLDAKIKDNHD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DJumpLabelRegistered, KLDAKIKDNHD);
		HEFIKEHGAOK hEFIKEHGAOK = AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK?.BAECKMHJHKB?.KMBPEBMHKDL;
		if (hEFIKEHGAOK != null)
		{
			hEFIKEHGAOK.CGCMCHPJEMK = true;
		}
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.33f, (object BPHHALPPCME) =>
		{
			DHOMKPNLOEP();
		});
	}

	private void PLDEFFBEKAG()
	{
		KALKOCPNEMK = new BBBAAHIGCHN();
		KALKOCPNEMK.CCKNOJOIDKN(KCIGGCJCDOG);
		KALKOCPNEMK.KPKDEOOEDBK(LHAKAMMMCHM: false);
		IDIFDAKBCOE = KALKOCPNEMK.IDIFDAKBCOE;
	}

	private void LKLDDHJBKME()
	{
		if (!(FBOHHOIFOGD == null) && !(IBCOPGINJLI == null))
		{
			FBOHHOIFOGD.gameObject.GGIKAPJFCNL<ManualRotationFollowConstraint>().PGPOOPHHKOE(IDIFDAKBCOE.transform, IBCOPGINJLI, ManualRotationFollowConstraint.DKBHGJEIFNF.Full, ManualRotationFollowConstraint.PNAPPCMGIAF.CinemachineCameraUpdated, KCIGGCJCDOG?.cameraBrain, IDIFDAKBCOE);
			if (KCIGGCJCDOG?.cameraBrain != null)
			{
				KCIGGCJCDOG.cameraBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.HardIn, 0f);
			}
		}
	}

	public static bool DLJLKMHCHNH()
	{
		bool flag = OACHACLCCJF();
		BDJAJIFPHMF bDJAJIFPHMF = Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE<BDJAJIFPHMF>();
		if (bDJAJIFPHMF != null)
		{
			if (!bDJAJIFPHMF.FFKLMGGKODF())
			{
				flag &= bDJAJIFPHMF.JLCJEDKIIDK;
				flag &= bDJAJIFPHMF.JCCEIMNHPDO;
				flag &= bDJAJIFPHMF.ENJLOFIHEHG;
			}
			else
			{
				LoggerHelper.Error("[Regress AVG] Poll Timeout.");
			}
		}
		return flag;
	}

	public static void OMODBLPBKEE()
	{
		HEFIKEHGAOK hEFIKEHGAOK = AVG3DMainSystem.IMEHFOJFKKB?.AFCNKFAELJK?.BAECKMHJHKB?.KMBPEBMHKDL;
		if (hEFIKEHGAOK != null)
		{
			hEFIKEHGAOK.CGCMCHPJEMK = false;
		}
	}

	private static string DNPKJMCPNGM(NGGBAOMODNK AHNDCJGENCE)
	{
		bool flag = LobbyHelper.ELPMFBDPLID();
		string text = (flag ? AHNDCJGENCE.PFGMONFJDKJ : AHNDCJGENCE.NIKMMFHKBNH);
		string text2 = (flag ? string.Empty : "_Night");
		string text3 = IPLBBEFEDIP.CJFACLOEAON();
		return "Assets/ArtsResource/Scene/Aimo/01Aimo/01Aimo_Lobby" + text2 + "/" + text + "/Common/" + text + text3 + "_SubSceneDataV1_Runtime.asset";
	}

	[CompilerGenerated]
	private void ECOMELNMOIK(object BPNAMLNEDMJ)
	{
		GFELBHHACOC(OMODBLPBKEE);
	}

	private void HMGDGNMJAMG(UnityEngine.Object PDPDNNHGBML)
	{
		BKDLKLDPAIJ = PDPDNNHGBML as GameObject;
		if (BKDLKLDPAIJ == null)
		{
			LoggerHelper.Error("[Regress AVG] 相机初始化失败");
			return;
		}
		KCIGGCJCDOG = BKDLKLDPAIJ.GetComponent<LobbyCameraNode>();
		PLDEFFBEKAG();
		LKLDDHJBKME();
		JFCDPHJDAMM = true;
	}

	public static void NCDOLMGAAHE()
	{
		OAGAIHHCNLB = false;
		HHPPEODEABI = 0;
		string text = IHMBLKGLKKE();
		LoggerHelper.Info("[Regress AVG] Loading Scene: [" + text + "]");
		Singleton<FBMILMFLJFI>.Instance.GJEJAFBDBEP<BDJAJIFPHMF>(OPAIOHOAACK.Regress, text);
		HHDJOJPDFDL = true;
		HPJAJNAOGCM();
		CEHBELDCKEA();
		PBIMHPPOJLK();
	}

	private void GIBIMMHCPAG()
	{
		if (IDIFDAKBCOE != null)
		{
			IDIFDAKBCOE.gameObject.GGIKAPJFCNL<CriAtomListener>();
		}
	}

	private void OODJFMEMHKG()
	{
		MessageBox.FJCKNDEFDKB("This is TEST msg", "I'm gonna show you some fake rewards, click the mid btn.", null, null, MessageBox.MNHIMMPCGOE.eMidBtn, null, (object BPNAMLNEDMJ) =>
		{
			GFELBHHACOC(OMODBLPBKEE);
		}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	protected void IPKIOHLCEFI(Action JJKNCOLEFOO)
	{
		EKDEHLCDEKC eKDEHLCDEKC = new EKDEHLCDEKC();
		eKDEHLCDEKC._003C_003E4__this = this;
		eKDEHLCDEKC.callback = JJKNCOLEFOO;
		List<IMDMKIDNBDE> list = new List<IMDMKIDNBDE>();
		LKPKEOCIFAI.FKIBPNEIPHK.ForcePreLoadAll();
		foreach (IMDMKIDNBDE item in LKPKEOCIFAI.FKIBPNEIPHK.GetList())
		{
			string[] array = item.KFNMDMCJOCD.Split(',');
			uint num = 0u;
			uint num2 = 0u;
			if (array.Length != 0)
			{
				num = uint.Parse(array[0]);
			}
			if (array.Length > 1)
			{
				num2 = uint.Parse(array[1]);
			}
			if (num == 101 || num2 == 101)
			{
				list.Add(item);
			}
		}
		GNECAONMOOF = list.Count;
		LoggerHelper.Info($"[Regress AVG] 共有 {GNECAONMOOF} 扇门需要加载");
		if (LIAKIONNBNJ == null)
		{
			LIAKIONNBNJ = new GameObject("[DoorRoot]");
		}
		using List<IMDMKIDNBDE>.Enumerator enumerator = list.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CGCBHLNDKBI CS_0024_003C_003E8__locals15 = new CGCBHLNDKBI();
			CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1 = eKDEHLCDEKC;
			CS_0024_003C_003E8__locals15.door = enumerator.Current;
			Singleton<JIHMNDGPNMF>.Instance.OJLLFBELLFB(CS_0024_003C_003E8__locals15.door.KBBFODEPNLK, (GameObject doorGo) =>
			{
				if (doorGo != null)
				{
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.MPPIFKLFJIM.Add(doorGo);
					doorGo.transform.SetParent(CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.LIAKIONNBNJ.transform);
					doorGo.transform.position = CS_0024_003C_003E8__locals15.door.FKJCIEMPALK;
					doorGo.transform.localEulerAngles = CS_0024_003C_003E8__locals15.door.NNIBKKIJDIO;
					doorGo.gameObject.name += $"_{CS_0024_003C_003E8__locals15.door.ONFNKGIOIAH}";
					doorGo.GGIKAPJFCNL<RegressSceneDoor>().ENGADFKMDHK();
				}
				CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI + 1;
				LoggerHelper.Info(string.Format("[Regress AVG] 门加载进度 {0}/{1} ({2})", CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI, CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.GNECAONMOOF, (doorGo != null) ? "成功" : "失败"));
				if (CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.EJPHNGDIIEI >= CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1._003C_003E4__this.GNECAONMOOF)
				{
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals1.callback?.Invoke();
				}
			});
		}
	}

	private bool FFKLMGGKODF()
	{
		if (GINLKGPGIEG == 0f)
		{
			GINLKGPGIEG = Time.realtimeSinceStartup;
		}
		return Time.realtimeSinceStartup > GINLKGPGIEG + 15f;
	}

	private void ONFDIIIHFKP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1806u, ONFDIIIHFKP);
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(0.5f, null, Ease.Linear, EECHJBEKAJE: false);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		AEKLNPFDNME?.Update(Time.deltaTime);
	}

	private void IOHNJECGPLF()
	{
		if (!NFPCBJLKFBL)
		{
			return;
		}
		LoggerHelper.Info($"[Regress AVG] 等待加载完毕 IsVisible:[{NFPCBJLKFBL}] _roomsRemaining:[{FDBMJGCLJFC}] _cameraLoaded:[{JFCDPHJDAMM}] _doorLoadedCount:[{EJPHNGDIIEI}/{GNECAONMOOF}]");
		if (LAJMIAEHMFJ == null)
		{
			LoggerHelper.Info($"[Regress AVG] 设置超时时间: {15}s");
			LAJMIAEHMFJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(15f, (object BPHHALPPCME) =>
			{
				if (!ABBENELCIPH)
				{
					LoggerHelper.Info($"[Regress AVG] 加载超时 ({15}s)，已加载 {EJPHNGDIIEI}/{GNECAONMOOF}，直接播放 AVG");
					OAGAIHHCNLB = true;
					MCNOPOMPJKO();
				}
			});
		}
		if (JLCJEDKIIDK && JCCEIMNHPDO && ENJLOFIHEHG && !ABBENELCIPH)
		{
			OIPILAFOFDF();
		}
	}

	protected void KDENMMEOIAG()
	{
		KDLGCOEBIIP();
		foreach (GameObject item in MPPIFKLFJIM)
		{
			if (!(item == null))
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item);
			}
		}
		MPPIFKLFJIM.Clear();
		if (LIAKIONNBNJ != null)
		{
			UnityEngine.Object.Destroy(LIAKIONNBNJ);
			LIAKIONNBNJ = null;
		}
	}

	private void CPBJMJJCLKC()
	{
		MOFOKIHEAKP = new GameObject("[AVG3DSystem]");
		BGHAECKPGPA.JFJNIHOINEF(MOFOKIHEAKP);
	}

	public static void HPJAJNAOGCM()
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(NEHNHAKBBHB.MBELAKBIKOC, (string _, UnityEngine.Object asset, object __) =>
		{
			LoggerHelper.Info("[Regress AVG] 相机预加载完成");
			if (OAGAIHHCNLB)
			{
				LoggerHelper.Info("[Regress AVG] 已超时，销毁相机");
				GameObject gameObject = asset as GameObject;
				if (gameObject != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			else
			{
				NPFOKPDOPPD = new KDMCIOMGICE
				{
					LDODPLIDHMB = asset
				};
				EJJEANEGLFD(Singleton<FBMILMFLJFI>.Instance?.FCEJBCNIDFE<BDJAJIFPHMF>());
			}
		});
	}

	[CompilerGenerated]
	private void MEJADNCGHGN(object BPHHALPPCME)
	{
		if (!ABBENELCIPH)
		{
			LoggerHelper.Info($"[Regress AVG] 加载超时 ({15}s)，已加载 {EJPHNGDIIEI}/{GNECAONMOOF}，直接播放 AVG");
			OAGAIHHCNLB = true;
			MCNOPOMPJKO();
		}
	}

	[CompilerGenerated]
	private void KDCLIODEFEB()
	{
		LoggerHelper.Info("[Regress AVG] Hall background ready, recover UI");
		FEDJFAIONGI();
	}

	[CompilerGenerated]
	private void BNJIDGFKIED()
	{
		if (!Singleton<MKEEOCNKMMM>.Instance.MHNMMGIKFPC())
		{
			Singleton<MKEEOCNKMMM>.Instance.OKCJFIMIHAK();
		}
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
		{
			MCNOPOMPJKO();
		});
	}

	protected override void GDFIIIIBNKO()
	{
		LoggerHelper.Info("[Regress AVG] On Scene Enter");
		GAIJCGKOOKH = DMLAAAJAFLL.DFEGCAIJOBG;
		SceneManager.SetActiveScene(GAIJCGKOOKH);
		LDOEDDJNFNE();
		EJJEANEGLFD(this);
		HKJJIFJHBKK();
		CPBJMJJCLKC();
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		Singleton<MessageSystemEx>.Instance.AddListener(1806u, ONFDIIIHFKP);
		NFPCBJLKFBL = true;
		FCHGPGONDMM(KGLHBNLBMMA: false);
	}

	private static BIMHIAPDNGO NKKFJJOOFGE(uint KANBFHACCCK)
	{
		return new BIMHIAPDNGO(KANBFHACCCK)
		{
			FOPAOAMGKIC = "Regress",
			HPPLELFEEAN = false,
			GJLMGFDKHII = false,
			LCKMGCLKDGK = true,
			GKLNJBICKJJ = true,
			PKHEHCPBCPC = true,
			JINNJEGELDP = true,
			LELAJMIKFCK = 0.1f,
			FADLJBHPDKA = true,
			BCOELJGOHMO = true,
			ACFCHHFPLNB = true
		};
	}

	private void FEDJFAIONGI()
	{
		JMONJFCHFJH kLFIEEFFCBB = Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICommandCenterPanelV4, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.Default, null, () =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(42450u, null);
		});
		Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH()?.ANLINPMELJA(kLFIEEFFCBB);
	}

	[CompilerGenerated]
	private void GCHKIMDCPBE(object NAPOICNDPCB)
	{
		MCNOPOMPJKO();
	}

	private void MCNOPOMPJKO()
	{
		if (!HHDJOJPDFDL)
		{
			return;
		}
		HHDJOJPDFDL = false;
		if (OAGAIHHCNLB)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(1806u, ONFDIIIHFKP);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
		}
		CLGELBDAINI cLGELBDAINI = Singleton<FBMILMFLJFI>.Instance.PKNMDDKMCLH();
		if (cLGELBDAINI == null)
		{
			FEDJFAIONGI();
			return;
		}
		cLGELBDAINI.IEHELNOGDLE(0u, () =>
		{
			LoggerHelper.Info("[Regress AVG] Hall background ready, recover UI");
			FEDJFAIONGI();
		});
	}

	private void NIHJDIGDGKH()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DJumpLabelRegistered, KLDAKIKDNHD);
		HHDJOJPDFDL = false;
		DBEKNKDOBDJ?.OFCHJEBIIKP();
		DBEKNKDOBDJ = null;
		EGKEPKBDCOC?.NIJCKENBIHJ();
		EGKEPKBDCOC = null;
		LAJMIAEHMFJ?.OFCHJEBIIKP();
		LAJMIAEHMFJ = null;
		BGHAECKPGPA.JILDAMEJFCK();
		UnityEngine.Object.Destroy(MOFOKIHEAKP);
	}

	protected override void DHEEPDDFIEI(bool KGLHBNLBMMA)
	{
		LoggerHelper.Info($"[Regress AVG] On Scene VisibleChange: {KGLHBNLBMMA}");
		if (!((NFPCBJLKFBL == KGLHBNLBMMA) & KGLHBNLBMMA))
		{
			NFPCBJLKFBL = KGLHBNLBMMA;
			GameObject[] rootGameObjects = GAIJCGKOOKH.GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				rootGameObjects[i].KJKHOEOBEPE(KGLHBNLBMMA);
			}
			if (NFPCBJLKFBL)
			{
				SceneManager.SetActiveScene(GAIJCGKOOKH);
				IOHNJECGPLF();
			}
		}
	}

	[CompilerGenerated]
	private void HCMIBAPDDAP(object BPHHALPPCME)
	{
		DHOMKPNLOEP();
	}

	public static void CEHBELDCKEA()
	{
		uint[] array = new uint[2] { 101u, 201u };
		foreach (uint num in array)
		{
			FBMBLEGKIGM CS_0024_003C_003E8__locals4 = new FBMBLEGKIGM();
			NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(num);
			if (dataById == null)
			{
				continue;
			}
			CS_0024_003C_003E8__locals4.path = DNPKJMCPNGM(dataById);
			if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals4.path))
			{
				continue;
			}
			Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<DynamicWorldSubSceneData>(CS_0024_003C_003E8__locals4.path, (string _, UnityEngine.Object asset, object __) =>
			{
				LoggerHelper.Info("[Regress AVG] 房间 SubSceneData 预加载完成: " + CS_0024_003C_003E8__locals4.path);
				if (OAGAIHHCNLB)
				{
					LoggerHelper.Info("[Regress AVG] 已超时，销毁房间");
					if (asset != null)
					{
						Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(asset);
					}
				}
				else
				{
					HHPPEODEABI++;
					PCLKPAIDJNN(Singleton<FBMILMFLJFI>.Instance?.FCEJBCNIDFE<BDJAJIFPHMF>());
				}
			});
		}
	}

	private void DBJNMBICHIC()
	{
		AEKLNPFDNME?.GCOIBHGFMOC();
		AEKLNPFDNME = null;
		FDBMJGCLJFC = 0;
		HHPPEODEABI = 0;
	}

	private void DHOMKPNLOEP()
	{
		if (!Singleton<MKEEOCNKMMM>.Instance.FPDLNCNNAMM().PFBIHIAOKBP)
		{
			JNLEBGKABFH dMLAAAJAFLL = new JNLEBGKABFH
			{
				JDAIKKCGNKN = true,
				GMNHPOPNMGH = OMODBLPBKEE
			};
			Singleton<MKEEOCNKMMM>.Instance.EPGJDCCMJKP(dMLAAAJAFLL, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			Singleton<MKEEOCNKMMM>.Instance.OKCJFIMIHAK();
			OMODBLPBKEE();
		}
	}

	private void HLDMIIECHOE()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(BCEMBMPDFGJ.OnAvg3DTimelineMarker, OAMHONOHFFG);
	}

	public override void IEHELNOGDLE(uint OFCGONAHHGK = 0u)
	{
		base.IEHELNOGDLE(OFCGONAHHGK);
	}

	private void KDLGCOEBIIP()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(BCEMBMPDFGJ.OnAvg3DTimelineMarker, OAMHONOHFFG);
	}
}
