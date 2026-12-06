using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using FogOfWarRenderer;
using GF2.Message;
using Spine;
using UnityEngine;

public class EFHOOBPELFA : HDLEEHNMIDE
{
	[CompilerGenerated]
	private sealed class EIIKDPHNMOE
	{
		public Action onCompleted;

		internal void IEIJLPNFMCK(GFSpine spine)
		{
			onCompleted?.Invoke();
		}

		public EIIKDPHNMOE()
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
	private sealed class DJLIGFBCINN
	{
		public Action onCompleted;

		internal void PBACJNFPPCL(GFSpine spine)
		{
			onCompleted?.Invoke();
		}

		public DJLIGFBCINN()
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
	private sealed class JDIJFOJFMBM
	{
		public EFHOOBPELFA _003C_003E4__this;

		public Vector3 localPos;

		public Action complete;

		internal void GMBLGDPJACE(float x)
		{
			_003C_003E4__this.ANKAOONOMAO.transform.localPosition = localPos.KCLNMEODEMN(x);
		}

		internal void HMHIDACOGAN()
		{
			complete?.Invoke();
		}

		public JDIJFOJFMBM()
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

		internal float JJHDACKMHJK()
		{
			return _003C_003E4__this.ANKAOONOMAO.transform.localPosition.x;
		}
	}

	private Transform LGFEFCNHLBF;

	private GameObject ACJNKCJIGAD;

	private HIKBIPGBMCJ EEEDHAJELCN;

	private GameObject BDADFOGMDCG;

	private FogOfWarExplorer LPPPELGCGEO;

	private GFSpine ANKAOONOMAO;

	private Tweener AGHPMKJKPIJ;

	private KNEIEALBCIK.FPLOKCHOLEE LNLINLBOIGA = KNEIEALBCIK.FPLOKCHOLEE.Right;

	private KNEIEALBCIK.FPHCDCHJHEO JDDNLJFCIPO = KNEIEALBCIK.FPHCDCHJHEO.Bottom;

	private int HKMDEKDPKFD;

	private bool HNLNOGBIPGE;

	public Vector3 DIGBPALPCIE()
	{
		return LGFEFCNHLBF.position;
	}

	public void PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN ANLACDKGNHD, bool ABIFNFEAIOP, Spine.AnimationState.TrackEntryDelegate HNLPNIFPNNG = null)
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return;
		}
		if (!KNEIEALBCIK.JMDFLDCCNIA.TryGetValue((int)ANLACDKGNHD, out var value))
		{
			JPEAOPCAEDK.MLMGJKIELBH($"Spine:{EEEDHAJELCN.LOFOELMBDBM}, Not Find Anim: {ANLACDKGNHD}");
			return;
		}
		TrackEntry trackEntry = ANKAOONOMAO.PADJHECFOCO(value, ABIFNFEAIOP);
		if (HNLPNIFPNNG != null)
		{
			trackEntry.Complete += HNLPNIFPNNG;
		}
	}

	public Vector3 GGGDINFACOE()
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return Vector3.zero;
		}
		Vector3 localPosition = ANKAOONOMAO.transform.localPosition;
		localPosition.y += ANKAOONOMAO.MICLJJNHJEA.y;
		return LGFEFCNHLBF.TransformPoint(localPosition);
	}

	public virtual void IKFEKJOELCN(Vector3 OPADFCOKLIM)
	{
		LGFEFCNHLBF.position = OPADFCOKLIM;
	}

	public void ACJOBJIEFBO()
	{
		if (AGHPMKJKPIJ != null)
		{
			DOTween.Kill(AGHPMKJKPIJ);
		}
		ANKAOONOMAO.transform.localPosition.KCLNMEODEMN(0f);
	}

	private void PAHKIGOFAGM(string LJOKKHADJFE, UnityEngine.Object BPHHALPPCME, object KFGMKBJHBGB)
	{
		BDADFOGMDCG = (GameObject)BPHHALPPCME;
		if (!(BDADFOGMDCG == null))
		{
			BDADFOGMDCG.name = EEEDHAJELCN.LOFOELMBDBM;
			BDADFOGMDCG.transform.SetParent(LGFEFCNHLBF, worldPositionStays: false);
			BDADFOGMDCG.transform.localPosition = Vector3.zero;
			BDADFOGMDCG.layer = CKIHNPMHFCC();
			ANKAOONOMAO = BDADFOGMDCG.GetComponent<GFSpine>();
			ANKAOONOMAO.userData = EEEDHAJELCN;
			ANKAOONOMAO.MFIFILPBCGD(EEEDHAJELCN.LOFOELMBDBM);
			ANKAOONOMAO.PBEDHJLFBHF(EEEDHAJELCN.LOFOELMBDBM);
			PADJHECFOCO(KNEIEALBCIK.HIJFGJCLAKN.Idle, ABIFNFEAIOP: true);
			CHNPKOKJJID(KNEIEALBCIK.FPHCDCHJHEO.Bottom);
			GCOMOJDHOPL(LNLINLBOIGA);
			HNLNOGBIPGE = true;
			EEEDHAJELCN.JOBCHJPNNLB();
		}
	}

	private int CKIHNPMHFCC()
	{
		return KBEBLHEANKM.HFBHJCMDEBI;
	}

	public void JFDGPGHLCKL(float LMPKNNDBFFF, Action HNLPNIFPNNG = null)
	{
		DJLIGFBCINN CS_0024_003C_003E8__locals2 = new DJLIGFBCINN();
		CS_0024_003C_003E8__locals2.onCompleted = HNLPNIFPNNG;
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return;
		}
		DOTween.Kill(ACJNKCJIGAD);
		ANKAOONOMAO.JFDGPGHLCKL(LMPKNNDBFFF, (GFSpine spine) =>
		{
			CS_0024_003C_003E8__locals2.onCompleted?.Invoke();
		});
	}

	public virtual void LDDAGPILMGO(Vector3 LLKOLAIIBDB)
	{
		LGFEFCNHLBF.rotation = Quaternion.Euler(LLKOLAIIBDB);
	}

	public void GCOMOJDHOPL(KNEIEALBCIK.FPLOKCHOLEE PAPJDGEPNMB)
	{
		LNLINLBOIGA = PAPJDGEPNMB;
		if (ANKAOONOMAO != null && ANKAOONOMAO.KNGLGBNKODF != null)
		{
			ANKAOONOMAO.HACOGMHEFEM = LNLINLBOIGA != KNEIEALBCIK.FPLOKCHOLEE.Right;
		}
	}

	public void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
		}
		else
		{
			ANKAOONOMAO.DGGKOILCEBJ(NCAKKBGLALN);
		}
	}

	public bool LPBKNGMCMHM()
	{
		return HNLNOGBIPGE;
	}

	public void CMLLINHIJIF(float HIBJHKBGELE, Action MKHDLMMIPJG)
	{
		JDIJFOJFMBM CS_0024_003C_003E8__locals7 = new JDIJFOJFMBM();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		CS_0024_003C_003E8__locals7.complete = MKHDLMMIPJG;
		if (AGHPMKJKPIJ != null)
		{
			DOTween.Kill(AGHPMKJKPIJ);
		}
		CS_0024_003C_003E8__locals7.localPos = ANKAOONOMAO.transform.localPosition;
		AGHPMKJKPIJ = DOTween.To(() => CS_0024_003C_003E8__locals7._003C_003E4__this.ANKAOONOMAO.transform.localPosition.x, (float x) =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.ANKAOONOMAO.transform.localPosition = CS_0024_003C_003E8__locals7.localPos.KCLNMEODEMN(x);
		}, HIBJHKBGELE, 0.3f);
		AGHPMKJKPIJ.onComplete = () =>
		{
			CS_0024_003C_003E8__locals7.complete?.Invoke();
		};
	}

	private void OCODCBAEOCH()
	{
		Singleton<JIHMNDGPNMF>.Instance.HDJBHLLKGNP(EEEDHAJELCN.LOFOELMBDBM, PAHKIGOFAGM);
	}

	public void FEEKDCBABFF(int MOJFEFKDEPO)
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return;
		}
		HKMDEKDPKFD = MOJFEFKDEPO;
		ANKAOONOMAO.CJGPGBEDFBF = (int)(JDDNLJFCIPO + HKMDEKDPKFD);
	}

	public GameObject GBNCDMBLKMC()
	{
		return ACJNKCJIGAD;
	}

	public void NMJBENFMHEF(Vector3 NLEPJEHDPIN)
	{
		LGFEFCNHLBF.localScale = NLEPJEHDPIN;
	}

	public void LDBHIPMNKLN(float MKLGCENPBKL)
	{
		if (!(ANKAOONOMAO == null))
		{
			ANKAOONOMAO.AEGBKIDCNEK.JIOBDPLJEBO(MKLGCENPBKL);
		}
	}

	public bool GENHMNKEKID()
	{
		return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(Singleton<GAHOKFNCHNN>.Instance.NKAPEHMHMDB), ANKAOONOMAO.OIIJCLGOLKF);
	}

	public uint KEONPIGAJJB()
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return 0u;
		}
		return (uint)JDDNLJFCIPO;
	}

	public void EKPALGJNNIE(float LMPKNNDBFFF, Action HNLPNIFPNNG = null)
	{
		EIIKDPHNMOE CS_0024_003C_003E8__locals2 = new EIIKDPHNMOE();
		CS_0024_003C_003E8__locals2.onCompleted = HNLPNIFPNNG;
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return;
		}
		DOTween.Kill(ACJNKCJIGAD);
		ANKAOONOMAO.EKPALGJNNIE(LMPKNNDBFFF, (GFSpine spine) =>
		{
			CS_0024_003C_003E8__locals2.onCompleted?.Invoke();
		});
	}

	public void MADIPFCCMIB(KNEIEALBCIK.CJDDKPOPEKM JEMMDMDKIJK)
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return;
		}
		SpineEffectController.NIAPFFGHNHP pAPJDGEPNMB = ((JEMMDMDKIJK != KNEIEALBCIK.CJDDKPOPEKM.Selected) ? SpineEffectController.NIAPFFGHNHP.Selectable : SpineEffectController.NIAPFFGHNHP.Selected);
		ANKAOONOMAO.EBOMBLPIGNE(pAPJDGEPNMB);
	}

	public void MHPLJOKMBAP()
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
		}
		else
		{
			ANKAOONOMAO.HAAIFIPANFC();
		}
	}

	public void GCOIBHGFMOC()
	{
		DOTween.Kill(ACJNKCJIGAD);
		if (BDADFOGMDCG != null)
		{
			ANKAOONOMAO.DGGKOILCEBJ(1f);
			ANKAOONOMAO.HAAIFIPANFC();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BDADFOGMDCG);
		}
		if (ACJNKCJIGAD != null)
		{
			UnityEngine.Object.Destroy(ACJNKCJIGAD);
		}
	}

	public void CHNPKOKJJID(KNEIEALBCIK.FPHCDCHJHEO OEDHDOMEKDI)
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return;
		}
		JDDNLJFCIPO = OEDHDOMEKDI;
		ANKAOONOMAO.CJGPGBEDFBF = (int)(JDDNLJFCIPO + HKMDEKDPKFD);
	}

	public EFHOOBPELFA(HIKBIPGBMCJ HLENOEFFOKD, Transform NMMILDIJDLE = null)
	{
		ACJNKCJIGAD = new GameObject(HLENOEFFOKD.LOFOELMBDBM);
		LGFEFCNHLBF = ACJNKCJIGAD.transform;
		LPPPELGCGEO = ACJNKCJIGAD.GGIKAPJFCNL<FogOfWarExplorer>();
		LPPPELGCGEO.fovType = FOVType.Circular;
		LPPPELGCGEO.INJEPMGBMBH(3f);
		EEEDHAJELCN = HLENOEFFOKD;
		if (NMMILDIJDLE != null)
		{
			LGFEFCNHLBF.SetParent(NMMILDIJDLE.gameObject.transform, worldPositionStays: false);
		}
		OCODCBAEOCH();
	}

	public Vector3 MEAPNABCPIA()
	{
		if (ANKAOONOMAO == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH("Spine 还未加载完成");
			return Vector3.zero;
		}
		Vector3 localPosition = ANKAOONOMAO.transform.localPosition;
		localPosition.x -= ANKAOONOMAO.MICLJJNHJEA.x / 2f;
		localPosition.y += ANKAOONOMAO.MICLJJNHJEA.y;
		return LGFEFCNHLBF.TransformPoint(localPosition);
	}

	public void LFOBCGNGCPB()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.OnClickActor, EEEDHAJELCN, this);
	}
}
