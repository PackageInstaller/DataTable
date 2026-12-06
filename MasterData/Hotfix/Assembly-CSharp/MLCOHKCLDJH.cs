using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MLCOHKCLDJH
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

	private Text AEAEMNGPIFA;

	private Text DCLHIBHKHKB;

	private GFButton KKFKPDKJILF;

	private RectTransform HCCCMKBBEIF;

	private RectTransform ABFJBFIIGFE;

	private RectTransform CPGCFLLBDBD;

	private Animator MHAPMCCNKLP;

	private Text MEEEMHEBNOF;

	private Text OABCELFMDBP;

	private RectTransform FGGNEDGFHEO;

	private RectTransform OOABBFPKNDA;

	private RectTransform HDHGLJNFBID;

	private RectTransform DEMCPIHEDHB;

	private RectTransform NOOFIJHINNP;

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

	public void PKGCMHDMGHN(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public MLCOHKCLDJH(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(KKFKPDKJILF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke();
		};
	}

	public void Update()
	{
		JDDFDDIPHHH();
	}

	public void MHEEICBDOEE()
	{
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
				AEAEMNGPIFA.text = string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273012L).NHIJNFCHPLL), dateTime.Month.ToString("D2"), dateTime.Day.ToString("D2"), dateTime2.Month.ToString("D2"), dateTime2.Day.ToString("D2"));
			}
		}
		else
		{
			AEAEMNGPIFA.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(273011L).NHIJNFCHPLL);
		}
		if (POOPHEBFFIO)
		{
			bool flag2 = (PAPJDGEPNMB & 4) != 0;
			CPGCFLLBDBD.KJKHOEOBEPE(flag | flag2);
			FGGNEDGFHEO.KJKHOEOBEPE(flag | flag2);
			DEMCPIHEDHB.KJKHOEOBEPE(!flag && !flag2);
			NOOFIJHINNP.KJKHOEOBEPE(!flag && !flag2);
		}
		else
		{
			CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (MHAPMCCNKLP != null)
		{
			MHAPMCCNKLP.SetBool("Locked", !flag);
		}
		JMIMJLGFKGJ();
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(EAMAEBBNIGL.SubmoduleOpen, null, OILOCBFJNAI);
		}
	}

	public void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(KDABBICNPDJ, OILOCBFJNAI);
		HCCCMKBBEIF.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		KKFKPDKJILF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AnniversaryMain");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
		MHAPMCCNKLP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_AnniversaryMain");
		MEEEMHEBNOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum");
		OABCELFMDBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardNum");
		FGGNEDGFHEO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPrograss");
		OOABBFPKNDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNor");
		HDHGLJNFBID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHard");
		DEMCPIHEDHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextLocked");
		NOOFIJHINNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLocked");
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

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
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
}
