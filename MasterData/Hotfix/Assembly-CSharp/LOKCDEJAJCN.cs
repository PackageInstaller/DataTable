using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LOKCDEJAJCN : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class KBCAPCEDHKG
	{
		public List<uint> ODOFBGJCOIF;

		public uint BOMMPOGHGMC;

		public KBCAPCEDHKG(List<uint> GNAHHKPLLCL, uint PDJCGFJMLIK)
		{
			ODOFBGJCOIF = GNAHHKPLLCL;
			BOMMPOGHGMC = PDJCGFJMLIK;
		}
	}

	[CompilerGenerated]
	private sealed class NCOGCGGLLJN
	{
		public uint levelId;

		public LOKCDEJAJCN _003C_003E4__this;

		internal int BOBBJGAHGLG(uint taskId)
		{
			return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(_003C_003E4__this.EGMLJPAGJED, taskId) switch
			{
				PNJFNFMIEAA.CanReceive => 0, 
				PNJFNFMIEAA.NotComplete => 1, 
				_ => 2, 
			};
		}

		internal bool HJCEJKLDMDA(uint taskId)
		{
			return LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(taskId).JBNHCMFEPCG == levelId;
		}

		public NCOGCGGLLJN()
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
	private sealed class FAIKMJAIKMB
	{
		public LOKCDEJAJCN _003C_003E4__this;

		public int index;

		public uint levelId;

		public FAIKMJAIKMB()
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

		internal void JMKPPIHPEAF()
		{
			_003C_003E4__this.KMDACELDEBE = index;
			_003C_003E4__this.PIKJBEFEMKK.OOBMAFNFHCM();
			_003C_003E4__this.HLJGLJDHNLF(levelId);
		}
	}

	private List<uint> ODOFBGJCOIF = new List<uint>();

	private uint BOMMPOGHGMC;

	private JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP EGMLJPAGJED = JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.TpsShoot;

	private List<uint> GHOILEMOMNP = new List<uint>();

	private uint[] OIEBEMMJGNG;

	private int KMDACELDEBE;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button OEBBOMKBAPE;

	private SuperGridScrollerController PIKJBEFEMKK;

	private SuperGridScrollerController CMKMNMPAKDE;

	private RectTransform JJCGIKMOGBP;

	private void CALCNGGCEOI(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new HFKKPGABIDC(OIAPNLFMIFI.HEBBAPGFALO);
	}

	[CompilerGenerated]
	private void HBKINCLDOLI(int JENJHNLHGFO)
	{
		if (JENJHNLHGFO == -1000001)
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				PIKJBEFEMKK.OOBMAFNFHCM();
				CMKMNMPAKDE.OOBMAFNFHCM();
				GIADJNADKKK();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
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

	private void GIADJNADKKK()
	{
		FNGNEGKDHFF dataById = LKPKEOCIFAI.DFFIBKLMPDK.GetDataById(BOMMPOGHGMC);
		OIEBEMMJGNG = dataById.BJHIGAPDGBP.Where((uint HNPMAKOFEGO) =>
		{
			//IL_0002: Expected I8, but got I4
			((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
			if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (ushort)/*Error near IL_0008: Stack underflow*/;
			/*Error near IL_0008: Unknown opcode: 0xE2*/;
		}).ToArray();
		JJCGIKMOGBP.KJKHOEOBEPE(OIEBEMMJGNG.Length != 0);
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < GHOILEMOMNP.Count && OIAPNLFMIFI.DMLAAAJAFLL is CMMDNJOFAMB cMMDNJOFAMB)
		{
			uint dLAPGBMEGJK = GHOILEMOMNP.get_Item(JFDBEBMJNEE);
			cMMDNJOFAMB.PKBKGFGNFBL(dLAPGBMEGJK, () =>
			{
				PIKJBEFEMKK.OOBMAFNFHCM();
				GIADJNADKKK();
			});
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}

	private void PMJMJNMEGPI(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		FAIKMJAIKMB CS_0024_003C_003E8__locals13 = new FAIKMJAIKMB();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.index = JFDBEBMJNEE;
		if (CS_0024_003C_003E8__locals13.index >= 0 && CS_0024_003C_003E8__locals13.index < ODOFBGJCOIF.Count && OIAPNLFMIFI.DMLAAAJAFLL is HFKKPGABIDC hFKKPGABIDC)
		{
			CS_0024_003C_003E8__locals13.levelId = ODOFBGJCOIF.get_Item(CS_0024_003C_003E8__locals13.index);
			hFKKPGABIDC.PKBKGFGNFBL(CS_0024_003C_003E8__locals13.levelId, BOMMPOGHGMC, CS_0024_003C_003E8__locals13.index == KMDACELDEBE, () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.KMDACELDEBE = CS_0024_003C_003E8__locals13.index;
				CS_0024_003C_003E8__locals13._003C_003E4__this.PIKJBEFEMKK.OOBMAFNFHCM();
				CS_0024_003C_003E8__locals13._003C_003E4__this.HLJGLJDHNLF(CS_0024_003C_003E8__locals13.levelId);
			});
		}
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		OIAPNLFMIFI.DMLAAAJAFLL = new CMMDNJOFAMB(OIAPNLFMIFI.HEBBAPGFALO);
	}

	[CompilerGenerated]
	private bool OHGJDPNFHBG(uint HNPMAKOFEGO)
	{
		//IL_0002: Expected I8, but got I4
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xE2*/;
	}

	private void HLJGLJDHNLF(uint NAJIIMOICOE)
	{
		NCOGCGGLLJN CS_0024_003C_003E8__locals4 = new NCOGCGGLLJN();
		CS_0024_003C_003E8__locals4.levelId = NAJIIMOICOE;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		FNGNEGKDHFF dataById = LKPKEOCIFAI.DFFIBKLMPDK.GetDataById(BOMMPOGHGMC);
		GHOILEMOMNP = (from taskId in dataById.BJHIGAPDGBP
			where LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(taskId).JBNHCMFEPCG == CS_0024_003C_003E8__locals4.levelId
			orderby Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(CS_0024_003C_003E8__locals4._003C_003E4__this.EGMLJPAGJED, taskId) switch
			{
				PNJFNFMIEAA.CanReceive => 0, 
				PNJFNFMIEAA.NotComplete => 1, 
				_ => 2, 
			}, taskId
			select taskId).ToList();
		CMKMNMPAKDE.NDHGHLJMJKB = GHOILEMOMNP.Count;
		CMKMNMPAKDE.OOBMAFNFHCM();
	}

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		if (OIEBEMMJGNG.Length == 0)
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(EGMLJPAGJED, OIEBEMMJGNG, (int JENJHNLHGFO) =>
		{
			if (JENJHNLHGFO == -1000001)
			{
				PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
				{
					PIKJBEFEMKK.OOBMAFNFHCM();
					CMKMNMPAKDE.OOBMAFNFHCM();
					GIADJNADKKK();
				});
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
			}
		});
	}

	[CompilerGenerated]
	private void MNLJEPIEPNB()
	{
		PIKJBEFEMKK.OOBMAFNFHCM();
		CMKMNMPAKDE.OOBMAFNFHCM();
		GIADJNADKKK();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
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

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		OEBBOMKBAPE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnAgain");
		PIKJBEFEMKK = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpLeftTabList");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		JJCGIKMOGBP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBottom");
	}

	[CompilerGenerated]
	private bool NPAENCKBFOE(uint HNPMAKOFEGO)
	{
		//IL_0002: Expected I8, but got I4
		((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = (ushort)/*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xE2*/;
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

	[CompilerGenerated]
	private void HJHPEFJCFPF()
	{
		PIKJBEFEMKK.OOBMAFNFHCM();
		GIADJNADKKK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(OEBBOMKBAPE).onClick = BECKCELCNCG;
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is KBCAPCEDHKG kBCAPCEDHKG))
		{
			return;
		}
		ODOFBGJCOIF = kBCAPCEDHKG.ODOFBGJCOIF;
		BOMMPOGHGMC = kBCAPCEDHKG.BOMMPOGHGMC;
		if (ODOFBGJCOIF == null)
		{
			return;
		}
		GIADJNADKKK();
		if (ODOFBGJCOIF.Count > 0)
		{
			KMDACELDEBE = 0;
			uint num = LKPKEOCIFAI.DFFIBKLMPDK.GetDataById(BOMMPOGHGMC).BJHIGAPDGBP.FirstOrDefault((uint HNPMAKOFEGO) =>
			{
				//IL_0002: Expected I8, but got I4
				((long[])/*Error near IL_0002: Stack underflow*/)[/*Error near IL_0002: Stack underflow*/] = 5L;
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (ushort)/*Error near IL_0008: Stack underflow*/;
				/*Error near IL_0008: Unknown opcode: 0xE2*/;
			});
			if (num != 0)
			{
				FBDDIKKDPOG dataById = LKPKEOCIFAI.MJJKMLOKKGN.GetDataById(num);
				int num2 = ODOFBGJCOIF.IndexOf(dataById.JBNHCMFEPCG);
				if (num2 >= 0)
				{
					KMDACELDEBE = num2;
				}
			}
		}
		SuperGridScrollerController pIKJBEFEMKK = PIKJBEFEMKK;
		pIKJBEFEMKK.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(pIKJBEFEMKK.FNDPOPNPFMI, new Action<LoopGridViewItem>(CALCNGGCEOI));
		SuperGridScrollerController pIKJBEFEMKK2 = PIKJBEFEMKK;
		pIKJBEFEMKK2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(pIKJBEFEMKK2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(PMJMJNMEGPI));
		PIKJBEFEMKK.NDHGHLJMJKB = ODOFBGJCOIF.Count;
		PIKJBEFEMKK.CHMBEHKCGJE(KMDACELDEBE);
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		HLJGLJDHNLF(ODOFBGJCOIF.get_Item(KMDACELDEBE));
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	public LOKCDEJAJCN(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}
}
