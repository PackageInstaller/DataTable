using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KANFMLEGKOC
{
	[CompilerGenerated]
	private sealed class BOJDGLBHPBI
	{
		public KANFMLEGKOC _003C_003E4__this;

		public KFKGCDODJIE data;

		public BOJDGLBHPBI()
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

		internal void IONALCKIEOG(GameObject x)
		{
			_003C_003E4__this.CJCNLDHHCFA(data);
		}
	}

	[CompilerGenerated]
	private sealed class FMLPKDJNDEE
	{
		public KANFMLEGKOC _003C_003E4__this;

		public KFKGCDODJIE data;

		public FMLPKDJNDEE()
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

		internal void CILBBKJHNPC(Action action, bool isSkip)
		{
			if (_003C_003E4__this.OHCOPGIHPJG == null)
			{
				_003C_003E4__this.OHCOPGIHPJG = new FJAPFAILGMG();
			}
			uint pAPNJOHELJJ = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(data.KANBFHACCCK).NPBGNICOHNH;
			uint kANBFHACCCK = data.KANBFHACCCK;
			_003C_003E4__this.OHCOPGIHPJG.EHHDIGMOFAA(pAPNJOHELJJ, kANBFHACCCK, isSkip);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StagePlotLog, null, _003C_003E4__this.OHCOPGIHPJG);
		}
	}

	private bool KDLLOKLCKHC;

	private long OOIEDNONODL;

	private FJAPFAILGMG OHCOPGIHPJG;

	private uint EBGHHMIKNKK;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton MFPEDNACJMN;

	private Text ALECGJNLLNK;

	private RectTransform FOAMHCANCNA;

	private Animator GDNHABAAPBK;

	private Image GCLAMIDCKEG;

	private RectTransform HDNOCBKKKCH;

	private Text MDPHBEDHNFI;

	private RectTransform MBODFKLICHK;

	public void PBGDDHCCAEM()
	{
		if (KDLLOKLCKHC)
		{
			GDNHABAAPBK.SetBool("Unlock", value: true);
		}
		else
		{
			GDNHABAAPBK.SetBool("Unlock", value: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		MFPEDNACJMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ArchivesCenterPlotLevelItemV2");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FOAMHCANCNA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLock");
		GDNHABAAPBK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_ArchivesCenterPlotLevelItemV2");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		MDPHBEDHNFI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Title");
		MBODFKLICHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAudio");
	}

	public KANFMLEGKOC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		GDNHABAAPBK.keepAnimatorControllerStateOnDisable = true;
	}

	public void CJCNLDHHCFA(KFKGCDODJIE DMLAAAJAFLL)
	{
		FMLPKDJNDEE CS_0024_003C_003E8__locals11 = new FMLPKDJNDEE();
		CS_0024_003C_003E8__locals11._003C_003E4__this = this;
		CS_0024_003C_003E8__locals11.data = DMLAAAJAFLL;
		if (KDLLOKLCKHC)
		{
			if (OOIEDNONODL != 0L && DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() - OOIEDNONODL <= 2)
			{
				return;
			}
			OOIEDNONODL = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			if (!ResUtils.LICEGJMOEDD(CS_0024_003C_003E8__locals11.data.JBNLGMDCFFI))
			{
				Singleton<GLPNLDJOLPF>.Instance.KOJBFNAOFJP(CS_0024_003C_003E8__locals11.data.JBNLGMDCFFI);
				return;
			}
			KECMOMBLHJL.CJCFMJDCPML(CS_0024_003C_003E8__locals11.data.KANBFHACCCK, (Action action, bool isSkip) =>
			{
				if (CS_0024_003C_003E8__locals11._003C_003E4__this.OHCOPGIHPJG == null)
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.OHCOPGIHPJG = new FJAPFAILGMG();
				}
				uint pAPNJOHELJJ = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(CS_0024_003C_003E8__locals11.data.KANBFHACCCK).NPBGNICOHNH;
				uint kANBFHACCCK = CS_0024_003C_003E8__locals11.data.KANBFHACCCK;
				CS_0024_003C_003E8__locals11._003C_003E4__this.OHCOPGIHPJG.EHHDIGMOFAA(pAPNJOHELJJ, kANBFHACCCK, isSkip);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.StagePlotLog, null, CS_0024_003C_003E8__locals11._003C_003E4__this.OHCOPGIHPJG);
			}, CELMLDNPNDJ: true, FJHIADICLKM: true, MIJOBIEIBDJ: false);
		}
		else
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(110016));
		}
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void HHMMGKMILOG()
	{
		if (EBGHHMIKNKK != 0)
		{
			bool jLDANEKNAAH = Singleton<ANLAMDLLMCM>.Instance.GMAAANMFEGG(EBGHHMIKNKK);
			MBODFKLICHK.KJKHOEOBEPE(jLDANEKNAAH);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(KFKGCDODJIE DMLAAAJAFLL)
	{
		BOJDGLBHPBI CS_0024_003C_003E8__locals5 = new BOJDGLBHPBI();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.data = DMLAAAJAFLL;
		MHCKECCEIAH.DCCGIKDBLPO(MFPEDNACJMN.gameObject).onClick = (GameObject x) =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.CJCNLDHHCFA(CS_0024_003C_003E8__locals5.data);
		};
		ALECGJNLLNK.gameObject.SetActive(value: false);
		FOAMHCANCNA.gameObject.SetActive(value: false);
		MDPHBEDHNFI.gameObject.SetActive(value: false);
		JAFFCABNAIL dataById = LKPKEOCIFAI.OBNIFJJNHBG.GetDataById(CS_0024_003C_003E8__locals5.data.KANBFHACCCK);
		if (dataById == null)
		{
			return;
		}
		EBGHHMIKNKK = dataById.FJPEDDJOIPP;
		JIOFPMCDBFC dataById2 = LKPKEOCIFAI.HIOEBCDMLDJ.GetDataById(dataById.NPBGNICOHNH);
		if (dataById2 != null && Singleton<DMDCDBLCFBL>.Instance.PPHKFFEDLOE(dataById2.INBEPFFJIJG) && (dataById.FJPEDDJOIPP == 0 || Singleton<DMDCDBLCFBL>.Instance.DKHCKIGJIFC(dataById.FJPEDDJOIPP)))
		{
			KDLLOKLCKHC = true;
			if (!string.IsNullOrEmpty(dataById.LOFOELMBDBM.EFBNCCHMFCE))
			{
				ALECGJNLLNK.text = dataById.LOFOELMBDBM.EFBNCCHMFCE + JPKBLHJDOAI.MEKONCAOKFG(dataById.LGBKMADJNPD);
			}
			else
			{
				ALECGJNLLNK.text = dataById.LGBKMADJNPD.ToString();
			}
			if (dataById.FJPEDDJOIPP == 0)
			{
				MDPHBEDHNFI.text = "";
			}
			else
			{
				HNOIJIAPLAD dataById3 = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dataById.FJPEDDJOIPP);
				if (dataById3 != null)
				{
					MDPHBEDHNFI.text = dataById3.CLPIBAHMDDP;
				}
			}
			MDPHBEDHNFI.gameObject.SetActive(value: true);
			ALECGJNLLNK.gameObject.SetActive(value: true);
		}
		else
		{
			FOAMHCANCNA.gameObject.SetActive(value: true);
			KDLLOKLCKHC = false;
		}
		PBGDDHCCAEM();
		HHMMGKMILOG();
	}
}
