using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ONMLNDAMDLL
{
	private readonly string BIINLLDONGD = "Icon_Professional_Suppress_Pattern";

	private readonly string CPKEHIIEFNK = "Icon_Professional_Suppress_Pattern_G";

	private readonly string DMMELPJGOPC = "Icon_Professional_Scout_Pattern";

	private readonly string LJFKBLKPFGP = "Icon_Professional_Scout_Pattern_G";

	private readonly string LOBPHOCFCOB = "Icon_Professional_Assist_Pattern";

	private readonly string ALAABEEBENC = "Icon_Professional_Assist_Pattern_G";

	private readonly string DKOKMIDAFCG = "Icon_Professional_Guard_Pattern";

	private readonly string GLNFNBAAOPE = "Icon_Professional_Guard_Pattern_G";

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private RectTransform IMPCIJNPDAM;

	private Image GNFGNIFLLDD;

	private RectTransform CBMDBBMGDGF;

	private Image NCEGOEHKOFD;

	public static void PFIIFNHHGAE(MFIBNDNAIKP HJBMADMLDLD, string OGFICFLOGKJ, ScrollListChild FPOBJFHKGJI, Color DEMILDDLMBN, bool NINBDFJJMNM = false, bool IADFHFNHAJJ = false)
	{
		Transform transform = FPOBJFHKGJI.JBJILGPFMHJ();
		new ONMLNDAMDLL(transform).ALIEEBALKGH(HJBMADMLDLD, OGFICFLOGKJ, DEMILDDLMBN, NINBDFJJMNM: false, CPALKGOHLLH: true, IADFHFNHAJJ);
		transform.SetAsLastSibling();
	}

	private void EFFIDEOMIEC(MFIBNDNAIKP HJBMADMLDLD, bool IADFHFNHAJJ)
	{
		string nOAHFPNCGBI = "";
		switch (HJBMADMLDLD)
		{
		case MFIBNDNAIKP.Defense:
			nOAHFPNCGBI = (IADFHFNHAJJ ? GLNFNBAAOPE : DKOKMIDAFCG);
			break;
		case MFIBNDNAIKP.Pioneer:
			nOAHFPNCGBI = (IADFHFNHAJJ ? LJFKBLKPFGP : DMMELPJGOPC);
			break;
		case MFIBNDNAIKP.Support:
			nOAHFPNCGBI = (IADFHFNHAJJ ? ALAABEEBENC : LOBPHOCFCOB);
			break;
		case MFIBNDNAIKP.Power:
			nOAHFPNCGBI = (IADFHFNHAJJ ? CPKEHIIEFNK : BIINLLDONGD);
			break;
		}
		GNFGNIFLLDD.NOKAKOLECDM(APCFNMEIDEM.LHADNHFKEGP(nOAHFPNCGBI));
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		IMPCIJNPDAM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Divide");
		GNFGNIFLLDD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Color");
		CBMDBBMGDGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDotColor");
		NCEGOEHKOFD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DotColor");
	}

	public static void JMJCFAAHFLG(Dictionary<MFIBNDNAIKP, uint> ELPCHDDGFPI, uint KCNFEPHPKNN, ScrollListChild FPOBJFHKGJI, ALPIPCJHNHH DCNCKLOKFJM)
	{
		int num = 0;
		LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(KCNFEPHPKNN);
		FPOBJFHKGJI.PNIJEOPHBEE();
		foreach (object value2 in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			if (num >= dataById.PKCGOFDNHPM.Count)
			{
				break;
			}
			MFIBNDNAIKP mFIBNDNAIKP = (MFIBNDNAIKP)value2;
			uint num2 = dataById.PKCGOFDNHPM[num];
			ELPCHDDGFPI.TryGetValue(mFIBNDNAIKP, out var value);
			num++;
			if (num2 == 0)
			{
				continue;
			}
			bool iADFHFNHAJJ = false;
			Color dEMILDDLMBN;
			if (DCNCKLOKFJM != ALPIPCJHNHH.Lock)
			{
				if (num2 > value)
				{
					ColorUtility.TryParseHtmlString("#607073", out var color);
					dEMILDDLMBN = color;
					iADFHFNHAJJ = true;
				}
				else
				{
					ColorUtility.TryParseHtmlString("#EFEFEF", out var color2);
					dEMILDDLMBN = color2;
				}
			}
			else
			{
				ColorUtility.TryParseHtmlString("#607073", out var color3);
				dEMILDDLMBN = color3;
				iADFHFNHAJJ = true;
			}
			PFIIFNHHGAE(mFIBNDNAIKP, num2.ToString(), FPOBJFHKGJI, dEMILDDLMBN, NINBDFJJMNM: false, iADFHFNHAJJ);
		}
	}

	private ONMLNDAMDLL(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void AEOAFJKCJML(MFIBNDNAIKP PAPJDGEPNMB, bool NINBDFJJMNM = false, bool IADFHFNHAJJ = false)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		ALECGJNLLNK.KJKHOEOBEPE(JLDANEKNAAH: false);
		IMPCIJNPDAM.KJKHOEOBEPE(NINBDFJJMNM);
		JJEEANHFGPF(PAPJDGEPNMB, IADFHFNHAJJ);
		GNFGNIFLLDD.KJKHOEOBEPE(JLDANEKNAAH: false);
		CBMDBBMGDGF.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	public static void EGLJGOFGGEE(Transform IIHMKDNGOAA, int PAPJDGEPNMB, int INBEPFFJIJG)
	{
		ONMLNDAMDLL oNMLNDAMDLL = new ONMLNDAMDLL(IIHMKDNGOAA);
		oNMLNDAMDLL.EFFIDEOMIEC((MFIBNDNAIKP)PAPJDGEPNMB, IADFHFNHAJJ: false);
		oNMLNDAMDLL.IMPCIJNPDAM.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (INBEPFFJIJG < 0)
		{
			oNMLNDAMDLL.ALECGJNLLNK.text = "?";
		}
		else
		{
			oNMLNDAMDLL.ALECGJNLLNK.text = INBEPFFJIJG.ToString();
		}
	}

	public static void PFIMMBPOKGE(uint KCNFEPHPKNN, ScrollListChild FPOBJFHKGJI)
	{
		int num = 0;
		LKABKKBJFDM dataById = LKPKEOCIFAI.EBDOKMLDHDE.GetDataById(KCNFEPHPKNN);
		FPOBJFHKGJI.PNIJEOPHBEE();
		foreach (object value in Enum.GetValues(typeof(MFIBNDNAIKP)))
		{
			if (num >= dataById.PKCGOFDNHPM.Count)
			{
				break;
			}
			MFIBNDNAIKP hJBMADMLDLD = (MFIBNDNAIKP)value;
			uint num2 = dataById.PKCGOFDNHPM[num];
			num++;
			if (num2 != 0)
			{
				PFIIFNHHGAE(hJBMADMLDLD, num2.ToString(), FPOBJFHKGJI, Color.white);
			}
		}
	}

	public static void PIAFCJPHELB(uint DONIJOKCEHD, uint JJDBINEHHEK, ScrollListChild FPOBJFHKGJI)
	{
		FPOBJFHKGJI.PNIJEOPHBEE();
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(JJDBINEHHEK, out var value);
		if (value == null)
		{
			kNILHBPDLDO.DIMJNKMKLIN.TryGetValue(1u, out var value2);
			value = value2;
		}
		uint num = Singleton<LIKELBFEHGG>.Instance.MKKCPCPKAOF(DONIJOKCEHD);
		for (int i = 0; i < num; i++)
		{
			Transform transform = FPOBJFHKGJI.JBJILGPFMHJ();
			transform.SetSiblingIndex(i);
			new ONMLNDAMDLL(transform).AEOAFJKCJML((MFIBNDNAIKP)value.PAPJDGEPNMB, NINBDFJJMNM: false, num - JJDBINEHHEK >= i + 1);
		}
	}

	private void ALIEEBALKGH(MFIBNDNAIKP PAPJDGEPNMB, string INBEPFFJIJG, Color DEMILDDLMBN, bool NINBDFJJMNM = false, bool CPALKGOHLLH = true, bool IADFHFNHAJJ = false)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		EFFIDEOMIEC(PAPJDGEPNMB, IADFHFNHAJJ);
		ALECGJNLLNK.KJKHOEOBEPE(CPALKGOHLLH);
		ALECGJNLLNK.text = INBEPFFJIJG;
		IMPCIJNPDAM.KJKHOEOBEPE(NINBDFJJMNM);
		if (DEMILDDLMBN != Color.white)
		{
			ALECGJNLLNK.color = DEMILDDLMBN;
		}
		GNFGNIFLLDD.KJKHOEOBEPE(JLDANEKNAAH: true);
		CBMDBBMGDGF.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void JJEEANHFGPF(MFIBNDNAIKP HJBMADMLDLD, bool IADFHFNHAJJ)
	{
		TextImgColorList component = NCEGOEHKOFD.GetComponent<TextImgColorList>();
		if (IADFHFNHAJJ)
		{
			NCEGOEHKOFD.color = component.ImageColor.get_Item(0);
		}
		else
		{
			NCEGOEHKOFD.color = component.ImageColor.get_Item((int)HJBMADMLDLD);
		}
	}
}
