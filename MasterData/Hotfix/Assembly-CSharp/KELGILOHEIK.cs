using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KELGILOHEIK
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Text JBBGBKGHMPL;

	private Text HCJEDBBIJCJ;

	private Text BGMGBCBCJDD;

	private Text IKLALFNOPIJ;

	private RectTransform GNKBEFFADIE;

	private RectTransform MCEPFCGNNGC;

	private RectTransform DFMFEOLDJBK;

	public void PKBKGFGNFBL()
	{
		AGHHMENBCAK(IDJOLHPECMD: true);
		PGKMDPEOCOO();
	}

	public void MHEEICBDOEE()
	{
	}

	public KELGILOHEIK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void LAOHAIGECEA()
	{
		int num = 2;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UISimCombatMythicMainPanel, num);
	}

	private void PGKMDPEOCOO()
	{
		if (!Singleton<LMKIDGKIIJK>.Instance.EKFAAIENOBO())
		{
			return;
		}
		LNIJADLJNDL dataById = LKPKEOCIFAI.GJABBFHCAJN.GetDataById(Singleton<LMKIDGKIIJK>.Instance.HBMKKOPEIJP(), ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = dataById.NMCLPAKMMLC;
		if (repeatedField == null)
		{
			return;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			HOALBBIDICP dataById2 = LKPKEOCIFAI.PFANBALMIKP.GetDataById(repeatedField[i]);
			if (dataById2 != null)
			{
				switch (i)
				{
				case 0:
				{
					uint num5 = Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]);
					int num6 = Singleton<LMKIDGKIIJK>.Instance.KEMCBHIADKE(repeatedField[i]);
					PGNJGOFEKHH.text = num5.ToString();
					CACFOENHGOB.text = "/" + num6;
					GNKBEFFADIE.gameObject.JMHGAPHAOEO(Singleton<LMKIDGKIIJK>.Instance.NJKCHEDCHIL(repeatedField[i]) && Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]) >= dataById2.ACAPCNCFILK);
					break;
				}
				case 1:
				{
					uint num3 = Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]);
					int num4 = Singleton<LMKIDGKIIJK>.Instance.KEMCBHIADKE(repeatedField[i]);
					JBBGBKGHMPL.text = num3.ToString();
					HCJEDBBIJCJ.text = "/" + num4;
					MCEPFCGNNGC.gameObject.JMHGAPHAOEO(Singleton<LMKIDGKIIJK>.Instance.NJKCHEDCHIL(repeatedField[i]) && Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]) >= dataById2.ACAPCNCFILK);
					break;
				}
				case 2:
				{
					uint num = Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]);
					int num2 = Singleton<LMKIDGKIIJK>.Instance.KEMCBHIADKE(repeatedField[i]);
					BGMGBCBCJDD.text = num.ToString();
					IKLALFNOPIJ.text = "/" + num2;
					DFMFEOLDJBK.gameObject.JMHGAPHAOEO(Singleton<LMKIDGKIIJK>.Instance.NJKCHEDCHIL(repeatedField[i]) && Singleton<LMKIDGKIIJK>.Instance.MPPHKMCJMAF(repeatedField[i]) >= dataById2.ACAPCNCFILK);
					break;
				}
				}
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		JBBGBKGHMPL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1_1");
		HCJEDBBIJCJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2_1");
		BGMGBCBCJDD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1_2");
		IKLALFNOPIJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2_2");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		MCEPFCGNNGC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish_1");
		DFMFEOLDJBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish_2");
	}
}
