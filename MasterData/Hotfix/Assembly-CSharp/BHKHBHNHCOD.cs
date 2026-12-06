using System.Collections.Generic;
using System.Globalization;
using CommonFrameWork;
using GF.DarKov.AVG;

public static class BHKHBHNHCOD
{
	private const uint HDHCHEBMPDO = 5u;

	public static bool PFMOKNBCNKK(GDFEHAAFFIP HDJIJGPCHHM, out IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB)
	{
		List<DarKovAVGBacklogEntry> list = (List<DarKovAVGBacklogEntry>)(IINEHHIDJBB = new List<DarKovAVGBacklogEntry>());
		if (HDJIJGPCHHM == null || (HDJIJGPCHHM.NLCEOGLCJCH != GDFEHAAFFIP.JLADLNFPNMA.MainQuest && HDJIJGPCHHM.NLCEOGLCJCH != GDFEHAAFFIP.JLADLNFPNMA.SideQuest))
		{
			return false;
		}
		HashSet<uint> hMCKGIABEOB = new HashSet<uint>();
		HashSet<uint> jAMBFJILCAB = new HashSet<uint>();
		CAAAAEAKCDF(HDJIJGPCHHM.LJAGHNDEDCH, hMCKGIABEOB, jAMBFJILCAB, list);
		CAAAAEAKCDF(HDJIJGPCHHM.BFANOJMOAPK, hMCKGIABEOB, jAMBFJILCAB, list);
		return list.Count > 0;
	}

	private static bool DNOHPKNLCDL(uint KANBFHACCCK, out IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB)
	{
		if (!new OCFCBBLHGHM().NCHMKAODIHA(KANBFHACCCK, out var NMLOGDNDIPP, out var _) || NMLOGDNDIPP == null || PAMEMNNBLIG.MIAJHEKJIMG(NMLOGDNDIPP) != EFMHHANNLLE.FullScreen)
		{
			IINEHHIDJBB = null;
			return false;
		}
		List<DarKovAVGBacklogEntry> list = new List<DarKovAVGBacklogEntry>();
		for (int i = 0; i < NMLOGDNDIPP.pages.Count; i++)
		{
			FEDLOEJFPGH(list, NMLOGDNDIPP.pages.get_Item(i)?.dialogue);
		}
		IINEHHIDJBB = list;
		return list.Count > 0;
	}

	private static void HFEIJIFPIAJ(IEnumerable<uint> AGOMLFNFEMC, HashSet<uint> HMCKGIABEOB, HashSet<uint> JAMBFJILCAB, List<DarKovAVGBacklogEntry> PLDNADKNAIA)
	{
		if (AGOMLFNFEMC == null)
		{
			return;
		}
		foreach (uint item in AGOMLFNFEMC)
		{
			if (item == 0 || !HMCKGIABEOB.Add(item))
			{
				continue;
			}
			HMJHIDBDFAK dataById = LKPKEOCIFAI.GKJLPENCPHJ.GetDataById(item);
			if (dataById != null && dataById.PAPJDGEPNMB == 5 && uint.TryParse(dataById.MLFAICGELIL, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result) && result != 0 && !JAMBFJILCAB.Contains(result) && DNOHPKNLCDL(result, out var IINEHHIDJBB))
			{
				JAMBFJILCAB.Add(result);
				for (int i = 0; i < IINEHHIDJBB.Count; i++)
				{
					PLDNADKNAIA.Add(IINEHHIDJBB.get_Item(i));
				}
			}
		}
	}

	public static bool PFMOKNBCNKK(GHCJGELIJML BBBCBJOMFIE, out IReadOnlyList<DarKovAVGBacklogEntry> IINEHHIDJBB)
	{
		List<DarKovAVGBacklogEntry> list = (List<DarKovAVGBacklogEntry>)(IINEHHIDJBB = new List<DarKovAVGBacklogEntry>());
		if (BBBCBJOMFIE == null || (BBBCBJOMFIE.NLCEOGLCJCH != KLHLNPFLBCH.Main && BBBCBJOMFIE.NLCEOGLCJCH != KLHLNPFLBCH.Side))
		{
			return false;
		}
		HashSet<uint> hMCKGIABEOB = new HashSet<uint>();
		HashSet<uint> jAMBFJILCAB = new HashSet<uint>();
		for (int i = 0; i < BBBCBJOMFIE.CPKAEMIMMKK.Count; i++)
		{
			BAFGDOHJGHK bAFGDOHJGHK = BBBCBJOMFIE.CPKAEMIMMKK.get_Item(i);
			if (bAFGDOHJGHK != null && bAFGDOHJGHK.CHBHOPHEGHL)
			{
				HFEIJIFPIAJ(bAFGDOHJGHK.ALMBAJMCLLP, hMCKGIABEOB, jAMBFJILCAB, list);
				HFEIJIFPIAJ(bAFGDOHJGHK.KMDKADMHKCE, hMCKGIABEOB, jAMBFJILCAB, list);
			}
		}
		return list.Count > 0;
	}

	private static void CAAAAEAKCDF(IEnumerable<HGMFEIEDOKA> FCCLKAPJDNH, HashSet<uint> HMCKGIABEOB, HashSet<uint> JAMBFJILCAB, List<DarKovAVGBacklogEntry> PLDNADKNAIA)
	{
		if (FCCLKAPJDNH == null)
		{
			return;
		}
		foreach (HGMFEIEDOKA item in FCCLKAPJDNH)
		{
			if (item != null && item.HNOBDDMAMNP != null && item.ANCLLGMIGPE())
			{
				HFEIJIFPIAJ(item.HNOBDDMAMNP.KCKIAJDCBPA, HMCKGIABEOB, JAMBFJILCAB, PLDNADKNAIA);
				HFEIJIFPIAJ(item.HNOBDDMAMNP.GADFCKHHHOE, HMCKGIABEOB, JAMBFJILCAB, PLDNADKNAIA);
			}
		}
	}

	private static void FEDLOEJFPGH(List<DarKovAVGBacklogEntry> IINEHHIDJBB, DarKovAVGDialogueLine ODKPJDPIGOE)
	{
		if (ODKPJDPIGOE == null)
		{
			return;
		}
		string text = ((Singleton<AccountNetCmdHandler>.Instance != null && Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1 && !string.IsNullOrWhiteSpace(ODKPJDPIGOE.femaleText)) ? ODKPJDPIGOE.femaleText : ODKPJDPIGOE.text);
		if (!string.IsNullOrWhiteSpace(text))
		{
			string text2 = FMKGMFKNLAO.JLMICOGNMBA(ODKPJDPIGOE.displayName?.Trim());
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = (string.IsNullOrWhiteSpace(ODKPJDPIGOE.speaker) ? "旁白" : ODKPJDPIGOE.speaker.Trim());
			}
			IINEHHIDJBB.Add(new DarKovAVGBacklogEntry(NPKCMHBECDP.Dialogue, ODKPJDPIGOE.lineId, text2, text));
		}
	}
}
