using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FMPEKAKFPEH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class HLBKGDBPBAJ
	{
		public FMPEKAKFPEH _003C_003E4__this;

		public DLKJKMKGOIC itemTaskData;

		internal void ABFEGJCACLH()
		{
			_003C_003E4__this.BBCNIMIIHKM(itemTaskData.BJHIGAPDGBP);
		}

		public HLBKGDBPBAJ()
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

	private FIIHKPPPKLA OJLLFEALCPN;

	private List<DLKJKMKGOIC> EKDANFLEAJF;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DIPELDNAGKI;

	private Button MDOKDHOMPNJ;

	private Button FCBDKDLIEJE;

	private RectTransform INDJIGPILHB;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController AJDIGIIJICL;

	private Button GDAFPBPJKPG;

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DIPELDNAGKI.text = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(CCKKINBLHBI.GFFDLAIBOMC, MDNIILLFDAD: false, 0L).ToString();
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = PMFPKGHKKNI;
		ButtonEventTriggerListener.GMBACJEEACH(FCBDKDLIEJE).onClick = LEJHHDNCMEE;
		MLMKNPCIAIB(6009u, ICPEJHOIGPA);
		AJDIGIIJICL.FNDPOPNPFMI = FNDPOPNPFMI;
		AJDIGIIJICL.PLPAJEHLGFB = PLPAJEHLGFB;
		if (MMCIMBBDCPD.CEGOMBCLFEM is KJENFMDMCBJ.HHJGKOMGPAM { OPDLOFANENP: var bOMMPOGHGMC } hHJGKOMGPAM)
		{
			if (hHJGKOMGPAM.PFINJNBFBFG != 0)
			{
				OJLLFEALCPN = LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(hHJGKOMGPAM.PFINJNBFBFG);
			}
			EKDANFLEAJF = IOMHLHKIOOM(bOMMPOGHGMC);
			if (EKDANFLEAJF != null)
			{
				CGECMKLPJAO();
			}
		}
	}

	private bool IHCCBBPKKLG()
	{
		return Singleton<MGAKAMGODCN>.Instance.GCBGJNMEKEH(OJLLFEALCPN.IHCHOJFOAAJ, () =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private List<DLKJKMKGOIC> IOMHLHKIOOM(uint BOMMPOGHGMC)
	{
		return Singleton<MGAKAMGODCN>.Instance.MLNGIIJKIHP(BOMMPOGHGMC);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DIPELDNAGKI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Number");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		FCBDKDLIEJE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceiveAll");
		INDJIGPILHB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_GrpBg");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		AJDIGIIJICL = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpRewardList");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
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

	public FMPEKAKFPEH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
	{
		//IL_000a: Invalid comparison between I4 and F4
		//IL_000e: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (7f == 4.1026937E-08f)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0010: Stack underflow*/ > ((long[])/*Error near IL_000e: Stack underflow*/)[(short)/*Error near IL_000d: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		NFDNMIABNJA();
		bool jLDANEKNAAH = false;
		foreach (DLKJKMKGOIC item in EKDANFLEAJF)
		{
			if (MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, item.IHCHOJFOAAJ) == MOFNJMHMBDL.FEOPNALCPEM.CanReceive)
			{
				jLDANEKNAAH = true;
				break;
			}
		}
		FCBDKDLIEJE.transform.parent.KJKHOEOBEPE(jLDANEKNAAH);
		AJDIGIIJICL.FHFAPLPACHG(EKDANFLEAJF.Count);
		AJDIGIIJICL.OOBMAFNFHCM();
	}

	private void PMFPKGHKKNI(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void NFDNMIABNJA()
	{
		EKDANFLEAJF.Sort((DLKJKMKGOIC l, DLKJKMKGOIC r) =>
		{
			MOFNJMHMBDL.FEOPNALCPEM fEOPNALCPEM = MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, l.IHCHOJFOAAJ);
			MOFNJMHMBDL.FEOPNALCPEM fEOPNALCPEM2 = MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, r.IHCHOJFOAAJ);
			if (fEOPNALCPEM > fEOPNALCPEM2)
			{
				return 1;
			}
			return (fEOPNALCPEM == fEOPNALCPEM2) ? ((int)(l.IHCHOJFOAAJ - r.IHCHOJFOAAJ)) : (-1);
		});
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void PLPAJEHLGFB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HLBKGDBPBAJ CS_0024_003C_003E8__locals6 = new HLBKGDBPBAJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= EKDANFLEAJF.Count || !(OIAPNLFMIFI.DMLAAAJAFLL is FDCHDLKGPDI fDCHDLKGPDI))
		{
			return;
		}
		CS_0024_003C_003E8__locals6.itemTaskData = EKDANFLEAJF.get_Item(JFDBEBMJNEE);
		if (CS_0024_003C_003E8__locals6.itemTaskData != null)
		{
			fDCHDLKGPDI.PKBKGFGNFBL(CS_0024_003C_003E8__locals6.itemTaskData, () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.BBCNIMIIHKM(CS_0024_003C_003E8__locals6.itemTaskData.BJHIGAPDGBP);
			});
			fDCHDLKGPDI.OOBMAFNFHCM();
		}
	}

	[CompilerGenerated]
	private void JNIDNHMPOPG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void LAPPDKADPFM()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private async void BBCNIMIIHKM(uint HNPMAKOFEGO)
	{
		List<uint> aIMGGLMIDCB = new List<uint> { HNPMAKOFEGO };
		DLODMMBEMDK(NGADOECMJMP: false);
		(DAABGJAHEON, OOBABDMOAKP) tuple = await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, aIMGGLMIDCB, CancellationToken.None);
		DLODMMBEMDK(NGADOECMJMP: true);
		if (tuple.Item2 != OOBABDMOAKP.Success)
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB2*/;
		}, EGNEOBEKBEO: true);
		await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
	}

	private async void LEJHHDNCMEE(GameObject PJIBLJBPEAO)
	{
		if (IHCCBBPKKLG())
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (DLKJKMKGOIC item in EKDANFLEAJF)
		{
			if (MOFNJMHMBDL.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, item.IHCHOJFOAAJ) == MOFNJMHMBDL.FEOPNALCPEM.CanReceive)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		DLODMMBEMDK(NGADOECMJMP: false);
		(DAABGJAHEON, OOBABDMOAKP) tuple = await OGOCIJPIFPC.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityItemTask, list, CancellationToken.None);
		DLODMMBEMDK(NGADOECMJMP: true);
		if (tuple.Item2 != OOBABDMOAKP.Success)
		{
			return;
		}
		PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB2*/;
		}, EGNEOBEKBEO: true);
		await Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ).LFCIBIJEMJO(CancellationToken.None);
	}

	private void ICPEJHOIGPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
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

	private void FNDPOPNPFMI(LoopGridViewItem OIAPNLFMIFI)
	{
		FDCHDLKGPDI iMBDBDFDNLH = new FDCHDLKGPDI(OIAPNLFMIFI.HEBBAPGFALO);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
	}
}
