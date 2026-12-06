using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PADOPIONJCD
{
	private uint KDABBICNPDJ;

	private uint OILOCBFJNAI;

	private uint OAENJCJJELG;

	private bool POOPHEBFFIO;

	private Action DALNIJFAHFB;

	private bool IBPMLDGDKPO;

	private int BNNEPNCJAHK = -1;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private Text AEAEMNGPIFA;

	private Text FJEAONFIMDO;

	private GFButton BHMBNPHKLKN;

	private Text MEEEMHEBNOF;

	private Text OABCELFMDBP;

	private RectTransform OOABBFPKNDA;

	private RectTransform HDHGLJNFBID;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKGCMHDMGHN(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public void BNGPMGBBNEO(uint JBNLGMDCFFI)
	{
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		foreach (AAINJJBBNDM item in dataById.BIPPGFMJDIN())
		{
			bool flag = MHCKECCEIAH.DDJAFONMJDC(item.AKJFLNJEBCF).Length > 0;
			if (item.LLCFCPHDLLG == 1)
			{
				if (flag)
				{
					OOABBFPKNDA.KJKHOEOBEPE(JLDANEKNAAH: false);
					continue;
				}
				OOABBFPKNDA.KJKHOEOBEPE(JLDANEKNAAH: true);
				BNGPMGBBNEO(item, MEEEMHEBNOF);
			}
			else if (item.LLCFCPHDLLG == 2)
			{
				if (flag)
				{
					HDHGLJNFBID.KJKHOEOBEPE(JLDANEKNAAH: false);
					continue;
				}
				HDHGLJNFBID.KJKHOEOBEPE(JLDANEKNAAH: true);
				BNGPMGBBNEO(item, OABCELFMDBP);
			}
		}
	}

	public void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(KDABBICNPDJ, OILOCBFJNAI);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	[CompilerGenerated]
	private void NBGKNHHJAGP(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke();
	}

	private void BNGPMGBBNEO(AAINJJBBNDM IAODALOHIHI, Text GNEKILMCAMG)
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0003: Stack underflow*/ >= 5)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error near IL_0005: Invalid branch target*/;
			}
			_ = /*Error near IL_0038: Stack underflow*/+ (ulong)/*Error near IL_0037: Stack underflow*/;
			/*Error near IL_0038: Unknown opcode: 0xC1*/;
		}
		if ((int)/*Error near IL_003f: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		do
		{
			if (/*Error near IL_0044: Stack underflow*/ < /*Error near IL_0044: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
		}
		while (/*Error near IL_0046: Stack underflow*/ < /*Error near IL_0046: Stack underflow*/);
		/*Error near IL_0046: Not a type handle*/;
	}

	public PADOPIONJCD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke();
		};
	}

	public void JDDFDDIPHHH(bool KOIOGLNOFPH = false)
	{
		bool flag = Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var _, out var PAPJDGEPNMB);
		if (!KOIOGLNOFPH && IBPMLDGDKPO == flag && BNNEPNCJAHK == PAPJDGEPNMB)
		{
			return;
		}
		IBPMLDGDKPO = flag;
		BNNEPNCJAHK = PAPJDGEPNMB;
		if ((PAPJDGEPNMB & 4) == 0)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
			if (dataById != null)
			{
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.EFEEKGFGNAF());
				DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById.COCEFBFAFOA());
				if ((PAPJDGEPNMB & 2) != 0)
				{
					AEAEMNGPIFA.text = string.Empty;
				}
				else
				{
					AEAEMNGPIFA.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273012L).NHIJNFCHPLL), dateTime.Month.ToString("D2"), dateTime.Day.ToString("D2"), dateTime2.Month.ToString("D2"), dateTime2.Day.ToString("D2"));
				}
				if (OILOCBFJNAI == 2001 || OILOCBFJNAI == 2005)
				{
					FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(274008);
				}
				else
				{
					FJEAONFIMDO.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273012L).NHIJNFCHPLL), dateTime.Month.ToString("D2"), dateTime.Day.ToString("D2"), dateTime2.Month.ToString("D2"), dateTime2.Day.ToString("D2"));
				}
				Animator component = BHMBNPHKLKN.transform.GetComponent<Animator>();
				if (component != null)
				{
					component.SetInteger("Switch", ((PAPJDGEPNMB & 2) != 0) ? 1 : 0);
				}
			}
		}
		else
		{
			FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(274010);
			AEAEMNGPIFA.text = string.Empty;
			Animator component2 = BHMBNPHKLKN.transform.GetComponent<Animator>();
			if (component2 != null)
			{
				component2.SetInteger("Switch", 2);
			}
		}
		JMIMJLGFKGJ();
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(EAMAEBBNIGL.SubmoduleOpen, null, OILOCBFJNAI);
		}
	}

	public void JELKHJJEHDL(uint DJNFMGONDPM = 0u)
	{
		if (DJNFMGONDPM == 0 || OILOCBFJNAI != 11001)
		{
			return;
		}
		AEAEMNGPIFA.text = string.Empty;
		Transform transform = IIOABMACGMK.Find("GrpInfo/Trans_GrpCurrency");
		if (!(transform != null))
		{
			return;
		}
		transform.KJKHOEOBEPE(JLDANEKNAAH: true);
		int num = 1;
		Image component = transform.Find("GrpNum1/GrpIcon/ImgIcon").GetComponent<Image>();
		Image component2 = transform.Find("GrpNum2/GrpIcon/ImgIcon").GetComponent<Image>();
		Text component3 = transform.Find("GrpNum1/Text_Num").GetComponent<Text>();
		Text component4 = transform.Find("GrpNum2/Text_Num").GetComponent<Text>();
		string[] array = LKPKEOCIFAI.FHBIFFBLIIF.GetDataById(DJNFMGONDPM).NKALKLGKJIG.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			uint num2 = uint.Parse(array[i].Split(':')[0]);
			switch (num)
			{
			case 1:
				component.sprite = APCFNMEIDEM.NKNPPPJIJLH(num2);
				component3.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L).ToString();
				break;
			case 2:
				component2.sprite = APCFNMEIDEM.NKNPPPJIJLH(num2);
				component4.text = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num2, 0L).ToString();
				break;
			}
			num++;
		}
	}

	public void MHEEICBDOEE()
	{
	}

	public void PKBKGFGNFBL(uint DNFIFPEJNHB, uint JGLCKKOKFKO, uint CILOLBFHGEB, bool BKMIHDFKLCD, Action GDLFDPMPIDP)
	{
		KDABBICNPDJ = DNFIFPEJNHB;
		OILOCBFJNAI = JGLCKKOKFKO;
		OAENJCJJELG = CILOLBFHGEB;
		POOPHEBFFIO = BKMIHDFKLCD;
		DALNIJFAHFB = GDLFDPMPIDP;
		JDDFDDIPHHH(KOIOGLNOFPH: true);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		MEEEMHEBNOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum");
		OABCELFMDBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardNum");
		OOABBFPKNDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNor");
		HDHGLJNFBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHard");
	}
}
