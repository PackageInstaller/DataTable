using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AABOCAELEDE
{
	private Action CBJECHEOPGG;

	private Action DGBIHNNHKCB;

	private Func<bool> FCGNEJIFIPB;

	private Func<bool> OHBNFELACAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OEHFEGDHIBB;

	private GFButton GOBJDDJFKMG;

	private Image COKLBIDBOBB;

	private Image AIKJDEEDLFJ;

	private RectTransform NNDBJLHDKLG;

	private RectTransform HFKJCFGNNGM;

	public void OCLLDACDFED(Func<bool> LBMGENDDBAI)
	{
		OHBNFELACAC = LBMGENDDBAI;
	}

	public void EINGKOKPMLD(Func<bool> LBMGENDDBAI)
	{
		FCGNEJIFIPB = LBMGENDDBAI;
	}

	[CompilerGenerated]
	private void EMGPNPGLHFC(GameObject MDLJCPCEJCM)
	{
		CBJECHEOPGG();
	}

	public void COLOPNEGPOD(Action LBMGENDDBAI)
	{
		DGBIHNNHKCB = LBMGENDDBAI;
		if (DGBIHNNHKCB != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
			{
				DGBIHNNHKCB();
			};
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(GOBJDDJFKMG.gameObject).onClick = null;
		}
	}

	public AABOCAELEDE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void MNEMIAPDEKD()
	{
		bool jLDANEKNAAH = FCGNEJIFIPB != null && FCGNEJIFIPB();
		HNPDKPBBNJF.EJIOKCJNFOL(OEHFEGDHIBB.gameObject, jLDANEKNAAH);
		jLDANEKNAAH = OHBNFELACAC != null && OHBNFELACAC();
		HNPDKPBBNJF.EJIOKCJNFOL(GOBJDDJFKMG.gameObject, jLDANEKNAAH);
	}

	public void KHKDFHCDADJ(bool ECACABAAFDJ)
	{
		NNDBJLHDKLG.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OEHFEGDHIBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PreGun");
		GOBJDDJFKMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NextGun");
		COKLBIDBOBB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowLeft");
		AIKJDEEDLFJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowRight");
		NNDBJLHDKLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointLeft");
		HFKJCFGNNGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointRight");
	}

	public void OCFEDDOAMEM(bool ECACABAAFDJ)
	{
		HFKJCFGNNGM.KJKHOEOBEPE(ECACABAAFDJ);
	}

	[CompilerGenerated]
	private void EADOCOGOHCI(GameObject MDLJCPCEJCM)
	{
		DGBIHNNHKCB();
	}

	public void FEJIFPHPEGM(Action LBMGENDDBAI)
	{
		CBJECHEOPGG = LBMGENDDBAI;
		if (CBJECHEOPGG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB.gameObject).onClick = (GameObject MDLJCPCEJCM) =>
			{
				CBJECHEOPGG();
			};
		}
		else
		{
			MHCKECCEIAH.DCCGIKDBLPO(OEHFEGDHIBB.gameObject).onClick = null;
		}
	}
}
