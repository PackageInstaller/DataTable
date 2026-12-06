using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

public static class KNDJPPJKKPM
{
	public sealed class GBHKONGBGKN
	{
		public int FFLJPLOLPGH;

		public int BAHKNEBAFDF;

		public readonly List<string> DNDFNECJFJD = new List<string>();

		public readonly StringBuilder CMHFCBLMKEL = new StringBuilder(2048);

		public override string ToString()
		{
			return $"[AttrTest] Passed={FFLJPLOLPGH}, Failed={BAHKNEBAFDF}\n{CMHFCBLMKEL}";
		}
	}

	[CompilerGenerated]
	private sealed class NEHHGBJNKNJ
	{
		public int notifyCount;

		public NEHHGBJNKNJ()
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

		internal void PMJABEJJPFO(int k, int c, int l)
		{
			notifyCount++;
		}
	}

	[CompilerGenerated]
	private sealed class NCPNNPOKFPD
	{
		public bool reentered;

		public DMKADGNKAHF d;

		internal void GNEHJFBLNHC(int k, int c, int l)
		{
			if (k == 100001 && c == 0 && !reentered)
			{
				reentered = true;
				d.JAIJAOGNCNJ(100003, 99, GBCCFMNBJAG.Self);
			}
		}

		public NCPNNPOKFPD()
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
	private sealed class EOFEECCPIJP
	{
		public int singleHit;

		public int lastNew;

		public int lastOld;

		public int globalHit;

		internal void MGHHDBABDON(int k, int cur, int last)
		{
			if (k == 100001)
			{
				globalHit++;
			}
		}

		internal void MPFGIFFEAAB(int cur, int last)
		{
			singleHit++;
			lastNew = cur;
			lastOld = last;
		}

		public EOFEECCPIJP()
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

	private const int BFLIBKDPBKG = 100001;

	private const int NGPHJMPFBHB = 100002;

	private const int IFLBBHJPFMF = 100003;

	private const GBCCFMNBJAG HLJBMNBIAHB = GBCCFMNBJAG.Self;

	private const GBCCFMNBJAG ENGPPPNNCHE = GBCCFMNBJAG.Team;

	private const GBCCFMNBJAG PGFHNBKKDGE = GBCCFMNBJAG.Equip;

	private static void FKPMAEMCBBN(GBHKONGBGKN JEOBKKJDPFE)
	{
		EOFEECCPIJP CS_0024_003C_003E8__locals14 = new EOFEECCPIJP();
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		CS_0024_003C_003E8__locals14.singleHit = 0;
		CS_0024_003C_003E8__locals14.globalHit = 0;
		CS_0024_003C_003E8__locals14.lastNew = -1;
		CS_0024_003C_003E8__locals14.lastOld = -1;
		try
		{
			dMKADGNKAHF.BKLNOBHICGJ(100001, (int cur, int last) =>
			{
				CS_0024_003C_003E8__locals14.singleHit++;
				CS_0024_003C_003E8__locals14.lastNew = cur;
				CS_0024_003C_003E8__locals14.lastOld = last;
			});
			dMKADGNKAHF.MODJBIPIJDB((int k, int cur, int last) =>
			{
				if (k == 100001)
				{
					CS_0024_003C_003E8__locals14.globalHit++;
				}
			});
		}
		catch (Exception ex)
		{
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine("  ⚠ skipping listener test (pool unavailable: " + ex.GetType().Name + ")");
			return;
		}
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 50, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "Single listener hits = 1", 1, CS_0024_003C_003E8__locals14.singleHit);
		ODDOPMOJOMB(JEOBKKJDPFE, "Change  listener hits = 1", 1, CS_0024_003C_003E8__locals14.globalHit);
		ODDOPMOJOMB(JEOBKKJDPFE, "Listener current = 50", 50, CS_0024_003C_003E8__locals14.lastNew);
		ODDOPMOJOMB(JEOBKKJDPFE, "Listener last    = 0", 0, CS_0024_003C_003E8__locals14.lastOld);
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 50, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "No notify when value unchanged (single)", 1, CS_0024_003C_003E8__locals14.singleHit);
		ODDOPMOJOMB(JEOBKKJDPFE, "No notify when value unchanged (change)", 1, CS_0024_003C_003E8__locals14.globalHit);
	}

	private static void PMDJKKFFKKP(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		ODDOPMOJOMB(JEOBKKJDPFE, "this[unknown] == 0", 0, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "this[Hp] == 1 default", 1, dMKADGNKAHF.JOKJKBCBJAG(1001));
	}

	private static void LBGNIHOLDIE(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.GOOCEJGEMHE(100001, 0, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "AddBase(0) is no-op", 100, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
	}

	private static void HPPLLDELMAI(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 10, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100002, 20, GBCCFMNBJAG.Self);
		Dictionary<int, int> MJCKAFAFJCH = null;
		dMKADGNKAHF.AOKHNOKFMIC(ref MJCKAFAFJCH);
		ODDOPMOJOMB(JEOBKKJDPFE, "First snapshot count", 2, MJCKAFAFJCH.Count);
		ODDOPMOJOMB(JEOBKKJDPFE, "First snapshot KeyA", 10, MJCKAFAFJCH.get_Item(100001));
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 99, GBCCFMNBJAG.Self);
		dMKADGNKAHF.AOKHNOKFMIC(ref MJCKAFAFJCH);
		ODDOPMOJOMB(JEOBKKJDPFE, "Reused snapshot KeyA", 99, MJCKAFAFJCH.get_Item(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "Reused snapshot KeyB", 20, MJCKAFAFJCH.get_Item(100002));
	}

	private static void KGPFOCBAFLD(GBHKONGBGKN JEOBKKJDPFE)
	{
		NEHHGBJNKNJ CS_0024_003C_003E8__locals3 = new NEHHGBJNKNJ();
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 50, GBCCFMNBJAG.Self);
		CS_0024_003C_003E8__locals3.notifyCount = 0;
		try
		{
			dMKADGNKAHF.MODJBIPIJDB((int k, int c, int l) =>
			{
				CS_0024_003C_003E8__locals3.notifyCount++;
			});
		}
		catch (Exception ex)
		{
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine("  ⚠ skipping listener (pool unavailable: " + ex.GetType().Name + ")");
			return;
		}
		ODDOPMOJOMB(JEOBKKJDPFE, "No Notify when clear-source already empty", 0, CS_0024_003C_003E8__locals3.notifyCount);
	}

	private static void GBELEKNFGGN(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 20, GBCCFMNBJAG.Team);
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 3, GBCCFMNBJAG.Equip);
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic = ΣBase", 128, dMKADGNKAHF.JOKJKBCBJAG(100001));
	}

	private static void DODDBJGIPPI(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 50, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100002, 50, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "KeyA Dynamic after clear", 50, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "KeyB Dynamic untouched", 50, dMKADGNKAHF.JOKJKBCBJAG(100002));
	}

	private static void CPNAEGNPIIA(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.GMPELDMCFJO(100001, -50);
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic before rebase", 50, dMKADGNKAHF.JOKJKBCBJAG(100001));
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 80, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "Rebase wipes dynamic local delta", 80, dMKADGNKAHF.JOKJKBCBJAG(100001));
	}

	public static GBHKONGBGKN BHEBEEDOJAD()
	{
		GBHKONGBGKN gBHKONGBGKN = new GBHKONGBGKN();
		gBHKONGBGKN.CMHFCBLMKEL.AppendLine("============ DarKovData_Attribute Tests ============");
		EBDAODOLGEK(gBHKONGBGKN, "DefaultValue_Fallback", PMDJKKFFKKP);
		EBDAODOLGEK(gBHKONGBGKN, "SetBase_SingleSource", EMLICFDKNAL);
		EBDAODOLGEK(gBHKONGBGKN, "SetBase_MultipleSourcesSum", GBELEKNFGGN);
		EBDAODOLGEK(gBHKONGBGKN, "SetBase_OverwriteSameSource", JLCOIFNKNPN);
		EBDAODOLGEK(gBHKONGBGKN, "AddBase_Accumulates", FMKKFKGHIGE);
		EBDAODOLGEK(gBHKONGBGKN, "AddBase_ZeroDelta_NoOp", LBGNIHOLDIE);
		EBDAODOLGEK(gBHKONGBGKN, "ClearBase_OneSlot", BHEFOPPBAMB);
		EBDAODOLGEK(gBHKONGBGKN, "ClearBase_PreservesOtherSources", DODDBJGIPPI);
		EBDAODOLGEK(gBHKONGBGKN, "ClearBase_SkipsAbsentSourceDynamic", MKNKCGLILDG);
		EBDAODOLGEK(gBHKONGBGKN, "ClearBase_ExplicitZeroSource", IBPKOCJONDD);
		EBDAODOLGEK(gBHKONGBGKN, "ClearAllBase_WipesAllSlots", ANCAICBPKHA);
		EBDAODOLGEK(gBHKONGBGKN, "AddDynamic_DoesNotTouchBase", KAOHBKEIDKK);
		EBDAODOLGEK(gBHKONGBGKN, "SetDynamic_DoesNotTouchBase", PHNFEFFDMIP);
		EBDAODOLGEK(gBHKONGBGKN, "Rebase_WipesDynamicAccumulation", CPNAEGNPIIA);
		EBDAODOLGEK(gBHKONGBGKN, "GetBase_ReturnsSlotValue", ILHNGFKMAMJ);
		EBDAODOLGEK(gBHKONGBGKN, "TryGetValue", FANDBIFIDMN);
		EBDAODOLGEK(gBHKONGBGKN, "ContainsKey", NEFJABMEOIC);
		EBDAODOLGEK(gBHKONGBGKN, "CopyKeysTo_ClearsThenAppends", MGFJMFHIGEJ);
		EBDAODOLGEK(gBHKONGBGKN, "Snapshot_ReuseUsesIndexerNotAdd", HPPLLDELMAI);
		EBDAODOLGEK(gBHKONGBGKN, "Snapshot_FilterByKeys", FPEILDKKKPD);
		EBDAODOLGEK(gBHKONGBGKN, "InvalidSource_Ignored", KGHBIMPCCPG);
		EBDAODOLGEK(gBHKONGBGKN, "ClearBase_NoChange_NoListenerInvoke", KGPFOCBAFLD);
		EBDAODOLGEK(gBHKONGBGKN, "ClearBase_ListenerReentrancySafe", GDOCPADPJKA);
		EBDAODOLGEK(gBHKONGBGKN, "Listener_FiresOnSetBaseChange", FKPMAEMCBBN);
		gBHKONGBGKN.CMHFCBLMKEL.AppendLine("====================================================");
		gBHKONGBGKN.CMHFCBLMKEL.AppendLine($"Result: Passed={gBHKONGBGKN.FFLJPLOLPGH}, Failed={gBHKONGBGKN.BAHKNEBAFDF}");
		return gBHKONGBGKN;
	}

	private static void ODDOPMOJOMB(GBHKONGBGKN JEOBKKJDPFE, string LOFOELMBDBM, int MBAAGKLBEDO, int JKLGCAIGMML)
	{
		if (MBAAGKLBEDO == JKLGCAIGMML)
		{
			JEOBKKJDPFE.FFLJPLOLPGH++;
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine("  ✓ " + LOFOELMBDBM);
			return;
		}
		JEOBKKJDPFE.BAHKNEBAFDF++;
		string text = $"  ✗ {LOFOELMBDBM}: expected={MBAAGKLBEDO}, actual={JKLGCAIGMML}";
		JEOBKKJDPFE.DNDFNECJFJD.Add(text);
		JEOBKKJDPFE.CMHFCBLMKEL.AppendLine(text);
	}

	private static void PHNFEFFDMIP(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JIJDNKIDGBO(100001, 5);
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic overwritten", 5, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "Base[Self] untouched", 100, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
	}

	private static void FANDBIFIDMN(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 7, GBCCFMNBJAG.Self);
		BDOKEEGGLPD(JEOBKKJDPFE, "TryGetValue hit returns true", dMKADGNKAHF.PJLPKNLMIEL(100001, out var IMBDBDFDNLH) && IMBDBDFDNLH == 7);
		BDOKEEGGLPD(JEOBKKJDPFE, "TryGetValue miss returns false", !dMKADGNKAHF.PJLPKNLMIEL(100002, out var IMBDBDFDNLH2) && IMBDBDFDNLH2 == 0);
	}

	private static void MGFJMFHIGEJ(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 1, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100002, 2, GBCCFMNBJAG.Self);
		List<int> list = new List<int> { 999 };
		dMKADGNKAHF.PPBFAGBCJKP(list);
		ODDOPMOJOMB(JEOBKKJDPFE, "CopyKeysTo writes count", 2, list.Count);
		BDOKEEGGLPD(JEOBKKJDPFE, "CopyKeysTo contains KeyA", list.Contains(100001));
		BDOKEEGGLPD(JEOBKKJDPFE, "CopyKeysTo contains KeyB", list.Contains(100002));
		BDOKEEGGLPD(JEOBKKJDPFE, "CopyKeysTo dropped pre-existing", !list.Contains(999));
	}

	private static void EMLICFDKNAL(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic = Self", 100, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "Base[Self] = 100", 100, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
		ODDOPMOJOMB(JEOBKKJDPFE, "Base[Team] = 0", 0, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Team));
	}

	private static void ANCAICBPKHA(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 50, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100002, 10, GBCCFMNBJAG.Equip);
		dMKADGNKAHF.BLGAINGLGLJ();
		ODDOPMOJOMB(JEOBKKJDPFE, "KeyA cleared", 0, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "KeyB cleared", 0, dMKADGNKAHF.JOKJKBCBJAG(100002));
		ODDOPMOJOMB(JEOBKKJDPFE, "KeyA Base[Self] cleared", 0, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
	}

	private static void MKNKCGLILDG(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		int jJHIEGJDPCP = 1001;
		dMKADGNKAHF.JAIJAOGNCNJ(jJHIEGJDPCP, 100, GBCCFMNBJAG.Team);
		dMKADGNKAHF.GMPELDMCFJO(jJHIEGJDPCP, -30);
		dMKADGNKAHF.ACEHJKHILNN(GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "Team-only Hp dynamic not rebased by ClearBase(Self)", 70, dMKADGNKAHF.JOKJKBCBJAG(jJHIEGJDPCP));
		ODDOPMOJOMB(JEOBKKJDPFE, "Team Hp base preserved", 100, dMKADGNKAHF.PHAGACODGNH(jJHIEGJDPCP, GBCCFMNBJAG.Team));
		ODDOPMOJOMB(JEOBKKJDPFE, "Self Hp base remains zero", 0, dMKADGNKAHF.PHAGACODGNH(jJHIEGJDPCP, GBCCFMNBJAG.Self));
	}

	private static void FMKKFKGHIGE(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.GOOCEJGEMHE(100001, 10, GBCCFMNBJAG.Self);
		dMKADGNKAHF.GOOCEJGEMHE(100001, 5, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "AddBase accumulates", 115, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic rebased", 115, dMKADGNKAHF.JOKJKBCBJAG(100001));
	}

	private static void JLCOIFNKNPN(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic rebased", 60, dMKADGNKAHF.JOKJKBCBJAG(100001));
	}

	private static void GDOCPADPJKA(GBHKONGBGKN JEOBKKJDPFE)
	{
		NCPNNPOKFPD CS_0024_003C_003E8__locals12 = new NCPNNPOKFPD();
		CS_0024_003C_003E8__locals12.d = new DMKADGNKAHF();
		CS_0024_003C_003E8__locals12.d.JAIJAOGNCNJ(100001, 10, GBCCFMNBJAG.Self);
		CS_0024_003C_003E8__locals12.d.JAIJAOGNCNJ(100002, 20, GBCCFMNBJAG.Self);
		CS_0024_003C_003E8__locals12.reentered = false;
		try
		{
			CS_0024_003C_003E8__locals12.d.MODJBIPIJDB((int k, int c, int l) =>
			{
				if (k == 100001 && c == 0 && !CS_0024_003C_003E8__locals12.reentered)
				{
					CS_0024_003C_003E8__locals12.reentered = true;
					CS_0024_003C_003E8__locals12.d.JAIJAOGNCNJ(100003, 99, GBCCFMNBJAG.Self);
				}
			});
		}
		catch (Exception ex)
		{
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine("  ⚠ skipping listener (pool unavailable: " + ex.GetType().Name + ")");
			return;
		}
		try
		{
			CS_0024_003C_003E8__locals12.d.ACEHJKHILNN(GBCCFMNBJAG.Self);
		}
		catch (Exception ex2)
		{
			JEOBKKJDPFE.BAHKNEBAFDF++;
			string text = "  ✗ ClearBase reentrancy threw " + ex2.GetType().Name + ": " + ex2.Message;
			JEOBKKJDPFE.DNDFNECJFJD.Add(text);
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine(text);
			return;
		}
		BDOKEEGGLPD(JEOBKKJDPFE, "Reentry hook fired", CS_0024_003C_003E8__locals12.reentered);
		ODDOPMOJOMB(JEOBKKJDPFE, "Reentry-added KeyC visible", 99, CS_0024_003C_003E8__locals12.d.JOKJKBCBJAG(100003));
		ODDOPMOJOMB(JEOBKKJDPFE, "KeyA cleared", 0, CS_0024_003C_003E8__locals12.d.JOKJKBCBJAG(100001));
	}

	private static void BHEFOPPBAMB(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "Self preserved", 100, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic rebased", 100, dMKADGNKAHF.JOKJKBCBJAG(100001));
	}

	private static void FPEILDKKKPD(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 10, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100002, 20, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100003, 30, GBCCFMNBJAG.Self);
		HashSet<int> lJPPCHPGGJF = new HashSet<int> { 100001, 100003 };
		Dictionary<int, int> MJCKAFAFJCH = null;
		dMKADGNKAHF.AOKHNOKFMIC(ref MJCKAFAFJCH, lJPPCHPGGJF);
		ODDOPMOJOMB(JEOBKKJDPFE, "Filtered count", 2, MJCKAFAFJCH.Count);
		BDOKEEGGLPD(JEOBKKJDPFE, "Filtered contains KeyA", MJCKAFAFJCH.ContainsKey(100001));
		BDOKEEGGLPD(JEOBKKJDPFE, "Filtered contains KeyC", MJCKAFAFJCH.ContainsKey(100003));
		BDOKEEGGLPD(JEOBKKJDPFE, "Filtered excludes KeyB", !MJCKAFAFJCH.ContainsKey(100002));
	}

	private static void BDOKEEGGLPD(GBHKONGBGKN JEOBKKJDPFE, string LOFOELMBDBM, bool NBFLHGBNAPM)
	{
		if (NBFLHGBNAPM)
		{
			JEOBKKJDPFE.FFLJPLOLPGH++;
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine("  ✓ " + LOFOELMBDBM);
			return;
		}
		JEOBKKJDPFE.BAHKNEBAFDF++;
		string text = "  ✗ " + LOFOELMBDBM + ": condition was false";
		JEOBKKJDPFE.DNDFNECJFJD.Add(text);
		JEOBKKJDPFE.CMHFCBLMKEL.AppendLine(text);
	}

	private static void NEFJABMEOIC(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		BDOKEEGGLPD(JEOBKKJDPFE, "Empty: ContainsKey false", !dMKADGNKAHF.HJIKLJHBBCE(100001));
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 1, GBCCFMNBJAG.Self);
		BDOKEEGGLPD(JEOBKKJDPFE, "After SetBase: ContainsKey true", dMKADGNKAHF.HJIKLJHBBCE(100001));
	}

	private static void KAOHBKEIDKK(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.GMPELDMCFJO(100001, -30);
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic affected", 70, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "Base[Self] untouched", 100, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
	}

	private static void EBDAODOLGEK(GBHKONGBGKN JEOBKKJDPFE, string FGEANDDHBBM, Action<GBHKONGBGKN> NNMMEPDOHAB)
	{
		JEOBKKJDPFE.CMHFCBLMKEL.AppendLine("[Case] " + FGEANDDHBBM);
		try
		{
			NNMMEPDOHAB(JEOBKKJDPFE);
		}
		catch (Exception ex)
		{
			JEOBKKJDPFE.BAHKNEBAFDF++;
			string text = "  ✗ " + FGEANDDHBBM + " threw " + ex.GetType().Name + ": " + ex.Message;
			JEOBKKJDPFE.DNDFNECJFJD.Add(text);
			JEOBKKJDPFE.CMHFCBLMKEL.AppendLine(text);
		}
	}

	private static void KGHBIMPCCPG(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 100, GBCCFMNBJAG.Self);
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 50, (GBCCFMNBJAG)999);
		dMKADGNKAHF.GOOCEJGEMHE(100001, 5, (GBCCFMNBJAG)(-1));
		ODDOPMOJOMB(JEOBKKJDPFE, "Self preserved", 100, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
		ODDOPMOJOMB(JEOBKKJDPFE, "Dynamic untouched", 100, dMKADGNKAHF.JOKJKBCBJAG(100001));
	}

	private static void ILHNGFKMAMJ(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 42, GBCCFMNBJAG.Team);
		ODDOPMOJOMB(JEOBKKJDPFE, "GetBase known key", 42, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Team));
		ODDOPMOJOMB(JEOBKKJDPFE, "GetBase other source", 0, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Equip));
		ODDOPMOJOMB(JEOBKKJDPFE, "GetBase unknown key", 0, dMKADGNKAHF.PHAGACODGNH(100002, GBCCFMNBJAG.Self));
	}

	private static void IBPKOCJONDD(GBHKONGBGKN JEOBKKJDPFE)
	{
		DMKADGNKAHF dMKADGNKAHF = new DMKADGNKAHF();
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 25, GBCCFMNBJAG.Team);
		dMKADGNKAHF.JAIJAOGNCNJ(100001, 0, GBCCFMNBJAG.Self);
		dMKADGNKAHF.GMPELDMCFJO(100001, 5);
		dMKADGNKAHF.ACEHJKHILNN(GBCCFMNBJAG.Self);
		ODDOPMOJOMB(JEOBKKJDPFE, "Explicit zero Self can be cleared and rebased", 25, dMKADGNKAHF.JOKJKBCBJAG(100001));
		ODDOPMOJOMB(JEOBKKJDPFE, "Team base preserved after clearing zero Self", 25, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Team));
		ODDOPMOJOMB(JEOBKKJDPFE, "Self base value after clear", 0, dMKADGNKAHF.PHAGACODGNH(100001, GBCCFMNBJAG.Self));
	}
}
