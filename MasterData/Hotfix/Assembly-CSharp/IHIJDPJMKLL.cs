using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IHIJDPJMKLL : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	private Button CBDHKKBKIAF;

	private Transform NLHHIIAEBDJ;

	private Text JFIDDJLMPPM;

	private Transform MKAMBCHFJNH;

	private Transform CEHEPHEKBDD;

	private ScrollListChild OCLCFNBFBIG;

	private Transform KIGOKEBLLOG;

	private ScrollListChild FCIKCHPLNGA;

	private AutoScrollFade MEJGPJBEEIC;

	private AutoScrollFade NBBHHOGJKJH;

	private Animator EOBHELMIIEL;

	private List<HOOKCBGHHLC> FJOOBPFCDKN = new List<HOOKCBGHHLC>();

	private LOBBGMMAPGM.EPDKFGGMPPJ OCPHLCEEHLN;

	private uint NHCNICJHKLJ;

	private List<uint> EKEPNNOMDFP;

	private List<LOBBGMMAPGM.MDHMBFJPLEJ> NKHHFLCHPCD = new List<LOBBGMMAPGM.MDHMBFJPLEJ>(2);

	private FFLOGEICGNF BBKFNEADOHE;

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101183u, MPHMIFFENAD);
	}

	protected override void IAADGMJOODK()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x24*/;
	}

	private void PIPPLLCHPPG(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE < NKHHFLCHPCD.Count)
		{
			for (int i = JFDBEBMJNEE; i < NKHHFLCHPCD.Count; i++)
			{
				NKHHFLCHPCD.get_Item(i).FPNPPHIPMGF(IMBDBDFDNLH: false);
			}
		}
	}

	private void DOACLDNAAAH()
	{
		int num = 0;
		int fHHHHHIMABG = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH;
		foreach (uint item in EKEPNNOMDFP)
		{
			HOOKCBGHHLC dataById = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(item);
			if (dataById != null && !string.IsNullOrEmpty(dataById.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC(fHHHHHIMABG, 0))))
			{
				FJOOBPFCDKN.Add(dataById);
				CKEBAPGLGND(num).Update(dataById, num, BBBHHFHPGEK: false, num == EKEPNNOMDFP.Count - 1);
				num++;
			}
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (MDOEPDEILIN is object[] array)
		{
			NHCNICJHKLJ = (uint)array[0];
			EKEPNNOMDFP = (List<uint>)array[1];
			if (Singleton<OGNDAJIEOHA>.Instance.OAECLABODEA() != 0)
			{
				JFIDDJLMPPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80230), Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH, Singleton<OGNDAJIEOHA>.Instance.OAECLABODEA());
			}
			else
			{
				JFIDDJLMPPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80230), Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH, HOMJKCMHFCE.OEFJKLGKDEC(80060));
			}
			FNCINJOBLMH();
			DOACLDNAAAH();
		}
	}

	private LOBBGMMAPGM.EPDKFGGMPPJ CLKEPBNNBBK(GameObject GHKCAHCNLMK)
	{
		LOBBGMMAPGM.EPDKFGGMPPJ ePDKFGGMPPJ = new LOBBGMMAPGM.EPDKFGGMPPJ(GHKCAHCNLMK);
		ePDKFGGMPPJ.Update(NHCNICJHKLJ);
		return ePDKFGGMPPJ;
	}

	protected override void MHEEICBDOEE()
	{
		MODICEEOPPK();
		OCPHLCEEHLN?.MHEEICBDOEE();
		OCPHLCEEHLN = null;
		if (NKHHFLCHPCD == null)
		{
			return;
		}
		foreach (LOBBGMMAPGM.MDHMBFJPLEJ item in NKHHFLCHPCD)
		{
			item.MHEEICBDOEE();
		}
		NKHHFLCHPCD.Clear();
		NKHHFLCHPCD = null;
	}

	protected override void FALCDMCOLAO()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (sbyte)(short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((IntPtr[])/*Error near IL_000a: Stack underflow*/)[/*Error near IL_000a: Stack underflow*/] = (nint)(short)/*Error near IL_0009: Stack underflow*/;
		if (/*Error near IL_000c: Stack underflow*/ <= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void GPPHFCCOBHM()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(209, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private LOBBGMMAPGM.MDHMBFJPLEJ CKEBAPGLGND(int JFDBEBMJNEE)
	{
		LOBBGMMAPGM.MDHMBFJPLEJ mDHMBFJPLEJ = null;
		if (NKHHFLCHPCD.Count > JFDBEBMJNEE)
		{
			mDHMBFJPLEJ = NKHHFLCHPCD.get_Item(JFDBEBMJNEE);
		}
		else
		{
			mDHMBFJPLEJ = new LOBBGMMAPGM.MDHMBFJPLEJ(UnityEngine.Object.Instantiate(OCLCFNBFBIG.childItem.gameObject, CEHEPHEKBDD));
			NKHHFLCHPCD.Add(mDHMBFJPLEJ);
		}
		return mDHMBFJPLEJ;
	}

	protected override void FAGHHFMMNLH()
	{
		BBKFNEADOHE = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<FFLOGEICGNF>();
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		NLHHIIAEBDJ = component.GMBACJEEACH<Transform>("mTransRoot");
		JFIDDJLMPPM = component.GMBACJEEACH<Text>("mTextRound");
		MKAMBCHFJNH = component.GMBACJEEACH<Transform>("mUIContainerClose");
		CEHEPHEKBDD = component.GMBACJEEACH<Transform>("mTransRightCon");
		OCLCFNBFBIG = component.GMBACJEEACH<ScrollListChild>("mScrollListChildRightCon");
		KIGOKEBLLOG = component.GMBACJEEACH<Transform>("mTransLeft");
		FCIKCHPLNGA = component.GMBACJEEACH<ScrollListChild>("mScrollListChildLeft");
		MEJGPJBEEIC = component.GMBACJEEACH<AutoScrollFade>("mAutoScrollFadeRightCon");
		NBBHHOGJKJH = component.GMBACJEEACH<AutoScrollFade>("mAutoScrollFadeLeft");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		CBDHKKBKIAF = MHCKECCEIAH.LAHMENLJLNI(MKAMBCHFJNH);
		CBDHKKBKIAF.onClick.AddListener(GPPHFCCOBHM);
		BKLNOBHICGJ();
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, CBDHKKBKIAF);
	}

	private void FNCINJOBLMH()
	{
		GameObject gHKCAHCNLMK = UnityEngine.Object.Instantiate(FCIKCHPLNGA.childItem.gameObject, KIGOKEBLLOG);
		OCPHLCEEHLN = CLKEPBNNBBK(gHKCAHCNLMK);
	}

	public IHIJDPJMKLL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101183u, MPHMIFFENAD);
	}

	private void MPHMIFFENAD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DOACLDNAAAH();
	}
}
