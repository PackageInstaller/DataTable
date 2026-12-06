using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKJCNMHAMMP
{
	public int EOPPKHCIGKG;

	public Action<JKJCNMHAMMP> BBOLIGLOAOC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton FFMKONOGMHJ;

	private Animator KNLOEPNJDIK;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform CKPDCAKFEMG;

	private RectTransform HOICHDLPCFL;

	private RectTransform HJGKGIHMBKB;

	private RectTransform KLICIKEAKDI;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	[CompilerGenerated]
	private void MEMKGJNDNJP(GameObject PJIBLJBPEAO)
	{
		BBOLIGLOAOC?.Invoke(this);
	}

	public JKJCNMHAMMP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject PJIBLJBPEAO) =>
		{
			BBOLIGLOAOC?.Invoke(this);
		});
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, Action<JKJCNMHAMMP> JJKNCOLEFOO)
	{
		EOPPKHCIGKG = JFDBEBMJNEE;
		BBOLIGLOAOC = JJKNCOLEFOO;
		HOICHDLPCFL.KJKHOEOBEPE(JFDBEBMJNEE == 0);
		KLICIKEAKDI.KJKHOEOBEPE(JFDBEBMJNEE == 1);
		HJGKGIHMBKB.KJKHOEOBEPE(JLDANEKNAAH: false);
		DCLHIBHKHKB.text = ((JFDBEBMJNEE == 0) ? HOMJKCMHFCE.OEFJKLGKDEC(802530) : HOMJKCMHFCE.OEFJKLGKDEC(802531));
		BFGDLCJNHGK();
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public void BFGDLCJNHGK()
	{
		bool jLDANEKNAAH = false;
		bool jLDANEKNAAH2 = true;
		if (EOPPKHCIGKG == 0)
		{
			foreach (uint item in LKPKEOCIFAI.COOJJBMONPL.GetDataById(Singleton<ELCLECKEIGP>.Instance.JFAKHFNKKGD.FIFDALEFCLO).KJCIKGFCDEP)
			{
				NJLBAIADAGE dataById = LKPKEOCIFAI.PEBEFNNLGOJ.GetDataById(item);
				KGPEDMPELBH dataById2 = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(dataById.OLJNLKIMMFB);
				if (dataById2 == null)
				{
					continue;
				}
				foreach (uint item2 in dataById2.NCJEBBJBGDG)
				{
					PNJFNFMIEAA pNJFNFMIEAA = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item2);
					if (pNJFNFMIEAA == PNJFNFMIEAA.CanReceive)
					{
						jLDANEKNAAH = true;
					}
					if (pNJFNFMIEAA != PNJFNFMIEAA.Received)
					{
						jLDANEKNAAH2 = false;
					}
				}
			}
		}
		else
		{
			KGPEDMPELBH dataById3 = LKPKEOCIFAI.GPPLGHBFOMK.GetDataById(Singleton<ELCLECKEIGP>.Instance.JFAKHFNKKGD.NMILBIFJKLP);
			if (dataById3 != null)
			{
				foreach (uint item3 in dataById3.NCJEBBJBGDG)
				{
					PNJFNFMIEAA pNJFNFMIEAA2 = Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ButtGameV2, item3);
					if (pNJFNFMIEAA2 == PNJFNFMIEAA.CanReceive)
					{
						jLDANEKNAAH = true;
					}
					if (pNJFNFMIEAA2 != PNJFNFMIEAA.Received)
					{
						jLDANEKNAAH2 = false;
					}
				}
			}
		}
		CKPDCAKFEMG.KJKHOEOBEPE(jLDANEKNAAH2);
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		CKPDCAKFEMG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpGet");
		HOICHDLPCFL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpL");
		HJGKGIHMBKB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpCenter");
		KLICIKEAKDI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpR");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
