using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMCFFPLCEFO
{
	[CompilerGenerated]
	private sealed class CGAPBNOFDEJ
	{
		public bool isTimeUnlock;

		public long openTime;

		public bool isPreStageUnlock;

		public KDPCGKHFFJC stageCfg;

		public FMCFFPLCEFO _003C_003E4__this;

		internal void IONALCKIEOG(GameObject go)
		{
			if (!isTimeUnlock)
			{
				if (openTime < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					Singleton<KOOODOBOGBA>.Instance.BCANDBBGAKC();
					return;
				}
				string arg = DKPKAKAEJLO.FGFEBGGJAKA((uint)(int)openTime - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420005), arg));
			}
			else if (!isPreStageUnlock)
			{
				KDPCGKHFFJC dataById = LKPKEOCIFAI.MNOBIJBHMNL.GetDataById(stageCfg.ONHBCDADION);
				if (dataById != null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(270311), dataById.LOFOELMBDBM.EFBNCCHMFCE));
				}
			}
			else
			{
				_003C_003E4__this.LBMGENDDBAI?.Invoke(_003C_003E4__this.JGHOMMNALCB, _003C_003E4__this, _003C_003E4__this.GICFPAGICGE);
			}
		}

		public CGAPBNOFDEJ()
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

	public int JGHOMMNALCB;

	public uint GICFPAGICGE;

	private Action<int, FMCFFPLCEFO, uint> LBMGENDDBAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text MJMIPKLNPOA;

	private Text ALECGJNLLNK;

	private Image HNLCNHBDNAN;

	private Image NHNCLAPKKHL;

	private Image HHOFLBADHPA;

	private Animator KNLOEPNJDIK;

	private GFButton FFMKONOGMHJ;

	private RectTransform HDNOCBKKKCH;

	public void MHEEICBDOEE()
	{
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	public void MKHOMKGKKHK(bool JMIBAFKJDJF)
	{
		HDNOCBKKKCH.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, uint PAPNJOHELJJ)
	{
		CGAPBNOFDEJ CS_0024_003C_003E8__locals23 = new CGAPBNOFDEJ();
		CS_0024_003C_003E8__locals23._003C_003E4__this = this;
		JGHOMMNALCB = JFDBEBMJNEE;
		GICFPAGICGE = PAPNJOHELJJ;
		HODKCDNNKCG.EHECJJMPJFI.MCMMDCGIIAP mCMMDCGIIAP = BPFLPDBCAJM.IMEHFOJFKKB.PGCLMIMIHDE(GICFPAGICGE);
		CS_0024_003C_003E8__locals23.stageCfg = LKPKEOCIFAI.MNOBIJBHMNL.GetDataById(PAPNJOHELJJ);
		CS_0024_003C_003E8__locals23.openTime = BPFLPDBCAJM.IMEHFOJFKKB.NILKLGIPNMI + CS_0024_003C_003E8__locals23.stageCfg.EAFGFACGJOP * 3600;
		CS_0024_003C_003E8__locals23.isTimeUnlock = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= CS_0024_003C_003E8__locals23.openTime;
		CS_0024_003C_003E8__locals23.isPreStageUnlock = CS_0024_003C_003E8__locals23.stageCfg.ONHBCDADION == 0;
		if (CS_0024_003C_003E8__locals23.stageCfg.ONHBCDADION != 0)
		{
			HODKCDNNKCG.EHECJJMPJFI.MCMMDCGIIAP mCMMDCGIIAP2 = BPFLPDBCAJM.IMEHFOJFKKB.PGCLMIMIHDE(CS_0024_003C_003E8__locals23.stageCfg.ONHBCDADION);
			CS_0024_003C_003E8__locals23.isPreStageUnlock = mCMMDCGIIAP2 != null && mCMMDCGIIAP2.BMEIDPOBFAE != 0;
		}
		KNLOEPNJDIK.SetBool("Lock", CS_0024_003C_003E8__locals23.isTimeUnlock & CS_0024_003C_003E8__locals23.isPreStageUnlock);
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals23.stageCfg.MOLMKCBPIAH.EFBNCCHMFCE;
		MJMIPKLNPOA.text = ((mCMMDCGIIAP.JPHBINHCMEL == 0) ? "-" : mCMMDCGIIAP.JPHBINHCMEL.ToString());
		ALECGJNLLNK.text = (JFDBEBMJNEE + 1).ToString("00");
		char[] array = Convert.ToString(mCMMDCGIIAP.BMEIDPOBFAE, 2).ToCharArray();
		HNLCNHBDNAN.KJKHOEOBEPE(mCMMDCGIIAP.BMEIDPOBFAE != 0 && array.Length >= 1 && array[0] == '1');
		NHNCLAPKKHL.KJKHOEOBEPE(mCMMDCGIIAP.BMEIDPOBFAE != 0 && array.Length >= 2 && array[1] == '1');
		HHOFLBADHPA.KJKHOEOBEPE(mCMMDCGIIAP.BMEIDPOBFAE != 0 && array.Length >= 3 && array[2] == '1');
		FFMKONOGMHJ.HNHNMLLJGOI((GameObject go) =>
		{
			if (!CS_0024_003C_003E8__locals23.isTimeUnlock)
			{
				if (CS_0024_003C_003E8__locals23.openTime < DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD())
				{
					Singleton<KOOODOBOGBA>.Instance.BCANDBBGAKC();
				}
				else
				{
					string arg = DKPKAKAEJLO.FGFEBGGJAKA((uint)(int)CS_0024_003C_003E8__locals23.openTime - DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(420005), arg));
				}
			}
			else if (!CS_0024_003C_003E8__locals23.isPreStageUnlock)
			{
				KDPCGKHFFJC dataById = LKPKEOCIFAI.MNOBIJBHMNL.GetDataById(CS_0024_003C_003E8__locals23.stageCfg.ONHBCDADION);
				if (dataById != null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(270311), dataById.LOFOELMBDBM.EFBNCCHMFCE));
				}
			}
			else
			{
				CS_0024_003C_003E8__locals23._003C_003E4__this.LBMGENDDBAI?.Invoke(CS_0024_003C_003E8__locals23._003C_003E4__this.JGHOMMNALCB, CS_0024_003C_003E8__locals23._003C_003E4__this, CS_0024_003C_003E8__locals23._003C_003E4__this.GICFPAGICGE);
			}
		});
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void OnSelect(bool GFDABLKFBKG)
	{
		FFMKONOGMHJ.interactable = !GFDABLKFBKG;
	}

	public FMCFFPLCEFO(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		MJMIPKLNPOA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Score");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		HNLCNHBDNAN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_On");
		NHNCLAPKKHL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_On_1");
		HHOFLBADHPA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_On_2");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void BIAOPJMJOEO(Action<int, FMCFFPLCEFO, uint> EKKHGACDHMG)
	{
		LBMGENDDBAI = EKKHGACDHMG;
	}
}
