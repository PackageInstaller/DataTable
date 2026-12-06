using System;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PBMDBOBPDPA
{
	private uint IHCHOJFOAAJ;

	private Action<uint> GPIPHCCKPAL;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Image FOBCCEGPHCE;

	private RectTransform PMBOJOKBPBF;

	private RectTransform HADAAEDLJPE;

	private RectTransform BAFHFLHGCCC;

	public PBMDBOBPDPA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = NIKANBHBPND;
	}

	public void PKBKGFGNFBL(uint DLPHPPPOBCE)
	{
		IHCHOJFOAAJ = DLPHPPPOBCE;
		CELONHEICEF dataById = LKPKEOCIFAI.CDBCLLDBKOA.GetDataById(IHCHOJFOAAJ);
		DCLHIBHKHKB.text = dataById.PIEEKBLDHKB.EFBNCCHMFCE;
		if (LKPKEOCIFAI.CPHPFDMEIKK.GetDataById(dataById.EOBBHLLGECD).PAPJDGEPNMB == 101)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.FJFPDMPPPNJ);
			int num = (int)Singleton<AccountNetCmdHandler>.Instance.IBNKKCGBOPB();
			int num2 = num / 100;
			if (num2 <= 0 || num2 > 12)
			{
				num2 = 1;
				LoggerHelper.Error($"[Account]错误的生日数据：{num}");
			}
			DateTime dateTime2 = new DateTime(dateTime.Year, num2, 1);
			AEAEMNGPIFA.text = dateTime2.ToString("yyyy.MM");
			BAFHFLHGCCC.KJKHOEOBEPE(JLDANEKNAAH: true);
			PMBOJOKBPBF.KJKHOEOBEPE(JLDANEKNAAH: true);
			HADAAEDLJPE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			AEAEMNGPIFA.text = DKPKAKAEJLO.ODOGCFLNIEM(dataById.PJGLDKEOBNI).ToString("yyyy.MM");
			BAFHFLHGCCC.KJKHOEOBEPE(JLDANEKNAAH: false);
			PMBOJOKBPBF.KJKHOEOBEPE(JLDANEKNAAH: false);
			HADAAEDLJPE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		FOBCCEGPHCE.sprite = APCFNMEIDEM.AFIPGJBMFPD(dataById.OLJLFOAFPCB);
		HCCCMKBBEIF.KJKHOEOBEPE(Singleton<AccountNetCmdHandler>.Instance.MOLJJPNBNEJ(IHCHOJFOAAJ));
	}

	private void NIKANBHBPND(GameObject ILBHDFODPJI)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(JLDANEKNAAH: false);
		Singleton<AccountNetCmdHandler>.Instance.JFOBDAPNCFB(IHCHOJFOAAJ);
		GPIPHCCKPAL?.Invoke(IHCHOJFOAAJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		PMBOJOKBPBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgBirthday");
		HADAAEDLJPE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgNormal");
		BAFHFLHGCCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BgBirthdayTag");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
		GPIPHCCKPAL = null;
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = null;
	}

	public void JHMPJCBCGLM(Action<uint> FAPMMFAGJFE)
	{
		GPIPHCCKPAL = FAPMMFAGJFE;
	}
}
