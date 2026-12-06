using System;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKCFALGJAPO
{
	private uint NGCBKMPJCKI;

	private int COACHGFPJNP;

	private Action<int, uint> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform BIADDINIJDP;

	private RectTransform OKJPGEMEIEG;

	private RectTransform IDNEDBCFLEN;

	private RectTransform OEAADILIKID;

	private GFButton FFMKONOGMHJ;

	private RectTransform DKDEJLOACEG;

	private RectTransform HCCCMKBBEIF;

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		FFMKONOGMHJ.interactable = !AEGBDPPNNHC;
	}

	public void BIAOPJMJOEO(Action<int, uint> JJKNCOLEFOO)
	{
		BBOLIGLOAOC = JJKNCOLEFOO;
	}

	public JKCFALGJAPO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint PAPNJOHELJJ)
	{
		COACHGFPJNP = JFDBEBMJNEE;
		NGCBKMPJCKI = PAPNJOHELJJ;
		PPLLHILLAJP();
		PDCBPDPOBAG();
		OJEBPCEDGBL();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		OKJPGEMEIEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_On1");
		IDNEDBCFLEN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_On2");
		OEAADILIKID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_On3");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DKDEJLOACEG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStar");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	private void PPLLHILLAJP()
	{
		MLMEIPLHCFE dataById = LKPKEOCIFAI.JANNAKFDGHF.GetDataById(NGCBKMPJCKI);
		DCLHIBHKHKB.text = dataById.GIJKEOCDPIN.EFBNCCHMFCE;
	}

	private void PDCBPDPOBAG()
	{
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(NGCBKMPJCKI);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(NGCBKMPJCKI);
		bool[] array = new bool[dataById.IIHDGNAOLPM.Count];
		int aCCGGGPIHAM = (int)oJKLJBHFLLF.ILCLKEOEEBF;
		for (int i = 0; i < dataById.IIHDGNAOLPM.Count; i++)
		{
			array[i] = MOHDDLHALDC(aCCGGGPIHAM, 1 << i) > 0;
		}
		if (array.Length != 0)
		{
			OKJPGEMEIEG.gameObject.SetActive(array[0]);
		}
		if (array.Length > 1)
		{
			IDNEDBCFLEN.gameObject.SetActive(array[1]);
		}
		if (array.Length > 2)
		{
			OEAADILIKID.gameObject.SetActive(array[2]);
		}
	}

	private int MOHDDLHALDC(int ACCGGGPIHAM, int FMDHHEJLPML)
	{
		int num = 1;
		int num2 = 0;
		while (ACCGGGPIHAM > 0 && FMDHHEJLPML > 0)
		{
			int num3 = ACCGGGPIHAM % 2;
			int num4 = FMDHHEJLPML % 2;
			if (num3 + num4 > 1)
			{
				num2 += num;
			}
			ACCGGGPIHAM = (ACCGGGPIHAM - num3) / 2;
			FMDHHEJLPML = (FMDHHEJLPML - num4) / 2;
			num *= 2;
		}
		return num2;
	}

	public void OKDGDDLGOAH(bool OLNJLCGMCGL)
	{
		BIADDINIJDP.gameObject.SetActive(OLNJLCGMCGL);
		DKDEJLOACEG.gameObject.SetActive(!OLNJLCGMCGL);
	}

	public void HCMKIKPHAKM(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(COACHGFPJNP, NGCBKMPJCKI);
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = HCMKIKPHAKM;
	}

	public void LIECKMJFODD(bool HJAADDBHFJK)
	{
		HCCCMKBBEIF.parent.gameObject.SetActive(HJAADDBHFJK);
	}
}
