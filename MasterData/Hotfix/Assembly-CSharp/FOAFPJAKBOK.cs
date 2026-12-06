using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FOAFPJAKBOK
{
	private Action JJKNCOLEFOO;

	public uint IMOJDBGBFMP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton HBIKALEDCHO;

	private RectTransform HCCCMKBBEIF;

	private Image BGGGAFKCENO;

	private Animator PJIGLJLDBIJ;

	private RectTransform OGDCODHAKIF;

	private Text ALECGJNLLNK;

	private Image GEJDEBKKECA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		HBIKALEDCHO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TabItem");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BGGGAFKCENO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_icon");
		PJIGLJLDBIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Item");
		OGDCODHAKIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RepairNum");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GEJDEBKKECA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Line");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void NKKEJDKGIKJ(uint IMOJDBGBFMP)
	{
		HBIKALEDCHO.interactable = this.IMOJDBGBFMP != IMOJDBGBFMP;
	}

	public void HIBKCJLJIOC(bool IDJOLHPECMD)
	{
		GEJDEBKKECA.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public void EOKNLCFCHHI(int INBEPFFJIJG)
	{
		OGDCODHAKIF.KJKHOEOBEPE(INBEPFFJIJG > 0);
		ALECGJNLLNK.text = INBEPFFJIJG.ToString();
	}

	public void PKBKGFGNFBL(uint IMOJDBGBFMP, Action JJKNCOLEFOO)
	{
		this.JJKNCOLEFOO = JJKNCOLEFOO;
		this.IMOJDBGBFMP = IMOJDBGBFMP;
		OGDCODHAKIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		GOHMINAOAOF dataById = LKPKEOCIFAI.KBEKDFCICLP.GetDataById(IMOJDBGBFMP, ignoreEmpty: true);
		if (dataById != null)
		{
			BGGGAFKCENO.sprite = APCFNMEIDEM.OOIALDOLBOF(dataById.HJANMMINPGN);
		}
		else if (IMOJDBGBFMP == 0)
		{
			BGGGAFKCENO.sprite = APCFNMEIDEM.OOIALDOLBOF("UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_All");
		}
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		JJKNCOLEFOO?.Invoke();
	}

	public FOAFPJAKBOK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(HBIKALEDCHO).onClick = (GameObject PJIBLJBPEAO) =>
		{
			JJKNCOLEFOO?.Invoke();
		};
	}

	public void MHEEICBDOEE()
	{
	}
}
