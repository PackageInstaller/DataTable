using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAHHHALGJNB : LAFHHMMEIFI
{
	private List<MJHJCPICCOD> JHDGFPINPLC = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text EANMNJCIKNF;

	private UICountdown AEAEMNGPIFA;

	private Button MFOACPGPPMN;

	private RectTransform HFGHFMJGDEH;

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		EANMNJCIKNF = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextFit_Info");
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mText_Time");
		MFOACPGPPMN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Goto");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	private void NFAMDIMLLCC(GameObject PJIBLJBPEAO)
	{
		if (!CPCHHGOFGPK.NADKMOPHAHO())
		{
			CPCHHGOFGPK.HLOBHDPCLOL();
			LAKBNJOKOPJ.LGLCGIKHDJK lCHDHKPOFMB = new LAKBNJOKOPJ.LGLCGIKHDJK(FNGJOOCFPDL, DFENLGALDEA);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIUserImportMainPanel, lCHDHKPOFMB);
		}
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FNGJOOCFPDL);
		LGBMNMMHLLL dataById2 = LKPKEOCIFAI.MPLIFJJBOAJ.GetDataById(FNGJOOCFPDL);
		DCLHIBHKHKB.text = dataById2.LOFOELMBDBM.EFBNCCHMFCE;
		EANMNJCIKNF.text = dataById2.CKDEHPPKOEB.EFBNCCHMFCE;
		AEAEMNGPIFA.GMBABDPHHIL(dataById.ONICPOLHFEP);
		MHCKECCEIAH.DCCGIKDBLPO(MFOACPGPPMN).onClick = NFAMDIMLLCC;
		Singleton<KPJKINEKOFP>.Instance.LCJDBMAJHKA();
	}

	public PAHHHALGJNB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override GameObject PJAAFIACCHN()
	{
		return IIOABMACGMK.gameObject;
	}

	public void MHEEICBDOEE()
	{
	}

	public override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		PPLLHILLAJP();
	}

	private unsafe uint[] ACDBAAPEGLC(LGBMNMMHLLL DMLAAAJAFLL)
	{
		//IL_002e: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected native int or pointer, but got Obj
		//IL_0009: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ >= /*Error near IL_0004: Stack underflow*/)
			{
				string[] array = default;
				if ((nint)(/*Error near IL_0007: Stack underflow*/ - /*Error near IL_0004: ldloca 59 (out-of-bounds)*/) >= (nint)(*(IntPtr*)(nint)array))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 2.5043828714125638E-110;
				_ = 8;
				/*Error near IL_0015: Unknown opcode: 0xAB*/;
			}
			if (/*Error near IL_002d: Stack underflow*/ == /*Error near IL_002d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0033: Stack underflow*/ > 7)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0033: Unknown opcode: 0xAA*/;
		}
		/*Error near IL_0017: Unknown opcode: 0xEB*/;
	}
}
