using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EEPGJNANANP
{
	public int IHGDNGKAEBP;

	private Action<EEPGJNANANP> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DMJCCIDEPAN;

	private Text ODBKPPCJABF;

	private RectTransform DLKGNKNFGEA;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DMJCCIDEPAN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTip");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
	}

	public void MDMEDCFCNJN()
	{
		bool flag = false;
		if (IHGDNGKAEBP == 0)
		{
			if (JCNLFECFFKK())
			{
				flag = true;
				ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(2019056);
				EGHAHGFIPNA();
			}
			else
			{
				long num = Singleton<MHJIIPMGNOD>.Instance.HKDOGJLBAGM();
				long num2 = num - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (NHMAJHAKFHH() && num2 < LKPKEOCIFAI.PBKDJDIEMAG.FHCHEECFFNN * 24 * 3600)
				{
					flag = true;
					ODBKPPCJABF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019019), NJLJGIPKOMP.DPNHHMCGAOC(num));
					NNCKJAFBCMA();
				}
			}
		}
		else if (IHGDNGKAEBP == 2)
		{
			List<MHJIIPMGNOD.BGLFKCHOBNP> list = Singleton<MHJIIPMGNOD>.Instance.HPEKGLGNNMO();
			int num3 = -1;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).DCNCKLOKFJM != PNJFNFMIEAA.NotComplete)
				{
					num3 = i;
				}
			}
			int num4 = num3 + 1;
			if (num3 >= 0 && num4 < list.Count)
			{
				MHJIIPMGNOD.BGLFKCHOBNP bGLFKCHOBNP = list.get_Item(num4);
				long num5 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
				if (bGLFKCHOBNP.OONONEFFMKM != 0L && num5 < bGLFKCHOBNP.OONONEFFMKM)
				{
					if (AAEMHNLEJCA())
					{
						flag = true;
						ODBKPPCJABF.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(2019042), NJLJGIPKOMP.DPNHHMCGAOC(bGLFKCHOBNP.OONONEFFMKM));
						OAPKLPIBFCO();
					}
				}
				else if (LJAFIFJOCJO(bGLFKCHOBNP.PAPNJOHELJJ))
				{
					flag = true;
					ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(2019070);
					NBCHGJFAJBD(bGLFKCHOBNP.PAPNJOHELJJ);
				}
			}
		}
		if (flag)
		{
			DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: true);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(3f, (object BPHHALPPCME) =>
			{
				DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: false);
			});
		}
		else
		{
			DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private string BBBKLGLJFPA(string PAPJDGEPNMB)
	{
		return "ESSeasonQuest_" + PAPJDGEPNMB + "_" + MBOKFAKLNCK();
	}

	public void PKBKGFGNFBL(int IHCHOJFOAAJ, string LOFOELMBDBM, Action<EEPGJNANANP> JJKNCOLEFOO = null)
	{
		IHGDNGKAEBP = IHCHOJFOAAJ;
		BBOLIGLOAOC = JJKNCOLEFOO;
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	private void NBCHGJFAJBD(uint PAPNJOHELJJ)
	{
		PGCDLFJOLEL.JLMFMPLFJFL(JOCNEEKKLFM(PAPNJOHELJJ), 1);
	}

	private bool AAEMHNLEJCA()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(BBBKLGLJFPA("Season")) == 0;
	}

	public void MHEEICBDOEE()
	{
	}

	public void NEKENOLFAJM(bool OLNJLCGMCGL)
	{
		DLKGNKNFGEA.KJKHOEOBEPE(OLNJLCGMCGL);
	}

	private void OAPKLPIBFCO()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(BBBKLGLJFPA("Season"), 1);
	}

	private bool JCNLFECFFKK()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(MBFMFNMDGJC()) == 0;
	}

	private bool NHMAJHAKFHH()
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(BBBKLGLJFPA("Weekly")) == 0;
	}

	public EEPGJNANANP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject BPHHALPPCME) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	[CompilerGenerated]
	private void CJFOBHLLOAG(object BPHHALPPCME)
	{
		DMJCCIDEPAN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private string PBOBMMCNFOC()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(Singleton<MHJIIPMGNOD>.Instance.ENDEDDLALGD());
		return $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	public void LIECKMJFODD(bool IDJOLHPECMD)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void NLBHKHDBMOF(GameObject BPHHALPPCME)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public Transform PHKKBFFGJKH()
	{
		return HDNOCBKKKCH;
	}

	private string MBFMFNMDGJC()
	{
		return "ESSeasonQuest_WeeklyRefresh_" + PBOBMMCNFOC();
	}

	private bool LJAFIFJOCJO(uint PAPNJOHELJJ)
	{
		return PGCDLFJOLEL.OOCOIBFDPPE(JOCNEEKKLFM(PAPNJOHELJJ)) == 0;
	}

	private void EGHAHGFIPNA()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(MBFMFNMDGJC(), 1);
	}

	private string MBOKFAKLNCK()
	{
		DateTime dateTime = DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.NHEJINFICBJ(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD(), 5, 0));
		return $"{dateTime.Year}_{dateTime.Month}_{dateTime.Day}";
	}

	private void NNCKJAFBCMA()
	{
		PGCDLFJOLEL.JLMFMPLFJFL(BBBKLGLJFPA("Weekly"), 1);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private string JOCNEEKKLFM(uint PAPNJOHELJJ)
	{
		return $"ESSeasonQuest_StageUnlock_{PAPNJOHELJJ}";
	}

	public void NKKEJDKGIKJ(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}
}
