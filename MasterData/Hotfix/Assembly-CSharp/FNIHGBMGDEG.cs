using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FNIHGBMGDEG
{
	private LGDONJHMKFM HDJIJGPCHHM;

	private int JFDBEBMJNEE;

	private Action<int> BKBDCGCKCFD;

	private int BCLOIBADFNF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button CGKIGDPEGBM;

	private Button HHLCCPMCHCB;

	private RectTransform GMJGMENDLDL;

	private Text ALECGJNLLNK;

	private Text EGGFMCMCMOK;

	private Image GCLAMIDCKEG;

	private Animator NLMIAIOLNIJ;

	private Text LHIJDMGMAPP;

	private Text DIECGJFBLIE;

	public void PKBKGFGNFBL(LGDONJHMKFM GFHKMDFHGCD, int JFDBEBMJNEE, Action<int> BKBDCGCKCFD, int BCLOIBADFNF)
	{
		HDJIJGPCHHM = GFHKMDFHGCD;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		this.BKBDCGCKCFD = BKBDCGCKCFD;
		this.BCLOIBADFNF = BCLOIBADFNF;
	}

	public void OOBMAFNFHCM()
	{
		string[] array = HDJIJGPCHHM.GIEMIDBBNDA.Split(':');
		int num = 0;
		int num2 = 0;
		if (array.Length != 0)
		{
			num = int.Parse(array[0]);
			num2 = int.Parse(array[1].Split(';')[0]);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.JDOODAFMHIC(num);
		}
		ALECGJNLLNK.text = "0" + JFDBEBMJNEE + "/";
		EGGFMCMCMOK.text = HDJIJGPCHHM.LOFOELMBDBM;
		LHIJDMGMAPP.text = num2.ToString();
		GMJGMENDLDL.KJKHOEOBEPE(JLDANEKNAAH: false);
		HHLCCPMCHCB.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		CGKIGDPEGBM.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (HDJIJGPCHHM.CEBFNMDHFAA)
		{
			NLMIAIOLNIJ.SetInteger("Switch", 2);
			BBFIBBDPJDC(FMDHHEJLPML: false);
		}
		else if (HDJIJGPCHHM.PNPKGJGDIMB)
		{
			NLMIAIOLNIJ.SetInteger("Switch", 1);
			BBFIBBDPJDC(FMDHHEJLPML: true);
		}
		else
		{
			NLMIAIOLNIJ.SetInteger("Switch", 0);
			BBFIBBDPJDC(FMDHHEJLPML: true);
		}
	}

	private void FPNPPHIPMGF(GameObject BPNAMLNEDMJ, bool JLDANEKNAAH)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 33;
		/*Error near IL_0004: Unknown opcode: 0xEF*/;
	}

	public void BBFIBBDPJDC(bool FMDHHEJLPML)
	{
		HIDInputBindPage component = IIOABMACGMK.GetComponent<HIDInputBindPage>();
		if (component != null)
		{
			component.enabled = FMDHHEJLPML;
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void OLCMCEFKCLL(GameObject BPHHALPPCME)
	{
		KKKEAMKBLMF();
	}

	public FNIHGBMGDEG(Transform JOKHGFMKLHL, Transform NMMILDIJDLE)
	{
		Transform iIHMKDNGOAA = UnityEngine.Object.Instantiate(JOKHGFMKLHL, NMMILDIJDLE);
		CABFAEFNFJI(iIHMKDNGOAA);
		NLMIAIOLNIJ.keepAnimatorControllerStateOnDisable = true;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = (GameObject BPHHALPPCME) =>
		{
			OJCCDAKGFGH();
		};
		MHCKECCEIAH.DCCGIKDBLPO(CGKIGDPEGBM).onClick = (GameObject BPHHALPPCME) =>
		{
			KKKEAMKBLMF();
		};
		RectTransform component = CGKIGDPEGBM.transform.Find("BtnSee_PS").transform.GetComponent<RectTransform>();
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, CGKIGDPEGBM, component);
		RectTransform component2 = HHLCCPMCHCB.transform.Find("BtnReceive_PS").transform.GetComponent<RectTransform>();
		EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, HHLCCPMCHCB, component2);
		DIECGJFBLIE.text = HOMJKCMHFCE.OEFJKLGKDEC(112025);
		HDJIJGPCHHM = null;
		JFDBEBMJNEE = 0;
	}

	private void JKDCJPCOPMH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			BKBDCGCKCFD?.Invoke(FBALCCPOKGO);
		}
	}

	[CompilerGenerated]
	private void BHDBNGBKDLM(GameObject BPHHALPPCME)
	{
		OJCCDAKGFGH();
	}

	public void GCOIBHGFMOC()
	{
		HHLCCPMCHCB.onClick.RemoveAllListeners();
		HDJIJGPCHHM = null;
		JFDBEBMJNEE = 0;
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CGKIGDPEGBM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_See");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EGGFMCMCMOK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Content");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NLMIAIOLNIJ = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_NewTaskItem");
		LHIJDMGMAPP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_IndexNum");
		DIECGJFBLIE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Receive");
	}

	private void KKKEAMKBLMF()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewTaskSeeDialog, HDJIJGPCHHM);
	}

	private void OJCCDAKGFGH()
	{
		foreach (KeyValuePair<uint, uint> item in HDJIJGPCHHM.EMPMEEGDDMO)
		{
			if (Singleton<KPCJJPMADCP>.Instance.NIDEONHKDAO((int)item.Key, (int)item.Value))
			{
				return;
			}
		}
		Singleton<MGPGAIFINMN>.Instance.JCNNMALPNOG(new uint[1] { HDJIJGPCHHM.BJHIGAPDGBP }, JKDCJPCOPMH);
	}
}
