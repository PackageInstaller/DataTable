using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using LogEngine;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class OCCJAAEHIOF : BDCLPAOIKGP
{
	[CompilerGenerated]
	private sealed class NBKHLIBNADN
	{
		public OCCJAAEHIOF _003C_003E4__this;

		public Action<bool> moveEndAction;

		public NBKHLIBNADN()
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

		internal void PHOCCDAMHKP()
		{
			moveEndAction?.Invoke(obj: true);
		}

		internal void LKKCGFGGIDK(Vector3 x)
		{
			_003C_003E4__this.EEEDHAJELCN.IKFEKJOELCN(x);
		}

		internal Vector3 FBFFPKOBLOD()
		{
			return _003C_003E4__this.EEEDHAJELCN.DIGBPALPCIE();
		}
	}

	[CompilerGenerated]
	private sealed class MOPKKMBIHLK
	{
		public OCCJAAEHIOF _003C_003E4__this;

		public int trackIndex;

		public string animationName;

		public MOPKKMBIHLK()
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

		internal void EBPPODBMPEP(TrackEntry trackEntry)
		{
			_003C_003E4__this.ANKAOONOMAO.LDCBIHFPLKK(trackIndex, animationName, LDIKKALICGJ: false);
		}
	}

	protected ActivityKittyCafeModel EEEDHAJELCN;

	protected GameObject ACJNKCJIGAD;

	protected Transform LGFEFCNHLBF;

	protected GameObject BDADFOGMDCG;

	private GFSpine ANKAOONOMAO;

	protected MFACDEPEBID.BAKJDKGDFNI LNLINLBOIGA = MFACDEPEBID.BAKJDKGDFNI.Right;

	private MFACDEPEBID.HMEDDFFJJJG JDDNLJFCIPO = MFACDEPEBID.HMEDDFFJJJG.Level1;

	private int HKMDEKDPKFD;

	private Tweener AIJIPAMPBFC;

	private ButtonEventTriggerListener NHDIGDKHCHO;

	protected bool HNLNOGBIPGE;

	protected Transform IDFFKCOGDOH;

	private Action OBCBPFPFOEO;

	private Action<bool> IIEIHNFDAEC;

	protected float MIEILFAFMLF;

	protected float PPPCMGGLAEH;

	private int IIBKACPKGLA = Shader.PropertyToID("_Cutoff");

	private int HHKIFAJEFHC = Shader.PropertyToID("_ZWrite");

	private bool OHJLAFHGBBN;

	protected virtual void LMJCCCKCIGF()
	{
		OCODCBAEOCH();
	}

	protected void JGAEAJCIHPI()
	{
		Renderer component = BDADFOGMDCG.GetComponent<Renderer>();
		if (component != null)
		{
			MIEILFAFMLF = component.bounds.size.x;
		}
	}

	public float PJJNEDBFLAF()
	{
		if (null == BDADFOGMDCG)
		{
			return float.MaxValue;
		}
		BoxCollider component = BDADFOGMDCG.GetComponent<BoxCollider>();
		if (null == component)
		{
			return float.MaxValue;
		}
		ActivityKittyCafePlayer activityKittyCafePlayer = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IOJEAFJFLEL;
		if (null == activityKittyCafePlayer)
		{
			return float.MaxValue;
		}
		if (EEEDHAJELCN.FFBPLOIDHDG == 101)
		{
			List<uint> list = Singleton<LMAIIFAKIDH>.Instance.DFNPBBMMBIL();
			if (list == null || list.Count == 0)
			{
				return float.MaxValue;
			}
		}
		Vector3 vector = activityKittyCafePlayer.DIGBPALPCIE();
		Vector3 b = component.ClosestPointOnBounds(vector);
		return Vector3.Distance(vector, b);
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

	public GameObject GBNCDMBLKMC()
	{
		return ACJNKCJIGAD;
	}

	public void LDCBIHFPLKK(int MAPPOCOBJGK, string LFGOCJJOAIB)
	{
		MOPKKMBIHLK CS_0024_003C_003E8__locals10 = new MOPKKMBIHLK();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.trackIndex = MAPPOCOBJGK;
		CS_0024_003C_003E8__locals10.animationName = LFGOCJJOAIB;
		if (EEEDHAJELCN.NMNNDHHFFIC == 2)
		{
			TrackEntry trackEntry = ANKAOONOMAO.PGDLEPENCMN.SetAnimation(CS_0024_003C_003E8__locals10.trackIndex, CS_0024_003C_003E8__locals10.animationName, loop: false);
			float animationEnd = trackEntry.AnimationEnd;
			float num = 6f;
			float trackTime = animationEnd - num;
			trackEntry.TrackTime = trackTime;
			trackEntry.Complete += (TrackEntry trackEntry2) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.ANKAOONOMAO.LDCBIHFPLKK(CS_0024_003C_003E8__locals10.trackIndex, CS_0024_003C_003E8__locals10.animationName, LDIKKALICGJ: false);
			};
		}
		else
		{
			ANKAOONOMAO.LDCBIHFPLKK(CS_0024_003C_003E8__locals10.trackIndex, CS_0024_003C_003E8__locals10.animationName);
		}
	}

	public void GHLECOCMHFL()
	{
		DOTween.Kill(ACJNKCJIGAD);
		IIEIHNFDAEC?.Invoke(obj: false);
	}

	public void DPMPFJECIFM()
	{
		ANKAOONOMAO.DJIKJFKEIFF(1, 0f);
	}

	public float AAMMBGGAHPB()
	{
		return MIEILFAFMLF;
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

	public float PHKINIMLLPN()
	{
		return PPPCMGGLAEH;
	}

	public virtual void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		LGFEFCNHLBF.position = OPADFCOKLIM;
	}

	public void MMGIFABKEFM()
	{
		BoxCollider component = BDADFOGMDCG.GetComponent<BoxCollider>();
		if (!(null == component))
		{
			PPPCMGGLAEH = component.size.x / 2f;
		}
	}

	public void NMJBENFMHEF(Vector3 NLEPJEHDPIN)
	{
		LGFEFCNHLBF.localScale = NLEPJEHDPIN;
	}

	public float MKJLIHJPIJI(string LFGOCJJOAIB)
	{
		if (null == ANKAOONOMAO || null == ANKAOONOMAO.spine || ANKAOONOMAO.spine.Skeleton == null || ANKAOONOMAO.spine.Skeleton.Data == null)
		{
			return 0f;
		}
		return ANKAOONOMAO.LDLIOMMPMLA(LFGOCJJOAIB)?.Duration ?? 0f;
	}

	public void ENAOHNBNLNG(Vector3 OPADFCOKLIM, Action<bool> IIEIHNFDAEC = null, bool HHDAJADNEMG = false)
	{
		NBKHLIBNADN CS_0024_003C_003E8__locals6 = new NBKHLIBNADN();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.moveEndAction = IIEIHNFDAEC;
		float a = Vector3.Distance(DIGBPALPCIE(), OPADFCOKLIM) / MFACDEPEBID.AKCLENMNPLF;
		a = Mathf.Max(a, 0.01f);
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

	public void MHPLJOKMBAP()
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
		}
		else
		{
			ANKAOONOMAO.HAAIFIPANFC();
		}
	}

	public Vector3 EMJKLFHGECA()
	{
		if (null == BDADFOGMDCG)
		{
			return Vector3.zero;
		}
		BoxCollider component = BDADFOGMDCG.GetComponent<BoxCollider>();
		if (null == component)
		{
			return Vector3.zero;
		}
		ActivityKittyCafePlayer activityKittyCafePlayer = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IOJEAFJFLEL;
		if (null == activityKittyCafePlayer)
		{
			return Vector3.zero;
		}
		Vector3 position = activityKittyCafePlayer.DIGBPALPCIE();
		return component.ClosestPointOnBounds(position);
	}

	public Vector3 DIGBPALPCIE()
	{
		return LGFEFCNHLBF.position;
	}

	public void PHELMPIFJOB(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		PADJHECFOCO(1, IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	public GFSpine JPMNIPPIEKN()
	{
		return ANKAOONOMAO;
	}

	public virtual Vector3 JOAJJJMMHIC()
	{
		if (null != IDFFKCOGDOH)
		{
			return IDFFKCOGDOH.position;
		}
		return new Vector3(10000f, 10000f, 0f);
	}

	public virtual void GCOMOJDHOPL(MFACDEPEBID.BAKJDKGDFNI PAPJDGEPNMB)
	{
		LNLINLBOIGA = PAPJDGEPNMB;
		if (ANKAOONOMAO != null && ANKAOONOMAO.KNGLGBNKODF != null)
		{
			ANKAOONOMAO.HACOGMHEFEM = LNLINLBOIGA != MFACDEPEBID.BAKJDKGDFNI.Right;
		}
	}

	public OCCJAAEHIOF(ActivityKittyCafeModel HLENOEFFOKD, string LOFOELMBDBM, Transform NMMILDIJDLE = null)
	{
		ACJNKCJIGAD = HLENOEFFOKD.gameObject;
		ACJNKCJIGAD.name = LOFOELMBDBM;
		LGFEFCNHLBF = ACJNKCJIGAD.transform;
		EEEDHAJELCN = HLENOEFFOKD;
		if (NMMILDIJDLE != null)
		{
			LGFEFCNHLBF.SetParent(NMMILDIJDLE.gameObject.transform, worldPositionStays: false);
		}
		LMJCCCKCIGF();
	}

	public void NBKKGGLJIID(GameObject PJIBLJBPEAO)
	{
		OBCBPFPFOEO?.Invoke();
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.OnClickActor, EEEDHAJELCN, this);
	}

	public void CLDHMDLKHHP(Action JJKNCOLEFOO)
	{
		BoxCollider[] componentsInChildren = BDADFOGMDCG.GetComponentsInChildren<BoxCollider>();
		if (componentsInChildren == null || componentsInChildren.Length <= 1)
		{
			BDADFOGMDCG.GGIKAPJFCNL<GFButton>();
			NHDIGDKHCHO = ButtonEventTriggerListener.GMBACJEEACH(BDADFOGMDCG);
			NHDIGDKHCHO.onClick = NBKKGGLJIID;
			NHDIGDKHCHO.onEnter = LBLKBPDKPEL;
			NHDIGDKHCHO.onExit = KGIAMOJICPN;
		}
		else
		{
			BoxCollider[] array = componentsInChildren;
			foreach (BoxCollider boxCollider in array)
			{
				if (!(boxCollider.gameObject == BDADFOGMDCG.gameObject))
				{
					boxCollider.gameObject.GGIKAPJFCNL<GFButton>();
					ButtonEventTriggerListener buttonEventTriggerListener = ButtonEventTriggerListener.GMBACJEEACH(boxCollider);
					buttonEventTriggerListener.onClick = NBKKGGLJIID;
					buttonEventTriggerListener.onEnter = LBLKBPDKPEL;
					buttonEventTriggerListener.onExit = KGIAMOJICPN;
				}
			}
		}
		OBCBPFPFOEO = JJKNCOLEFOO;
	}

	public virtual void KGIAMOJICPN(GameObject PJIBLJBPEAO)
	{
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

	protected int CKIHNPMHFCC()
	{
		return KBEBLHEANKM.HFBHJCMDEBI;
	}

	public void DDKKDEEKJDC()
	{
		ANKAOONOMAO.DJIKJFKEIFF(0, 0f);
	}

	public virtual void LBLKBPDKPEL(GameObject PJIBLJBPEAO)
	{
	}

	public void JCAGGFOAOOJ(string IFJKIICMFLO, bool ABIFNFEAIOP = true, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		PADJHECFOCO(0, IFJKIICMFLO, ABIFNFEAIOP, HNLPNIFPNNG);
	}

	public virtual void LDDAGPILMGO(Vector3 LLKOLAIIBDB)
	{
		LGFEFCNHLBF.rotation = Quaternion.Euler(LLKOLAIIBDB);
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
		uint num = ((EEEDHAJELCN.NBGBMEBFKEK != null) ? EEEDHAJELCN.NBGBMEBFKEK.LCHMEGGPHNH : 0u);
		BDADFOGMDCG.name = $"{EEEDHAJELCN.LOFOELMBDBM} : {EEEDHAJELCN.FFBPLOIDHDG}, PathId : {num}";
		LGFEFCNHLBF.name = $"{EEEDHAJELCN.LOFOELMBDBM} : {EEEDHAJELCN.FFBPLOIDHDG}, PathId : {num}";
		BDADFOGMDCG.transform.SetParent(LGFEFCNHLBF, worldPositionStays: false);
		BDADFOGMDCG.transform.localPosition = Vector3.zero;
		BDADFOGMDCG.layer = CKIHNPMHFCC();
		if (EEEDHAJELCN.NMNNDHHFFIC == 2)
		{
			BDADFOGMDCG.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		}
		else
		{
			BDADFOGMDCG.transform.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		}
		ANKAOONOMAO = BDADFOGMDCG.GetComponent<GFSpine>();
		ANKAOONOMAO.userData = EEEDHAJELCN;
		DFGBMGNIAOB(NMBFAHLNFFF: true);
		CHNPKOKJJID(MFACDEPEBID.HMEDDFFJJJG.Level1);
		GCOMOJDHOPL(LNLINLBOIGA);
		if (BDADFOGMDCG.GetComponentInChildren<BoxCollider>() != null)
		{
			EEEDHAJELCN.CLDHMDLKHHP(() =>
			{
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.AEGIDENGAHP(EEEDHAJELCN);
			});
		}
		HNLNOGBIPGE = true;
		MPBNLKINNMC();
		MMGIFABKEFM();
		GFSpine componentInChildren = BDADFOGMDCG.GetComponentInChildren<GFSpine>();
		if (componentInChildren != null)
		{
			componentInChildren.PBEDHJLFBHF(EEEDHAJELCN.LOFOELMBDBM);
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
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.HPIAPGKEMON();
	}

	public bool LPBKNGMCMHM()
	{
		return HNLNOGBIPGE;
	}

	public void MADIPFCCMIB(MFACDEPEBID.FDBCFAFBGMP JEMMDMDKIJK)
	{
		if (ANKAOONOMAO == null)
		{
			LoggerHelper.Error("Spine 还未加载完成");
			return;
		}
		SpineEffectController.NIAPFFGHNHP pAPJDGEPNMB = ((JEMMDMDKIJK != MFACDEPEBID.FDBCFAFBGMP.Selected) ? SpineEffectController.NIAPFFGHNHP.Selectable : SpineEffectController.NIAPFFGHNHP.Selected);
		ANKAOONOMAO.EBOMBLPIGNE(pAPJDGEPNMB);
	}

	protected virtual void MPBNLKINNMC()
	{
		SkeletonUtilityBone skeletonUtilityBone = ANKAOONOMAO.AIJDBFHKCBJ("Ui_Upper");
		if (null != skeletonUtilityBone)
		{
			IDFFKCOGDOH = skeletonUtilityBone.transform;
		}
	}

	private void OCODCBAEOCH()
	{
		if (EEEDHAJELCN.NMNNDHHFFIC == 2 || EEEDHAJELCN.NMNNDHHFFIC == 6)
		{
			CLOCNNANHPN cLOCNNANHPN = new CLOCNNANHPN(EEEDHAJELCN.FFBPLOIDHDG, LGFEFCNHLBF);
			cLOCNNANHPN.JPGNMHPJGCI(PAHKIGOFAGM);
			cLOCNNANHPN.BKEKONHMMOE();
		}
		else if (EEEDHAJELCN.NMNNDHHFFIC == 1 || EEEDHAJELCN.NMNNDHHFFIC == 3)
		{
			OHJLAFHGBBN = true;
			if (EEEDHAJELCN.LOFOELMBDBM.EndsWith("_F"))
			{
				Singleton<JIHMNDGPNMF>.Instance.INAMAANCGNF("customer_F", PAHKIGOFAGM);
			}
			if (EEEDHAJELCN.LOFOELMBDBM.EndsWith("_M"))
			{
				Singleton<JIHMNDGPNMF>.Instance.INAMAANCGNF("customer_M", PAHKIGOFAGM);
			}
		}
		else if (EEEDHAJELCN.NMNNDHHFFIC == 4)
		{
			Singleton<JIHMNDGPNMF>.Instance.LPBOJIEKONB(EEEDHAJELCN.LOFOELMBDBM, PAHKIGOFAGM);
		}
		else
		{
			Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(EEEDHAJELCN.LOFOELMBDBM, PAHKIGOFAGM);
		}
	}

	public virtual void GCOIBHGFMOC()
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
				}
				ANKAOONOMAO.DGGKOILCEBJ(1f);
				ANKAOONOMAO.HAAIFIPANFC();
			}
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
		}
		if (LGFEFCNHLBF != null)
		{
			UnityEngine.Object.Destroy(LGFEFCNHLBF.gameObject);
		}
	}

	[CompilerGenerated]
	private void MJFEINGONAA()
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.AEGIDENGAHP(EEEDHAJELCN);
	}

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

	public void LFLKIPPACEA()
	{
		AIJIPAMPBFC.Kill();
	}
}
