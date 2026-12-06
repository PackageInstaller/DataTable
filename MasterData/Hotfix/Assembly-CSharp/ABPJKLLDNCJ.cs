using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ABPJKLLDNCJ
{
	[CompilerGenerated]
	private sealed class AAHNKHAIAFJ
	{
		public ABPJKLLDNCJ _003C_003E4__this;

		public AFPAFNDDPKD esCatalogueMainData;

		public AAHNKHAIAFJ()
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

		internal void IONALCKIEOG(string str, int count)
		{
			if (count > 0)
			{
				_003C_003E4__this.FOBCCEGPHCE.sprite = APCFNMEIDEM.FMDKIMCMDMB(esCatalogueMainData.OGIFHCMFPKP);
			}
			else
			{
				_003C_003E4__this.FOBCCEGPHCE.sprite = APCFNMEIDEM.FMDKIMCMDMB(esCatalogueMainData.NOPHJEJDMOC);
			}
		}
	}

	private Action<ABPJKLLDNCJ> CIMIALCIFIL;

	public AFPAFNDDPKD OEDJAIAEONJ;

	public bool MLAEJJNBIAI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private Animator KNLOEPNJDIK;

	private RectTransform OKDDFIBONLK;

	private Image LMOJAIEHJMC;

	private Image FOBCCEGPHCE;

	private Image DPJBKDDKKMJ;

	private Image FBKJPHGGHNN;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void FDLJOFLLPCM(GameObject PJIBLJBPEAO)
	{
		CIMIALCIFIL?.Invoke(this);
	}

	public void PKBKGFGNFBL(AFPAFNDDPKD JLOCNOMEBKL, Action<ABPJKLLDNCJ> LFDLMAOFDEH)
	{
		AAHNKHAIAFJ CS_0024_003C_003E8__locals14 = new AAHNKHAIAFJ();
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		CS_0024_003C_003E8__locals14.esCatalogueMainData = JLOCNOMEBKL;
		OEDJAIAEONJ = CS_0024_003C_003E8__locals14.esCatalogueMainData;
		MLAEJJNBIAI = Singleton<FOPPEEBGHKL>.Instance.EKJPJDCKMHK(CS_0024_003C_003E8__locals14.esCatalogueMainData.IHCHOJFOAAJ);
		KNLOEPNJDIK.SetBool("Lock", MLAEJJNBIAI);
		FOBCCEGPHCE.sprite = APCFNMEIDEM.FMDKIMCMDMB(CS_0024_003C_003E8__locals14.esCatalogueMainData.NOPHJEJDMOC);
		if (CS_0024_003C_003E8__locals14.esCatalogueMainData.DDEBGGPJONC > 9 && CS_0024_003C_003E8__locals14.esCatalogueMainData.DDEBGGPJONC <= 99)
		{
			int num = (int)CS_0024_003C_003E8__locals14.esCatalogueMainData.DDEBGGPJONC / 10;
			DPJBKDDKKMJ.sprite = APCFNMEIDEM.FMDKIMCMDMB(FOPPEEBGHKL.OPMDDKKIPGA[num]);
		}
		else
		{
			DPJBKDDKKMJ.sprite = APCFNMEIDEM.FMDKIMCMDMB(FOPPEEBGHKL.OPMDDKKIPGA[0]);
			FBKJPHGGHNN.sprite = APCFNMEIDEM.FMDKIMCMDMB(FOPPEEBGHKL.OPMDDKKIPGA[CS_0024_003C_003E8__locals14.esCatalogueMainData.DDEBGGPJONC]);
		}
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals14.esCatalogueMainData.HJGJGJGAOGB.EFBNCCHMFCE;
		CIMIALCIFIL = LFDLMAOFDEH;
		string jOKMLKMJMFD = string.Format("{0}/map_{1}/chapter_{2}", "ESHandbookInternalRedRoot/ESHandbook_Quest_Root/MainQuest", OEDJAIAEONJ.PGBOJOIBNEE, OEDJAIAEONJ.DDEBGGPJONC);
		UIRedPointWatcher.FNHOIPPPNIL(OKDDFIBONLK, jOKMLKMJMFD, (string str, int count) =>
		{
			if (count > 0)
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.FOBCCEGPHCE.sprite = APCFNMEIDEM.FMDKIMCMDMB(CS_0024_003C_003E8__locals14.esCatalogueMainData.OGIFHCMFPKP);
			}
			else
			{
				CS_0024_003C_003E8__locals14._003C_003E4__this.FOBCCEGPHCE.sprite = APCFNMEIDEM.FMDKIMCMDMB(CS_0024_003C_003E8__locals14.esCatalogueMainData.NOPHJEJDMOC);
			}
		});
	}

	public ABPJKLLDNCJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = FDLJOFLLPCM;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OKDDFIBONLK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpNew");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		DPJBKDDKKMJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgNum1");
		FBKJPHGGHNN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Num2");
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK.gameObject);
	}
}
