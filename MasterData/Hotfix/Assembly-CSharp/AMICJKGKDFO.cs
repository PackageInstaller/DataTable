using System;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;

public class AMICJKGKDFO : BDCLPAOIKGP
{
	[CompilerGenerated]
	private sealed class LEBMHMLNCHK
	{
		public AMICJKGKDFO _003C_003E4__this;

		public Action<bool> moveEndAction;

		internal void PHOCCDAMHKP()
		{
			moveEndAction?.Invoke(obj: true);
		}

		public LEBMHMLNCHK()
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

		internal Vector3 FBFFPKOBLOD()
		{
			return _003C_003E4__this.EEEDHAJELCN.DIGBPALPCIE();
		}

		internal void LKKCGFGGIDK(Vector3 x)
		{
			_003C_003E4__this.EEEDHAJELCN.IKFEKJOELCN(x);
		}
	}

	protected ActivityKittyCafePlayer EEEDHAJELCN;

	protected GameObject ACJNKCJIGAD;

	protected Transform LGFEFCNHLBF;

	protected GameObject BDADFOGMDCG;

	private GFSpine ANKAOONOMAO;

	protected MFACDEPEBID.BAKJDKGDFNI LNLINLBOIGA = MFACDEPEBID.BAKJDKGDFNI.Right;

	private MFACDEPEBID.HMEDDFFJJJG JDDNLJFCIPO = MFACDEPEBID.HMEDDFFJJJG.Level1;

	private int HKMDEKDPKFD;

	private Tweener AIJIPAMPBFC;

	protected bool HNLNOGBIPGE;

	protected Transform IDFFKCOGDOH;

	private Action OBCBPFPFOEO;

	private Action<bool> IIEIHNFDAEC;

	protected float MIEILFAFMLF;

	protected float PPPCMGGLAEH;

	private int IIBKACPKGLA = Shader.PropertyToID("_Cutoff");

	private int HHKIFAJEFHC = Shader.PropertyToID("_ZWrite");

	public void FEEKDCBABFF(int MOJFEFKDEPO)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
			return;
		}
		HKMDEKDPKFD = MOJFEFKDEPO;
		ANKAOONOMAO.CJGPGBEDFBF = (int)(JDDNLJFCIPO + HKMDEKDPKFD);
	}

	public GameObject GBNCDMBLKMC()
	{
		return ACJNKCJIGAD;
	}

	private void OCODCBAEOCH()
	{
		Singleton<JIHMNDGPNMF>.Instance.LPBOJIEKONB(EEEDHAJELCN.LOFOELMBDBM, PAHKIGOFAGM);
	}

	public void LFLKIPPACEA()
	{
		AIJIPAMPBFC?.Kill();
	}

	public void LDCBIHFPLKK(int MAPPOCOBJGK, string LFGOCJJOAIB)
	{
		ANKAOONOMAO.LDCBIHFPLKK(MAPPOCOBJGK, LFGOCJJOAIB);
	}

	public void NBKKGGLJIID(GameObject PJIBLJBPEAO)
	{
	}

	public void CLDHMDLKHHP(Action JJKNCOLEFOO)
	{
	}

	public Vector3 DIGBPALPCIE()
	{
		return LGFEFCNHLBF.position;
	}

	public float MKJLIHJPIJI(string LFGOCJJOAIB)
	{
		return ANKAOONOMAO.LDLIOMMPMLA(LFGOCJJOAIB)?.Duration ?? 0f;
	}

	public void ENAOHNBNLNG(Vector3 OPADFCOKLIM, Action<bool> IIEIHNFDAEC = null, bool HHDAJADNEMG = false)
	{
		LEBMHMLNCHK CS_0024_003C_003E8__locals6 = new LEBMHMLNCHK();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.moveEndAction = IIEIHNFDAEC;
		float num = Vector3.Distance(DIGBPALPCIE(), OPADFCOKLIM);
		float lOPKPOIIHDF = MFACDEPEBID.LOPKPOIIHDF;
		if (HHDAJADNEMG)
		{
			lOPKPOIIHDF = MFACDEPEBID.LOPKPOIIHDF;
		}
		float a = num / lOPKPOIIHDF;
		a = Mathf.Max(a, 0.01f);
		AIJIPAMPBFC?.Kill();
		AIJIPAMPBFC = DOTween.To(() => CS_0024_003C_003E8__locals6._003C_003E4__this.EEEDHAJELCN.DIGBPALPCIE(), (Vector3 x) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EEEDHAJELCN.IKFEKJOELCN(x);
		}, OPADFCOKLIM, a);
		AIJIPAMPBFC.SetTarget(GBNCDMBLKMC());
		AIJIPAMPBFC.SetEase(Ease.Linear);
		this.IIEIHNFDAEC = CS_0024_003C_003E8__locals6.moveEndAction;
		AIJIPAMPBFC.onComplete = () =>
		{
			CS_0024_003C_003E8__locals6.moveEndAction?.Invoke(obj: true);
		};
	}

	public void DPMPFJECIFM()
	{
		ANKAOONOMAO.DJIKJFKEIFF(1, 0f);
	}

	protected void JGAEAJCIHPI()
	{
		Renderer component = BDADFOGMDCG.GetComponent<Renderer>();
		if (component != null)
		{
			MIEILFAFMLF = component.bounds.size.x;
		}
	}

	protected virtual void MPBNLKINNMC()
	{
		SkeletonUtilityBone skeletonUtilityBone = ANKAOONOMAO.AIJDBFHKCBJ("Ui_Upper");
		if (null != skeletonUtilityBone)
		{
			IDFFKCOGDOH = skeletonUtilityBone.transform;
		}
	}

	public void DDKKDEEKJDC()
	{
		ANKAOONOMAO.DJIKJFKEIFF(0, 0f);
	}

	public virtual void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		LGFEFCNHLBF.position = OPADFCOKLIM;
	}

	public float PHKINIMLLPN()
	{
		return PPPCMGGLAEH;
	}

	public Vector3 EMJKLFHGECA()
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xA9*/;
	}

	private void DFGBMGNIAOB(bool NMBFAHLNFFF)
	{
		if (!(null == ANKAOONOMAO) && !(null == ANKAOONOMAO.spine) && ANKAOONOMAO.spine.Skeleton != null && ANKAOONOMAO.spine.Skeleton.Data != null)
		{
			Skin skin = ANKAOONOMAO.spine.Skeleton.Data.FindSkin("Open_Shadow");
			if (skin != null)
			{
				ANKAOONOMAO.DFGBMGNIAOB(NMBFAHLNFFF);
			}
		}
	}

	protected int CKIHNPMHFCC()
	{
		return KBEBLHEANKM.HFBHJCMDEBI;
	}

	public float PJJNEDBFLAF()
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public AMICJKGKDFO(ActivityKittyCafePlayer BPNAMLNEDMJ, string LOFOELMBDBM, Transform NMMILDIJDLE = null)
	{
		EEEDHAJELCN = BPNAMLNEDMJ;
		ACJNKCJIGAD = BPNAMLNEDMJ.gameObject;
		ACJNKCJIGAD.name = LOFOELMBDBM;
		LGFEFCNHLBF = ACJNKCJIGAD.transform;
		if (NMMILDIJDLE != null)
		{
			LGFEFCNHLBF.SetParent(NMMILDIJDLE.gameObject.transform, worldPositionStays: false);
		}
		LMJCCCKCIGF();
	}

	public virtual void LDDAGPILMGO(Vector3 LLKOLAIIBDB)
	{
		LGFEFCNHLBF.rotation = Quaternion.Euler(LLKOLAIIBDB);
	}

	public void PHELMPIFJOB(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		PADJHECFOCO(1, IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	private void PADJHECFOCO(int MAPPOCOBJGK, string IFJKIICMFLO, bool ABIFNFEAIOP, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
		}
		else
		{
			if (ANKAOONOMAO.KNGLGBNKODF == null)
			{
				return;
			}
			Spine.Animation animation = ANKAOONOMAO.LDLIOMMPMLA(IFJKIICMFLO);
			if (animation != null)
			{
				TrackEntry trackEntry = ANKAOONOMAO.PADJHECFOCO(MAPPOCOBJGK, IFJKIICMFLO, ABIFNFEAIOP);
				if (HNLPNIFPNNG != null)
				{
					trackEntry.Complete += HNLPNIFPNNG;
				}
			}
		}
	}

	public bool LPBKNGMCMHM()
	{
		return HNLNOGBIPGE;
	}

	public uint KEONPIGAJJB()
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
			return 0u;
		}
		return (uint)JDDNLJFCIPO;
	}

	public void JCAGGFOAOOJ(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		PADJHECFOCO(0, IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	private void PAHKIGOFAGM(string LJOKKHADJFE, UnityEngine.Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		if (null == EEEDHAJELCN)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD((GameObject)BPHHALPPCME);
			return;
		}
		BDADFOGMDCG = (GameObject)BPHHALPPCME;
		if (BDADFOGMDCG == null)
		{
			return;
		}
		BDADFOGMDCG.name = EEEDHAJELCN.LOFOELMBDBM ?? "";
		BDADFOGMDCG.transform.SetParent(LGFEFCNHLBF, worldPositionStays: false);
		BDADFOGMDCG.transform.localPosition = Vector3.zero;
		BDADFOGMDCG.layer = CKIHNPMHFCC();
		ANKAOONOMAO = BDADFOGMDCG.GetComponent<GFSpine>();
		ANKAOONOMAO.userData = EEEDHAJELCN;
		DFGBMGNIAOB(NMBFAHLNFFF: true);
		ANKAOONOMAO.PBEDHJLFBHF(EEEDHAJELCN.LOFOELMBDBM);
		CHNPKOKJJID(MFACDEPEBID.HMEDDFFJJJG.Level1);
		GCOMOJDHOPL(LNLINLBOIGA);
		HNLNOGBIPGE = true;
		MPBNLKINNMC();
		MMGIFABKEFM();
		GFSpine componentInChildren = BDADFOGMDCG.GetComponentInChildren<GFSpine>();
		if (componentInChildren != null)
		{
			componentInChildren.gameObject.GGIKAPJFCNL<SortingGroup>();
			Material sharedMaterial = componentInChildren.GetComponent<MeshRenderer>().sharedMaterial;
			if (null != sharedMaterial)
			{
				sharedMaterial.renderQueue = 3000;
				sharedMaterial.SetFloat(IIBKACPKGLA, 0.25f);
				sharedMaterial.SetInt(HHKIFAJEFHC, 1);
			}
		}
		EEEDHAJELCN.PAHKIGOFAGM();
		JGAEAJCIHPI();
	}

	public GFSpine JPMNIPPIEKN()
	{
		return ANKAOONOMAO;
	}

	public void CHNPKOKJJID(MFACDEPEBID.HMEDDFFJJJG OEDHDOMEKDI)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
		}
		else
		{
			ANKAOONOMAO.CJGPGBEDFBF = (int)(JDDNLJFCIPO + HKMDEKDPKFD);
		}
	}

	protected virtual void LMJCCCKCIGF()
	{
		OCODCBAEOCH();
	}

	public virtual Vector3 JOAJJJMMHIC()
	{
		if (null != IDFFKCOGDOH)
		{
			return IDFFKCOGDOH.position;
		}
		return Vector3.zero;
	}

	public float AAMMBGGAHPB()
	{
		return MIEILFAFMLF;
	}

	public virtual void GCOMOJDHOPL(MFACDEPEBID.BAKJDKGDFNI PAPJDGEPNMB)
	{
		LNLINLBOIGA = PAPJDGEPNMB;
		if (ANKAOONOMAO != null && ANKAOONOMAO.KNGLGBNKODF != null)
		{
			ANKAOONOMAO.HACOGMHEFEM = LNLINLBOIGA != MFACDEPEBID.BAKJDKGDFNI.Right;
		}
	}

	public void MMGIFABKEFM()
	{
		BoxCollider component = BDADFOGMDCG.GetComponent<BoxCollider>();
		if (!(null == component))
		{
			PPPCMGGLAEH = component.size.x / 2f;
		}
	}

	public void GCOIBHGFMOC()
	{
		DOTween.Kill(ACJNKCJIGAD);
		if (BDADFOGMDCG != null)
		{
			if (ANKAOONOMAO != null)
			{
				ANKAOONOMAO.gameObject.GGIKAPJFCNL<SortingGroup>();
				Material sharedMaterial = ANKAOONOMAO.GetComponent<MeshRenderer>().sharedMaterial;
				if (null != sharedMaterial)
				{
					sharedMaterial.SetFloat(IIBKACPKGLA, 0.25f);
					sharedMaterial.SetInt(HHKIFAJEFHC, 0);
					ANKAOONOMAO.DGGKOILCEBJ(1f);
					ANKAOONOMAO.HAAIFIPANFC();
				}
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
		}
		if (LGFEFCNHLBF != null)
		{
			UnityEngine.Object.Destroy(LGFEFCNHLBF.gameObject);
		}
	}

	public void GHLECOCMHFL()
	{
		DOTween.Kill(ACJNKCJIGAD);
		IIEIHNFDAEC?.Invoke(obj: false);
	}

	public void NMJBENFMHEF(Vector3 NLEPJEHDPIN)
	{
		LGFEFCNHLBF.localScale = NLEPJEHDPIN;
	}
}
