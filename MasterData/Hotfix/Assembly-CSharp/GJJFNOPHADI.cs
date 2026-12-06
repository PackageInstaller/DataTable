using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using Lobby.World;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GJJFNOPHADI
{
	private uint KDABBICNPDJ;

	private uint OILOCBFJNAI;

	private uint OAENJCJJELG;

	private bool POOPHEBFFIO;

	private Action DALNIJFAHFB;

	private bool IBPMLDGDKPO;

	private int BNNEPNCJAHK = -1;

	private uint EOKKEJFALAJ;

	private bool LCCDONIHKKO;

	private int MLJNGELDAON;

	private int FACABNNGMAE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private RectTransform OKLDBLBAHGG;

	private Text AEAEMNGPIFA;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private Text MEEEMHEBNOF;

	private Text OABCELFMDBP;

	private RectTransform LNMBAIFCPNO;

	private RectTransform CBLDABBGKMK;

	private RectTransform MBMCIEDOFJP;

	private RectTransform CJPOOFMFHDF;

	[CompilerGenerated]
	private void DDNIAJLAHML(GameObject PJIBLJBPEAO)
	{
		DALNIJFAHFB?.Invoke();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		OKLDBLBAHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Time");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		MEEEMHEBNOF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NormalNum");
		OABCELFMDBP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_HardNum");
		LNMBAIFCPNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Remind");
		CBLDABBGKMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PartyOpen");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		CJPOOFMFHDF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Hard");
	}

	public void JMIMJLGFKGJ()
	{
		bool jLDANEKNAAH = Singleton<FDBHFFLALCK>.Instance.MLGMKALJEDF(KDABBICNPDJ, OILOCBFJNAI);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public void BNGPMGBBNEO(uint JBNLGMDCFFI, int KPLNKJDPGKC = 0, int FGEGCEJBMGD = 0)
	{
		EOKKEJFALAJ = JBNLGMDCFFI;
		MLJNGELDAON = KPLNKJDPGKC;
		FACABNNGMAE = FGEGCEJBMGD;
		AAINJJBBNDM dataById = LKPKEOCIFAI.HGMFFMCAHOO.GetDataById(JBNLGMDCFFI, ignoreEmpty: true);
		if (dataById == null)
		{
			return;
		}
		bool jLDANEKNAAH = false;
		bool jLDANEKNAAH2 = false;
		if (dataById.LLCFCPHDLLG == 1 || dataById.LLCFCPHDLLG == 3)
		{
			jLDANEKNAAH = true;
		}
		else if (dataById.LLCFCPHDLLG == 2)
		{
			jLDANEKNAAH2 = true;
		}
		foreach (AAINJJBBNDM item in dataById.BIPPGFMJDIN())
		{
			bool flag = MHCKECCEIAH.DDJAFONMJDC(item.AKJFLNJEBCF).Length > 0;
			if ((item.LLCFCPHDLLG == 1 || item.LLCFCPHDLLG == 3) && MEEEMHEBNOF != null)
			{
				if (flag)
				{
					MEEEMHEBNOF.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else
				{
					MEEEMHEBNOF.KJKHOEOBEPE(JLDANEKNAAH: true);
					BNGPMGBBNEO(item, MEEEMHEBNOF, KPLNKJDPGKC);
				}
				jLDANEKNAAH = true;
			}
			else if (item.LLCFCPHDLLG == 2 && OABCELFMDBP != null)
			{
				if (flag)
				{
					OABCELFMDBP.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				else
				{
					OABCELFMDBP.KJKHOEOBEPE(JLDANEKNAAH: true);
					BNGPMGBBNEO(item, OABCELFMDBP, FGEGCEJBMGD);
				}
				jLDANEKNAAH2 = true;
			}
		}
		MBMCIEDOFJP.KJKHOEOBEPE(jLDANEKNAAH);
		CJPOOFMFHDF.KJKHOEOBEPE(jLDANEKNAAH2);
	}

	private void BNGPMGBBNEO(AAINJJBBNDM IAODALOHIHI, Text GNEKILMCAMG, int KPLNKJDPGKC = 0)
	{
		float num = 0f;
		if (IAODALOHIHI.INJMNEOMHJB.Count > 0)
		{
			num = math.floor(Singleton<ANLAMDLLMCM>.Instance.LDNINLKLOLP(IAODALOHIHI.IHCHOJFOAAJ) * 100f);
		}
		else
		{
			List<CNIHEGJDDHA> list = HOMJKCMHFCE.DDIKJJEAFPH(IAODALOHIHI.IHCHOJFOAAJ, EPDPIGGHLGA: false);
			float num2 = 0f;
			for (int i = 0; i < list.Count; i++)
			{
				if (Singleton<MGAKAMGODCN>.Instance.OFLBACIGMDO(IAODALOHIHI.JCBIJCJMMHJ, list.get_Item(i).IHCHOJFOAAJ))
				{
					num2++;
				}
			}
			num = math.floor(num2 / (float)list.Count * 100f);
		}
		num = Mathf.Min(num, 100f);
		if (KPLNKJDPGKC != 0)
		{
			GNEKILMCAMG.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(KPLNKJDPGKC), num);
		}
		else
		{
			GNEKILMCAMG.text = $"{num}%";
		}
	}

	public void Update()
	{
		JDDFDDIPHHH();
	}

	public void PKBKGFGNFBL(uint DNFIFPEJNHB, uint JGLCKKOKFKO, uint CILOLBFHGEB, bool BKMIHDFKLCD, Action GDLFDPMPIDP, bool FPDBHCDBCEH = false)
	{
		KDABBICNPDJ = DNFIFPEJNHB;
		OILOCBFJNAI = JGLCKKOKFKO;
		OAENJCJJELG = CILOLBFHGEB;
		POOPHEBFFIO = BKMIHDFKLCD;
		DALNIJFAHFB = GDLFDPMPIDP;
		LCCDONIHKKO = Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var _, out var _);
		JDDFDDIPHHH(KOIOGLNOFPH: true);
	}

	public void NAMGCCHFDFI()
	{
		if (EOKKEJFALAJ != 0)
		{
			BNGPMGBBNEO(EOKKEJFALAJ, MLJNGELDAON, FACABNNGMAE);
		}
	}

	public void PKGCMHDMGHN(string EFAOABPGIJN)
	{
		if (!(DCLHIBHKHKB == null))
		{
			DCLHIBHKHKB.text = EFAOABPGIJN;
		}
	}

	public GJJFNOPHADI(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = (GameObject PJIBLJBPEAO) =>
		{
			DALNIJFAHFB?.Invoke();
		};
	}

	public void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void BFAPPFFJLND()
	{
		uint oILOCBFJNAI = OILOCBFJNAI;
		if (oILOCBFJNAI == 25001)
		{
			uint num = Singleton<ELCLECKEIGP>.Instance.KPCPCCBPCLA();
			if (num == 0 || !LobbyHelper.JJCNPPPLHIE(num))
			{
				RectTransform cBLDABBGKMK = CBLDABBGKMK;
				if ((object)cBLDABBGKMK != null)
				{
					cBLDABBGKMK.EJIOKCJNFOL(JMIBAFKJDJF: true);
				}
				RectTransform oKLDBLBAHGG = OKLDBLBAHGG;
				if ((object)oKLDBLBAHGG != null)
				{
					oKLDBLBAHGG.EJIOKCJNFOL(JMIBAFKJDJF: false);
				}
				AEAEMNGPIFA.text = "";
			}
			else
			{
				RectTransform oKLDBLBAHGG2 = OKLDBLBAHGG;
				if ((object)oKLDBLBAHGG2 != null)
				{
					oKLDBLBAHGG2.EJIOKCJNFOL(JMIBAFKJDJF: true);
				}
				bool flag = Singleton<ELCLECKEIGP>.Instance.OGIKFKDILNO(num)?.DNGDKJONIMN() ?? false;
				AEAEMNGPIFA.text = (flag ? HOMJKCMHFCE.OEFJKLGKDEC(274718) : HOMJKCMHFCE.OEFJKLGKDEC(274717));
			}
		}
		else
		{
			FIIHKPPPKLA dataById = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(OAENJCJJELG);
			if (dataById != null && AEAEMNGPIFA != null)
			{
				DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(dataById.EFEEKGFGNAF());
				DateTime dateTime2 = DKPKAKAEJLO.ODOGCFLNIEM(dataById.COCEFBFAFOA());
				AEAEMNGPIFA.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(273012), dateTime.Month.ToString("D2"), dateTime.Day.ToString("D2"), dateTime2.Month.ToString("D2"), dateTime2.Day.ToString("D2"));
			}
		}
	}

	public void JDDFDDIPHHH(bool KOIOGLNOFPH = false)
	{
		bool flag = Singleton<FDBHFFLALCK>.Instance.IGKKBMEHGFP(KDABBICNPDJ, OILOCBFJNAI, out var _, out var PAPJDGEPNMB);
		if (flag && !LCCDONIHKKO)
		{
			Singleton<LCHCJLPEHJI>.Instance.NAGOBFAKCBE(EAOCDGOHLLM.PlanFunctionActivityThematic);
		}
		LCCDONIHKKO = flag;
		if (!KOIOGLNOFPH && IBPMLDGDKPO == flag && BNNEPNCJAHK == PAPJDGEPNMB)
		{
			return;
		}
		IBPMLDGDKPO = flag;
		BNNEPNCJAHK = PAPJDGEPNMB;
		bool flag2 = (PAPJDGEPNMB & 4) != 0;
		RectTransform cBLDABBGKMK = CBLDABBGKMK;
		if ((object)cBLDABBGKMK != null)
		{
			cBLDABBGKMK.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
		LNMBAIFCPNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		OKLDBLBAHGG.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (22002 == OILOCBFJNAI)
		{
			LNMBAIFCPNO.KJKHOEOBEPE(JLDANEKNAAH: true);
			OKLDBLBAHGG.KJKHOEOBEPE(LNMBAIFCPNO == null);
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(274514);
		}
		else if (flag)
		{
			BFAPPFFJLND();
		}
		else if (flag2)
		{
			if (AEAEMNGPIFA != null)
			{
				AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(273011);
			}
		}
		else if (AEAEMNGPIFA != null)
		{
			AEAEMNGPIFA.text = HOMJKCMHFCE.OEFJKLGKDEC(274211);
		}
		if (BDOHHLOOFPP != null)
		{
			if (flag)
			{
				BDOHHLOOFPP.SetInteger("Switch", 0);
			}
			else if (flag2)
			{
				BDOHHLOOFPP.SetInteger("Switch", 2);
			}
			else
			{
				BDOHHLOOFPP.SetInteger("Switch", 1);
			}
		}
		JMIMJLGFKGJ();
		if (flag)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(EAMAEBBNIGL.SubmoduleOpen, null, OILOCBFJNAI);
		}
	}
}
