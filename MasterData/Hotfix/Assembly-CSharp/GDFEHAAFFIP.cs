using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;

public class GDFEHAAFFIP
{
	public enum JLADLNFPNMA
	{
		Default,
		MainQuest,
		SideQuest,
		GunQuest
	}

	public enum OALJIMKFGNN
	{
		Default,
		NotAcceptable,
		Acceptable,
		InProgress,
		ReadyToSubmit,
		Completed
	}

	[CompilerGenerated]
	private sealed class IOJNKOLKCEI
	{
		public HGMFEIEDOKA target;

		public IOJNKOLKCEI()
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

		internal bool JAENBEOFCFP(MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		internal bool JNGPHDCEFAO(MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		}
	}

	[CompilerGenerated]
	private sealed class CAJAJPEPDLC
	{
		public HGMFEIEDOKA target;

		internal bool BOEKGICIFKB(MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		internal bool FOOIAONOBKF(MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		public CAJAJPEPDLC()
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

	public JLADLNFPNMA NLCEOGLCJCH;

	public OALJIMKFGNN BFNMHCFDELN;

	public uint BJJDGJBHGNC;

	public List<HGMFEIEDOKA> LJAGHNDEDCH;

	public List<HGMFEIEDOKA> BFANOJMOAPK;

	public HADMJIALLOH HNOBDDMAMNP;

	public static readonly string NMKALKLMKFM = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_MainQuest.png";

	public static readonly string JCMPCDIOFJG = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_SideQuest.png";

	public static readonly string CCLICJIKBBK = "Assets/_UI/UIRes/Atlas/ES/PlayerDetails/Icon_ESPlayerDetails_Type_WeaponInProgress.png";

	public uint BJHIGAPDGBP => BJJDGJBHGNC;

	private void LPPAJJGAGKC()
	{
		if (Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(BJJDGJBHGNC))
		{
			BFNMHCFDELN = OALJIMKFGNN.Completed;
			return;
		}
		bool flag = Singleton<FOPPEEBGHKL>.Instance.LMGPIMEHPBB(BJJDGJBHGNC);
		foreach (uint item in HNOBDDMAMNP.ALDHODIFIEJ)
		{
			if (!flag && !Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(item))
			{
				BFNMHCFDELN = OALJIMKFGNN.NotAcceptable;
				return;
			}
		}
		if (flag)
		{
			foreach (HGMFEIEDOKA item2 in LJAGHNDEDCH)
			{
				if (item2.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !item2.ANCLLGMIGPE())
				{
					BFNMHCFDELN = OALJIMKFGNN.InProgress;
					return;
				}
			}
			foreach (HGMFEIEDOKA item3 in BFANOJMOAPK)
			{
				if (item3.HNOBDDMAMNP.PBIPMMHIDBI == 0 && !item3.ANCLLGMIGPE())
				{
					BFNMHCFDELN = OALJIMKFGNN.InProgress;
					return;
				}
			}
			BFNMHCFDELN = OALJIMKFGNN.ReadyToSubmit;
		}
		else if (HNOBDDMAMNP.MLBONCLPFGJ == 1)
		{
			BFNMHCFDELN = OALJIMKFGNN.Acceptable;
		}
		else
		{
			BFNMHCFDELN = OALJIMKFGNN.NotAcceptable;
		}
	}

	public static Sprite AECBCEFGCJB(List<GDFEHAAFFIP> KLCBNCGKNPH)
	{
		int index = 0;
		int num = CBKPJGNGIDA(KLCBNCGKNPH.get_Item(index).BFNMHCFDELN, KLCBNCGKNPH.get_Item(index).NLCEOGLCJCH);
		for (int i = 1; i < KLCBNCGKNPH.Count; i++)
		{
			_ = KLCBNCGKNPH.get_Item(i).BFNMHCFDELN;
			int num2 = CBKPJGNGIDA(KLCBNCGKNPH.get_Item(i).BFNMHCFDELN, KLCBNCGKNPH.get_Item(i).NLCEOGLCJCH);
			if (num2 < num)
			{
				num = num2;
				index = i;
			}
		}
		return AECBCEFGCJB(KLCBNCGKNPH.get_Item(index));
	}

	public static int CBKPJGNGIDA(OALJIMKFGNN DCNCKLOKFJM, JLADLNFPNMA PAPJDGEPNMB)
	{
		int num = 0;
		if (PAPJDGEPNMB == JLADLNFPNMA.SideQuest)
		{
			num = 10;
		}
		return DCNCKLOKFJM switch
		{
			OALJIMKFGNN.ReadyToSubmit => num, 
			OALJIMKFGNN.Acceptable => 1 + num, 
			OALJIMKFGNN.InProgress => 98 + num, 
			OALJIMKFGNN.Completed => 2 + num, 
			OALJIMKFGNN.NotAcceptable => 99 + num, 
			_ => 999 + num, 
		};
	}

	public bool GJHJEKPILND()
	{
		if (BFNMHCFDELN == OALJIMKFGNN.Acceptable)
		{
			return GJGBODGHLAN();
		}
		return false;
	}

	public bool JLECCHDJNKL()
	{
		if (BJJDGJBHGNC == 0 || HNOBDDMAMNP == null)
		{
			BFNMHCFDELN = OALJIMKFGNN.Default;
			return false;
		}
		KOKEFPMLONK();
		LPPAJJGAGKC();
		return true;
	}

	public bool GJGBODGHLAN()
	{
		foreach (uint item in HNOBDDMAMNP.GEOGHOODCKP)
		{
			IMNBKECFGEE dataById = LKPKEOCIFAI.AALLPHFMKFE.GetDataById(item);
			if (dataById != null && dataById.PAPJDGEPNMB == 8 && Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP < dataById.BGHNGDJOPPC.KBPCOLMMOPB())
			{
				return false;
			}
		}
		return true;
	}

	public GDFEHAAFFIP(uint IHCHOJFOAAJ)
	{
		BJJDGJBHGNC = IHCHOJFOAAJ;
		HNOBDDMAMNP = LKPKEOCIFAI.KJPEADEJLAH.GetDataById(IHCHOJFOAAJ);
		if (HNOBDDMAMNP == null)
		{
			Debug.LogError($"ESQuestData: 任务表中未找到任务数据，id={IHCHOJFOAAJ}");
			return;
		}
		NLCEOGLCJCH = (JLADLNFPNMA)HNOBDDMAMNP.PAPJDGEPNMB;
		BFNMHCFDELN = OALJIMKFGNN.Default;
		LJAGHNDEDCH = new List<HGMFEIEDOKA>();
		foreach (uint item3 in HNOBDDMAMNP.EOEGAAFJLHM)
		{
			HGMFEIEDOKA item = new HGMFEIEDOKA(item3, BJJDGJBHGNC, 0);
			LJAGHNDEDCH.Add(item);
		}
		BFANOJMOAPK = new List<HGMFEIEDOKA>();
		RepeatedField<string> repeatedField = HNOBDDMAMNP.NHAGDDEJDLL;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			string[] array = repeatedField[i].Split(',');
			foreach (string text in array)
			{
				if (uint.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var result) && result != 0)
				{
					HGMFEIEDOKA item2 = new HGMFEIEDOKA(result, BJJDGJBHGNC, i);
					BFANOJMOAPK.Add(item2);
				}
				else
				{
					Debug.LogWarning($"[DarKovQuestConfigRepository] Invalid rear_quest_target_list entry, questId={BJJDGJBHGNC}, value={text}");
				}
			}
		}
		JLECCHDJNKL();
	}

	public bool GJGBODGHLAN(ref uint GFBACICECDP)
	{
		foreach (uint item in HNOBDDMAMNP.GEOGHOODCKP)
		{
			IMNBKECFGEE dataById = LKPKEOCIFAI.AALLPHFMKFE.GetDataById(item);
			if (dataById != null && dataById.PAPJDGEPNMB == 8 && Singleton<MHJIIPMGNOD>.Instance.GFBACICECDP < dataById.BGHNGDJOPPC.KBPCOLMMOPB())
			{
				GFBACICECDP = dataById.BGHNGDJOPPC.KBPCOLMMOPB();
				return false;
			}
		}
		return true;
	}

	public static Sprite AECBCEFGCJB(GDFEHAAFFIP JBMFNALODFH)
	{
		if (JBMFNALODFH == null)
		{
			return null;
		}
		if (JBMFNALODFH.BFNMHCFDELN == OALJIMKFGNN.ReadyToSubmit && JBMFNALODFH.HNOBDDMAMNP.HHMAEAELOEM == 1)
		{
			if (JBMFNALODFH.NLCEOGLCJCH == JLADLNFPNMA.MainQuest)
			{
				return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_MainCompleted");
			}
			if (JBMFNALODFH.NLCEOGLCJCH == JLADLNFPNMA.SideQuest)
			{
				return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_SIdeCompleted");
			}
			if (JBMFNALODFH.NLCEOGLCJCH == JLADLNFPNMA.GunQuest)
			{
				return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_WeaponCompleted");
			}
		}
		if (JBMFNALODFH.BFNMHCFDELN == OALJIMKFGNN.Acceptable && JBMFNALODFH.HNOBDDMAMNP.MLBONCLPFGJ == 1)
		{
			if (JBMFNALODFH.NLCEOGLCJCH == JLADLNFPNMA.MainQuest)
			{
				return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_MainAvailable");
			}
			if (JBMFNALODFH.NLCEOGLCJCH == JLADLNFPNMA.SideQuest)
			{
				return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_SideAvailable");
			}
			if (JBMFNALODFH.NLCEOGLCJCH == JLADLNFPNMA.GunQuest)
			{
				return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_WeaponAvailable");
			}
		}
		if (JBMFNALODFH.BFNMHCFDELN == OALJIMKFGNN.InProgress)
		{
			return APCFNMEIDEM.JOHGMFCNGNO("Icon_ESPlayerDetails_Map_QuestProcessing");
		}
		return null;
	}

	private void KOKEFPMLONK()
	{
		if (Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(BJJDGJBHGNC))
		{
			foreach (HGMFEIEDOKA item in LJAGHNDEDCH)
			{
				item.EFNODPDPDBH(item.AAPHKFHNEPB.CCFNJIAIHMB);
			}
			{
				foreach (HGMFEIEDOKA item2 in BFANOJMOAPK)
				{
					item2.EFNODPDPDBH(item2.AAPHKFHNEPB.CCFNJIAIHMB);
				}
				return;
			}
		}
		if (!Singleton<FOPPEEBGHKL>.Instance.OMBNAEHHAJN(BJJDGJBHGNC, out var CBJNHMPKKCN))
		{
			return;
		}
		List<MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN> list = new List<MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN>(CBJNHMPKKCN.CELBPCHDMMA);
		using (List<HGMFEIEDOKA>.Enumerator enumerator = LJAGHNDEDCH.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				IOJNKOLKCEI CS_0024_003C_003E8__locals2 = new IOJNKOLKCEI();
				CS_0024_003C_003E8__locals2.target = enumerator.Current;
				if (!list.Exists((MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
				}))
				{
					continue;
				}
				MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN aGPKCDDOGJN = list.Find((MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
				});
				CS_0024_003C_003E8__locals2.target.EFNODPDPDBH((int)aGPKCDDOGJN.NAEJIDJEDKH);
			}
		}
		using List<HGMFEIEDOKA>.Enumerator enumerator = BFANOJMOAPK.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CAJAJPEPDLC CS_0024_003C_003E8__locals5 = new CAJAJPEPDLC();
			CS_0024_003C_003E8__locals5.target = enumerator.Current;
			if (!list.Exists((MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}))
			{
				continue;
			}
			MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN aGPKCDDOGJN2 = list.Find((MHFIKIPKGJJ.INDNEIBFNCC.AGPKCDDOGJN t) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			});
			CS_0024_003C_003E8__locals5.target.EFNODPDPDBH((int)aGPKCDDOGJN2.NAEJIDJEDKH);
		}
	}
}
