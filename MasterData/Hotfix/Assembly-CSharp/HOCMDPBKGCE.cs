using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HOCMDPBKGCE
{
	public bool OBKLHNMLLHH;

	public LCKLPHAEICP PAAHAPAJDHF;

	public HCPMEFFIMNA HJAAAABKFDM;

	private Action<HOCMDPBKGCE> GKDDMGGNGPH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Image JLAOPHIJGLJ;

	private RectTransform JEBCEHIOMLB;

	private Image IFJAPIDJFEP;

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject PJIBLJBPEAO)
	{
		NIKANBHBPND();
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		JEBCEHIOMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuff");
		IFJAPIDJFEP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Buff");
	}

	public void NIKANBHBPND()
	{
		GKDDMGGNGPH?.Invoke(this);
	}

	public void PKBKGFGNFBL(bool AJKFHCPKDPE, Action<HOCMDPBKGCE> PLCGFDNJJPI, LCKLPHAEICP OIIEAJEHOGA = null)
	{
		OBKLHNMLLHH = AJKFHCPKDPE;
		GKDDMGGNGPH = PLCGFDNJJPI;
		PAAHAPAJDHF = OIIEAJEHOGA;
		if (OBKLHNMLLHH)
		{
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.LACOLGMKKAJ("Avatar_Head_Unknown_Spine");
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			if (PAAHAPAJDHF == null)
			{
				return;
			}
			JLAOPHIJGLJ.sprite = APCFNMEIDEM.LACOLGMKKAJ(PAAHAPAJDHF.BBMNEBPFMPL);
			JEBCEHIOMLB.KJKHOEOBEPE(PAAHAPAJDHF.DOHNFJGIJDP != 0);
			if (PAAHAPAJDHF.DOHNFJGIJDP != 0)
			{
				IKACDEAPLHP dataById = LKPKEOCIFAI.DCAIEEHFIEN.GetDataById(PAAHAPAJDHF.DOHNFJGIJDP);
				if (dataById != null)
				{
					HJAAAABKFDM = LKPKEOCIFAI.MCICFOEIDJE.GetDataById(dataById.AIGDKNCFJMJ[0]);
					IFJAPIDJFEP.sprite = APCFNMEIDEM.IIJIOGDLGDF(HJAAAABKFDM.HJANMMINPGN);
				}
			}
			else
			{
				HJAAAABKFDM = null;
			}
		}
	}

	public HOCMDPBKGCE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			NIKANBHBPND();
		});
	}
}
