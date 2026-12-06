using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DzMapIconView : MonoBehaviour, HMIAFLNBENB
{
	private Image DPALLAMJDAL;

	private RectTransform CCLGGJGMFPJ;

	private EPGBMPBMCMA AILMLNPNKPO;

	private Transform HPLCFIDKNDL;

	private Transform CJKCNPKCJOL;

	private void CDGBJPIFIIN(Transform NMMILDIJDLE)
	{
		CCLGGJGMFPJ.SetParent(NMMILDIJDLE, worldPositionStays: false);
	}

	private void GCOIBHGFMOC()
	{
		if (AILMLNPNKPO != null)
		{
			KCPLPALDBBP();
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
			AILMLNPNKPO = null;
		}
	}

	private void PHIBCFJGFMI(EPGBMPBMCMA JFBOPDPJMIN)
	{
		JFBOPDPJMIN.KEKHDGCAMLI += IKFEKJOELCN;
		JFBOPDPJMIN.GCLAIDBJANI += LDDAGPILMGO;
		JFBOPDPJMIN.HGDDLGBCDPO += FCHGPGONDMM;
		JFBOPDPJMIN.DMHIIDAGDEC += JHBDBMCLKCK;
		JFBOPDPJMIN.HPCMFMLKEEE += OINEFCMHPIM;
		JFBOPDPJMIN.MBIEFCNMCDO += CDGBJPIFIIN;
		JFBOPDPJMIN.MKHJOOGEGCM += ABDJHMBFMBN;
		JFBOPDPJMIN.GCIJMNKKDBH += DGGKOILCEBJ;
		JFBOPDPJMIN.KFBEBFGHCMP += GCOIBHGFMOC;
		JFBOPDPJMIN.PJDCNEBBHJL = (Func<Vector3>)Delegate.Combine(JFBOPDPJMIN.PJDCNEBBHJL, new Func<Vector3>(DIGBPALPCIE));
		JFBOPDPJMIN.BIHINNPBMFP += FPPDBAMFCLM;
	}

	private void ABDJHMBFMBN(HOMOEOCDEBP DCNCKLOKFJM)
	{
		UIGray.HANLDOKMLNO(DPALLAMJDAL.transform, DCNCKLOKFJM == HOMOEOCDEBP.Inactive);
		AGAKLCLLJEN.FPNPPHIPMGF(HPLCFIDKNDL, DCNCKLOKFJM == HOMOEOCDEBP.ActiveButDisable);
	}

	private void OINEFCMHPIM(string LOFOELMBDBM)
	{
		CCLGGJGMFPJ.gameObject.name = LOFOELMBDBM;
	}

	private void AOKPBKMKMJI()
	{
		if (AILMLNPNKPO.FOEMOECPPDF)
		{
			BBMFFFNGJKJ(AILMLNPNKPO.LFOBCGNGCPB);
		}
	}

	private void CLAPPNNDEDD(Sprite IFECOKPIPNB)
	{
		DPALLAMJDAL.sprite = IFECOKPIPNB;
		DPALLAMJDAL.gameObject.SetActive(value: true);
	}

	private void LDDAGPILMGO(Vector3 LLKOLAIIBDB)
	{
		CCLGGJGMFPJ.localEulerAngles = LLKOLAIIBDB;
	}

	private void Awake()
	{
		CCLGGJGMFPJ = GetComponent<RectTransform>();
		CCLGGJGMFPJ.sizeDelta = new Vector2(50f, 50f);
		transform.localScale = Vector3.one;
		DPALLAMJDAL = transform.Find("Root/Icon_Mark1").GetComponent<Image>();
		HPLCFIDKNDL = DPALLAMJDAL.transform.Find("Trans_Forbid");
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void KCPLPALDBBP()
	{
		if (AILMLNPNKPO != null)
		{
			AILMLNPNKPO.KEKHDGCAMLI -= IKFEKJOELCN;
			AILMLNPNKPO.GCLAIDBJANI -= LDDAGPILMGO;
			AILMLNPNKPO.HGDDLGBCDPO -= FCHGPGONDMM;
			AILMLNPNKPO.DMHIIDAGDEC -= JHBDBMCLKCK;
			AILMLNPNKPO.HPCMFMLKEEE -= OINEFCMHPIM;
			AILMLNPNKPO.MBIEFCNMCDO -= CDGBJPIFIIN;
			AILMLNPNKPO.MKHJOOGEGCM -= ABDJHMBFMBN;
			AILMLNPNKPO.GCIJMNKKDBH -= DGGKOILCEBJ;
			AILMLNPNKPO.KFBEBFGHCMP -= GCOIBHGFMOC;
			EPGBMPBMCMA aILMLNPNKPO = AILMLNPNKPO;
			aILMLNPNKPO.PJDCNEBBHJL = (Func<Vector3>)Delegate.Remove(aILMLNPNKPO.PJDCNEBBHJL, new Func<Vector3>(DIGBPALPCIE));
			AILMLNPNKPO.BIHINNPBMFP -= FPPDBAMFCLM;
		}
	}

	public DzMapIconView()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void IKFEKJOELCN(Vector3 HIBJHKBGELE)
	{
		CCLGGJGMFPJ.anchoredPosition = HIBJHKBGELE;
	}

	private void FPPDBAMFCLM(bool JMIBAFKJDJF, float DHGMFPJDFNG)
	{
		if (CJKCNPKCJOL == null)
		{
			CJKCNPKCJOL = transform.Find("Root/Icon_ArrowAirection");
		}
		if (CJKCNPKCJOL != null)
		{
			AGAKLCLLJEN.FPNPPHIPMGF(CJKCNPKCJOL, JMIBAFKJDJF);
			if (JMIBAFKJDJF)
			{
				CJKCNPKCJOL.localEulerAngles = new Vector3(0f, 0f, DHGMFPJDFNG);
			}
		}
	}

	private Vector3 DIGBPALPCIE()
	{
		return CCLGGJGMFPJ.position;
	}

	private void DGGKOILCEBJ(float NCAKKBGLALN)
	{
		Color color = DPALLAMJDAL.color;
		color.a = NCAKKBGLALN;
		DPALLAMJDAL.color = color;
	}

	private void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		gameObject.SetActive(KGLHBNLBMMA);
	}

	public void BECGLGNGOJH(EPGBMPBMCMA JFBOPDPJMIN)
	{
		AILMLNPNKPO = JFBOPDPJMIN;
		PHIBCFJGFMI(JFBOPDPJMIN);
		IKFEKJOELCN(JFBOPDPJMIN.KFNOEACGGPM());
		LDDAGPILMGO(JFBOPDPJMIN.AJDEBIJLBLE());
		CLAPPNNDEDD(JFBOPDPJMIN.IMDEHMPOOBF);
		ABDJHMBFMBN(JFBOPDPJMIN.FECAHMOIFMO);
		AOKPBKMKMJI();
	}

	private void JHBDBMCLKCK(Vector3 NLEPJEHDPIN)
	{
		CCLGGJGMFPJ.localScale = NLEPJEHDPIN;
	}

	private void BBMFFFNGJKJ(UnityAction FAPMMFAGJFE)
	{
		GFButton gFButton = CCLGGJGMFPJ.gameObject.GGIKAPJFCNL<GFButton>();
		gFButton.enabled = true;
		gFButton.image = DPALLAMJDAL;
		DPALLAMJDAL.raycastTarget = true;
		gFButton.onClick.AddListener(FAPMMFAGJFE);
	}

	public static DzMapIconView CPHAJOBJLKL()
	{
		return Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Darkzone/DarkzoneMapMarkItem.prefab").AddComponent<DzMapIconView>();
	}
}
