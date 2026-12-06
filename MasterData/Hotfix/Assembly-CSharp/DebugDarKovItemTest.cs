using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Sirenix.OdinInspector;
using UnityEngine;

public class DebugDarKovItemTest : DarKovMonoDebugBase<DebugDarKovItemTest>
{
	[CompilerGenerated]
	private sealed class JONAMOJLIKN
	{
		public uint shardId;

		public int progress;

		public JONAMOJLIKN()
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

		internal void FGHADFOHBOO()
		{
			BDDHEHGFMJL(shardId, progress);
		}
	}

	private const string NKFCJKEFDIC = "道具";

	public uint selectedItemType;

	public uint selectedItemId;

	public uint sendItemCount = 1u;

	private OBKKFMJNPNJ GMHAALCPBBG = OBKKFMJNPNJ.Get;

	private const string CFPNAHLCPDP = "背包";

	private const string JAEKIHJKPNM = "名枪";

	[Range(1f, 5f)]
	public int famousGunShardProgress = 1;

	private const string OOBILFNEGGA = "临时背包测试";

	private const string BIFFKJLKPKP = "临时背包测试/通用参数";

	private const string FPGGCLLKLLC = "临时背包测试/筛选模式";

	private const string FABFIINHKJG = "临时背包测试/重量谜题";

	private const string KFLNHNGDKGJ = "临时背包测试/道具数量谜题";

	public int tempBagTestItemCount = 2;

	public int tempBagTestCapacity = 12;

	public bool tempBagTestSkipLoading = true;

	public uint tempBagTestInteractBagId;

	public int tempBagTestInteractType;

	public LGKMAACCKOO tempBagTestFilterType = LGKMAACCKOO.EsNormal;

	public int tempBagWeightSlotCount = 10;

	public float tempBagWeightMinKg = 8.5f;

	public float tempBagWeightMaxKg = 10.5f;

	public string tempBagItemPuzzlePrompt = "请选择合适的道具";

	public uint tempBagItemPuzzleAnswerItemId;

	public int tempBagItemPuzzleAnswerCount = 2;

	public bool FNOFLNGLJJE => BBPAEBCFJHG.FBPJDDNOMMK;

	public override string NFOHNMBCPAM()
	{
		return "道具测试";
	}

	private void FMIJHFJHJLA()
	{
		if (tempBagItemPuzzleAnswerItemId == 0)
		{
			Debug.LogError("[TempBagGM] 请先配置道具数量谜题的“正确道具Id”。");
			return;
		}
		GPFGFHEHJBG[] dOKEMBADEGH = new GPFGFHEHJBG[1]
		{
			new GPFGFHEHJBG(tempBagItemPuzzleAnswerItemId, Mathf.Max(1, tempBagItemPuzzleAnswerCount))
		};
		FILBJFEGLHE bLBAOLKJKLI = FILBJFEGLHE.MFHDDIMNIHF(tempBagItemPuzzlePrompt, dOKEMBADEGH, KMLGOOCNACD, CPCFBMCJDKA);
		FGANOKIMDGG(bLBAOLKJKLI, BPFHHIAFMNM.ItemPuzzle);
		LEDDGKHKOMM(bLBAOLKJKLI);
	}

	private void HEDBNEFPJNL()
	{
		if (BMILBOOLFKB(out var FJCKKPPFOEF))
		{
			FILBJFEGLHE bLBAOLKJKLI = FILBJFEGLHE.BPIKNDJGMFA(FJCKKPPFOEF, Mathf.Max(1, tempBagTestCapacity), AKHPECBFPNL, tempBagTestSkipLoading);
			FGANOKIMDGG(bLBAOLKJKLI, BPFHHIAFMNM.Standard);
			LEDDGKHKOMM(bLBAOLKJKLI);
		}
	}

	private static bool MLNBOAIGFMN(uint OKIEOHGDNME, out uint EICKOKPLAJM)
	{
		EICKOKPLAJM = 0u;
		LKPKEOCIFAI.LJMPJECCEHB.ForcePreLoadAll();
		List<CKDBDGAELKE> list = LKPKEOCIFAI.LJMPJECCEHB.GetList();
		if (list == null)
		{
			return false;
		}
		foreach (CKDBDGAELKE item in list)
		{
			if (item?.EFFEMOKMGEH == null)
			{
				continue;
			}
			for (int i = 0; i < item.EFFEMOKMGEH.Count; i++)
			{
				if (item.EFFEMOKMGEH[i] == OKIEOHGDNME)
				{
					EICKOKPLAJM = item.HOHEFNPLCLH;
					return EICKOKPLAJM != 0;
				}
			}
		}
		return false;
	}

	private static void BDDHEHGFMJL(uint OKIEOHGDNME, int DEFOAMHMDLH)
	{
		if (!MLNBOAIGFMN(OKIEOHGDNME, out var EICKOKPLAJM))
		{
			Debug.LogError($"[FamousGunShardPerform] 未找到碎片对应的名枪配置, shardId={OKIEOHGDNME}");
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESMainWeaponReceiveDialog, new JKKMFKEACJD.GOBJIPIBJBD
		{
			HOHEFNPLCLH = EICKOKPLAJM,
			MLDOOLDLOHK = OKIEOHGDNME,
			KGCNJCBHGNB = DEFOAMHMDLH
		});
	}

	private void HJGLOBGIJGC()
	{
		BBPAEBCFJHG.FBPJDDNOMMK = !BBPAEBCFJHG.FBPJDDNOMMK;
	}

	private ValueDropdownList<uint> OEBIFHCFNFA()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		if (selectedItemType == 0)
		{
			valueDropdownList.Add("无", 0u);
			return valueDropdownList;
		}
		foreach (DCELPPJBMDK item in OIKKNMIIFIO.GCLMOCACKOK(selectedItemType))
		{
			valueDropdownList.Add(item.MOLMKCBPIAH, item.BJHIGAPDGBP);
		}
		return valueDropdownList;
	}

	private ValueDropdownList<OBKKFMJNPNJ> AAFBKNPPAJA()
	{
		ValueDropdownList<OBKKFMJNPNJ> valueDropdownList = new ValueDropdownList<OBKKFMJNPNJ>();
		if (selectedItemId == 0)
		{
			return valueDropdownList;
		}
		BCIDMEPMAIE bCIDMEPMAIE = LKPKEOCIFAI.FILDPFFGOPC?.GetDataById(selectedItemId);
		if (bCIDMEPMAIE == null)
		{
			return valueDropdownList;
		}
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Get, "获取 / GetAudio", bCIDMEPMAIE.GCOMOELLLIF);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Use, "使用 / UseAudio", bCIDMEPMAIE.EJBDNEOOOBL);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Split, "拆分 / SplotAudio", bCIDMEPMAIE.JPMMILICPHG);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Discard, "丢弃 / DiscardAudio", bCIDMEPMAIE.PLLMDJIMHBK);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Find, "发现 / FindAudio", bCIDMEPMAIE.MOOEFFBJFDK);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Search, "搜索 / SearchAudio", bCIDMEPMAIE.ICIAGOEBPPD);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Drag, "拖拽 / DragAudio", bCIDMEPMAIE.LPCPGKDEKFB);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Release, "释放 / ReleaseAudio", bCIDMEPMAIE.FJEDODFHKPJ);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Equip, "装备 / EquipAudio", bCIDMEPMAIE.ONBLMBBMPLD);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Takeoff, "卸下 / TakeoffAudio", bCIDMEPMAIE.DPNNLHEOGGL);
		JIECLFFBAHE(valueDropdownList, OBKKFMJNPNJ.Transfer, "转移 / TransferAudio", bCIDMEPMAIE.NFBBBBHICIN);
		return valueDropdownList;
	}

	public override FBBHDKMEKOM DMEBMIFKMJC()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void IGAEMBFJFFG(uint KOKKEMABOMA, uint CCFNJIAIHMB)
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is JDLIKLIDHNC)
		{
			LMPEDABGEMK.EFGJEDPMABF($"1#SendItem@{KOKKEMABOMA}@{CCFNJIAIHMB}");
		}
		else
		{
			LMPEDABGEMK.KHBDPPNHLMH($"SendItem@{KOKKEMABOMA}@{CCFNJIAIHMB}");
		}
	}

	private static void LEDDGKHKOMM(FILBJFEGLHE BLBAOLKJKLI)
	{
		string PGJKIKKCAPJ = ((BLBAOLKJKLI == null) ? "TempBagOpenParam is null." : string.Empty);
		if (BLBAOLKJKLI == null || !BLBAOLKJKLI.PMHNADPCLIN(out PGJKIKKCAPJ))
		{
			Debug.LogError("[TempBagGM] 打开参数无效: " + PGJKIKKCAPJ);
			return;
		}
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<JDOEBBAABDG>(LODPNJFOIBN.UIESPlayerDetailsPanel) != null)
		{
			Debug.LogWarning("[TempBagGM] 角色详情面板已经打开，请先点击“关闭角色详情面板”再切换模式。");
			return;
		}
		Debug.Log($"[TempBagGM] Open mode={BLBAOLKJKLI.BFPDEPBEOAK}, capacity={BLBAOLKJKLI.FEOHJKIIAIF}, " + $"interactBagId={BLBAOLKJKLI.ALHIJNLHOHE}, interactType={BLBAOLKJKLI.DGMKMLBJDDM}");
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESPlayerDetailsPanel, BLBAOLKJKLI);
	}

	private void MGKBNNFOBCA()
	{
		JONAMOJLIKN CS_0024_003C_003E8__locals5 = new JONAMOJLIKN();
		if (selectedItemId == 0)
		{
			return;
		}
		NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
		DDNJKCJGEKB dDNJKCJGEKB = DMAIBPDOCDD.CINPAIOLNBD;
		if (nOIBENINIII != null && dDNJKCJGEKB != null)
		{
			CS_0024_003C_003E8__locals5.shardId = selectedItemId;
			CS_0024_003C_003E8__locals5.progress = Mathf.Clamp(famousGunShardProgress, 1, 5);
			GLPOFEKIJNM gLPOFEKIJNM = new GLPOFEKIJNM();
			gLPOFEKIJNM.MGMLFPBAKDG = new uint[1] { CS_0024_003C_003E8__locals5.shardId };
			gLPOFEKIJNM.IBEOOLBAGLA = nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI;
			gLPOFEKIJNM.NPBJLBJAAOK = nOIBENINIII.COAJIAIFHLN.KJHBGFCCFCE;
			gLPOFEKIJNM.KKGEHCPMFDC = nOIBENINIII;
			gLPOFEKIJNM.KNGEEAGMJOE = () =>
			{
				BDDHEHGFMJL(CS_0024_003C_003E8__locals5.shardId, CS_0024_003C_003E8__locals5.progress);
			};
			GLPOFEKIJNM oIPNMIIEPGM = gLPOFEKIJNM;
			dDNJKCJGEKB.JNKMEMGLAID(PKCCHEMPLAH.FamousGunShardDrop, oIPNMIIEPGM, out var _);
		}
	}

	private static void CPCFBMCJDKA()
	{
		Debug.Log("[TempBagGM] OnCloseCallback");
	}

	private void NACPOJCGGLG()
	{
		if (BMILBOOLFKB(out var FJCKKPPFOEF))
		{
			FILBJFEGLHE bLBAOLKJKLI = FILBJFEGLHE.CLIDBFGOCAH(FJCKKPPFOEF, Mathf.Max(1, tempBagTestCapacity), new LGKMAACCKOO[1] { tempBagTestFilterType }, AKHPECBFPNL, tempBagTestSkipLoading);
			FGANOKIMDGG(bLBAOLKJKLI, BPFHHIAFMNM.Filtered);
			LEDDGKHKOMM(bLBAOLKJKLI);
		}
	}

	private static void AKHPECBFPNL(List<HIHIFAFGBPG> FJCKKPPFOEF)
	{
		Debug.Log($"[TempBagGM] RefreshCallback itemCount={FJCKKPPFOEF?.Count ?? 0}");
	}

	private ValueDropdownList<uint> EDFNMGPPBOH()
	{
		ValueDropdownList<uint> valueDropdownList = new ValueDropdownList<uint>();
		foreach (DCELPPJBMDK item in OIKKNMIIFIO.BIPMHGJHNMN())
		{
			valueDropdownList.Add(item.MOLMKCBPIAH, item.BJHIGAPDGBP);
		}
		return valueDropdownList;
	}

	private static void KMLGOOCNACD(BDIKAMILMMF FKBHFFLLKGE)
	{
		MLJMBAEDINK mLJMBAEDINK = FKBHFFLLKGE.AOKHNOKFMIC;
		Debug.Log($"[TempBagGM] PuzzleEvent kind={FKBHFFLLKGE.HPJHGCMDJAB}, " + $"filled={mLJMBAEDINK?.NNDHJNFGJMG ?? 0}/{mLJMBAEDINK?.LMCDLMLGMNE ?? 0}, " + $"weight={mLJMBAEDINK?.AKNLJJCPCKP ?? 0f:0.0}, solved={mLJMBAEDINK?.JJOMGDBIABB ?? false}");
	}

	private void DACOKMJFMAM()
	{
		if (!Application.isPlaying || selectedItemId == 0)
		{
			Debug.LogWarning("[ItemAudioTest] Enter Play Mode and select an item first.");
			return;
		}
		foreach (ValueDropdownItem<OBKKFMJNPNJ> item in AAFBKNPPAJA())
		{
			if (item.Value == GMHAALCPBBG)
			{
				Debug.Log($"[ItemAudioTest] Play itemId={selectedItemId}, cue={GMHAALCPBBG}");
				new FNDELNPLAFC().FPAPOHKMACF(GMHAALCPBBG, selectedItemId);
				return;
			}
		}
		Debug.LogWarning($"[ItemAudioTest] No configured audio for itemId={selectedItemId}, cue={GMHAALCPBBG}. Select an available audio type.");
	}

	private static void JIECLFFBAHE(ValueDropdownList<OBKKFMJNPNJ> NJABPDAJKEF, OBKKFMJNPNJ IPOOHDCBDBG, string LOFOELMBDBM, uint CFOJAGIBLJB)
	{
		if (CFOJAGIBLJB != 0)
		{
			NJABPDAJKEF.Add($"{LOFOELMBDBM} ({CFOJAGIBLJB})", IPOOHDCBDBG);
		}
	}

	private void EHEKKEOBFEL()
	{
		if (selectedItemId != 0)
		{
			IGAEMBFJFFG(selectedItemId, sendItemCount);
		}
	}

	private void FGANOKIMDGG(FILBJFEGLHE BLBAOLKJKLI, BPFHHIAFMNM GDOKHMHOCKH)
	{
		BLBAOLKJKLI.BFPDEPBEOAK = GDOKHMHOCKH;
		BLBAOLKJKLI.FMNJBOAOHEJ = $"DebugDarKovItemTest/{GDOKHMHOCKH}";
		BLBAOLKJKLI.ALHIJNLHOHE = tempBagTestInteractBagId;
		BLBAOLKJKLI.DGMKMLBJDDM = tempBagTestInteractType;
	}

	private void ALDJHAIHFFF()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIESPlayerDetailsPanel);
	}

	private void NMMNEHBOBMI()
	{
		int hPHAFMGIFKK = Mathf.Max(1, tempBagWeightSlotCount);
		float num = Mathf.Max(0f, tempBagWeightMinKg);
		float mIDGCGLFIIM = Mathf.Max(num, tempBagWeightMaxKg);
		FILBJFEGLHE bLBAOLKJKLI = FILBJFEGLHE.GIDOEIHHHNC(hPHAFMGIFKK, num, mIDGCGLFIIM, KMLGOOCNACD, CPCFBMCJDKA);
		FGANOKIMDGG(bLBAOLKJKLI, BPFHHIAFMNM.WeightPuzzle);
		LEDDGKHKOMM(bLBAOLKJKLI);
	}

	private bool BMILBOOLFKB(out List<HIHIFAFGBPG> FJCKKPPFOEF)
	{
		FJCKKPPFOEF = null;
		if (selectedItemId == 0)
		{
			Debug.LogError("[TempBagGM] 请先在“道具”分组选择测试道具Id。");
			return false;
		}
		FJCKKPPFOEF = new List<HIHIFAFGBPG>
		{
			new HIHIFAFGBPG(selectedItemId, Mathf.Max(1, tempBagTestItemCount), DateTime.UtcNow.Ticks, 0, 0, 0, 0, 0, 0, 0, MDGMOALONOI: false, 0u, 0uL)
		};
		return true;
	}
}
