using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LCILDAIFJME : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public struct BIKHINPALEA
	{
		public uint JEDGIMGJCPF;

		public uint JBJHPLGHFAL;
	}

	[CompilerGenerated]
	private sealed class PLIMMPJFOHI
	{
		public LCILDAIFJME _003C_003E4__this;

		public HFCKPIMEEOP item;

		public PLIMMPJFOHI()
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

		internal void IMFPGOLEIFH(HFCKPIMEEOP _)
		{
			_003C_003E4__this.JDBFAPAGNHC(item);
		}
	}

	[CompilerGenerated]
	private sealed class BJHJCIDFHLM
	{
		public uint currSupportingGunId;

		internal int FEPGMHAOCEM(MBMALCLKELO a, MBMALCLKELO b)
		{
			if (a.IHCHOJFOAAJ == currSupportingGunId || b.IHCHOJFOAAJ == currSupportingGunId)
			{
				if (a.IHCHOJFOAAJ != currSupportingGunId)
				{
					return 1;
				}
				return -1;
			}
			uint num = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(a.IHCHOJFOAAJ);
			uint num2 = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(b.IHCHOJFOAAJ);
			if (num == num2)
			{
				return a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ);
			}
			return num.CompareTo(num2);
		}

		public BJHJCIDFHLM()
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
	private sealed class IGEFAHKOIKM
	{
		public LCILDAIFJME _003C_003E4__this;

		public uint gunId;

		public AEGKGJHBPAN gunItem;

		internal void BICOMKGPMGH()
		{
			_003C_003E4__this.OMBDPHHCNKO = gunId;
			_003C_003E4__this.KALCPIOAMCA?.HHHDLJNKFDF(CFACBHFGIJJ: true);
			_003C_003E4__this.KALCPIOAMCA = gunItem;
			_003C_003E4__this.KALCPIOAMCA.HHHDLJNKFDF(CFACBHFGIJJ: false);
		}

		public IGEFAHKOIKM()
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

	private uint LNELHJPOFHG;

	private uint IIMCLFKKLCP;

	private uint OMBDPHHCNKO;

	private List<MBMALCLKELO> NGMLEEFDPLM = new List<MBMALCLKELO>();

	private List<MBMALCLKELO> KHDKEBDPPLM = new List<MBMALCLKELO>();

	private MDMJDHJHNHF CDOJJGBIJCG;

	private HFCKPIMEEOP JHFLJFCDLIH;

	private POHHMJFNEAD KALCPIOAMCA;

	private List<HFCKPIMEEOP> FPMAMMPFBMA = new List<HFCKPIMEEOP>();

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button EFNGIBDCLCK;

	private Button AHPKDCHMMLK;

	private ScrollListChild JLPOGNFEGMF;

	private ScrollListChild NDKBOALKGPN;

	private ScrollRect CGOHGICFNFG;

	private SuperGridScrollerController PDBGKIEKFOE;

	private void JDBFAPAGNHC(HFCKPIMEEOP OIAPNLFMIFI)
	{
		CDOJJGBIJCG = OIAPNLFMIFI.MDOEPDEILIN;
		JHFLJFCDLIH?.OCJHPGDFPFE(JGOFOKFGDKI: false);
		JHFLJFCDLIH = OIAPNLFMIFI;
		JHFLJFCDLIH.OCJHPGDFPFE(JGOFOKFGDKI: true);
		IGMFKMLGAGM();
	}

	protected override void FALCDMCOLAO()
	{
		FPMAMMPFBMA.ForEach((HFCKPIMEEOP item) =>
		{
			item.MHEEICBDOEE();
		});
		FPMAMMPFBMA.Clear();
	}

	private void GCBILNMIFDL()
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

	private void GEIBLOHADIF()
	{
		LKPKEOCIFAI.GJCANLMIECC.ForcePreLoadAll();
		ALOAKEKPGHH(null);
		for (int i = 0; i < LKPKEOCIFAI.GJCANLMIECC.Count; i++)
		{
			MDMJDHJHNHF dataByIndex = LKPKEOCIFAI.GJCANLMIECC.GetDataByIndex(i);
			if (dataByIndex.AFOMHPCOFPG)
			{
				ALOAKEKPGHH(dataByIndex);
			}
		}
	}

	[CompilerGenerated]
	private void BALDLKIDFDD(GameObject BPHHALPPCME)
	{
		GCBILNMIFDL();
	}

	private void KFPHNKPNIPP(LoopGridViewItem OIAPNLFMIFI)
	{
		AEGKGJHBPAN iMBDBDFDNLH = new AEGKGJHBPAN(OIAPNLFMIFI.transform);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void PFGNIPBMFKJ()
	{
		if (OMBDPHHCNKO == IIMCLFKKLCP)
		{
			OBBAHOMKLNP();
		}
		else
		{
			if (CPCHHGOFGPK.NADKMOPHAHO())
			{
				return;
			}
			CPCHHGOFGPK.HLOBHDPCLOL();
			uint jGCHJNDCACB = BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG);
			Singleton<BNDNAEHHCIL>.Instance.DNACLEMABBM(jGCHJNDCACB, OMBDPHHCNKO, (int FBALCCPOKGO) =>
			{
				if (FBALCCPOKGO.PDGJBGCPCDD())
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnVoteRankViewChrChanged, this, OMBDPHHCNKO);
				}
				OBBAHOMKLNP();
			});
		}
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		IGEFAHKOIKM CS_0024_003C_003E8__locals15 = new IGEFAHKOIKM();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		if ((CS_0024_003C_003E8__locals15.gunItem = OIAPNLFMIFI.DMLAAAJAFLL as AEGKGJHBPAN) != null && JFDBEBMJNEE < KHDKEBDPPLM.Count)
		{
			uint jGCHJNDCACB = BNDNAEHHCIL.KJCDGIMEPEC(LNELHJPOFHG);
			uint bJBACMLLNMA = Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG);
			CS_0024_003C_003E8__locals15.gunId = KHDKEBDPPLM.get_Item(JFDBEBMJNEE).IHCHOJFOAAJ;
			MBMALCLKELO cJPNAAFBGDN = EKNJBMDHOAF(KHDKEBDPPLM.get_Item(JFDBEBMJNEE));
			uint lLHOLOLDGHL = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(CS_0024_003C_003E8__locals15.gunId);
			CS_0024_003C_003E8__locals15.gunItem.PCLOCEKPHPK(jGCHJNDCACB, lLHOLOLDGHL, cJPNAAFBGDN, bJBACMLLNMA, () =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.OMBDPHHCNKO = CS_0024_003C_003E8__locals15.gunId;
				CS_0024_003C_003E8__locals15._003C_003E4__this.KALCPIOAMCA?.HHHDLJNKFDF(CFACBHFGIJJ: true);
				CS_0024_003C_003E8__locals15._003C_003E4__this.KALCPIOAMCA = CS_0024_003C_003E8__locals15.gunItem;
				CS_0024_003C_003E8__locals15._003C_003E4__this.KALCPIOAMCA.HHHDLJNKFDF(CFACBHFGIJJ: false);
			});
			if (OMBDPHHCNKO == CS_0024_003C_003E8__locals15.gunId)
			{
				KALCPIOAMCA?.HHHDLJNKFDF(CFACBHFGIJJ: true);
				KALCPIOAMCA = CS_0024_003C_003E8__locals15.gunItem;
			}
			CS_0024_003C_003E8__locals15.gunItem.HHHDLJNKFDF(OMBDPHHCNKO != CS_0024_003C_003E8__locals15.gunId);
		}
	}

	[CompilerGenerated]
	private void KNDGIDLHDOG(GameObject BPHHALPPCME)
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
		EFNGIBDCLCK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnCancel");
		AHPKDCHMMLK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnConfirm");
		JLPOGNFEGMF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTabRoot");
		NDKBOALKGPN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GunList");
		CGOHGICFNFG = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GunList");
		PDBGKIEKFOE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpListGun");
	}

	[CompilerGenerated]
	private void EKEHCNOGOJN(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO.PDGJBGCPCDD())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(AFJBEEJGGLM.OnVoteRankViewChrChanged, this, OMBDPHHCNKO);
		}
		OBBAHOMKLNP();
	}

	[CompilerGenerated]
	private void INGOFGDBENP(GameObject BPHHALPPCME)
	{
		PFGNIPBMFKJ();
	}

	[CompilerGenerated]
	private void CJEHENNOJIL(GameObject BPHHALPPCME)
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

	private void IGMFKMLGAGM()
	{
		BJHJCIDFHLM CS_0024_003C_003E8__locals4 = new BJHJCIDFHLM();
		KHDKEBDPPLM.Clear();
		foreach (MBMALCLKELO item in NGMLEEFDPLM)
		{
			if (CDOJJGBIJCG == null)
			{
				KHDKEBDPPLM.Add(item);
			}
			else if (item.FMHGHGPINNA == CDOJJGBIJCG.IHCHOJFOAAJ)
			{
				KHDKEBDPPLM.Add(item);
			}
			else if (AGNPAGGKDAM(item.FMHGHGPINNA))
			{
				KHDKEBDPPLM.Add(item);
			}
		}
		CS_0024_003C_003E8__locals4.currSupportingGunId = Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(Singleton<BNDNAEHHCIL>.Instance.IHMNLGKIEFI(LNELHJPOFHG));
		KHDKEBDPPLM.Sort((MBMALCLKELO a, MBMALCLKELO b) =>
		{
			if (a.IHCHOJFOAAJ == CS_0024_003C_003E8__locals4.currSupportingGunId || b.IHCHOJFOAAJ == CS_0024_003C_003E8__locals4.currSupportingGunId)
			{
				if (a.IHCHOJFOAAJ != CS_0024_003C_003E8__locals4.currSupportingGunId)
				{
					return 1;
				}
				return -1;
			}
			uint num3 = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(a.IHCHOJFOAAJ);
			uint num4 = Singleton<BNDNAEHHCIL>.Instance.AHAHBJEAANL(b.IHCHOJFOAAJ);
			return (num3 == num4) ? a.IHCHOJFOAAJ.CompareTo(b.IHCHOJFOAAJ) : num3.CompareTo(num4);
		});
		int count = KHDKEBDPPLM.Count;
		PDBGKIEKFOE.NDHGHLJMJKB = 0;
		PDBGKIEKFOE.NDHGHLJMJKB = count;
		int num = 0;
		for (int num2 = 0; num2 < count && KHDKEBDPPLM.get_Item(num2).IHCHOJFOAAJ != Singleton<JPNCPBHPNLA>.Instance.EBKECMLHDEK(IIMCLFKKLCP); num2++)
		{
			num++;
		}
		if (num < count)
		{
			PDBGKIEKFOE.CHMBEHKCGJE(num);
		}
	}

	public LCILDAIFJME(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		BIKHINPALEA bIKHINPALEA = (BIKHINPALEA)BLBAOLKJKLI.CEGOMBCLFEM;
		LNELHJPOFHG = bIKHINPALEA.JEDGIMGJCPF;
		IIMCLFKKLCP = bIKHINPALEA.JBJHPLGHFAL;
		OMBDPHHCNKO = IIMCLFKKLCP;
	}

	private bool AGNPAGGKDAM(uint MHNGCGDMNGC)
	{
		if (CDOJJGBIJCG == null)
		{
			return false;
		}
		MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(MHNGCGDMNGC);
		if (dataById == null)
		{
			return false;
		}
		foreach (uint item in dataById.CGICCNONPAJ)
		{
			if (item == CDOJJGBIJCG.IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	private MBMALCLKELO EKNJBMDHOAF(MBMALCLKELO DMLAAAJAFLL)
	{
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
			{
				_ = 5;
				_ = 8;
				/*Error near IL_0006: Unknown opcode: 0xEA*/;
			}
			if (/*Error near IL_0030: Stack underflow*/ >= /*Error near IL_0030: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
		if (/*Error near IL_0020: Stack underflow*/ < /*Error near IL_0020: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0020: Invalid field token*/;
	}

	private void ENCCEMFBGEI()
	{
		LKPKEOCIFAI.FJGKDEHCBJB.ForcePreLoadAll();
		for (int i = 0; i < LKPKEOCIFAI.FJGKDEHCBJB.Count; i++)
		{
			MBMALCLKELO dataByIndex = LKPKEOCIFAI.FJGKDEHCBJB.GetDataByIndex(i);
			if (dataByIndex != null && !dataByIndex.BDOACHPHOKE)
			{
				NGMLEEFDPLM.Add(dataByIndex);
			}
		}
		PDBGKIEKFOE.FNDPOPNPFMI = KFPHNKPNIPP;
		PDBGKIEKFOE.PLPAJEHLGFB = IBKHNIKNMJB;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		EFGDDDIDPFC();
		GEIBLOHADIF();
		ENCCEMFBGEI();
		JDBFAPAGNHC(FPMAMMPFBMA.get_Item(0));
	}

	private void EFGDDDIDPFC()
	{
		ButtonEventTriggerListener.GMBACJEEACH(GDAFPBPJKPG).onClick = (GameObject BPHHALPPCME) =>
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
		};
		ButtonEventTriggerListener.GMBACJEEACH(MDOKDHOMPNJ).onClick = (GameObject BPHHALPPCME) =>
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
		};
		ButtonEventTriggerListener.GMBACJEEACH(EFNGIBDCLCK).onClick = (GameObject BPHHALPPCME) =>
		{
			GCBILNMIFDL();
		};
		ButtonEventTriggerListener.GMBACJEEACH(AHPKDCHMMLK).onClick = (GameObject BPHHALPPCME) =>
		{
			PFGNIPBMFKJ();
		};
	}

	private void ALOAKEKPGHH(MDMJDHJHNHF DMLAAAJAFLL)
	{
		PLIMMPJFOHI CS_0024_003C_003E8__locals6 = new PLIMMPJFOHI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.item = new HFCKPIMEEOP(JLPOGNFEGMF.GHHMGPGKEBD());
		CS_0024_003C_003E8__locals6.item.CNOJEBGJKCK(DMLAAAJAFLL, (HFCKPIMEEOP _) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.JDBFAPAGNHC(CS_0024_003C_003E8__locals6.item);
		});
		FPMAMMPFBMA.Add(CS_0024_003C_003E8__locals6.item);
	}
}
