using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GFJDEFGGLKI : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class CFCEGCHAPKL
	{
		public RolePublicCmdData data;

		public GFJDEFGGLKI _003C_003E4__this;

		public int index;

		internal void KHNJOFOHEDP(int code)
		{
			if (code == -1000001)
			{
				Singleton<BGOLELMCJCK>.Instance.EJNEFFOFCNA.Add(data.FMMHLGLPKKM);
				_003C_003E4__this.CMKMNMPAKDE.OOBMAFNFHCM(index);
			}
		}

		public CFCEGCHAPKL()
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

	[CompilerGenerated]
	private sealed class BAMJIPOGAHH
	{
		public bool isAgree;

		public GFJDEFGGLKI _003C_003E4__this;

		public int index;

		internal void NBNBFNKAAMP(int code)
		{
			if (!isAgree)
			{
				_003C_003E4__this.MLIMAGAGDEA(index);
			}
			else if (code == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390242));
				_003C_003E4__this.MLIMAGAGDEA(index);
				Singleton<MessageSystemEx>.Instance.SendMessage(2005u, null);
			}
			else if (code != HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.GuildMemberFull) && code != HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.GuildNoAccess))
			{
				_003C_003E4__this.MLIMAGAGDEA(index);
			}
		}

		public BAMJIPOGAHH()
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

	private BNEIFNNNHFB IEHJGDFOIFB;

	private List<RolePublicCmdData> BFKKJFJBEBL = new List<RolePublicCmdData>();

	private int ACBGECANHHJ;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KBOMLNAKKAE;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button DECCAFLHDBM;

	private Button AHPKDCHMMLK;

	private Button KGLJMHCFNAP;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform JNJGFMJKPNC;

	private Text FJEAONFIMDO;

	private RectTransform CIJIPAGBOBI;

	private RectTransform OIPBBKAMALJ;

	private void MLIMAGAGDEA(int JFDBEBMJNEE)
	{
		Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.RemoveAt(JFDBEBMJNEE);
		CNCMJJGDIDN();
		LBCHAEAPNHH();
	}

	private void ELNDJNFKFON(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	private void LONFKADMIAH(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		OKCNCIJMEBE oKCNCIJMEBE = OIAPNLFMIFI.DMLAAAJAFLL as OKCNCIJMEBE;
		if (IEHJGDFOIFB.LHDBHFGNLEJ == LNLGJENDJMP.Approve)
		{
			oKCNCIJMEBE.LLIOKINJPDI(JFDBEBMJNEE, Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.get_Item(JFDBEBMJNEE), ACBGECANHHJ);
			oKCNCIJMEBE.LGEHLCCAICP(OOOBEGDCNPH);
		}
		else
		{
			oKCNCIJMEBE.LDFKGAAOFGF(JFDBEBMJNEE, BFKKJFJBEBL.get_Item(JFDBEBMJNEE));
			oKCNCIJMEBE.MBCDINBFGLE(FMHNLGJKODP);
		}
	}

	public GFJDEFGGLKI(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		IEHJGDFOIFB = BLBAOLKJKLI.CEGOMBCLFEM as BNEIFNNNHFB;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		ACBGECANHHJ = Singleton<BGOLELMCJCK>.Instance.GLALGEJMAAG();
		CNCMJJGDIDN();
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void NGIFAJHGHHA(GameObject PJIBLJBPEAO)
	{
		Singleton<BGOLELMCJCK>.Instance.ILELPBHOIPH(0uL, AEGBCJKHFEL: false, PDNEGGAJMFC: true, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390283));
				Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.Clear();
				CNCMJJGDIDN();
				LBCHAEAPNHH();
			}
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<BGOLELMCJCK>.Instance.DAIDKFHOKBF();
	}

	private void ENGADFKMDHK()
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xE6*/;
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void LBCHAEAPNHH()
	{
		if (IEHJGDFOIFB.LHDBHFGNLEJ == LNLGJENDJMP.Approve)
		{
			CMKMNMPAKDE.NDHGHLJMJKB = Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.Count;
		}
		else
		{
			CMKMNMPAKDE.NDHGHLJMJKB = BFKKJFJBEBL.Count;
		}
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void OOOBEGDCNPH(int JFDBEBMJNEE, bool OBJDDKKKCKJ)
	{
		BAMJIPOGAHH CS_0024_003C_003E8__locals12 = new BAMJIPOGAHH();
		CS_0024_003C_003E8__locals12.isAgree = OBJDDKKKCKJ;
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		CS_0024_003C_003E8__locals12.index = JFDBEBMJNEE;
		FAKAOGGEFPN fAKAOGGEFPN = AccountNetCmdHandler.MBOFIKPHPBM(Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.get_Item(CS_0024_003C_003E8__locals12.index).JBGLLFEKJMH);
		if (fAKAOGGEFPN == null)
		{
			return;
		}
		Singleton<BGOLELMCJCK>.Instance.ILELPBHOIPH(fAKAOGGEFPN.EEKPIJAHOFK, CS_0024_003C_003E8__locals12.isAgree, PDNEGGAJMFC: false, (int code) =>
		{
			if (!CS_0024_003C_003E8__locals12.isAgree)
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.MLIMAGAGDEA(CS_0024_003C_003E8__locals12.index);
			}
			else if (code == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390242));
				CS_0024_003C_003E8__locals12._003C_003E4__this.MLIMAGAGDEA(CS_0024_003C_003E8__locals12.index);
				Singleton<MessageSystemEx>.Instance.SendMessage(2005u, null);
			}
			else if (code != HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.GuildMemberFull) && code != HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.GuildNoAccess))
			{
				CS_0024_003C_003E8__locals12._003C_003E4__this.MLIMAGAGDEA(CS_0024_003C_003E8__locals12.index);
			}
		});
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		KBOMLNAKKAE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TitleText");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		DECCAFLHDBM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnRefuse");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		KGLJMHCFNAP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnInvite");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		JNJGFMJKPNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpEmpty");
		FJEAONFIMDO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_None");
		CIJIPAGBOBI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpLine2");
		OIPBBKAMALJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mGrpAction");
	}

	private void GMEFNBIMCGK(LoopGridViewItem OIAPNLFMIFI)
	{
		OKCNCIJMEBE iMBDBDFDNLH = new OKCNCIJMEBE(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void APGHKMLKKDB(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(390283));
			Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.Clear();
			CNCMJJGDIDN();
			LBCHAEAPNHH();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void FMHNLGJKODP(int JFDBEBMJNEE)
	{
		CFCEGCHAPKL CS_0024_003C_003E8__locals8 = new CFCEGCHAPKL();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.index = JFDBEBMJNEE;
		CS_0024_003C_003E8__locals8.data = BFKKJFJBEBL.get_Item(CS_0024_003C_003E8__locals8.index);
		Singleton<PDAFHONNGIH>.Instance.DMFOEKINOFG(CS_0024_003C_003E8__locals8.data.FMMHLGLPKKM, Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL(), (int code) =>
		{
			if (code == -1000001)
			{
				Singleton<BGOLELMCJCK>.Instance.EJNEFFOFCNA.Add(CS_0024_003C_003E8__locals8.data.FMMHLGLPKKM);
				CS_0024_003C_003E8__locals8._003C_003E4__this.CMKMNMPAKDE.OOBMAFNFHCM(CS_0024_003C_003E8__locals8.index);
			}
		});
	}

	private void NHLOMINDDPJ(GameObject PJIBLJBPEAO)
	{
		ENGADFKMDHK();
	}

	private void NMGGHMIEONN()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(MDOKDHOMPNJ).onClick = ELNDJNFKFON;
		MHCKECCEIAH.DCCGIKDBLPO(DECCAFLHDBM).onClick = NGIFAJHGHHA;
		MHCKECCEIAH.DCCGIKDBLPO(AHPKDCHMMLK).onClick = NHLOMINDDPJ;
		KGLJMHCFNAP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		CMKMNMPAKDE.FNDPOPNPFMI = GMEFNBIMCGK;
		CMKMNMPAKDE.PLPAJEHLGFB = LONFKADMIAH;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NMGGHMIEONN();
	}

	private void CNCMJJGDIDN()
	{
		if (IEHJGDFOIFB.LHDBHFGNLEJ == LNLGJENDJMP.Approve)
		{
			KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(390094);
			int count = Singleton<BGOLELMCJCK>.Instance.EFOLPEGDEMF.Count;
			JNJGFMJKPNC.gameObject.JMHGAPHAOEO(count <= 0);
			AHPKDCHMMLK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			CIJIPAGBOBI.gameObject.JMHGAPHAOEO(count > 0);
			FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(390096);
			CMKMNMPAKDE.gameObject.JMHGAPHAOEO(count > 0);
			DECCAFLHDBM.transform.parent.gameObject.JMHGAPHAOEO(count > 0);
			OIPBBKAMALJ.gameObject.JMHGAPHAOEO(count > 0);
		}
		else
		{
			KBOMLNAKKAE.text = HOMJKCMHFCE.OEFJKLGKDEC(390097);
			BFKKJFJBEBL.Clear();
			List<RolePublicCmdData> list = Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD();
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).DCILJBPKDCB != Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL())
				{
					BFKKJFJBEBL.Add(list.get_Item(i));
				}
			}
			JNJGFMJKPNC.gameObject.JMHGAPHAOEO(BFKKJFJBEBL.Count <= 0);
			CIJIPAGBOBI.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			OIPBBKAMALJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			FJEAONFIMDO.text = HOMJKCMHFCE.OEFJKLGKDEC(390101);
			CMKMNMPAKDE.gameObject.JMHGAPHAOEO(BFKKJFJBEBL.Count > 0);
		}
		LBCHAEAPNHH();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
