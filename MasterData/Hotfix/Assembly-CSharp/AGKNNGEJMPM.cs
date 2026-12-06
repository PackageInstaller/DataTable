using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class AGKNNGEJMPM : OCCJAAEHIOF
{
	private ActivityKittycafe2ArticleModel DJBAGMGEOEH;

	private SpineEffectController LJHIIPODHOC;

	private string HHPJEJAJODP = "Upgrade_FX";

	private Transform ABHJJMMJCMO;

	private Transform LHKHFCAGMAP;

	private AJKNCHEJGEA PAHILHLKODI;

	public AGKNNGEJMPM(ActivityKittyCafeModel HLENOEFFOKD, string LOFOELMBDBM, Transform NMMILDIJDLE = null)
		: base(HLENOEFFOKD, LOFOELMBDBM, NMMILDIJDLE)
	{
		DJBAGMGEOEH = EEEDHAJELCN as ActivityKittycafe2ArticleModel;
	}

	protected override void LMJCCCKCIGF()
	{
		Singleton<JIHMNDGPNMF>.Instance.FAOLJCMFECE(EEEDHAJELCN.LOFOELMBDBM, PAHKIGOFAGM);
	}

	[CompilerGenerated]
	private void EIFFFAOPAEF()
	{
		MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.LHLBCFPFCGL(DJBAGMGEOEH);
	}

	public override void GCOMOJDHOPL(MFACDEPEBID.BAKJDKGDFNI PAPJDGEPNMB)
	{
		switch (PAPJDGEPNMB)
		{
		case MFACDEPEBID.BAKJDKGDFNI.Left:
			BDADFOGMDCG.transform.localScale = new Vector3(-1f, 1f, 1f);
			break;
		case MFACDEPEBID.BAKJDKGDFNI.Right:
			BDADFOGMDCG.transform.localScale = new Vector3(1f, 1f, 1f);
			break;
		}
	}

	public void MACBHLPMPPL()
	{
		ActivityKittycafe2ArticleModel activityKittycafe2ArticleModel = (ActivityKittycafe2ArticleModel)EEEDHAJELCN;
		if (!activityKittycafe2ArticleModel.IsUpdateLevel || null == ABHJJMMJCMO)
		{
			return;
		}
		ABHJJMMJCMO.GGIKAPJFCNL<AutoCloseParticle>();
		if (null != LHKHFCAGMAP)
		{
			LHKHFCAGMAP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		ABHJJMMJCMO.KJKHOEOBEPE(JLDANEKNAAH: true);
		PAHILHLKODI?.OFCHJEBIIKP();
		PAHILHLKODI = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.167f, (object BPHHALPPCME) =>
		{
			if (null != LHKHFCAGMAP)
			{
				LHKHFCAGMAP.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		});
		activityKittycafe2ArticleModel.IsUpdateLevel = false;
	}

	[CompilerGenerated]
	private void PCPABFBGAIE(object BPHHALPPCME)
	{
		if (null != LHKHFCAGMAP)
		{
			LHKHFCAGMAP.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public override void LBLKBPDKPEL(GameObject PJIBLJBPEAO)
	{
		SpineEffectController spineEffectController = null;
		MeshRenderer component = PJIBLJBPEAO.GetComponent<MeshRenderer>();
		spineEffectController = ((!(null != component)) ? LJHIIPODHOC : PJIBLJBPEAO.GGIKAPJFCNL<SpineEffectController>());
		if (!MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.FANCCKDPKHH())
		{
			if (null != spineEffectController && !MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.EELCMEKGKPH)
			{
				spineEffectController.BCKNIOOMPJF(NMBFAHLNFFF: false, Color.white);
			}
			return;
		}
		base.LBLKBPDKPEL(PJIBLJBPEAO);
		if (null != spineEffectController)
		{
			spineEffectController.BCKNIOOMPJF(NMBFAHLNFFF: true, BJELBPNBMGF.JPDCCPKBBJJ("EFEFEF"));
		}
	}

	public override Vector3 JOAJJJMMHIC()
	{
		if (null == IDFFKCOGDOH)
		{
			return base.JOAJJJMMHIC();
		}
		return IDFFKCOGDOH.position;
	}

	protected override void MPBNLKINNMC()
	{
		IDFFKCOGDOH = BDADFOGMDCG.transform.Find("Ui_Upper");
	}

	public override void GCOIBHGFMOC()
	{
		base.GCOIBHGFMOC();
		PAHILHLKODI?.OFCHJEBIIKP();
	}

	private void PAHKIGOFAGM(string LJOKKHADJFE, Object BPHHALPPCME, object KFGMKBJHBGB)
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
		BDADFOGMDCG.name = BDADFOGMDCG.name.Replace("(Clone)", "");
		ACJNKCJIGAD.name = $"{EEEDHAJELCN.LOFOELMBDBM} : {EEEDHAJELCN.FFBPLOIDHDG}";
		if (LGFEFCNHLBF.childCount > 0)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LGFEFCNHLBF.GetChild(0).gameObject);
		}
		BDADFOGMDCG.transform.SetParent(LGFEFCNHLBF, worldPositionStays: false);
		BDADFOGMDCG.transform.localPosition = Vector3.zero + new Vector3(0f, 0f, 0.02f);
		BDADFOGMDCG.layer = CKIHNPMHFCC();
		GCOMOJDHOPL(LNLINLBOIGA);
		if (DJBAGMGEOEH.BFEGBEDCDDC != null)
		{
			GameObject gameObject = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.DOGCCMHHLIM;
			LGFEFCNHLBF.SetParent(gameObject.transform, worldPositionStays: true);
		}
		if (DJBAGMGEOEH.PKCMHEJCJNC != null && DJBAGMGEOEH.PKCMHEJCJNC.GPDDACIFEMK > 1)
		{
			BDADFOGMDCG.PLEEIGGKEIJ<BoxCollider>();
			DJBAGMGEOEH.CLDHMDLKHHP(() =>
			{
				MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.LHLBCFPFCGL(DJBAGMGEOEH);
			});
			Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.LoadInteractArticleUI, DJBAGMGEOEH, null);
		}
		if (null != BDADFOGMDCG)
		{
			MeshRenderer componentInChildren = BDADFOGMDCG.GetComponentInChildren<MeshRenderer>();
			if (null != componentInChildren)
			{
				LJHIIPODHOC = componentInChildren.gameObject.GGIKAPJFCNL<SpineEffectController>();
			}
		}
		HNLNOGBIPGE = true;
		MPBNLKINNMC();
		ABHJJMMJCMO = BDADFOGMDCG.transform.Find(HHPJEJAJODP);
		if (DJBAGMGEOEH.HMGGDHPDJDI())
		{
			LHKHFCAGMAP = BDADFOGMDCG.transform.Find("activity_cafe_kittystaff");
		}
		if (DJBAGMGEOEH.EKDACEFIOPN())
		{
			LHKHFCAGMAP = BDADFOGMDCG.transform.Find("activity_cafe_kittycatch");
		}
		ABHJJMMJCMO.KJKHOEOBEPE(JLDANEKNAAH: false);
		EEEDHAJELCN.FAGMBBLGAGD();
		EEEDHAJELCN.PAHKIGOFAGM();
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ModelLoadEnd, DJBAGMGEOEH.FFBPLOIDHDG, null);
		Singleton<MessageSystemEx>.Instance.SendMessage(IHNIGKKFKBL.ArticleLoadEnd, DJBAGMGEOEH.BFEGBEDCDDC.BJHIGAPDGBP, null);
		JGAEAJCIHPI();
	}

	public override void KGIAMOJICPN(GameObject PJIBLJBPEAO)
	{
		SpineEffectController spineEffectController = null;
		MeshRenderer component = PJIBLJBPEAO.GetComponent<MeshRenderer>();
		spineEffectController = ((!(null != component)) ? LJHIIPODHOC : PJIBLJBPEAO.GGIKAPJFCNL<SpineEffectController>());
		if (!MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.FANCCKDPKHH())
		{
			if (null != spineEffectController && !MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.EELCMEKGKPH)
			{
				spineEffectController.BCKNIOOMPJF(NMBFAHLNFFF: false, Color.white);
			}
			return;
		}
		base.KGIAMOJICPN(PJIBLJBPEAO);
		if (null != spineEffectController)
		{
			spineEffectController.BCKNIOOMPJF(NMBFAHLNFFF: false, Color.white);
		}
	}
}
