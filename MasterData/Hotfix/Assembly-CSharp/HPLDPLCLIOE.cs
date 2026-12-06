using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HPLDPLCLIOE
{
	private uint AMGOCFKCFOL;

	private uint LNELHJPOFHG;

	private bool CNHFIIKIHOE;

	private int MBGHKIFMNKP = -1;

	private const string KCGNNCIHJHA = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

	private static int[] BHJGHIPAEGF = new int[11]
	{
		3, 9, 1, 5, 7, 10, 0, 4, 8, 2,
		6
	};

	private static List<long> FGPPBICLJJA = new List<long>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Animator EOBHELMIIEL;

	private GFButton LGIJLGKEHGO;

	private Text PCDAIGGMDHP;

	private Text PCLDBOLBMOD;

	private Image KNGEOLAIADA;

	private void LNABCJFJFMA(GameObject PJIBLJBPEAO)
	{
		if (CNHFIIKIHOE)
		{
			Singleton<JIOGEJPBIEP>.Instance.IGLNNJHPFNJ(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Lottery, AMGOCFKCFOL, (int ONIFPOFFDEJ) =>
			{
				PKBKGFGNFBL(AMGOCFKCFOL, LNELHJPOFHG);
			});
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void LBNPCFGDAIL(int ONIFPOFFDEJ)
	{
		PKBKGFGNFBL(AMGOCFKCFOL, LNELHJPOFHG);
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
		LGIJLGKEHGO = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn");
		PCDAIGGMDHP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Lock");
		PCLDBOLBMOD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Code");
		KNGEOLAIADA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num");
	}

	private static string FGMLLOKGLKA(ulong FJLPDJOIEAI, uint LEFOOIIGLDJ, uint OHIEAEDCIGB)
	{
		string text = $"{FJLPDJOIEAI:D10}";
		string text2 = $"{LEFOOIIGLDJ:D5}";
		string text3 = $"{OHIEAEDCIGB:D2}";
		long num = long.Parse(text2 + text3 + text);
		FGPPBICLJJA.Clear();
		while (num > 0)
		{
			FGPPBICLJJA.Add(num % 62);
			num /= 62;
		}
		while (FGPPBICLJJA.Count < 11)
		{
			FGPPBICLJJA.Add(0L);
		}
		StringBuilder stringBuilder = new StringBuilder("");
		StringBuilder stringBuilder2 = new StringBuilder("");
		for (int num2 = 10; num2 >= 0; num2--)
		{
			int index = BHJGHIPAEGF[num2];
			stringBuilder.Append("0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".get_Chars((int)FGPPBICLJJA.get_Item(index)));
			stringBuilder2.Append("0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".get_Chars((int)FGPPBICLJJA.get_Item(num2)));
		}
		return stringBuilder.ToString();
	}

	public void PKBKGFGNFBL(uint AMBEGJFIDFJ, uint BBADBPKMNDA)
	{
		AMGOCFKCFOL = AMBEGJFIDFJ;
		LNELHJPOFHG = BBADBPKMNDA;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(BBADBPKMNDA);
		RepeatedField<uint> repeatedField = dataById.FJOHFBDLKDH;
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		bool flag = dataById.PJGLDKEOBNI + repeatedField[0] * 3600 > num;
		HCIDPMCDHPK dataById2 = LKPKEOCIFAI.HHFIFAJDILM.GetDataById(AMBEGJFIDFJ);
		uint num2 = Singleton<DPOEAGPDNJG>.Instance.CFPDINLKEEA;
		bool flag2 = Singleton<JIOGEJPBIEP>.Instance.CLLAIBHOJJE(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.Lottery, AMBEGJFIDFJ);
		CNHFIIKIHOE = (!flag2 && num2 >= dataById2.CFPDINLKEEA) & flag;
		ALECGJNLLNK.text = $"{dataById2.GEGHENLENEF:D2}";
		PCDAIGGMDHP.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260380), dataById2.CFPDINLKEEA);
		PCLDBOLBMOD.text = FGMLLOKGLKA(Singleton<AccountNetCmdHandler>.Instance.GetUID(), BBADBPKMNDA, dataById2.GEGHENLENEF);
		KNGEOLAIADA.sprite = APCFNMEIDEM.ELMBHNGLMGJ($"Activity/Lottery/Img_AlvaLottery_Text{dataById2.GEGHENLENEF}");
		if (MBGHKIFMNKP == 2)
		{
			return;
		}
		if (flag2)
		{
			if (MBGHKIFMNKP == 1)
			{
				EOBHELMIIEL.SetInteger("Switch", 2);
				MBGHKIFMNKP = 2;
			}
			else
			{
				EOBHELMIIEL.SetInteger("Switch", 3);
				MBGHKIFMNKP = 0;
			}
		}
		else if (!flag)
		{
			MBGHKIFMNKP = 0;
			EOBHELMIIEL.SetInteger("Switch", 4);
		}
		else if (num2 < dataById2.CFPDINLKEEA)
		{
			MBGHKIFMNKP = 0;
			EOBHELMIIEL.SetInteger("Switch", 0);
		}
		else
		{
			MBGHKIFMNKP = 1;
			EOBHELMIIEL.SetInteger("Switch", 1);
		}
	}

	public HPLDPLCLIOE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(LGIJLGKEHGO).onClick = LNABCJFJFMA;
	}
}
