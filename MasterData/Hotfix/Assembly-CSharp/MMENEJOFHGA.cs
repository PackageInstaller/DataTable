using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class MMENEJOFHGA
{
	public EOICOPLMKAL HFFBNOLPGEK;

	public IPBMGBAOIHH.GKEKIPEOKAJ OEDJAIAEONJ;

	private int PHMIIFCMKOO = -1;

	private float NBIOJIEFCCO = 1.5f;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton MFPJBOMODDD;

	private RectTransform HCCCMKBBEIF;

	private ScrollListChild BCOGFCNNJGF;

	private ScrollListChild MNDLEJMJJJO;

	private Image JLAOPHIJGLJ;

	private RectTransform JPEFIOINHMD;

	private RectTransform AJDMOLIAKMJ;

	private Image GJMJBJBOALH;

	private Text MIFDJNKHAEC;

	private RectTransform LNMBAIFCPNO;

	private RectTransform NHCJKLJFPOB;

	private Text GNFKMKHLOLH;

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public MMENEJOFHGA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	[CompilerGenerated]
	private void MIDAMNJALMO(long MDLJCPCEJCM)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: starg 2 (out-of-bounds)*/;
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ >= /*Error near IL_0012: Stack underflow*/)
		{
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: Unknown opcode: 0xBD*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ >= /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0025: Read out of bounds.*/;
	}

	public void PKBKGFGNFBL(IPBMGBAOIHH.GKEKIPEOKAJ DMLAAAJAFLL)
	{
		PHMIIFCMKOO = -1;
		OEDJAIAEONJ = DMLAAAJAFLL;
		uint num = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(DMLAAAJAFLL.OMPKIALFHKL);
		HFFBNOLPGEK = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(num);
		bool item = Singleton<CBKFICBBIIB>.Instance.LHKFHFBCIJK(HFFBNOLPGEK.OMPKIALFHKL).hasMax;
		JLAOPHIJGLJ.sprite = APCFNMEIDEM.NHJEDHPGNFD("Img_ChrSkinPic_" + HFFBNOLPGEK.EEFEMGFCFOM);
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(HFFBNOLPGEK.KHPNDKKKENF.MOLMKCBPIAH);
		MHCKECCEIAH.DCCGIKDBLPO(MFPJBOMODDD).onClick = FJBEHAGHIBN;
		BCOGFCNNJGF.PNIJEOPHBEE();
		new HEGCPBKNPCI(BCOGFCNNJGF.JBJILGPFMHJ()).PKBKGFGNFBL(HFFBNOLPGEK);
		MNDLEJMJJJO.KJKHOEOBEPE(JLDANEKNAAH: false);
		LNMBAIFCPNO.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HFFBNOLPGEK.GNJKHHNHNDO != null)
		{
			EBOKHIFNPPP dataById = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(HFFBNOLPGEK.GNJKHHNHNDO.IKFEJIEOGIP);
			var (num2, num3) = Singleton<CBKFICBBIIB>.Instance.JNHEPGOODEC(HFFBNOLPGEK.OMPKIALFHKL);
			if (HFFBNOLPGEK.GNJKHHNHNDO.KEBPCGHDCNO >= dataById.KEBPCGHDCNO)
			{
				JPEFIOINHMD.KJKHOEOBEPE(JLDANEKNAAH: true);
				AJDMOLIAKMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				GJMJBJBOALH.fillAmount = Mathf.Lerp(0.098f, 0.91f, 1f);
				MIFDJNKHAEC.KJKHOEOBEPE(JLDANEKNAAH: true);
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(800816, OEDJAIAEONJ.ONAHILOCLMM - OEDJAIAEONJ.DALKKPFGNAM);
				MIFDJNKHAEC.text = $"<color=#ffcd4c>{num2}</color>/{num3}";
				GJMJBJBOALH.color = OGHFECDKBND.JPDCCPKBBJJ("ffcd4c");
				PHMIIFCMKOO = 1;
			}
			else
			{
				JPEFIOINHMD.KJKHOEOBEPE(JLDANEKNAAH: false);
				AJDMOLIAKMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
				MIFDJNKHAEC.KJKHOEOBEPE(JLDANEKNAAH: true);
				MIFDJNKHAEC.text = $"<color=#ffcd4c>{num2}</color>/{num3}";
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(800816, OEDJAIAEONJ.ONAHILOCLMM - OEDJAIAEONJ.DALKKPFGNAM);
				GJMJBJBOALH.fillAmount = Mathf.Lerp(0.098f, 0.91f, (float)num2 / (float)num3);
				GJMJBJBOALH.color = BJELBPNBMGF.JPDCCPKBBJJ((num2 >= num3) ? "ffcd4c" : "FFF100");
				PHMIIFCMKOO = 2;
			}
			uint num4 = (uint)Mathf.Max(0, OEDJAIAEONJ.APDIBAPKNLG);
			NHCJKLJFPOB.KJKHOEOBEPE(JLDANEKNAAH: true);
			GNFKMKHLOLH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(805065), num4);
			if (item)
			{
				ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(800813);
				MIFDJNKHAEC.text = HOMJKCMHFCE.OEFJKLGKDEC(810146);
			}
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MFPJBOMODDD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnDorm");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		BCOGFCNNJGF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpDormLoveVow");
		MNDLEJMJJJO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpAwardItem");
		JLAOPHIJGLJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Avatar");
		JPEFIOINHMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_");
		AJDMOLIAKMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ProgressBar");
		GJMJBJBOALH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExpBar");
		MIFDJNKHAEC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num_1");
		LNMBAIFCPNO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Remind");
		NHCJKLJFPOB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CleanlinesBuff");
		GNFKMKHLOLH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CleanlinessNum");
	}

	private void GGOCFLDOGHF()
	{
		MNDLEJMJJJO.KJKHOEOBEPE(JLDANEKNAAH: true);
		MNDLEJMJJJO.PNIJEOPHBEE();
		if (!OEDJAIAEONJ.BGEPPJKBMOK)
		{
			return;
		}
		foreach (BBIPLPPPFFN item in OEDJAIAEONJ.NBGJBKAKGMN)
		{
			new MJHJCPICCOD(MNDLEJMJJJO.JBJILGPFMHJ()).OEFDOBHINHI(item.CICBJAGANKJ, item.KPLBBCMGMKJ, 0L);
		}
	}

	[CompilerGenerated]
	private void DGGNAHHIHML(float MDLJCPCEJCM)
	{
		GJMJBJBOALH.fillAmount = MDLJCPCEJCM;
	}

	private void KECLCCACPHF(object BLBAOLKJKLI)
	{
		Singleton<CBKFICBBIIB>.Instance.HKJGFPBNLAN(HFFBNOLPGEK.OMPKIALFHKL);
		Singleton<CBKFICBBIIB>.Instance.FFFEOHGFKFF(NNGPNIPJDPC: false);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormGiftPanel);
	}

	private void FJBEHAGHIBN(GameObject PJIBLJBPEAO)
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(800820, HFFBNOLPGEK.KHPNDKKKENF.MOLMKCBPIAH.EFBNCCHMFCE), KECLCCACPHF);
	}

	[CompilerGenerated]
	private void AGONBAKKKPO(long MDLJCPCEJCM)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)/*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0006: starg 2 (out-of-bounds)*/;
		/*OpCode not supported: DebugBreak*/;
		if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0012: Stack underflow*/ >= /*Error near IL_0012: Stack underflow*/)
		{
			if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0015: Unknown opcode: 0xBD*/;
		}
		if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ >= /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0025: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private float FNCFNEGKDIP()
	{
		return GJMJBJBOALH.fillAmount;
	}

	internal void JCAGGFOAOOJ()
	{
		if (PHMIIFCMKOO == 1)
		{
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(800816, 0);
			long endValue = OEDJAIAEONJ.ONAHILOCLMM - OEDJAIAEONJ.DALKKPFGNAM;
			DOTween.To(() => 0L, (long MDLJCPCEJCM) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)/*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0006: starg 2 (out-of-bounds)*/;
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ >= /*Error near IL_0012: Stack underflow*/)
				{
					if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0015: Unknown opcode: 0xBD*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0025: Stack underflow*/ >= /*Error near IL_0025: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0025: Read out of bounds.*/;
			}, endValue, NBIOJIEFCCO);
		}
		else
		{
			if (PHMIIFCMKOO != 2)
			{
				return;
			}
			var (num, num2) = Singleton<CBKFICBBIIB>.Instance.JNHEPGOODEC(HFFBNOLPGEK.OMPKIALFHKL);
			ALECGJNLLNK.text = HOMJKCMHFCE.OEFJKLGKDEC(800816, 0);
			long num3 = OEDJAIAEONJ.ONAHILOCLMM - OEDJAIAEONJ.DALKKPFGNAM;
			GJMJBJBOALH.fillAmount = Mathf.Lerp(0.098f, 0.91f, (float)(num - num3) / (float)num2);
			DOTween.To(() => 0L, (long MDLJCPCEJCM) =>
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((IntPtr[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (IntPtr)/*Error near IL_0003: Stack underflow*/;
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(sbyte)/*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0006: starg 2 (out-of-bounds)*/;
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000e: Stack underflow*/ > /*Error near IL_000e: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0010: Stack underflow*/ < /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ >= /*Error near IL_0012: Stack underflow*/)
				{
					if (/*Error near IL_0015: Stack underflow*/ <= /*Error near IL_0015: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0015: Unknown opcode: 0xBD*/;
				}
				if (/*Error near IL_0024: Stack underflow*/ >= /*Error near IL_0024: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0025: Stack underflow*/ >= /*Error near IL_0025: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0025: Read out of bounds.*/;
			}, num3, NBIOJIEFCCO);
			DOTween.To(() => GJMJBJBOALH.fillAmount, (float MDLJCPCEJCM) =>
			{
				GJMJBJBOALH.fillAmount = MDLJCPCEJCM;
			}, Mathf.Lerp(0.098f, 0.91f, (float)num / (float)num2), NBIOJIEFCCO);
		}
	}

	public void MHEEICBDOEE()
	{
	}
}
