using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;

public class AKBJJOPGJOK
{
	public enum LGIBBEOJNCH
	{
		Receive,
		Finish,
		UnFinish
	}

	public enum FEOFIEENANJ
	{
		Record = 1,
		Title = 5
	}

	public enum DBLCICNOKPI
	{
		Challenge = 1,
		History,
		Jump
	}

	public enum AGEPFBEOGBL
	{
		AllFree = 1,
		HasFree,
		NoFree
	}

	public enum APGNGNDFEMO
	{
		TeamA
	}

	public enum AMGJIAEKMHG
	{
		Attack = 1,
		Defend,
		MeDefend
	}

	public const int CHCMDGILJGL = 3;

	public static bool NOJGGJJOCLK = false;

	public const string EHMAKNOOPHA = "{0}";

	public const int CGGFPCFCIMH = 1;

	public const int JMDDLHMHCMM = 102;

	public static List<LGIBBEOJNCH> DMFANGOBMNI = new List<LGIBBEOJNCH>();

	public static void PIMFAIONHIB(ScrollListChild CBNMEOKBFIC, List<EOICOPLMKAL> HPGJEDJCMNM, object DMLAAAJAFLL, AMGJIAEKMHG OELCLPADBDJ)
	{
		if (CBNMEOKBFIC == null || HPGJEDJCMNM == null)
		{
			return;
		}
		for (int i = 0; i < HPGJEDJCMNM.Count; i++)
		{
			GameObject gameObject = null;
			if (i < CBNMEOKBFIC.transform.childCount)
			{
				gameObject = CBNMEOKBFIC.transform.GetChild(i).gameObject;
			}
			else
			{
				gameObject = UnityEngine.Object.Instantiate(CBNMEOKBFIC.childItem.transform).gameObject;
				MHCKECCEIAH.AEADHDGMMFL(gameObject, CBNMEOKBFIC.gameObject);
			}
			EOICOPLMKAL hFFBNOLPGEK = HPGJEDJCMNM.get_Item(i);
			new MFGDPCEMNDN(gameObject.transform).JIKKKBNECKC(hFFBNOLPGEK, DMLAAAJAFLL, i, OELCLPADBDJ);
		}
	}

	public static string GDIHOGKLCBM(long LMPKNNDBFFF)
	{
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - LMPKNNDBFFF;
		num = ((num <= 0) ? 1 : num);
		if (num < 3600)
		{
			long num2 = (long)Math.Ceiling((double)num / 60.0);
			string arg = HOMJKCMHFCE.OEFJKLGKDEC(51);
			return $"{num2}{arg}";
		}
		if (num < 86400)
		{
			long num3 = (long)Math.Ceiling((double)num / 3600.0);
			string arg2 = HOMJKCMHFCE.OEFJKLGKDEC(52);
			return $"{num3}{arg2}";
		}
		long num4 = (long)Math.Ceiling((double)num / 86400.0);
		string arg3 = HOMJKCMHFCE.OEFJKLGKDEC(53);
		return $"{num4}{arg3}";
	}

	public static void OAECHCOJIFI(HJHFGOKNEEO NLPJHHGFDMC, Text KHJOGAIMLBF, Text DCJMHHBGCIB)
	{
		if (NLPJHHGFDMC != null && !(KHJOGAIMLBF == null) && !(DCJMHHBGCIB == null))
		{
			string text = ((NLPJHHGFDMC.PLDNADKNAIA || NLPJHHGFDMC.ENGLIKKKHOB >= 0) ? "+" : " ");
			DCJMHHBGCIB.text = HOMJKCMHFCE.OEFJKLGKDEC(120006) + text + NLPJHHGFDMC.ENGLIKKKHOB;
			KHJOGAIMLBF.text = GDIHOGKLCBM(NLPJHHGFDMC.FHFMNAEKKIL) + HOMJKCMHFCE.OEFJKLGKDEC(108045);
		}
	}

	public static List<uint> NEPJJFKMMAO()
	{
		List<uint> list = new List<uint>();
		GKGEPLIMDBK dNEIMDPHAFN = Singleton<IPEDFCLPJCD>.Instance.DNEIMDPHAFN;
		if (dNEIMDPHAFN == null)
		{
			return list;
		}
		PPNMFLLBIEI dataById = LKPKEOCIFAI.CJDCNCGHHFJ.GetDataById(dNEIMDPHAFN.PAPJDGEPNMB);
		if (dataById == null)
		{
			return list;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			list.Add(dataById.BJHIGAPDGBP[i]);
		}
		return list;
	}

	public static int DEBDOJCNKLP(uint JJDBINEHHEK, int JFDBEBMJNEE)
	{
		LNAJAEAPPEK dataById = LKPKEOCIFAI.PDJFKPLNGOH.GetDataById(JJDBINEHHEK);
		if (dataById == null)
		{
			return 0;
		}
		int[] array = new int[5] { dataById.NODGKDHCAOA, dataById.NCNKMCGIMHB, dataById.IKBCFLJJHCJ, dataById.EGCFCAEMPAC, dataById.GJPIMKCDAAM };
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= array.Length)
		{
			return 0;
		}
		return array[JFDBEBMJNEE];
	}

	public AKBJJOPGJOK()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
