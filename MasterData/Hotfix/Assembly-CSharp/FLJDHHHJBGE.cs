using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FLJDHHHJBGE
{
	private uint HHIGMHJBDFC;

	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform JDNIKOMNPDF;

	private Button NMLEDDFACCG;

	private RectTransform GKDDENBLEGI;

	private Text GAIMALEKKHI;

	public void MHEEICBDOEE()
	{
		FFOIIHJFIBC();
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void CINGBNDIAGE()
	{
		int num = Singleton<JKOBBBKOBKC>.Instance.PDGJLOLEHNK(HHIGMHJBDFC);
		GKDDENBLEGI.gameObject.SetActive(num == 2);
		NMLEDDFACCG.gameObject.SetActive(num == 1);
		JDNIKOMNPDF.gameObject.SetActive(num == 0);
		for (int i = 0; i < JHDGFPINPLC.Count; i++)
		{
			JHDGFPINPLC.get_Item(i).OEHACFHOMIH(num == 2);
		}
	}

	[CompilerGenerated]
	private void ILLKMBCHMNA(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CINGBNDIAGE);
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void JAIJAOGNCNJ(GGJFNNLNFCH OHOBGIGFMNL)
	{
		GAIMALEKKHI.text = OHOBGIGFMNL.JANBCAGKDBA.ToString();
		for (int i = 0; i < OHOBGIGFMNL.KMHJAMPPJBD.OMLJOLDNBOE.Count; i++)
		{
			uint iHCHOJFOAAJ = OHOBGIGFMNL.KMHJAMPPJBD.OMLJOLDNBOE[i];
			uint iNBEPFFJIJG = OHOBGIGFMNL.KMHJAMPPJBD.DNKINNAGKKE[i];
			MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.transform, OCGOGGDCOFE: true);
			mJHJCPICCOD.OEFDOBHINHI(iHCHOJFOAAJ, (int)iNBEPFFJIJG, 0L);
			JHDGFPINPLC.Add(mJHJCPICCOD);
		}
	}

	private void FHFNGGGOEKD(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		Singleton<JKOBBBKOBKC>.Instance.GIHDLJJCEOL(HHIGMHJBDFC, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, CINGBNDIAGE);
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	private void FFOIIHJFIBC()
	{
		for (int num = JHDGFPINPLC.Count - 1; num >= 0; num--)
		{
			JHDGFPINPLC.get_Item(num).MHEEICBDOEE();
		}
		JHDGFPINPLC.Clear();
	}

	public void PKBKGFGNFBL(GGJFNNLNFCH OHOBGIGFMNL)
	{
		HHIGMHJBDFC = OHOBGIGFMNL.IHCHOJFOAAJ;
		FFOIIHJFIBC();
		JAIJAOGNCNJ(OHOBGIGFMNL);
		OJEBPCEDGBL();
		CINGBNDIAGE();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		JDNIKOMNPDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnComplete");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
		GAIMALEKKHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextLv");
	}

	public FLJDHHHJBGE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = FHFNGGGOEKD;
	}
}
