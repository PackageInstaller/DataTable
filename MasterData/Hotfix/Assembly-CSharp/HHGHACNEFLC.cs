using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HHGHACNEFLC : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class IABOONLFHKC
	{
		public HashSet<uint> unlockedProtocolIds;

		public Func<uint, bool> _003C_003E9__1;

		public IABOONLFHKC()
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

		internal bool FEKLJCHJIBP(uint effectId)
		{
			MKGFCAGOKMA mKGFCAGOKMA = Singleton<MHJIIPMGNOD>.Instance.KPBMLNLBHOJ(effectId);
			if (mKGFCAGOKMA != null)
			{
				return !unlockedProtocolIds.Contains(mKGFCAGOKMA.IMEGLDFKOOA);
			}
			return true;
		}
	}

	private readonly PHOLGLFPJLJ NKMFKDOKDIB;

	private readonly bool JIPANEIGDOL;

	private readonly Action<MKGFCAGOKMA> NDPMFDLCPJD;

	private readonly Func<Dictionary<uint, uint>> IGOKHOGIKJD;

	private readonly Action BLEHGBHDHGI;

	private readonly List<FLLHPFNHGLK> NOLLKCKDCEK = new List<FLLHPFNHGLK>();

	private readonly List<uint> EGAALKPKFJN = new List<uint>();

	private readonly Dictionary<uint, uint> PJMFCLHAJLB = new Dictionary<uint, uint>();

	private readonly HashSet<uint> MGKGFNGOLCJ = new HashSet<uint>();

	private bool AODEPLLDOAG;

	private LuaBindingNew EBPOFLJGDIC;

	private Button GDAFPBPJKPG;

	private Button MDOKDHOMPNJ;

	private Button KGBCMHPKFJI;

	private ScrollListChild KAJIADBBMCL;

	private int HOJKALGLJGK(LLBHOPHKGKI EPMDFODHKLI)
	{
		return MHGFFEGFPMA(EPMDFODHKLI) switch
		{
			PNJFNFMIEAA.CanReceive => 0, 
			PNJFNFMIEAA.Received => 2, 
			_ => 1, 
		};
	}

	private void GIHDLJJCEOL(uint HNPMAKOFEGO)
	{
		if (HNPMAKOFEGO != 0)
		{
			AMKPMKJCBOL(new List<uint> { HNPMAKOFEGO });
		}
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and F4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((float)/*Error near IL_0006: Stack underflow*/ > ((float[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ > /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0008: Unknown opcode: 0xC4*/;
	}

	private void AMKPMKJCBOL(List<uint> GHOILEMOMNP)
	{
		GHOILEMOMNP.RemoveAll((uint taskId) => taskId == 0);
		if (GHOILEMOMNP.Count == 0)
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovEndGame, GHOILEMOMNP.ToArray(), (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP == -1000001)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				DKJJGBLOCJL();
			}
		});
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

	private void FGNKJMDAMMD()
	{
		foreach (FLLHPFNHGLK item in NOLLKCKDCEK)
		{
			item.MHEEICBDOEE();
		}
		NOLLKCKDCEK.Clear();
		KAJIADBBMCL?.PNIJEOPHBEE();
	}

	[CompilerGenerated]
	private bool CNAOHLJCAON(uint NDJODELPCEN)
	{
		foreach (uint value in PJMFCLHAJLB.Values)
		{
			if (value == NDJODELPCEN)
			{
				return false;
			}
		}
		return true;
	}

	private void JDIPBFBLCNK()
	{
		PJMFCLHAJLB.Clear();
		if (NDPMFDLCPJD == null || NKMFKDOKDIB == null)
		{
			return;
		}
		Dictionary<uint, uint> dictionary = IGOKHOGIKJD?.Invoke();
		if (dictionary != null)
		{
			foreach (KeyValuePair<uint, uint> item in dictionary)
			{
				if (item.Key != 0 && item.Value != 0)
				{
					PJMFCLHAJLB.set_Item(item.Key, item.Value);
				}
			}
			return;
		}
		foreach (ESEndgameProtocolSelectionData item2 in Singleton<MHJIIPMGNOD>.Instance.JCIMDIPECGO(NKMFKDOKDIB.NEHAAJCANMG, NKMFKDOKDIB.PLICOCCGIGE))
		{
			if (item2 != null && item2.ProtocolId != 0 && item2.EffectId != 0)
			{
				PJMFCLHAJLB.set_Item(item2.ProtocolId, item2.EffectId);
			}
		}
	}

	[CompilerGenerated]
	private void DFGELFFJGMO(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			DKJJGBLOCJL();
		}
	}

	public HHGHACNEFLC(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
		LAMFLJIHGDC lAMFLJIHGDC = BLBAOLKJKLI.CEGOMBCLFEM as LAMFLJIHGDC;
		NKMFKDOKDIB = lAMFLJIHGDC?.BHHGAOODPKH ?? (BLBAOLKJKLI.CEGOMBCLFEM as PHOLGLFPJLJ);
		JIPANEIGDOL = lAMFLJIHGDC?.NKGIKKCCAAG ?? false;
		NDPMFDLCPJD = lAMFLJIHGDC?.FFDEKLLDJMF;
		IGOKHOGIKJD = lAMFLJIHGDC?.KANLHBBMJMJ;
		BLEHGBHDHGI = lAMFLJIHGDC?.HENKKIGLCFI;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		GDAFPBPJKPG.HNHNMLLJGOI(PMFPKGHKKNI);
		MDOKDHOMPNJ.HNHNMLLJGOI(PMFPKGHKKNI);
		KGBCMHPKFJI.HNHNMLLJGOI(BECKCELCNCG);
		JDIPBFBLCNK();
		DKJJGBLOCJL();
	}

	private void BECKCELCNCG(GameObject PJIBLJBPEAO)
	{
		AMKPMKJCBOL(new List<uint>(EGAALKPKFJN));
	}

	private void DKJJGBLOCJL()
	{
		IABOONLFHKC CS_0024_003C_003E8__locals2 = new IABOONLFHKC();
		FGNKJMDAMMD();
		EGAALKPKFJN.Clear();
		KGBCMHPKFJI.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NKMFKDOKDIB == null || KAJIADBBMCL == null)
		{
			return;
		}
		List<LLBHOPHKGKI> list = Singleton<MHJIIPMGNOD>.Instance.IFFCOCGLIKG(NKMFKDOKDIB.OPDLOFANENP).OrderBy(HOJKALGLJGK).ToList();
		CS_0024_003C_003E8__locals2.unlockedProtocolIds = new HashSet<uint>(from protocol in Singleton<MHJIIPMGNOD>.Instance.PEDEECDGIAE(NKMFKDOKDIB.APAOOIPBMEJ)
			select protocol.IMEGLDFKOOA);
		foreach (LLBHOPHKGKI item in list)
		{
			BIFCLHKFPCP bIFCLHKFPCP = Singleton<MHJIIPMGNOD>.Instance.CFLALOKCIJH(item.NCJEBBJBGDG);
			if (bIFCLHKFPCP != null && bIFCLHKFPCP.JKCJOPHJBNE.Any((uint effectId) =>
			{
				MKGFCAGOKMA mKGFCAGOKMA = Singleton<MHJIIPMGNOD>.Instance.KPBMLNLBHOJ(effectId);
				return mKGFCAGOKMA == null || !CS_0024_003C_003E8__locals2.unlockedProtocolIds.Contains(mKGFCAGOKMA.IMEGLDFKOOA);
			}))
			{
				continue;
			}
			PNJFNFMIEAA pNJFNFMIEAA = MHGFFEGFPMA(item);
			if (JIPANEIGDOL && pNJFNFMIEAA != PNJFNFMIEAA.NotComplete)
			{
				continue;
			}
			Transform transform = KAJIADBBMCL.DADLGCOOECC();
			if (!(transform == null))
			{
				if (pNJFNFMIEAA == PNJFNFMIEAA.CanReceive && item != null)
				{
					EGAALKPKFJN.Add(item.NCJEBBJBGDG);
				}
				FLLHPFNHGLK fLLHPFNHGLK = new FLLHPFNHGLK(transform);
				fLLHPFNHGLK.PKBKGFGNFBL(item, pNJFNFMIEAA, GIHDLJJCEOL, NDPMFDLCPJD != null, PJMFCLHAJLB, FFDEKLLDJMF);
				fLLHPFNHGLK.AGHHMENBCAK(IDJOLHPECMD: true);
				fLLHPFNHGLK.KABIDMAFIBB(PJMFCLHAJLB);
				NOLLKCKDCEK.Add(fLLHPFNHGLK);
			}
		}
		KGBCMHPKFJI.KJKHOEOBEPE(!JIPANEIGDOL && EGAALKPKFJN.Count > 0);
	}

	private PNJFNFMIEAA MHGFFEGFPMA(LLBHOPHKGKI EPMDFODHKLI)
	{
		if (EPMDFODHKLI == null || EPMDFODHKLI.NCJEBBJBGDG == 0)
		{
			return PNJFNFMIEAA.NotComplete;
		}
		return Singleton<JIOGEJPBIEP>.Instance.LEALLLBDBLN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.DarkovEndGame, EPMDFODHKLI.NCJEBBJBGDG);
	}

	private void FFDEKLLDJMF(MKGFCAGOKMA GMIPMGAEFIL)
	{
		if (NDPMFDLCPJD == null || GMIPMGAEFIL == null)
		{
			return;
		}
		bool flag = PJMFCLHAJLB.TryGetValue(GMIPMGAEFIL.IMEGLDFKOOA, out var value) && value == GMIPMGAEFIL.GIJACPNFDLI;
		NDPMFDLCPJD(GMIPMGAEFIL);
		JDIPBFBLCNK();
		bool flag2 = PJMFCLHAJLB.TryGetValue(GMIPMGAEFIL.IMEGLDFKOOA, out value) && value == GMIPMGAEFIL.GIJACPNFDLI;
		AODEPLLDOAG |= flag != flag2;
		MGKGFNGOLCJ.RemoveWhere((uint NDJODELPCEN) =>
		{
			foreach (uint value2 in PJMFCLHAJLB.Values)
			{
				if (value2 == NDJODELPCEN)
				{
					return false;
				}
			}
			return true;
		});
		if (PJMFCLHAJLB.TryGetValue(GMIPMGAEFIL.IMEGLDFKOOA, out value))
		{
			MGKGFNGOLCJ.Add(value);
		}
		foreach (FLLHPFNHGLK item in NOLLKCKDCEK)
		{
			item.KABIDMAFIBB(PJMFCLHAJLB);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		MDOKDHOMPNJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_GrpClose");
		KGBCMHPKFJI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_ReceiveAll");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
	}

	protected override void FALCDMCOLAO()
	{
		if (NDPMFDLCPJD != null && MGKGFNGOLCJ.Count > 0)
		{
			PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(2025019));
		}
		if (AODEPLLDOAG)
		{
			BLEHGBHDHGI?.Invoke();
		}
		FGNKJMDAMMD();
		EGAALKPKFJN.Clear();
		base.FALCDMCOLAO();
	}
}
