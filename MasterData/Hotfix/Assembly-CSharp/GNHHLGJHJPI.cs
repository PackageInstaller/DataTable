using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GNHHLGJHJPI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private List<MJHJCPICCOD> AOKBLENKION;

	private int GCIJCICCBFP;

	private LuaBindingNew EBPOFLJGDIC;

	private Text FAAIAPONOAI;

	private Text DECLHFELHEL;

	private Text ALECGJNLLNK;

	private Text PGNJGOFEKHH;

	private Text CACFOENHGOB;

	private Text GELHFCNDIFB;

	private Button GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private Image EGMJHKAAIDG;

	private Image OCNNJIPGHLC;

	private Text ACHMCPDFFNM;

	private Text KCDGAIEEALN;

	private RectTransform HFGHFMJGDEH;

	private Animator KNLOEPNJDIK;

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject PJIBLJBPEAO)
	{
		FEDEEEMEKGJ();
	}

	private void FEDEEEMEKGJ()
	{
		float num = CPCHHGOFGPK.NEPKGLKMFPI(KNLOEPNJDIK);
		if (num < 0.26f)
		{
			CPCHHGOFGPK.EFBMLLEICLP(KNLOEPNJDIK, 0.26f);
			return;
		}
		if (num < 0.99f)
		{
			CPCHHGOFGPK.EFBMLLEICLP(KNLOEPNJDIK, 1f);
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIPVPSeasonSettlementDialog);
		Singleton<IPEDFCLPJCD>.Instance.MDPOJFGFPAI(Singleton<IPEDFCLPJCD>.Instance.CHKKFHNDLNA.JJDBINEHHEK, (int ret) =>
		{
		});
		if (AOKBLENKION == null)
		{
			return;
		}
		foreach (MJHJCPICCOD item in AOKBLENKION)
		{
			item.MHEEICBDOEE();
		}
		AOKBLENKION.Clear();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG.gameObject).onClick = (GameObject PJIBLJBPEAO) =>
		{
			FEDEEEMEKGJ();
		};
		Singleton<IPEDFCLPJCD>.Instance.HMNJKBKMOJC((int ret) =>
		{
			Singleton<IPEDFCLPJCD>.Instance.KCECKEFMCND();
		});
		FIIHKPPPKLA fIIHKPPPKLA = Singleton<IPEDFCLPJCD>.Instance.LFCAJPLAGJJ();
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(fIIHKPPPKLA.INGKKACELNO);
		DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(fIIHKPPPKLA.ONICPOLHFEP);
		string text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(120157), dateTime.ToString("yyyy.MM.dd"), dateTime2.ToString("yyyy.MM.dd"));
		FAAIAPONOAI.text = text;
		GKGEPLIMDBK dataById = LKPKEOCIFAI.PAFHPNGBBAA.GetDataById(fIIHKPPPKLA.JJJJFNFNCAI[0], ignoreEmpty: true);
		if (dataById != null)
		{
			if (dataById.DJGPNFNMKKD == 1)
			{
				GCIJCICCBFP = 1;
				ACHMCPDFFNM.text = HOMJKCMHFCE.OEFJKLGKDEC(120158);
				DECLHFELHEL.text = HOMJKCMHFCE.OEFJKLGKDEC(120159);
			}
			else
			{
				GCIJCICCBFP = 2;
				ACHMCPDFFNM.text = HOMJKCMHFCE.OEFJKLGKDEC(120156, dataById.LOFOELMBDBM);
				DECLHFELHEL.text = text;
			}
		}
		uint num = Singleton<IPEDFCLPJCD>.Instance.LAKDOINPCAF;
		if (num == 0)
		{
			num = 35u;
		}
		Singleton<IPEDFCLPJCD>.Instance.PBMOJMDGKKI(num, GCLAMIDCKEG, EGMJHKAAIDG);
		Singleton<IPEDFCLPJCD>.Instance.CNHABJBBFJI(num, OCNNJIPGHLC);
		JKDALJHGKOK jKDALJHGKOK = Singleton<IPEDFCLPJCD>.Instance.DPBGBJIILHH(num);
		AOKBLENKION = new List<MJHJCPICCOD>();
		if (jKDALJHGKOK != null)
		{
			KCDGAIEEALN.text = jKDALJHGKOK.LOFOELMBDBM.EFBNCCHMFCE;
			for (int num2 = 0; num2 < jKDALJHGKOK.NLKIIKFFHED.OMLJOLDNBOE.Count; num2++)
			{
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(HFGHFMJGDEH, OCGOGGDCOFE: true);
				mJHJCPICCOD.OEFDOBHINHI(jKDALJHGKOK.NLKIIKFFHED.OMLJOLDNBOE[num2], (int)jKDALJHGKOK.NLKIIKFFHED.DNKINNAGKKE[num2], 0L);
				AOKBLENKION.Add(mJHJCPICCOD);
			}
		}
		ALECGJNLLNK.text = Singleton<IPEDFCLPJCD>.Instance.GEACHOFDHML.MGGAMAAKFEI.ToString();
		CACFOENHGOB.text = Singleton<IPEDFCLPJCD>.Instance.GEACHOFDHML.KKPINEFKNFC + "/" + Singleton<IPEDFCLPJCD>.Instance.GEACHOFDHML.BAIPHHKEDFE;
	}

	public GNHHLGJHJPI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAAIAPONOAI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date");
		DECLHFELHEL = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Date1");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		PGNJGOFEKHH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num1");
		CACFOENHGOB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num2");
		GELHFCNDIFB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num3");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		EGMJHKAAIDG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_IconBg");
		OCNNJIPGHLC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_StarNum");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		KCDGAIEEALN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Rank");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
	}
}
