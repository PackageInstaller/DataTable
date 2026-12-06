public class GCLAMEBGLFH
{
	public static GKFPIKBNCMA KDJFMLLKLDK(bool HFKMPBLPHBK, HNOIJIAPLAD PLIAKPIMEOB, MICJOAPKCJA HEFEFCDHPBD, int EFOMAPJJJGM)
	{
		GKFPIKBNCMA gKFPIKBNCMA = new GKFPIKBNCMA(new MGGFGBMODLB(), PLIAKPIMEOB, HEFEFCDHPBD);
		bool flag = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnemyAIBehaviorTreeDebug);
		bool mMGBJKIKIOI = DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.RoundLog);
		bool hOJHAOPENNA = false;
		bool hKPGCDCOCNC = false;
		IABCJINPGJE aGHDGOOHMNC = BKAKIPGNLIN.CBJGEAINOIM(HFKMPBLPHBK, PLIAKPIMEOB, HEFEFCDHPBD, flag, flag, mMGBJKIKIOI, hOJHAOPENNA, EFOMAPJJJGM, LAGDGBCOLJP.Battle, hKPGCDCOCNC);
		IABCJINPGJE dHMDENIAGGF = BKAKIPGNLIN.CBJGEAINOIM(HFKMPBLPHBK, PLIAKPIMEOB, HEFEFCDHPBD, flag, flag, mMGBJKIKIOI, hOJHAOPENNA, EFOMAPJJJGM, LAGDGBCOLJP.Estimate);
		gKFPIKBNCMA.ALJNFJJCIKM(aGHDGOOHMNC, dHMDENIAGGF);
		return gKFPIKBNCMA;
	}

	public static COFKOADEIAK CEKBLCKNGPI(HNOIJIAPLAD PLIAKPIMEOB, IABCJINPGJE AGHDGOOHMNC, IABCJINPGJE DHMDENIAGGF)
	{
		MGGFGBMODLB fAKKPDMCNJH = new MGGFGBMODLB();
		IPJEBGDPLAL iPJEBGDPLAL = (IPJEBGDPLAL)PLIAKPIMEOB.PAPJDGEPNMB;
		ILHKLDBPLHF iLHKLDBPLHF;
		switch (iPJEBGDPLAL)
		{
		case IPJEBGDPLAL.BlankStage:
		case IPJEBGDPLAL.NormalStage:
		case IPJEBGDPLAL.SequenceStage:
		case IPJEBGDPLAL.StoryStage:
		case IPJEBGDPLAL.EventStage:
		case IPJEBGDPLAL.CashStage:
		case IPJEBGDPLAL.ExpStage:
		case IPJEBGDPLAL.DailyStage:
		case IPJEBGDPLAL.TowerStage:
		case IPJEBGDPLAL.WeeklyStage:
		case IPJEBGDPLAL.MythicStage:
		case IPJEBGDPLAL.TutorialStage:
		case IPJEBGDPLAL.DutyStage:
		case IPJEBGDPLAL.MythicChallengeStage:
		case IPJEBGDPLAL.WeaponExpStage:
		case IPJEBGDPLAL.DifficultStage:
		case IPJEBGDPLAL.TryStage:
		case IPJEBGDPLAL.EventMonopolyStage:
		case IPJEBGDPLAL.EventActivityStage:
		case IPJEBGDPLAL.DarkzoneStage:
		case IPJEBGDPLAL.WeaponModStage:
		case IPJEBGDPLAL.GuildDailyStage:
		case IPJEBGDPLAL.GuildOutpostStage:
		case IPJEBGDPLAL.GuildBossStage:
		case IPJEBGDPLAL.ExpandStage:
		case IPJEBGDPLAL.InfiniteStage:
		case IPJEBGDPLAL.EventScoreStage:
		case IPJEBGDPLAL.EventPazzleStage:
		case IPJEBGDPLAL.EventTogetherStage:
		case IPJEBGDPLAL.DungeonStage:
		case IPJEBGDPLAL.RogueStage:
		case IPJEBGDPLAL.StakeScoreStage:
		case IPJEBGDPLAL.ExStage:
		case IPJEBGDPLAL.DarkzoneEggStage:
		case IPJEBGDPLAL.MythicHardStage:
		case IPJEBGDPLAL.PartyStage:
		case IPJEBGDPLAL.RougeStageV2:
		case IPJEBGDPLAL.WorldBossStage:
		case IPJEBGDPLAL.GuildwarSearchStage:
		case IPJEBGDPLAL.GuildwarBossrushStage:
		case IPJEBGDPLAL.EndlessTowerStage:
			iLHKLDBPLHF = new ILHKLDBPLHF(fAKKPDMCNJH, PLIAKPIMEOB);
			break;
		case IPJEBGDPLAL.NrtpvpStage:
		case IPJEBGDPLAL.NrtpvpAdvanceStage:
			iLHKLDBPLHF = new ILHKLDBPLHF(fAKKPDMCNJH, PLIAKPIMEOB);
			break;
		default:
			NKPCJIMOOLG.HCACLDKOOCC($"不支持的战斗类型:{iPJEBGDPLAL}");
			return null;
		}
		iLHKLDBPLHF?.ALJNFJJCIKM(AGHDGOOHMNC, DHMDENIAGGF);
		return iLHKLDBPLHF;
	}

	public GCLAMEBGLFH()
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
