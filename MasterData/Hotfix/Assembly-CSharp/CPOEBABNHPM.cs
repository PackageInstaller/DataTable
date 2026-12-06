using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CPOEBABNHPM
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

	private RectTransform NOOFIJHINNP;

	public void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(KDABBICNPDJ, OILOCBFJNAI);
		HCCCMKBBEIF.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void PKGCMHDMGHN(string EFAOABPGIJN)
	{
		DCLHIBHKHKB.text = EFAOABPGIJN;
	}

	public void Update()
	{
		JDDFDDIPHHH();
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
		NOOFIJHINNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLocked");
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

	[CompilerGenerated]
	private void OJNDBEMDGIB(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke();
	}

	private void BNGPMGBBNEO(AAINJJBBNDM IAODALOHIHI, Text GNEKILMCAMG)
	{
		/*Error: stloc 50 (out-of-bounds)*/;
		/*Error near IL_0002: Invalid branch target*/;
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

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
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
		bool flag2 = (PAPJDGEPNMB & 4) != 0;
		if (!flag2)
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
			if (dataById != null)
			{
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.EFEEKGFGNAF());
				DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById.COCEFBFAFOA());
				AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273012), dateTime.Month.ToString("D2"), dateTime.Day.ToString("D2"), dateTime2.Month.ToString("D2"), dateTime2.Day.ToString("D2"));
			}
		}
		else
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(273011);
		}
		if (POOPHEBFFIO)
		{
			CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
			if (!flag && !flag2)
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(274211);
			}
			FGGNEDGFHEO.KJKHOEOBEPE(flag | flag2);
			ABFJBFIIGFE.KJKHOEOBEPE(!flag && !flag2);
		}
		else
		{
			CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		if (MHAPMCCNKLP != null)
		{
			MHAPMCCNKLP.SetBool("Locked", !flag);
			NOOFIJHINNP.KJKHOEOBEPE(!flag && !flag2);
		}
		JMIMJLGFKGJ();
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(EAMAEBBNIGL.SubmoduleOpen, null, OILOCBFJNAI);
		}
	}

	public CPOEBABNHPM(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(KKFKPDKJILF).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke();
		};
	}

	public void MHEEICBDOEE()
	{
	}
}
