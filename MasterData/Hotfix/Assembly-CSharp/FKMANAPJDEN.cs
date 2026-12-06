using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FKMANAPJDEN
{
	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private Text IIPEONCPGMB;

	private Text GAJLPFPHIAM;

	private RectTransform DLABECIBKKA;

	private RectTransform BHKOOKHEOHA;

	private RectTransform OIIMDPOGJPL;

	public void MHEEICBDOEE()
	{
	}

	public FKMANAPJDEN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, EIOOJNIJIDC LDMCCFNFFOO)
	{
		FJCGPAFIHFP dataById = LKPKEOCIFAI.FPKOMFAIDIE.GetDataById(LDMCCFNFFOO.PHFCPKNENHD);
		DCLHIBHKHKB.text = dataById?.CGEPCHNCGHL?.EFBNCCHMFCE ?? "";
		AEAEMNGPIFA.text = "";
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HABNFKLGNIG.GetDataById(9L)?.BJHIGAPDGBP;
		if (repeatedField != null)
		{
			for (int i = 0; i < repeatedField.Count; i++)
			{
				FIIHKPPPKLA dataById2 = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(repeatedField[i]);
				if (dataById2.FJOHFBDLKDH[0] == LDMCCFNFFOO.PHFCPKNENHD)
				{
					string text = DKPKAKAEJLO.ODOGCFLNIEM(dataById2.INGKKACELNO).ToString("yyyy.MM.dd");
					string text2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById2.ONICPOLHFEP).ToString("yyyy.MM.dd");
					AEAEMNGPIFA.text = text + " - " + text2;
					break;
				}
			}
		}
		IIPEONCPGMB.text = string.Concat(LDMCCFNFFOO.BCJJNFBAPAN);
		GAJLPFPHIAM.text = string.Concat(LDMCCFNFFOO.LEMLOIKCHHH);
		BHKOOKHEOHA.gameObject.JMHGAPHAOEO(LDMCCFNFFOO.ABLGLHCPKKI == 1);
		OIIMDPOGJPL.gameObject.JMHGAPHAOEO(LDMCCFNFFOO.ABLGLHCPKKI == 2);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		IIPEONCPGMB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_StarNum");
		GAJLPFPHIAM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExLv");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		BHKOOKHEOHA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgNormal");
		OIIMDPOGJPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgEx");
	}
}
