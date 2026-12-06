using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EOCDKLMNLKK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class KCNLELJKAJO
	{
		public EOCDKLMNLKK _003C_003E4__this;

		public int token;

		public KCNLELJKAJO()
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

		internal bool NCPLFJIPKJC()
		{
			return _003C_003E4__this.DBAALIPJEGG == token;
		}
	}

	[CompilerGenerated]
	private sealed class EDFAACACEBE
	{
		public EOCDKLMNLKK _003C_003E4__this;

		public int token;

		public EDFAACACEBE()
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

		internal void LJHFICLDGEH(int rtCode)
		{
			if (_003C_003E4__this.DBAALIPJEGG != token)
			{
				LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
			}
			else if (rtCode.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntRewardPanel);
			}
		}
	}

	private RepeatedField<uint> BDGPJFBPAPD = new RepeatedField<uint>();

	private Transform AEFCPMIPIPG;

	private int DBAALIPJEGG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button EOEFCKDNDBN;

	private Button CNIINIAEBBJ;

	private ScrollListChild AELNFFINKIM;

	private SuperGridScrollerController IGBLNABFKPG;

	private Button GGMOOAPGDEF;

	private Button MDABBCGDLMC;

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem HPPBJHDCLJE)
	{
		(HPPBJHDCLJE.DMLAAAJAFLL as ALELHAHBFHA).PKBKGFGNFBL(JFDBEBMJNEE, BDGPJFBPAPD[JFDBEBMJNEE], GJAEOOFLDNC);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		AEFCPMIPIPG = GGMOOAPGDEF.transform.Find("GrpIcon/Trans_RedPoint");
		AMHJCGJBFII();
		IGBLNABFKPG.FNDPOPNPFMI = GKLOCCJHCMN;
		IGBLNABFKPG.PLPAJEHLGFB = LONFKADMIAH;
		BDGPJFBPAPD = LKPKEOCIFAI.AOAKBHCPGAH.GetDataById(Singleton<DJPFBGFCPHG>.Instance.FHKOLGJMMGN)?.BJHIGAPDGBP;
		if (BDGPJFBPAPD != null)
		{
			IGBLNABFKPG.NDHGHLJMJKB = BDGPJFBPAPD.Count;
			IGBLNABFKPG.OOBMAFNFHCM();
			for (int i = 0; i < BDGPJFBPAPD.Count; i++)
			{
				if (Singleton<DJPFBGFCPHG>.Instance.CDKDAGLFIOM.Count > 0 && BDGPJFBPAPD[i] == Singleton<DJPFBGFCPHG>.Instance.CDKDAGLFIOM[0])
				{
					IGBLNABFKPG.CHMBEHKCGJE(i);
				}
			}
		}
		BKLNOBHICGJ();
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

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		DBAALIPJEGG = -1;
		MODICEEOPPK();
	}

	private void BIFDMBINOCE(GameObject PJIBLJBPEAO)
	{
		KCNLELJKAJO CS_0024_003C_003E8__locals4 = new KCNLELJKAJO();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.token = ++DBAALIPJEGG;
		Singleton<DJPFBGFCPHG>.Instance.ONDPHDHPIPA(() => CS_0024_003C_003E8__locals4._003C_003E4__this.DBAALIPJEGG == CS_0024_003C_003E8__locals4.token);
	}

	private void MAIFJPCNBGP()
	{
		AEFCPMIPIPG.KJKHOEOBEPE(JLDANEKNAAH: false);
		for (int i = 0; i < BDGPJFBPAPD.Count; i++)
		{
			if (Singleton<DJPFBGFCPHG>.Instance.JLLJCDIDCGA(BDGPJFBPAPD[i]).Count > 0)
			{
				AEFCPMIPIPG.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			}
		}
	}

	[CompilerGenerated]
	private void LMEHLOCCBHG(int JDDALMNFPKL)
	{
		IGBLNABFKPG.OOBMAFNFHCM();
		MAIFJPCNBGP();
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(200015u, FKHLBFBIBCD);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void AMHJCGJBFII()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = JFNODGJEAMI;
		MHCKECCEIAH.DCCGIKDBLPO(MDABBCGDLMC).onClick = BIFDMBINOCE;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GJAEOOFLDNC(int JFDBEBMJNEE)
	{
		DBAALIPJEGG++;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarFleetPanel, new DBAOLJCDGPE
		{
			CJDNFHLNMFP = MMKFFMBNHMK.RebukeBoos,
			HNBCJLFBJJB = BDGPJFBPAPD[JFDBEBMJNEE]
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		EOEFCKDNDBN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Home");
		CNIINIAEBBJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Description");
		AELNFFINKIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Currency");
		IGBLNABFKPG = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_List");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reward");
		MDABBCGDLMC = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_History");
	}

	private void JFNODGJEAMI(GameObject PJIBLJBPEAO)
	{
		EDFAACACEBE CS_0024_003C_003E8__locals4 = new EDFAACACEBE();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.token = ++DBAALIPJEGG;
		Singleton<DJPFBGFCPHG>.Instance.FEEOIALMCND((int rtCode) =>
		{
			if (CS_0024_003C_003E8__locals4._003C_003E4__this.DBAALIPJEGG != CS_0024_003C_003E8__locals4.token)
			{
				LoggerHelper.Info("[GuildWar] 弱网导致操作失效，面板取消打开");
			}
			else if (rtCode.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarHuntRewardPanel);
			}
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		MAIFJPCNBGP();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	public override void KOEBHNEGABE(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB, bool CEHPAIFMFEJ = false, bool HCBGDFJMKCK = false)
	{
		base.KOEBHNEGABE(CALAGKJPPDG, LCHDHKPOFMB, CEHPAIFMFEJ, HCBGDFJMKCK);
		GGCJNLGIJMO gGCJNLGIJMO = Singleton<DJPFBGFCPHG>.Instance.EGEGKPAEANK();
		if (gGCJNLGIJMO == null)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnPhaseChanged, this, null);
			return;
		}
		if (gGCJNLGIJMO.BJIPADJCAAE != 4)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnPhaseChanged, this, null);
			return;
		}
		Singleton<DJPFBGFCPHG>.Instance.GIGOEOHEBNK();
		Singleton<DJPFBGFCPHG>.Instance.FEEOIALMCND((int JDDALMNFPKL) =>
		{
			IGBLNABFKPG.OOBMAFNFHCM();
			MAIFJPCNBGP();
		});
	}

	private void GKLOCCJHCMN(LoopGridViewItem HPPBJHDCLJE)
	{
		ALELHAHBFHA iMBDBDFDNLH = new ALELHAHBFHA(HPPBJHDCLJE.transform);
		HPPBJHDCLJE.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	public EOCDKLMNLKK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void FKHLBFBIBCD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH() != this)
		{
			Singleton<KOOODOBOGBA>.Instance.KDLPEJGIOJG(LODPNJFOIBN.UIGuildWarHuntChapterPanel);
		}
		OBBAHOMKLNP();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(200014u, FKHLBFBIBCD);
		Singleton<MessageSystemEx>.Instance.AddListener(200015u, FKHLBFBIBCD);
	}
}
