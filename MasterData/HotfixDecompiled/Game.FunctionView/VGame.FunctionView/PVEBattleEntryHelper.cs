namespace VGame.FunctionView
{
	internal static class PVEBattleEntryHelper
	{
		public static BattleEntryData PrepareBattleState(Scene scene, int sceneId, int seed, string fakeSptName, bool bCloseAnimStream, bool isReconnect, bool keepZeroSeed = false)
		{
			int num = 3;
			int num3 = default;
			BattleEntryData battleEntryData2 = default;
			while (true)
			{
				BattleEntryData battleEntryData3;
				switch (num)
				{
				default:
				{
					battleEntryData3 = BattleEntryStateHelper.PrepareCommonBattleState((Scene)(scene), (sceneId));
					DungeonComponent dungeonComponent = ((Entity)(scene)).GetComponent<DungeonComponent>();
					BattleSetupData battleSetupData = ((BattleEntryData)(battleEntryData3)).Setup;
					int num4 = ((DungeonComponent)(dungeonComponent)).GetDungeonID();
					TraceRt.ViewEnter((416155463));
					((BattleSetupData)(battleSetupData)).BattleId = (num4);
					TraceRt.ViewExit();
					BattleSetupData battleSetupData2 = ((BattleEntryData)(battleEntryData3)).Setup;
					uint num5 = ((DungeonComponent)(dungeonComponent)).GetDungeonBattleID();
					TraceRt.ViewEnter((78674651));
					((BattleSetupData)(battleSetupData2)).DungeonBattleId = (num5);
					TraceRt.ViewExit();
					BattleEntryData battleEntryData4 = battleEntryData3;
					int num6 = 0;
					TraceRt.ViewEnter((67776453));
					((BattleEntryData)(battleEntryData4)).ExecutionMode = (BattleExecutionMode)(num6);
					TraceRt.ViewExit();
					BattleSetupData battleSetupData3 = ((BattleEntryData)(battleEntryData3)).Setup;
					int num7 = 101;
					TraceRt.ViewEnter((89901117));
					((BattleSetupData)(battleSetupData3)).FightType = (num7);
					TraceRt.ViewExit();
					num3 = seed;
					if (num3 == 0)
					{
						battleEntryData2 = battleEntryData3;
						num = 2;
						break;
					}
					goto IL_01aa;
				}
				case 1:
					battleEntryData3 = battleEntryData2;
					num3 = Convert.ToInt32((DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds);
					goto IL_01aa;
				case 2:
					battleEntryData3 = battleEntryData2;
					if (!keepZeroSeed)
					{
						battleEntryData2 = battleEntryData3;
						num = 1;
						break;
					}
					goto IL_01aa;
				case 0:
					{
						BattleEntryData battleEntryData = battleEntryData2;
						int num2 = num3;
						TraceRt.ViewEnter((175803734));
						((BattleEntryData)(battleEntryData)).Seed = (num2);
						TraceRt.ViewExit();
						TraceRt.ViewEnter((515592124));
						((BattleEntryData)(battleEntryData)).InitFakeSptName = (string)(fakeSptName);
						TraceRt.ViewExit();
						bool flag = isReconnect;
						TraceRt.ViewEnter((264059807));
						((BattleEntryData)(battleEntryData)).IsReconnectMode = ((flag ? ((byte)1) : ((byte)0))) != 0;
						TraceRt.ViewExit();
						return battleEntryData;
					}
					IL_01aa:
					battleEntryData2 = battleEntryData3;
					num = 0;
					break;
				}
			}
		}

		public unsafe static void PostEnterBattle(Scene scene, bool allowAutoOpen = true)
		{
			if (!allowAutoOpen)
			{
				return;
			}
			int num = 1;
			string text = default;
			PresetTeamData presetTeamData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Format((string)("BattleToolBox auto edit preset not found: {0}"), (string)(text))));
					return;
				case 0:
				{
					string text2 = text;
					TraceRt.ViewEnter((ExprUtility.Xor((-1327220087), (-1388088577))));
					PresetTeamData presetTeamData2 = PresetTeamData.LoadData((string)(text2));
					TraceRt.ViewExit();
					presetTeamData = presetTeamData2;
					num = ((presetTeamData == null) ? 2 : 3);
					continue;
				}
				case 3:
					BattleViewUtil.OpenTeamPreset((PresetTeamData)(presetTeamData));
					return;
				}
				TraceRt.ViewEnter((213764677));
				bool flag = BattleToolBoxLocalDebugSession.TryConsumeAutoOpen(out *(string*)((UIntPtr)(&text)));
				TraceRt.ViewExit();
				if (flag)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
