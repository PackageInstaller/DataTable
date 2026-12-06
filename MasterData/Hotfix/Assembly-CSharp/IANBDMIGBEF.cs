using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IANBDMIGBEF
{
	[CompilerGenerated]
	private sealed class PGHJGGMMDLE
	{
		public IANBDMIGBEF _003C_003E4__this;

		public Action<uint> callback;

		internal void AHJGIHDPLNG(GameObject o)
		{
			if (_003C_003E4__this.KJMBIJEDIIK == 0)
			{
				return;
			}
			if (_003C_003E4__this.LKBDNDMELML)
			{
				if (_003C_003E4__this.CBDEAKHCJPB == 0)
				{
					LoggerHelper.Error("时间错误");
					return;
				}
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399554, NJLJGIPKOMP.DPNHHMCGAOC(_003C_003E4__this.CBDEAKHCJPB)));
			}
			else if (!CPCHHGOFGPK.NADKMOPHAHO())
			{
				CPCHHGOFGPK.HLOBHDPCLOL();
				callback?.Invoke(_003C_003E4__this.KJMBIJEDIIK);
			}
		}

		public PGHJGGMMDLE()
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

	private bool FMGEPDCNEAK;

	private uint KJMBIJEDIIK;

	private int GBFDGLCHEBG;

	private bool LKBDNDMELML;

	private uint CBDEAKHCJPB;

	private List<EPBGLIHLOCK> GCEBILNKABO = new List<EPBGLIHLOCK>();

	private Image AFHLGOCMCFN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator KNLOEPNJDIK;

	private GFButton FFMKONOGMHJ;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private RectTransform CMKLGAFEKJI;

	private RectTransform LBFIFNKGNGG;

	private RectTransform PLEOELFLJOO;

	private RectTransform GNKBEFFADIE;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	private DJEEPJNHIDF JAGPGGIOBGF => LKPKEOCIFAI.DHDIKLKOLNG.GetDataById(KJMBIJEDIIK);

	public void AKIDFHCJCME(uint PCBGAALPLEI)
	{
		if (FMGEPDCNEAK)
		{
			return;
		}
		int num = 0;
		List<DJPFBGFCPHG.LIKPMHEOGHO> list = Singleton<DJPFBGFCPHG>.Instance.DPEEOILNLNK(PCBGAALPLEI);
		for (int i = 0; i < list.Count; i++)
		{
			DJPFBGFCPHG.LIKPMHEOGHO pAPJDGEPNMB = list.get_Item(num);
			EPBGLIHLOCK ePBGLIHLOCK;
			if (num >= GCEBILNKABO.Count)
			{
				ePBGLIHLOCK = new EPBGLIHLOCK(UnityEngine.Object.Instantiate((Transform)CMKLGAFEKJI, (Transform)LBFIFNKGNGG));
				GCEBILNKABO.Add(ePBGLIHLOCK);
			}
			else
			{
				ePBGLIHLOCK = GCEBILNKABO.get_Item(num);
			}
			ePBGLIHLOCK.PKBKGFGNFBL(pAPJDGEPNMB);
			ePBGLIHLOCK.PJLLJJMAMCD(JJGCJDLBELD: true);
			ePBGLIHLOCK.AGHHMENBCAK(IDJOLHPECMD: true);
			num++;
		}
		for (int j = num; j < GCEBILNKABO.Count; j++)
		{
			GCEBILNKABO.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void JNPPEMAIADP(bool NEKLDPPKGEA)
	{
		KNLOEPNJDIK.SetBool("Recommend", NEKLDPPKGEA);
	}

	public void GLNPAJDBHII(bool PIOLGGEOKDC)
	{
		GNKBEFFADIE.KJKHOEOBEPE(PIOLGGEOKDC);
	}

	public void DILHFGKLEHM(bool MDGMOALONOI, uint EEDJKGBKIAG = 0u)
	{
		bool lKBDNDMELML = LKBDNDMELML;
		LKBDNDMELML = MDGMOALONOI;
		KNLOEPNJDIK.SetBool("Lock", LKBDNDMELML);
		CBDEAKHCJPB = (LKBDNDMELML ? EEDJKGBKIAG : 0u);
		if (lKBDNDMELML && !LKBDNDMELML)
		{
			Singleton<EDKIFPKEJCF>.Instance.CHBLHFDLFMF("Main/Activity/Activity_GuildWar/Root/OutsideMission");
		}
	}

	public void LJIFGCCBABD(bool LIGNLLAANKI)
	{
		FFMKONOGMHJ.interactable = LIGNLLAANKI;
	}

	public void MKHOMKGKKHK(bool FGJJABECDIH)
	{
		HCCCMKBBEIF.KJKHOEOBEPE(FGJJABECDIH);
		HDNOCBKKKCH.KJKHOEOBEPE(FGJJABECDIH);
	}

	public void JJJFDMEIEAG()
	{
		bool mDGMOALONOI = true;
		uint num = uint.MaxValue;
		if (JAGPGGIOBGF?.FHPEIBHNCNJ != null)
		{
			uint num2 = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			foreach (uint item in JAGPGGIOBGF.FHPEIBHNCNJ)
			{
				KFKOHHDIAKG dataById = LKPKEOCIFAI.BKEBIMINHNF.GetDataById(item);
				if (dataById != null)
				{
					if (num2 >= dataById.AONOBFFFPFK)
					{
						mDGMOALONOI = false;
						break;
					}
					num = Math.Min(num, (uint)dataById.AONOBFFFPFK);
				}
			}
		}
		DILHFGKLEHM(mDGMOALONOI, (num != uint.MaxValue) ? num : 0u);
	}

	public void LKOLLIOIEBI(uint MODBLCHGDBL)
	{
		if (LKBDNDMELML && CBDEAKHCJPB != 0 && MODBLCHGDBL >= CBDEAKHCJPB)
		{
			uint cBDEAKHCJPB = CBDEAKHCJPB;
			JJJFDMEIEAG();
			if (CBDEAKHCJPB == cBDEAKHCJPB)
			{
				CBDEAKHCJPB = 0u;
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void JCKKEMPFJOB(bool IDJOLHPECMD)
	{
		PLEOELFLJOO.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public IANBDMIGBEF(Transform IIHMKDNGOAA, bool EHHCAIPCEMO)
	{
		FMGEPDCNEAK = EHHCAIPCEMO;
		CABFAEFNFJI(IIHMKDNGOAA);
		AFHLGOCMCFN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DecoNum");
		KNLOEPNJDIK.keepAnimatorControllerStateOnDisable = true;
		DILHFGKLEHM(MDGMOALONOI: false);
		LJIFGCCBABD(LIGNLLAANKI: true);
		GLNPAJDBHII(PIOLGGEOKDC: false);
		MKHOMKGKKHK(FGJJABECDIH: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		CMKLGAFEKJI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIcon");
		LBFIFNKGNGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpIconList");
		PLEOELFLJOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpName");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
	}

	public void PKBKGFGNFBL(uint IAGMODFENEJ, int JFDBEBMJNEE, Action<uint> JJKNCOLEFOO)
	{
		PGHJGGMMDLE CS_0024_003C_003E8__locals9 = new PGHJGGMMDLE();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		CS_0024_003C_003E8__locals9.callback = JJKNCOLEFOO;
		KJMBIJEDIIK = IAGMODFENEJ;
		GBFDGLCHEBG = JFDBEBMJNEE;
		ALECGJNLLNK.IADCEMBKBHK($"{GBFDGLCHEBG:D2}");
		if (KJMBIJEDIIK != 0)
		{
			DCLHIBHKHKB.IADCEMBKBHK(JAGPGGIOBGF.LOFOELMBDBM.EFBNCCHMFCE);
		}
		else
		{
			DCLHIBHKHKB.IADCEMBKBHK("");
		}
		AFHLGOCMCFN.NOKAKOLECDM(APCFNMEIDEM.GNJPECGNGKP($"Img_GuildWarOutsideMap_Num{GBFDGLCHEBG}"));
		if (IAGMODFENEJ != 0)
		{
			JJJFDMEIEAG();
		}
		else
		{
			DILHFGKLEHM(MDGMOALONOI: false);
		}
		if (CS_0024_003C_003E8__locals9.callback == null)
		{
			ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject o) =>
			{
			};
			return;
		}
		ButtonEventTriggerListener.GMBACJEEACH(FFMKONOGMHJ).onClick = (GameObject o) =>
		{
			if (CS_0024_003C_003E8__locals9._003C_003E4__this.KJMBIJEDIIK != 0)
			{
				if (CS_0024_003C_003E8__locals9._003C_003E4__this.LKBDNDMELML)
				{
					if (CS_0024_003C_003E8__locals9._003C_003E4__this.CBDEAKHCJPB == 0)
					{
						LoggerHelper.Error("时间错误");
					}
					else
					{
						PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(399554, NJLJGIPKOMP.DPNHHMCGAOC(CS_0024_003C_003E8__locals9._003C_003E4__this.CBDEAKHCJPB)));
					}
				}
				else if (!CPCHHGOFGPK.NADKMOPHAHO())
				{
					CPCHHGOFGPK.HLOBHDPCLOL();
					CS_0024_003C_003E8__locals9.callback?.Invoke(CS_0024_003C_003E8__locals9._003C_003E4__this.KJMBIJEDIIK);
				}
			}
		};
	}

	public void MHEEICBDOEE()
	{
		foreach (EPBGLIHLOCK item in GCEBILNKABO)
		{
			item.NALMLFBHNBK();
		}
		GCEBILNKABO.Clear();
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}
}
