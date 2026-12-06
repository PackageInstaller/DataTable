using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class RuntimeCharacterTimelineTestActorManager : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class BGANLBPKCLD
	{
		public RuntimeCharacterTimelineTestActorManager _003C_003E4__this;

		public CMHOPOPCEID merger;

		public GameObject actor;

		internal void AMHJCCKNPNO()
		{
			_003C_003E4__this.MEHOHPJFMIC(merger, actor);
		}

		public BGANLBPKCLD()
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

	private const int IBDCOGICIAG = 0;

	private const string DODMFKKEDMF = "Friend";

	[CompilerGenerated]
	private static RuntimeCharacterTimelineTestActorManager DHBKPJJECND__BackingField;

	[CompilerGenerated]
	private GameObject HOHCOKPHMOF__BackingField;

	[CompilerGenerated]
	private string LAFPCPEEDND__BackingField;

	[CompilerGenerated]
	private GameObject HBHDOKFAEME__BackingField;

	private CMHOPOPCEID IOLCFNJEPKI;

	private uint KIKJMPMHBMG;

	[CompilerGenerated]
	private bool NMFNHLHOPIC__BackingField = true;

	[CompilerGenerated]
	private uint EHBJCDJHGBE__BackingField;

	public static RuntimeCharacterTimelineTestActorManager IMEHFOJFKKB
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

	public GameObject FGHIOHCPJCF
	{
		[CompilerGenerated]
		get
		{
			return HOHCOKPHMOF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HOHCOKPHMOF__BackingField = value;
		}
	}

	public string MPFHIJHNEIP
	{
		[CompilerGenerated]
		get
		{
			return LAFPCPEEDND__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LAFPCPEEDND__BackingField = value;
		}
	}

	public GameObject HHCCPINIOMA
	{
		[CompilerGenerated]
		get
		{
			return HBHDOKFAEME__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBHDOKFAEME__BackingField = value;
		}
	}

	public bool HEFPNHOCGAE
	{
		[CompilerGenerated]
		get
		{
			return NMFNHLHOPIC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMFNHLHOPIC__BackingField = value;
		}
	}

	public uint LCGJGHODNLB
	{
		[CompilerGenerated]
		get
		{
			return EHBJCDJHGBE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EHBJCDJHGBE__BackingField = value;
		}
	}

	public static OOEDOMCFFAM NHKEPGJFGMD(uint GLMHFKJLMDP)
	{
		RuntimeCharacterTimelineTestActorManager runtimeCharacterTimelineTestActorManager = IMEHFOJFKKB;
		if (runtimeCharacterTimelineTestActorManager != null && runtimeCharacterTimelineTestActorManager.LCGJGHODNLB != 0)
		{
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(runtimeCharacterTimelineTestActorManager.LCGJGHODNLB);
			if (dataById != null)
			{
				return dataById;
			}
			LoggerHelper.Error($"[CharacterTestActor] ClothesData 表里没有指定的皮肤 {runtimeCharacterTimelineTestActorManager.LCGJGHODNLB}，回落到默认皮肤");
		}
		return KMPJGHMLCAM(GLMHFKJLMDP);
	}

	public static List<uint> LAHOPDJFAPH(uint GLMHFKJLMDP)
	{
		List<uint> list = new List<uint>();
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return list;
		}
		if (dataById.BAIAFHGECIA != null)
		{
			foreach (uint item in dataById.BAIAFHGECIA)
			{
				if (!list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		if (dataById.FBCJAAKEGHB != 0 && !list.Contains(dataById.FBCJAAKEGHB))
		{
			list.Insert(0, dataById.FBCJAAKEGHB);
		}
		return list;
	}

	private void MEHOHPJFMIC(CMHOPOPCEID GIJKGHICFIC, GameObject HLENOEFFOKD)
	{
		if (GIJKGHICFIC == null || GIJKGHICFIC != IOLCFNJEPKI || GIJKGHICFIC.AEMIODFJKKJ != null || GIJKGHICFIC.BBMEMCMILHO != null)
		{
			return;
		}
		try
		{
			GIJKGHICFIC.ENLBOFHCEDO(HLENOEFFOKD, MBHJIDNJNOF: false);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[CharacterTestActor] 武器合并抛异常：{arg}");
		}
	}

	private void OnDestroy()
	{
		NIJCKENBIHJ();
		if (IMEHFOJFKKB == this)
		{
			IMEHFOJFKKB = null;
		}
	}

	private static void FGJEHPIJONO(GameObject IIHMKDNGOAA)
	{
		int num = LayerMask.NameToLayer("Friend");
		if (num < 0)
		{
			LoggerHelper.Error("[CharacterTestActor] 找不到 Friend 层");
			return;
		}
		Transform[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = num;
		}
	}

	private static bool ANDPKAIIPFI(Renderer PIKMELFJMGI)
	{
		if (PIKMELFJMGI == null)
		{
			return false;
		}
		SkinnedMeshRenderer skinnedMeshRenderer = PIKMELFJMGI as SkinnedMeshRenderer;
		if (skinnedMeshRenderer != null)
		{
			return skinnedMeshRenderer.sharedMesh != null;
		}
		MeshFilter component = PIKMELFJMGI.GetComponent<MeshFilter>();
		if (component != null)
		{
			return component.sharedMesh != null;
		}
		return false;
	}

	public GameObject FENEIGCNMMP(uint GLMHFKJLMDP, uint JACONMNICNN)
	{
		LCGJGHODNLB = JACONMNICNN;
		NIJCKENBIHJ();
		return FJCKNDEFDKB(GLMHFKJLMDP, KIKJMPMHBMG);
	}

	private static void LPPAEGJOBMD(GameObject JFAPFGPBLIB)
	{
		Renderer[] componentsInChildren = JFAPFGPBLIB.GetComponentsInChildren<Renderer>(includeInactive: true);
		string text = string.Empty;
		foreach (Renderer renderer in componentsInChildren)
		{
			text = text + "\n  " + renderer.name + " " + renderer.GetType().Name + " 网格=" + (ANDPKAIIPFI(renderer) ? "有" : "空") + $" 启用={renderer.enabled} 节点激活={renderer.gameObject.activeInHierarchy}" + $" 深度={DACKDJKOHPI(renderer.transform, JFAPFGPBLIB.transform)}";
		}
		LoggerHelper.Error($"[CharacterTestActor] 武器合并后一份带网格的 renderer 都没有。武器下共 {componentsInChildren.Length} 个 Renderer：{text}");
	}

	public void NIJCKENBIHJ()
	{
		BLPOPODGHKE();
		KIKJMPMHBMG = 0u;
		if (FGHIOHCPJCF != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FGHIOHCPJCF);
			FGHIOHCPJCF = null;
		}
		MPFHIJHNEIP = null;
	}

	private static int DACKDJKOHPI(Transform NMHIDLMLBHE, Transform IIHMKDNGOAA)
	{
		int num = 0;
		while (NMHIDLMLBHE != null && NMHIDLMLBHE != IIHMKDNGOAA)
		{
			num++;
			NMHIDLMLBHE = NMHIDLMLBHE.parent;
		}
		return num;
	}

	public void BLPOPODGHKE()
	{
		if (IOLCFNJEPKI != null)
		{
			if (IOLCFNJEPKI.BBMEMCMILHO != null)
			{
				IOLCFNJEPKI.GGMBBFPLMHH();
			}
			IOLCFNJEPKI = null;
		}
		if (HHCCPINIOMA != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HHCCPINIOMA);
			HHCCPINIOMA = null;
		}
	}

	private void Awake()
	{
		IMEHFOJFKKB = this;
		RuntimeCharacterTimelineTestManager.BILNIAFOJML(transform);
	}

	public GameObject IJHMDPLPOKG(uint EICKOKPLAJM, GameObject HLENOEFFOKD)
	{
		BGANLBPKCLD CS_0024_003C_003E8__locals6 = new BGANLBPKCLD();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.actor = HLENOEFFOKD;
		BLPOPODGHKE();
		if (EICKOKPLAJM == 0)
		{
			LoggerHelper.Info("[CharacterTestActor] 没指定武器，跳过");
			return null;
		}
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM);
		if (dataById == null || string.IsNullOrEmpty(dataById.DMLMEKCKICG))
		{
			LoggerHelper.Error($"[CharacterTestActor] GunWeaponData 表里没有 {EICKOKPLAJM}");
			return null;
		}
		HHCCPINIOMA = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(Singleton<JIHMNDGPNMF>.Instance.EBKOMGGCDEB(dataById.DMLMEKCKICG));
		if (HHCCPINIOMA == null)
		{
			LoggerHelper.Error("[CharacterTestActor] 取不到武器：" + dataById.DMLMEKCKICG);
			return null;
		}
		HHCCPINIOMA.name = "Weapon_" + dataById.DMLMEKCKICG;
		FGJEHPIJONO(HHCCPINIOMA);
		IOLCFNJEPKI = new CMHOPOPCEID(HHCCPINIOMA);
		CS_0024_003C_003E8__locals6.merger = IOLCFNJEPKI;
		JGEMNJBFPEO(HHCCPINIOMA, () =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.MEHOHPJFMIC(CS_0024_003C_003E8__locals6.merger, CS_0024_003C_003E8__locals6.actor);
		});
		int num = KGANKNGGEDB();
		if (num > 0)
		{
			LoggerHelper.Info($"[CharacterTestActor] weapon={dataById.DMLMEKCKICG} 合并 renderer={num}");
		}
		else
		{
			LPPAEGJOBMD(HHCCPINIOMA);
		}
		return HHCCPINIOMA;
	}

	private static string JNJMMJIBAAO(uint GLMHFKJLMDP)
	{
		OOEDOMCFFAM oOEDOMCFFAM = NHKEPGJFGMD(GLMHFKJLMDP);
		if (oOEDOMCFFAM == null)
		{
			return null;
		}
		HBNAENDIDKG dataById = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(oOEDOMCFFAM.DHHOFLAJEIH);
		if (dataById == null)
		{
			LoggerHelper.Error($"[CharacterTestActor] ModelConfig 表里没有 {oOEDOMCFFAM.DHHOFLAJEIH}");
			return null;
		}
		return dataById.FPGEFLMBLHH;
	}

	private static void AIBINEHLKMM(GameObject IIHMKDNGOAA)
	{
		LODCustomGroup component = IIHMKDNGOAA.GetComponent<LODCustomGroup>();
		if (component == null)
		{
			LoggerHelper.Error("[CharacterTestActor] 模型根节点上没有 LODCustomGroup：" + IIHMKDNGOAA.name);
			return;
		}
		component.MLMEEEDKBPA(DEGIKJNDPNE: true);
		component.FMIGCLBEFLP(0, BOGLNCMNGGG: true);
		component.FOILKELLMPC(0);
	}

	public void FCOGFBDDCND(bool KGLHBNLBMMA)
	{
		if (HEFPNHOCGAE == KGLHBNLBMMA)
		{
			return;
		}
		HEFPNHOCGAE = KGLHBNLBMMA;
		if (KGLHBNLBMMA)
		{
			if (FGHIOHCPJCF != null && KIKJMPMHBMG != 0)
			{
				IJHMDPLPOKG(KIKJMPMHBMG, FGHIOHCPJCF);
			}
		}
		else
		{
			BLPOPODGHKE();
		}
	}

	private static void JGEMNJBFPEO(GameObject JFAPFGPBLIB, Action FIDMNMMCLJI)
	{
		LODCustomGroup lODCustomGroup = JFAPFGPBLIB.GGIKAPJFCNL<LODCustomGroup>();
		lODCustomGroup.MLMEEEDKBPA(DEGIKJNDPNE: true);
		lODCustomGroup.FMIGCLBEFLP(0, BOGLNCMNGGG: false, EEDDFJCHJJD: false, FIDMNMMCLJI);
		lODCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: false, COCPLDFPOOD: true);
	}

	private int KGANKNGGEDB()
	{
		IReadOnlyList<Renderer> readOnlyList = ((IOLCFNJEPKI != null) ? IOLCFNJEPKI.BBMEMCMILHO : null);
		if (readOnlyList == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (ANDPKAIIPFI(readOnlyList.get_Item(i)))
			{
				num++;
			}
		}
		return num;
	}

	public GameObject FJCKNDEFDKB(uint GLMHFKJLMDP, uint EICKOKPLAJM = 0u)
	{
		if (GLMHFKJLMDP == 0)
		{
			LoggerHelper.Error("[CharacterTestActor] gunId 为 0，没得建模型");
			return null;
		}
		if (EICKOKPLAJM == 0)
		{
			List<uint> list = LAHOPDJFAPH(GLMHFKJLMDP);
			if (list.Count > 0)
			{
				EICKOKPLAJM = list.get_Item(0);
			}
		}
		string text = JNJMMJIBAAO(GLMHFKJLMDP);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error($"[CharacterTestActor] 取不到模型资源名：gunId={GLMHFKJLMDP}");
			return null;
		}
		if (FGHIOHCPJCF != null && MPFHIJHNEIP == text)
		{
			if (EICKOKPLAJM != KIKJMPMHBMG)
			{
				KIKJMPMHBMG = EICKOKPLAJM;
				if (HEFPNHOCGAE)
				{
					IJHMDPLPOKG(EICKOKPLAJM, FGHIOHCPJCF);
				}
				else
				{
					BLPOPODGHKE();
				}
			}
			return FGHIOHCPJCF;
		}
		NIJCKENBIHJ();
		FGHIOHCPJCF = Singleton<JIHMNDGPNMF>.Instance.DIGJEIDLIMM(text);
		if (FGHIOHCPJCF == null)
		{
			LoggerHelper.Error("[CharacterTestActor] ResSys 取不到模型：" + text);
			return null;
		}
		FGHIOHCPJCF.name = "Actor_" + text;
		FGHIOHCPJCF.transform.SetParent(RuntimeCharacterTimelineTestOriginManager.DAEJCPIIMEE(transform), worldPositionStays: false);
		RuntimeCharacterTimelineTestManager.BILNIAFOJML(FGHIOHCPJCF.transform);
		RuntimeCharacterTimelineTestBackgroundManager runtimeCharacterTimelineTestBackgroundManager = RuntimeCharacterTimelineTestBackgroundManager.IMEHFOJFKKB;
		FGHIOHCPJCF.SetActive(runtimeCharacterTimelineTestBackgroundManager == null || !runtimeCharacterTimelineTestBackgroundManager.HEFMGNKCGDO);
		FGJEHPIJONO(FGHIOHCPJCF);
		AIBINEHLKMM(FGHIOHCPJCF);
		KIKJMPMHBMG = EICKOKPLAJM;
		if (HEFPNHOCGAE)
		{
			IJHMDPLPOKG(EICKOKPLAJM, FGHIOHCPJCF);
		}
		MPFHIJHNEIP = text;
		LoggerHelper.Info("[CharacterTestActor] model=" + text);
		return FGHIOHCPJCF;
	}

	public static OOEDOMCFFAM KMPJGHMLCAM(uint GLMHFKJLMDP)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null || dataById.AAJCEDDLHAD == null || dataById.AAJCEDDLHAD.Count == 0)
		{
			return null;
		}
		OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.AAJCEDDLHAD[0]);
		if (dataById2 == null)
		{
			LoggerHelper.Error($"[CharacterTestActor] ClothesData 表里没有 {dataById.AAJCEDDLHAD[0]}");
		}
		return dataById2;
	}
}
