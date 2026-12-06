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

public class IJACLIIIHOP : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class JDHBPBHLHHI
	{
		public IJACLIIIHOP _003C_003E4__this;

		public int index;

		public JDHBPBHLHHI()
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

		internal void DHMBIKNMDLL()
		{
			_003C_003E4__this.ONKLBJGNEBJ.OOBMAFNFHCM(index);
		}
	}

	[CompilerGenerated]
	private sealed class OJILCCMGFIC
	{
		public Action callback;

		public IJACLIIIHOP _003C_003E4__this;

		public Action _003C_003E9__1;

		public OJILCCMGFIC()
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

		internal void DFIFBFKJEII()
		{
			callback?.Invoke();
			_003C_003E4__this.HIBECECNPBA();
			_003C_003E4__this.MAIFJPCNBGP();
		}

		internal void HKIJBKHOEMK(int err)
		{
			if (err == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					callback?.Invoke();
					_003C_003E4__this.HIBECECNPBA();
					_003C_003E4__this.MAIFJPCNBGP();
				}));
			}
		}
	}

	private List<BFIJDBIMNKG> MEHOHEFMACC = new List<BFIJDBIMNKG>();

	private RepeatedField<uint> BDGPJFBPAPD = new RepeatedField<uint>();

	private RepeatedField<uint> BFCDENLLIAH = new RepeatedField<uint>();

	private uint GANPJDGNIIH;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild FAALMOIFKAC;

	private Image FOBCCEGPHCE;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private SuperGridScrollerController ONKLBJGNEBJ;

	private Button NMLEDDFACCG;

	private Button EFJPBLPJDAC;

	private RectTransform NMKHJIEKJGH;

	private Animator KNLOEPNJDIK;

	private Image NKLPOIGLNND;

	private Image GCLAMIDCKEG;

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.AddListener(200015u, FKHLBFBIBCD);
	}

	private void FKHLBFBIBCD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIGuildWarHuntRewardPanel);
		}
		OBBAHOMKLNP();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void IAFAJCBNJPM()
	{
		BDGPJFBPAPD = LKPKEOCIFAI.AOAKBHCPGAH.GetDataById(Singleton<DJPFBGFCPHG>.Instance.FHKOLGJMMGN)?.BJHIGAPDGBP;
		if (BDGPJFBPAPD == null)
		{
			BDGPJFBPAPD = new RepeatedField<uint>();
		}
		int num = -1;
		for (int i = 0; i < BDGPJFBPAPD.Count; i++)
		{
			if (i >= MEHOHEFMACC.Count)
			{
				BFIJDBIMNKG item = new BFIJDBIMNKG(FAALMOIFKAC.GHHMGPGKEBD());
				MEHOHEFMACC.Add(item);
			}
			MEHOHEFMACC.get_Item(i).PKBKGFGNFBL(i, BDGPJFBPAPD[i], GJAEOOFLDNC);
			MEHOHEFMACC.get_Item(i).CFHCDPHLFGL(Singleton<DJPFBGFCPHG>.Instance.CPACPMDJMJD(BDGPJFBPAPD[i]));
			bool flag = Singleton<DJPFBGFCPHG>.Instance.JLLJCDIDCGA(BDGPJFBPAPD[i]).Count > 0;
			MEHOHEFMACC.get_Item(i).LIECKMJFODD(flag);
			if (flag && num < 0)
			{
				num = i;
			}
		}
		GJAEOOFLDNC((num > 0) ? num : 0);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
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

	private void ONACPJFHKGB(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BDGPJFBPAPD.Count)
		{
			KNLOEPNJDIK.SetTrigger("Switch");
			GANPJDGNIIH = BDGPJFBPAPD[JFDBEBMJNEE];
			uint num = Singleton<DJPFBGFCPHG>.Instance.POLLIOIBDEG(GANPJDGNIIH);
			AGGEMAPOHCO dataById = LKPKEOCIFAI.OJCNIEEJMPM.GetDataById(BDGPJFBPAPD[JFDBEBMJNEE]);
			FOBCCEGPHCE.sprite = APCFNMEIDEM.DPCGOJHNAOL(dataById.KLPGHIAFNLC);
			NKLPOIGLNND.sprite = APCFNMEIDEM.DPCGOJHNAOL(dataById.KLPGHIAFNLC);
			uint num2 = Singleton<DJPFBGFCPHG>.Instance.JPPMBPFKNNH(num, dataById.NNOIDBNBAEH);
			INCHONNIDCI dataById2 = LKPKEOCIFAI.KJICDPDCKND.GetDataById(num2);
			GCLAMIDCKEG.sprite = APCFNMEIDEM.OBCOFMDHLHD(dataById2.HJANMMINPGN);
			uint num3 = Singleton<DJPFBGFCPHG>.Instance.CGMDOALAOID(dataById.NNOIDBNBAEH);
			if (num > num3)
			{
				ALECGJNLLNK.text = num.ToString();
			}
			else
			{
				ALECGJNLLNK.text = $"{num}/{dataById2.PLBJLNMMDCI}";
			}
			DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
			BFCDENLLIAH = LKPKEOCIFAI.BPJELIONLHO.GetDataById(dataById.NNOIDBNBAEH)?.BJHIGAPDGBP;
			if (BFCDENLLIAH == null)
			{
				BFCDENLLIAH = new RepeatedField<uint>();
			}
			ONKLBJGNEBJ.NDHGHLJMJKB = BFCDENLLIAH.Count;
			ONKLBJGNEBJ.OOBMAFNFHCM();
			HIBECECNPBA();
		}
	}

	private void GJAEOOFLDNC(int JFDBEBMJNEE)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < BDGPJFBPAPD.Count)
		{
			for (int i = 0; i < MEHOHEFMACC.Count; i++)
			{
				MEHOHEFMACC.get_Item(i).AMMIGFJMANB(i != JFDBEBMJNEE);
			}
			ONACPJFHKGB(JFDBEBMJNEE);
		}
	}

	private void HCLPCFPGDAP(int JFDBEBMJNEE)
	{
		JDHBPBHLHHI CS_0024_003C_003E8__locals5 = new JDHBPBHLHHI();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.index = JFDBEBMJNEE;
		MAEJAOKEDIM(new List<uint> { BFCDENLLIAH[CS_0024_003C_003E8__locals5.index] }, () =>
		{
			CS_0024_003C_003E8__locals5._003C_003E4__this.ONKLBJGNEBJ.OOBMAFNFHCM(CS_0024_003C_003E8__locals5.index);
		});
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

	private void GKLOCCJHCMN(LoopGridViewItem HPPBJHDCLJE)
	{
		GOMNNIPMFEB iMBDBDFDNLH = new GOMNNIPMFEB(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		List<uint> list = Singleton<DJPFBGFCPHG>.Instance.JLLJCDIDCGA(GANPJDGNIIH);
		if (list.Count > 0)
		{
			MAEJAOKEDIM(list, () =>
			{
				ONKLBJGNEBJ.OOBMAFNFHCM();
			});
		}
	}

	private void JLJCALAECFH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = BBBDNDNIHNJ;
		MHCKECCEIAH.DCCGIKDBLPO(EFJPBLPJDAC).onClick = NEHCKHOKLIN;
	}

	[CompilerGenerated]
	private void CNDKBLIABBL()
	{
		ONKLBJGNEBJ.OOBMAFNFHCM();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void MAIFJPCNBGP()
	{
		for (int i = 0; i < BDGPJFBPAPD.Count; i++)
		{
			bool fMDHHEJLPML = Singleton<DJPFBGFCPHG>.Instance.JLLJCDIDCGA(BDGPJFBPAPD[i]).Count > 0;
			MEHOHEFMACC.get_Item(i)?.LIECKMJFODD(fMDHHEJLPML);
			MEHOHEFMACC.get_Item(i)?.CFHCDPHLFGL(Singleton<DJPFBGFCPHG>.Instance.CPACPMDJMJD(BDGPJFBPAPD[i]));
		}
	}

	public IJACLIIIHOP(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ONKLBJGNEBJ = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_InfoList");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		EFJPBLPJDAC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnJoin");
		NMKHJIEKJGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TextTip");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		NKLPOIGLNND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Boss");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(200015u, FKHLBFBIBCD);
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		(HPPBJHDCLJE.DMLAAAJAFLL as GOMNNIPMFEB).PKBKGFGNFBL(JFDBEBMJNEE, BFCDENLLIAH[JFDBEBMJNEE], HCLPCFPGDAP, GANPJDGNIIH);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
	}

	private void MAEJAOKEDIM(List<uint> JMPAMAHIFAE, Action JJKNCOLEFOO)
	{
		OJILCCMGFIC CS_0024_003C_003E8__locals5 = new OJILCCMGFIC();
		CS_0024_003C_003E8__locals5.callback = JJKNCOLEFOO;
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (CPCHHGOFGPK.NADKMOPHAHO())
		{
			return;
		}
		CPCHHGOFGPK.HLOBHDPCLOL();
		RepeatedField<uint> repeatedField = new RepeatedField<uint>();
		foreach (uint item in JMPAMAHIFAE)
		{
			INCHONNIDCI dataById = LKPKEOCIFAI.KJICDPDCKND.GetDataById(item);
			if (dataById != null)
			{
				repeatedField.Add(dataById.JJDBINEHHEK);
			}
		}
		Singleton<DJPFBGFCPHG>.Instance.LGDLOAJHIKB(3u, GANPJDGNIIH, repeatedField, (int err) =>
		{
			if (err == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(() =>
				{
					CS_0024_003C_003E8__locals5.callback?.Invoke();
					CS_0024_003C_003E8__locals5._003C_003E4__this.HIBECECNPBA();
					CS_0024_003C_003E8__locals5._003C_003E4__this.MAIFJPCNBGP();
				}));
			}
		});
	}

	private void HIBECECNPBA()
	{
		bool flag = Singleton<DJPFBGFCPHG>.Instance.JLLJCDIDCGA(GANPJDGNIIH).Count > 0;
		bool flag2 = Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0;
		NMLEDDFACCG.KJKHOEOBEPE(flag);
		NMKHJIEKJGH.KJKHOEOBEPE(!flag && !flag2);
		EFJPBLPJDAC.KJKHOEOBEPE(!flag && !flag2);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		JLJCALAECFH();
		IAFAJCBNJPM();
		ONKLBJGNEBJ.FNDPOPNPFMI = GKLOCCJHCMN;
		ONKLBJGNEBJ.PLPAJEHLGFB = LONFKADMIAH;
		BKLNOBHICGJ();
	}

	private void NEHCKHOKLIN(GameObject PJIBLJBPEAO)
	{
		/*Error: Stack underflow*/;
		_ = 4;
		/*Error near IL_0002: Read out of bounds.*/;
	}
}
