using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EIHMCBFJKCK
{
	private uint KDABBICNPDJ;

	private uint OILOCBFJNAI;

	private uint OAENJCJJELG;

	private bool POOPHEBFFIO;

	private Action DALNIJFAHFB;

	private bool IBPMLDGDKPO;

	private int BNNEPNCJAHK = -1;

	private static readonly int GGKJCGLJEKO = Animator.StringToHash("Switch");

	private Text MEEEMHEBNOF;

	private Text OABCELFMDBP;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text MGAHKIBDGDI;

	private Text DCLHIBHKHKB;

	private Text AEAEMNGPIFA;

	private GFButton CELBEEAPNEP;

	private RectTransform ABFJBFIIGFE;

	private RectTransform NOOFIJHINNP;

	private Animator IBMNNEPBADD;

	private RectTransform HDNOCBKKKCH;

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
					MEEEMHEBNOF.KJKHOEOBEPE(JLDANEKNAAH: false);
					continue;
				}
				MEEEMHEBNOF.KJKHOEOBEPE(JLDANEKNAAH: true);
				BNGPMGBBNEO(item, MEEEMHEBNOF);
			}
			else if (item.LLCFCPHDLLG == 2)
			{
				if (flag)
				{
					OABCELFMDBP.KJKHOEOBEPE(JLDANEKNAAH: false);
					continue;
				}
				OABCELFMDBP.KJKHOEOBEPE(JLDANEKNAAH: true);
				BNGPMGBBNEO(item, OABCELFMDBP);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MGAHKIBDGDI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextFnish");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		CELBEEAPNEP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_QiuhuaMainEnterItem");
		ABFJBFIIGFE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLocked");
		NOOFIJHINNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLocked");
		IBMNNEPBADD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_QiuhuaMainEnterItem");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void PKGCMHDMGHN(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public EIHMCBFJKCK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(CELBEEAPNEP).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke();
		};
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void MHEEICBDOEE()
	{
	}

	public void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.EGKOIPLPCNN(KDABBICNPDJ, OILOCBFJNAI);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void Update()
	{
		JDDFDDIPHHH();
	}

	public void PKBKGFGNFBL(uint DNFIFPEJNHB, uint JGLCKKOKFKO, uint CILOLBFHGEB, bool BKMIHDFKLCD, Action GDLFDPMPIDP)
	{
		KDABBICNPDJ = DNFIFPEJNHB;
		OILOCBFJNAI = JGLCKKOKFKO;
		OAENJCJJELG = CILOLBFHGEB;
		POOPHEBFFIO = BKMIHDFKLCD;
		DALNIJFAHFB = GDLFDPMPIDP;
		switch (OILOCBFJNAI)
		{
		case 23001u:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(274310);
			break;
		case 23002u:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(274312);
			break;
		case 23003u:
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(274311);
			break;
		}
		JDDFDDIPHHH(KOIOGLNOFPH: true);
		JMIMJLGFKGJ();
	}

	[CompilerGenerated]
	private void CHEHOIPIOAB(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke();
	}

	private void BNGPMGBBNEO(AAINJJBBNDM IAODALOHIHI, Text GNEKILMCAMG)
	{
		/*Error: stloc 50 (out-of-bounds)*/;
		/*Error near IL_0002: Invalid branch target*/;
	}

	public void JDDFDDIPHHH(bool KOIOGLNOFPH = false)
	{
		bool flag = Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var _, out var PAPJDGEPNMB);
		bool flag2 = (PAPJDGEPNMB & 4) != 0;
		FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
		if (dataById != null)
		{
			DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.PJGLDKEOBNI);
			DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById.DPNEGCDHJHI);
			AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273012), dateTime.Month.ToString("D2"), dateTime.Day.ToString("D2"), dateTime2.Month.ToString("D2"), dateTime2.Day.ToString("D2"));
		}
		if (!KOIOGLNOFPH && IBPMLDGDKPO == flag && BNNEPNCJAHK == PAPJDGEPNMB)
		{
			return;
		}
		IBPMLDGDKPO = flag;
		BNNEPNCJAHK = PAPJDGEPNMB;
		if (POOPHEBFFIO)
		{
			if (!flag && !flag2)
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(274211);
			}
			ABFJBFIIGFE.KJKHOEOBEPE(!flag && !flag2);
		}
		if (IBMNNEPBADD != null)
		{
			if (flag2)
			{
				IBMNNEPBADD.SetInteger(GGKJCGLJEKO, 2);
				MGAHKIBDGDI.text = HOMJKCMHFCE.OEFJKLGKDEC(274212);
			}
			else if (!flag)
			{
				IBMNNEPBADD.SetInteger(GGKJCGLJEKO, 1);
			}
			else
			{
				IBMNNEPBADD.SetInteger(GGKJCGLJEKO, 0);
			}
			NOOFIJHINNP.KJKHOEOBEPE(!flag && !flag2);
		}
	}
}
