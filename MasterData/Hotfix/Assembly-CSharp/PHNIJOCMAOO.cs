using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PHNIJOCMAOO : EHKDLBMHLFP
{
	private uint JDELLKJPCJH;

	private long DFENLGALDEA;

	private List<uint> EPMOFLCHHCA = new List<uint>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Image LMOJAIEHJMC;

	private Text OLHEHCEJDAD;

	private Text JHLCGCEPODD;

	private SmoothMask MDGEMPAAABJ;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform OBOEPKHJEBJ;

	private RectTransform MKHIDAGGAKH;

	private Button NMLEDDFACCG;

	private void MDEOHDGLICJ()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		Singleton<MessageSystemEx>.Instance.AddListener(1900u, PAGONPLEJGH);
	}

	[CompilerGenerated]
	private void DGCMJABOBIG()
	{
		_ = 7;
		/*Error near IL_0001: Unknown opcode: 0xE3*/;
	}

	private void MODICEEOPPK()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		Singleton<MessageSystemEx>.Instance.RemoveListener(1900u, PAGONPLEJGH);
	}

	protected override long DMOHGDOLALP()
	{
		return DFENLGALDEA;
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		uint hNPMAKOFEGO = EPMOFLCHHCA.get_Item(AJHOHMNKFJH);
		((DCHAFKIKAGO)MHKAFCPGLBK.DMLAAAJAFLL).PKBKGFGNFBL(JDELLKJPCJH, hNPMAKOFEGO);
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = GPHNFJHIPEF;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = GPHNFJHIPEF;
	}

	private void PAGONPLEJGH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JAIJAOGNCNJ();
		PHBOMJGFMBI();
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void IADBOAOMBAL(GameObject PJIBLJBPEAO)
	{
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		List<uint> list = Singleton<LPLPFHDNJHM>.Instance.MIMAEPIDBCA(JDELLKJPCJH);
		if (list == null || list.Count == 0)
		{
			return;
		}
		Singleton<LPLPFHDNJHM>.Instance.GIHDLJJCEOL(JDELLKJPCJH, list.ToArray(), (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					_ = 7;
					/*Error near IL_0001: Unknown opcode: 0xE3*/;
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
	}

	private void JAIJAOGNCNJ()
	{
		IBGJMHOLCHI dataById = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(JDELLKJPCJH);
		uint num = Singleton<LPLPFHDNJHM>.Instance.FILHGMKPEKL(JDELLKJPCJH);
		JHLCGCEPODD.text = num.ToString();
		uint num2 = dataById.HFECNFHCGGM;
		uint val = Singleton<LPLPFHDNJHM>.Instance.LEMMOOEPCDK(JDELLKJPCJH);
		val = Math.Min(val, num);
		OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num2);
		OLHEHCEJDAD.text = val.ToString();
		MDGEMPAAABJ.FillAmount = (float)val / (float)num;
		LMOJAIEHJMC.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById2.HJANMMINPGN);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		LMOJAIEHJMC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ImgIcon");
		OLHEHCEJDAD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Now");
		JHLCGCEPODD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Max");
		MDGEMPAAABJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ProgressBar");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		OBOEPKHJEBJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_None");
		MKHIDAGGAKH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAction");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
	}

	private unsafe void GPHNFJHIPEF(GameObject PJIBLJBPEAO)
	{
		//IL_0003: Invalid comparison between Unknown and I4
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0009: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0005: Stack underflow*/ != checked((short)Unsafe.Read<object>(unchecked((void*)7))))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ <= 1)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Unknown opcode: 0xB0*/;
	}

	private void PHBOMJGFMBI()
	{
		EPMOFLCHHCA.Clear();
		if (Singleton<LPLPFHDNJHM>.Instance.MOKLFMMHOON(JDELLKJPCJH))
		{
			CMKMNMPAKDE.NDHGHLJMJKB = 0;
			OBOEPKHJEBJ.gameObject.SetActive(value: true);
		}
		else
		{
			OBOEPKHJEBJ.gameObject.SetActive(value: false);
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(JDELLKJPCJH).IPMOALBAPEF;
			for (int i = 0; i < repeatedField.Count; i++)
			{
				uint item = Singleton<LPLPFHDNJHM>.Instance.LNKHCIMHILC(repeatedField[i]);
				EPMOFLCHHCA.Add(item);
			}
			CPCHHGOFGPK.KNCONLNNDEP(EPMOFLCHHCA, JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.RubyShop);
			CMKMNMPAKDE.NDHGHLJMJKB = EPMOFLCHHCA.Count;
		}
		List<uint> list = Singleton<LPLPFHDNJHM>.Instance.MIMAEPIDBCA(JDELLKJPCJH);
		if (list != null && list.Count > 0)
		{
			MKHIDAGGAKH.EJIOKCJNFOL(JMIBAFKJDJF: true);
			MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = IADBOAOMBAL;
		}
		else
		{
			MKHIDAGGAKH.EJIOKCJNFOL(JMIBAFKJDJF: false);
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		DCHAFKIKAGO iMBDBDFDNLH = new DCHAFKIKAGO(BPNAMLNEDMJ.transform);
		BPNAMLNEDMJ.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	[CompilerGenerated]
	private void GNMBOJEAKPC(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				_ = 7;
				/*Error near IL_0001: Unknown opcode: 0xE3*/;
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	public PHNIJOCMAOO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			JPMAEMHFPPK jPMAEMHFPPK = (JPMAEMHFPPK)BLBAOLKJKLI.CEGOMBCLFEM;
			JDELLKJPCJH = jPMAEMHFPPK.HADLJHNHFNC;
			DFENLGALDEA = jPMAEMHFPPK.ONICPOLHFEP;
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		OJEBPCEDGBL();
		JAIJAOGNCNJ();
		PHBOMJGFMBI();
		MDEOHDGLICJ();
	}
}
