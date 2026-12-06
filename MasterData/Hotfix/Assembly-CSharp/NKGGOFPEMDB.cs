using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NKGGOFPEMDB
{
	private Action CBJECHEOPGG;

	private Action DGBIHNNHKCB;

	private Func<bool> FCGNEJIFIPB;

	private Func<bool> OHBNFELACAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OEHFEGDHIBB;

	private GFButton GOBJDDJFKMG;

	private Button JAILEGEKDNG;

	private Button CDEPHLPOLII;

	private Image COKLBIDBOBB;

	private Image AIKJDEEDLFJ;

	private RectTransform LCPALPCKOJN;

	private RectTransform NHLNEHOFMHE;

	public GFButton DHMMAECJJPA => OEHFEGDHIBB;

	public GFButton KHOEHFIDBCE => GOBJDDJFKMG;

	public Transform DEIIECLJEFM => JAILEGEKDNG.transform;

	public Transform LKMDFIJFGPG => CDEPHLPOLII.transform;

	public Image AJDIFEEMBDC => COKLBIDBOBB;

	public Image HAHCCLGKKAO => AIKJDEEDLFJ;

	public RectTransform GKEELKNFOKK => LCPALPCKOJN;

	public RectTransform NPBJCOCJJIF => NHLNEHOFMHE;

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OEHFEGDHIBB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PreGun");
		GOBJDDJFKMG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_NextGun");
		JAILEGEKDNG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointLeft");
		CDEPHLPOLII = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPointRight");
		COKLBIDBOBB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowLeft");
		AIKJDEEDLFJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ArrowRight");
		LCPALPCKOJN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPs_ArrowLeft");
		NHLNEHOFMHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mPs_ArrowRight");
	}

	public void OCLLDACDFED(Func<bool> LBMGENDDBAI)
	{
		OHBNFELACAC = LBMGENDDBAI;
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

	public void KHKDFHCDADJ(bool ECACABAAFDJ)
	{
		DEIIECLJEFM?.transform.parent.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void EINGKOKPMLD(Func<bool> LBMGENDDBAI)
	{
		FCGNEJIFIPB = LBMGENDDBAI;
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

	public void MNEMIAPDEKD()
	{
		bool jLDANEKNAAH = FCGNEJIFIPB != null && FCGNEJIFIPB();
		HNPDKPBBNJF.EJIOKCJNFOL(OEHFEGDHIBB.gameObject, jLDANEKNAAH);
		jLDANEKNAAH = OHBNFELACAC != null && OHBNFELACAC();
		HNPDKPBBNJF.EJIOKCJNFOL(GOBJDDJFKMG.gameObject, jLDANEKNAAH);
	}

	[CompilerGenerated]
	private void PNJDPGALNHP(GameObject MDLJCPCEJCM)
	{
		DGBIHNNHKCB();
	}

	[CompilerGenerated]
	private void OHIOCBHNANH(GameObject MDLJCPCEJCM)
	{
		CBJECHEOPGG();
	}

	public void OCFEDDOAMEM(bool ECACABAAFDJ)
	{
		LKMDFIJFGPG?.transform.parent.KJKHOEOBEPE(ECACABAAFDJ);
	}

	public NKGGOFPEMDB(Transform MEKEIOIDMNG, Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(MEKEIOIDMNG);
		IIOABMACGMK = IIHMKDNGOAA;
	}
}
