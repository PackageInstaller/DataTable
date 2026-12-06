using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFIMPPBLADC
{
	private int COACHGFPJNP;

	private uint NGCBKMPJCKI;

	private long NILKLGIPNMI;

	private uint JDELLKJPCJH;

	private Action<int> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform CAFNCFCJCMD;

	private RectTransform FOAMHCANCNA;

	private GFButton FFMKONOGMHJ;

	private RectTransform JKGFPEAMHJH;

	private RectTransform EPMPLPGCNAN;

	private RectTransform HCCCMKBBEIF;

	public void PKBKGFGNFBL(int LMOJOLOLOCJ, uint IHCHOJFOAAJ, long OCFEEOEPOME, uint FFKOCPJABGH)
	{
		COACHGFPJNP = LMOJOLOLOCJ;
		NGCBKMPJCKI = IHCHOJFOAAJ;
		NILKLGIPNMI = OCFEEOEPOME;
		JDELLKJPCJH = FFKOCPJABGH;
		ALECGJNLLNK.text = ((COACHGFPJNP + 1 < 10) ? $"0{COACHGFPJNP + 1}" : (COACHGFPJNP + 1).ToString());
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		int num2 = DKPKAKAEJLO.IMEHFOJFKKB.IMPDMOFAAAH(NILKLGIPNMI, num, 5);
		uint num3 = LKPKEOCIFAI.JANNAKFDGHF.GetDataById(NGCBKMPJCKI).AONOBFFFPFK;
		int num4 = 1;
		Color color = ALECGJNLLNK.color;
		if (num2 >= num3)
		{
			num4 = ((Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(NGCBKMPJCKI).IGAHIEELFOG != 0L) ? 3 : 2);
			color.a = 1f;
		}
		else
		{
			num4 = 1;
			color.a = 0.3f;
		}
		ALECGJNLLNK.color = color;
		CAFNCFCJCMD.gameObject.SetActive(num4 == 3);
		FOAMHCANCNA.gameObject.SetActive(num4 == 1);
		EPMPLPGCNAN.gameObject.SetActive(num4 == 1);
		JKGFPEAMHJH.gameObject.SetActive(num4 == 2);
		HCCCMKBBEIF.gameObject.SetActive(Singleton<JEFAJDDPMFO>.Instance.CJEDEDIIFDJ(NILKLGIPNMI, JDELLKJPCJH, NGCBKMPJCKI));
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = (GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(COACHGFPJNP);
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		CAFNCFCJCMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgComplete");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
		EPMPLPGCNAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNone");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public AFIMPPBLADC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void OCJHPGDFPFE(bool AEGBDPPNNHC)
	{
		FFMKONOGMHJ.interactable = !AEGBDPPNNHC;
		if (AEGBDPPNNHC)
		{
			Singleton<JEFAJDDPMFO>.Instance.LPCILNFBFDP(NILKLGIPNMI, JDELLKJPCJH, NGCBKMPJCKI);
			HCCCMKBBEIF.gameObject.SetActive(Singleton<JEFAJDDPMFO>.Instance.CJEDEDIIFDJ(NILKLGIPNMI, JDELLKJPCJH, NGCBKMPJCKI));
		}
		Singleton<JEFAJDDPMFO>.Instance.LPMJBJNIIGE();
	}

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void NCHGKOHGDBP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(COACHGFPJNP);
	}

	public uint KNEHOELGBIH()
	{
		return NGCBKMPJCKI;
	}

	public void JMBIMIDECAE(Action<int> JJKNCOLEFOO)
	{
		BBOLIGLOAOC = JJKNCOLEFOO;
	}
}
