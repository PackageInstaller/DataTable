using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HMBLEAGLEFP
{
	[CompilerGenerated]
	private sealed class NBKEMHCIIAA
	{
		public uint offSet;

		public NBKEMHCIIAA()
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

		internal void JIFADCPLOLP(GameObject go)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260405, offSet));
		}
	}

	[CompilerGenerated]
	private sealed class INLACNKGHHE
	{
		public string tips;

		public INLACNKGHHE()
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

		internal void AHNHJDLMFDO(GameObject go)
		{
			PDOCNHDPILG.DLPJCGHFIBL(tips);
		}
	}

	private JHGBKJOPBEF ILIEJECHCID;

	private Action DIKAJLMNINI;

	private List<MAJPINHKOHK> NMADCNHILHG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ECBBDDMKFKC;

	private Component MGMLILIPNKK;

	private Component EABBMBCPHCK;

	private Component LILHIFCADLB;

	private GFButton GPDECAHCEJH;

	private RectTransform GIILFALPCEI;

	private Animator KNLOEPNJDIK;

	private RectTransform DMDFFAPJPIB;

	private RectTransform FDFLDICCMEP;

	private Image GGHALAHIFDC;

	private Image IJMFAJNPLEL;

	private RectTransform ICBEICABLIC;

	private RectTransform DLKGNKNFGEA;

	private Text EDNCJFLNFKN;

	private Text BKLEAFOGOAJ;

	private RectTransform LFNONDBHKCB;

	private ScrollListChild MAFMPMGLLGD;

	private RectTransform NGGKGLBBIFF;

	private ScrollListChild NLBOCCFGNNL;

	private RectTransform CGJCPJELPAD;

	private ScrollListChild LIFHJHCDPLG;

	private ClickResponseComponent BBFNGCHBDKD;

	public HMBLEAGLEFP(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ILIEJECHCID = null;
		NMADCNHILHG = new List<MAJPINHKOHK>();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ECBBDDMKFKC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Day");
		MGMLILIPNKK = EBPOFLJGDIC.GMBACJEEACH<Component>("mImage_ItemIcon");
		EABBMBCPHCK = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_ItemName");
		LILHIFCADLB = EBPOFLJGDIC.GMBACJEEACH<Component>("mText_RewardCount");
		GPDECAHCEJH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SignIn");
		GIILFALPCEI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TomorrowCanGet");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		DMDFFAPJPIB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AlreadySignIn");
		FDFLDICCMEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CanSignIn");
		GGHALAHIFDC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgNormal");
		IJMFAJNPLEL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BgSpecial");
		ICBEICABLIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Get");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		EDNCJFLNFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTips");
		BKLEAFOGOAJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextTips_1");
		LFNONDBHKCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward1");
		MAFMPMGLLGD = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward1");
		NGGKGLBBIFF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward2");
		NLBOCCFGNNL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward2");
		CGJCPJELPAD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward3");
		LIFHJHCDPLG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Reward3");
		BBFNGCHBDKD = EBPOFLJGDIC.GMBACJEEACH<ClickResponseComponent>("mClickResponseComponent_Cast");
	}

	private void JHHHKOENFAM()
	{
		LFNONDBHKCB.KJKHOEOBEPE(JLDANEKNAAH: false);
		NGGKGLBBIFF.KJKHOEOBEPE(JLDANEKNAAH: false);
		CGJCPJELPAD.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ILIEJECHCID.CDLGLPAMBLK == null || ILIEJECHCID.CDLGLPAMBLK.OMLJOLDNBOE == null)
		{
			return;
		}
		int count = ILIEJECHCID.CDLGLPAMBLK.OMLJOLDNBOE.Count;
		if (NMADCNHILHG == null)
		{
			NMADCNHILHG = new List<MAJPINHKOHK>();
		}
		for (int i = NMADCNHILHG.Count; i < count; i++)
		{
			NMADCNHILHG.Add(null);
		}
		RectTransform rectTransform;
		ScrollListChild scrollListChild;
		switch (count)
		{
		case 1:
			LFNONDBHKCB.KJKHOEOBEPE(JLDANEKNAAH: true);
			rectTransform = LFNONDBHKCB;
			scrollListChild = MAFMPMGLLGD;
			break;
		case 2:
			NGGKGLBBIFF.KJKHOEOBEPE(JLDANEKNAAH: true);
			rectTransform = NGGKGLBBIFF;
			scrollListChild = NLBOCCFGNNL;
			break;
		default:
			CGJCPJELPAD.KJKHOEOBEPE(JLDANEKNAAH: true);
			rectTransform = CGJCPJELPAD;
			scrollListChild = LIFHJHCDPLG;
			break;
		}
		for (int j = 0; j < count; j++)
		{
			uint num = ILIEJECHCID.CDLGLPAMBLK.OMLJOLDNBOE[j];
			uint iNBEPFFJIJG = ILIEJECHCID.CDLGLPAMBLK.DNKINNAGKKE[j];
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById == null)
			{
				LoggerHelper.Error($"miss item {num} config!");
				continue;
			}
			if (NMADCNHILHG.get_Item(j) != null)
			{
				NMADCNHILHG.get_Item(j);
				continue;
			}
			Transform transform = UnityEngine.Object.Instantiate(scrollListChild.childItem);
			MAJPINHKOHK mAJPINHKOHK = new MAJPINHKOHK(transform);
			MHCKECCEIAH.AEADHDGMMFL(transform, rectTransform.gameObject);
			mAJPINHKOHK.AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, ILIEJECHCID.IADNFNMCMFF);
			NMADCNHILHG.set_Item(j, mAJPINHKOHK);
		}
	}

	private void IIKKCAPIEGJ(GameObject PJIBLJBPEAO)
	{
		Singleton<JDMIMBJNLIC>.Instance.FPNCHPBEBLN(ILIEJECHCID.HADLJHNHFNC, ILIEJECHCID.BJHIGAPDGBP, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				FMLOJIJGJJI();
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
	}

	private void FMLOJIJGJJI()
	{
		NBKEMHCIIAA CS_0024_003C_003E8__locals7 = new NBKEMHCIIAA();
		uint jDOAEINPJFL = ILIEJECHCID.HADLJHNHFNC;
		bool flag = Singleton<JDMIMBJNLIC>.Instance.OPMLAMAJBIF(jDOAEINPJFL);
		bool flag2 = Singleton<JDMIMBJNLIC>.Instance.DDKMAMOBOLC(jDOAEINPJFL, ILIEJECHCID.BJHIGAPDGBP);
		uint num = Singleton<JDMIMBJNLIC>.Instance.AHGGPNEPCHM(jDOAEINPJFL);
		uint num2 = 0u;
		if (ILIEJECHCID.BJHIGAPDGBP > 1)
		{
			num2 = LKPKEOCIFAI.FPKNMNACICG.GetDataById(ILIEJECHCID.BJHIGAPDGBP - 1)?.EBBAPBKCNFJ ?? 0;
		}
		GIILFALPCEI.KJKHOEOBEPE(JLDANEKNAAH: false);
		DMDFFAPJPIB.KJKHOEOBEPE(JLDANEKNAAH: false);
		FDFLDICCMEP.KJKHOEOBEPE(JLDANEKNAAH: false);
		ICBEICABLIC.KJKHOEOBEPE(JLDANEKNAAH: false);
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GPDECAHCEJH.interactable = false;
		IPIJLDFLMBO(NGADOECMJMP: false);
		if (!flag)
		{
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			IPIJLDFLMBO(NGADOECMJMP: true);
			GPDECAHCEJH.interactable = true;
			MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = (GameObject go) =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260408));
			};
		}
		else if (flag2)
		{
			DMDFFAPJPIB.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else if (num >= ILIEJECHCID.EBBAPBKCNFJ)
		{
			FDFLDICCMEP.KJKHOEOBEPE(JLDANEKNAAH: true);
			ICBEICABLIC.KJKHOEOBEPE(JLDANEKNAAH: true);
			BKLEAFOGOAJ.text = HOMJKCMHFCE.OEFJKLGKDEC(260410);
			GPDECAHCEJH.interactable = true;
			MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = IIKKCAPIEGJ;
		}
		else if (num2 <= num && ILIEJECHCID.EBBAPBKCNFJ > num)
		{
			INLACNKGHHE CS_0024_003C_003E8__locals6 = new INLACNKGHHE();
			GIILFALPCEI.KJKHOEOBEPE(JLDANEKNAAH: true);
			uint num3 = ILIEJECHCID.EBBAPBKCNFJ - num;
			if (num3 == 1)
			{
				CS_0024_003C_003E8__locals6.tips = HOMJKCMHFCE.OEFJKLGKDEC(260404);
			}
			else
			{
				CS_0024_003C_003E8__locals6.tips = HOMJKCMHFCE.OEFJKLGKDEC(260405, num3);
			}
			EDNCJFLNFKN.text = CS_0024_003C_003E8__locals6.tips;
			IPIJLDFLMBO(NGADOECMJMP: true);
			GPDECAHCEJH.interactable = true;
			MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = (GameObject go) =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(CS_0024_003C_003E8__locals6.tips);
			};
		}
		else
		{
			CS_0024_003C_003E8__locals7.offSet = ILIEJECHCID.EBBAPBKCNFJ - num;
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
			IPIJLDFLMBO(NGADOECMJMP: true);
			GPDECAHCEJH.interactable = true;
			MHCKECCEIAH.DCCGIKDBLPO(GPDECAHCEJH).onClick = (GameObject go) =>
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(260405, CS_0024_003C_003E8__locals7.offSet));
			};
		}
	}

	[CompilerGenerated]
	private void FINAHIAGOGF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			FMLOJIJGJJI();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
	}

	public void PKBKGFGNFBL(JHGBKJOPBEF DMLAAAJAFLL)
	{
		ILIEJECHCID = DMLAAAJAFLL;
		uint num = DMLAAAJAFLL.EBBAPBKCNFJ;
		string text = ((num >= 10) ? num.ToString() : ("0" + num));
		ECBBDDMKFKC.text = text;
		GGHALAHIFDC.KJKHOEOBEPE(!DMLAAAJAFLL.IADNFNMCMFF);
		IJMFAJNPLEL.KJKHOEOBEPE(DMLAAAJAFLL.IADNFNMCMFF);
		JHHHKOENFAM();
		FMLOJIJGJJI();
	}

	public void MHEEICBDOEE()
	{
	}

	private void IPIJLDFLMBO(bool NGADOECMJMP)
	{
		if (NMADCNHILHG == null)
		{
			return;
		}
		foreach (MAJPINHKOHK item in NMADCNHILHG)
		{
			item?.LJIFGCCBABD(NGADOECMJMP);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
