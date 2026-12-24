namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class SceneChangeLoadBattlePerpareEvent : EventWithRes2<Evt_SceneChangeLoadBattlePrepare>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <Run>d__7 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public Evt_SceneChangeLoadBattlePrepare args;

			public Scene scene;

			private BattleEntryData <entry>5__2;

			private BattleSetupData <setup>5__3;

			private DungeonComponent <dungeonComp>5__4;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				try
				{
					int num2 = ((num == 0) ? 14 : 17);
					CDungeonConf cDungeonConf = default;
					int num5 = default;
					VGame.Battle.Model.DungeonRecord dungeonRecord2 = default;
					ETTask<bool> eTTask = default;
					PVEDebugInfo pVEDebugInfo = default;
					object obj2 = default;
					int num13 = default;
					TeamSaveData item7 = default;
					VGame.Battle.Model.TeamExtraBuildData item8 = default;
					int num14 = default;
					TeamSaveData item9 = default;
					VGame.Battle.Model.TeamExtraBuildData item10 = default;
					int num6 = default;
					uint num9 = default;
					CSceneFeatureRandomGroup cSceneFeatureRandomGroup = default;
					List<int> list = default;
					List<(int, int)> list2 = default;
					int num4 = default;
					int num3 = default;
					SceneFeatureRandomData current = default;
					int num12 = default;
					int num11 = default;
					while (true)
					{
						object obj;
						BattleSetupData battleSetupData18;
						List<int> list3;
						BattleRecord battleRecord;
						BattleSetupData battleSetupData19;
						List<int> sceneRoundFeatureList;
						BattleEntryData battleEntryData4;
						int seed;
						switch (num2)
						{
						case 38:
							cDungeonConf = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num5));
							UnityEngine.Random.InitState((Convert.ToInt32((DateTime.UtcNow - new DateTime(1970, ExprUtility.Xor((-2097817526), (-2097817525)), 1, ExprUtility.Multiply((-1691519837), (0)), 0, 0)).TotalSeconds)));
							if (cDungeonConf != null)
							{
								num2 = 29;
								continue;
							}
							goto IL_149a;
						case 22:
							if (((BattleSetupData)(<setup>5__3)).BattleMode != (ePVEMode)3)
							{
								num2 = 27;
								continue;
							}
							num2 = 8;
							goto IL_13e8;
						case 31:
							if (!RecordSafeSaveSystem.MatchesCurrentConfig((VGame.Battle.Model.DungeonRecord)(dungeonRecord2)))
							{
								num2 = 3;
								continue;
							}
							goto IL_0ac9;
						case 21:
						{
							BattleSetupData battleSetupData27 = <setup>5__3;
							ePVEMode ePVEMode2 = ((DungeonComponent)(<dungeonComp>5__4)).GetDebugPVEMode();
							TraceRt.ViewEnter((ExprUtility.Add((-1751796702), (2088820727))));
							((BattleSetupData)(battleSetupData27)).BattleMode = (ePVEMode)((int)ePVEMode2);
							TraceRt.ViewExit();
							num2 = ((((BattleSetupData)(<setup>5__3)).BattleMode != ePVEMode.Normal) ? 22 : 37);
							continue;
						}
						case 10:
							if (!((VGame.Battle.Model.DungeonRecord)(dungeonRecord2)).Broken)
							{
								num2 = 31;
								continue;
							}
							goto IL_0ac9;
						case 1:
							num2 = ((((DungeonComponent)(<dungeonComp>5__4)).GetDebugPVEMode() == (ePVEMode)2) ? 26 : 13);
							continue;
						case 32:
						{
							((DungeonComponent)(<dungeonComp>5__4)).ClearDungeonRecord();
							int item = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonTeamID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							TeamSaveData item2 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamSaveData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							VGame.Battle.Model.TeamExtraBuildData item3 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamExtraBuildData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							BattleSetupData battleSetupData9 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple = (item, (byte)(0) != 0, item2, item3);
							TraceRt.ViewEnter((ExprUtility.Multiply((-2096340865), (-1107572316))));
							((BattleSetupData)(battleSetupData9)).AddTeamData((valueTuple));
							TraceRt.ViewExit();
							int item4 = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonTeamID((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							TeamSaveData item5 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamSaveData((((byte)(0))) != 0);
							VGame.Battle.Model.TeamExtraBuildData item6 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamExtraBuildData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							BattleSetupData battleSetupData10 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple2 = (item4, (byte)(1) != 0, item5, item6);
							TraceRt.ViewEnter((355751200));
							((BattleSetupData)(battleSetupData10)).AddTeamData((valueTuple2));
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 11:
							if (((ETTask<bool>)(eTTask)).GetResult())
							{
								num2 = 24;
								continue;
							}
							goto end_IL_0030;
						case 8:
						{
							BattleSetupData battleSetupData6 = <setup>5__3;
							List<int> debugRSF = pVEDebugInfo.debugRSF;
							TraceRt.ViewEnter((ExprUtility.Add((-227407575), (556770285))));
							((BattleSetupData)(battleSetupData6)).SetRoundFeature((List<int>)(debugRSF));
							TraceRt.ViewExit();
							goto IL_149a;
						}
						case 35:
							num2 = ((((DungeonComponent)(<dungeonComp>5__4)).GetDebugPVEMode() == (ePVEMode)(1)) ? 0 : 1);
							continue;
						case 13:
							if (((DungeonComponent)(<dungeonComp>5__4)).GetDebugPVEMode() == (ePVEMode)3)
							{
								num2 = 18;
								continue;
							}
							goto IL_09bb;
						case 5:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 6:
							dungeonRecord2 = (VGame.Battle.Model.DungeonRecord)obj2;
							if (dungeonRecord2 != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0ac9;
						case 0:
						{
							PVEDebugInfo pVEDebugInfo5 = ((DungeonComponent)(<dungeonComp>5__4)).GetPVEDebugInfo();
							string debugPlayerTeamName = pVEDebugInfo5.debugPlayerTeamName;
							TraceRt.ViewEnter((169883812));
							PresetTeamData presetTeamData5 = PresetTeamData.LoadData((string)(debugPlayerTeamName));
							TraceRt.ViewExit();
							PresetTeamData presetTeamData6 = presetTeamData5;
							BattleSetupData battleSetupData28 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple13 = (1, (byte)(0) != 0, presetTeamData6.info, presetTeamData6.data);
							TraceRt.ViewEnter((158045367));
							((BattleSetupData)(battleSetupData28)).AddTeamData((valueTuple13));
							TraceRt.ViewExit();
							string debugEnemyTeamName = pVEDebugInfo5.debugEnemyTeamName;
							TraceRt.ViewEnter((233861705));
							PresetTeamData presetTeamData7 = PresetTeamData.LoadData((string)(debugEnemyTeamName));
							TraceRt.ViewExit();
							PresetTeamData presetTeamData8 = presetTeamData7;
							BattleSetupData battleSetupData29 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple14 = (2, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, presetTeamData8.info, presetTeamData8.data);
							TraceRt.ViewEnter((317063028));
							((BattleSetupData)(battleSetupData29)).AddTeamData((valueTuple14));
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 24:
							if (!((BattleSetupData)(<setup>5__3)).IsPvp)
							{
								num2 = 28;
								continue;
							}
							goto IL_11de;
						case 34:
							num13 = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonTeamID((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							item7 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamSaveData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							item8 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamExtraBuildData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							num14 = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonTeamID((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							item9 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamSaveData((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
							item10 = ((DungeonComponent)(<dungeonComp>5__4)).GetTeamExtraBuildData((((byte)(0))) != 0);
							num2 = ((num13 > num14) ? 39 : 16);
							continue;
						case 14:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_09af;
						case 18:
						{
							PVEDebugInfo pVEDebugInfo4 = ((DungeonComponent)(<dungeonComp>5__4)).GetPVEDebugInfo();
							string recordFileName = pVEDebugInfo4.recordFileName;
							BattleRecord battleRecord2 = BattleRecord.LoadData((string)(recordFileName));
							BattleSetupData battleSetupData22 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple11 = (1, (byte)(0) != 0, battleRecord2.teamDatas[0].info, battleRecord2.teamDatas[0].data);
							TraceRt.ViewEnter((299905052));
							((BattleSetupData)(battleSetupData22)).AddTeamData((valueTuple11));
							TraceRt.ViewExit();
							BattleSetupData battleSetupData23 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple12 = (2, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, battleRecord2.teamDatas[1].info, battleRecord2.teamDatas[ExprUtility.Xor((-2097817526), (-2097817525))].data);
							TraceRt.ViewEnter((490003225));
							((BattleSetupData)(battleSetupData23)).AddTeamData((valueTuple12));
							TraceRt.ViewExit();
							BattleSetupData battleSetupData24 = <setup>5__3;
							TraceRt.ViewEnter((336114459));
							((BattleSetupData)(battleSetupData24)).RecordFileName = (string)(recordFileName);
							TraceRt.ViewExit();
							BattleSetupData battleSetupData25 = <setup>5__3;
							bool bAutoReplayOperations = pVEDebugInfo4.bAutoReplayOperations;
							TraceRt.ViewEnter((448954955));
							((BattleSetupData)(battleSetupData25)).BAutoReplayOperations = ((bAutoReplayOperations ? ((byte)1) : ((byte)0))) != 0;
							TraceRt.ViewExit();
							BattleSetupData battleSetupData26 = <setup>5__3;
							int enemyLineupRuleId = battleRecord2.enemyLineupRuleId;
							TraceRt.ViewEnter((411434624));
							((BattleSetupData)(battleSetupData26)).EnemyLineupRuleId = (enemyLineupRuleId);
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 33:
							((BattleSetupData)(<setup>5__3)).battleSceneInfo.SceneRoundFeatureList.AddRange(dungeonRecord2.roundFeature);
							goto IL_0b4b;
						case 23:
						{
							BattleEntryData battleEntryData5 = <entry>5__2;
							int seed2 = dungeonRecord2.seed;
							TraceRt.ViewEnter((61826218));
							((BattleEntryData)(battleEntryData5)).Seed = (seed2);
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 39:
						{
							BattleSetupData battleSetupData20 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple9 = (num14, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, item9, item10);
							TraceRt.ViewEnter((534451485));
							((BattleSetupData)(battleSetupData20)).AddTeamData((valueTuple9));
							TraceRt.ViewExit();
							BattleSetupData battleSetupData21 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple10 = (num13, (byte)(0) != 0, item7, item8);
							TraceRt.ViewEnter((252724368));
							((BattleSetupData)(battleSetupData21)).AddTeamData((valueTuple10));
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 4:
							if (dungeonRecord2.teamDatas != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0b3f;
						case 37:
							num6 = (int)((DungeonComponent)(<dungeonComp>5__4)).GetDungeonType();
							num5 = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonID();
							num9 = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonBattleID();
							goto IL_149a;
						case 2:
							if (dungeonRecord2.teamDatas.Count >= 2)
							{
								num2 = 12;
								continue;
							}
							goto IL_0b3f;
						case 15:
						{
							num6 = 0;
							num5 = 0;
							num9 = (uint)ExprUtility.Multiply((-1691519837), (0));
							BattleSetupData battleSetupData17 = <setup>5__3;
							int num16 = ExprUtility.Multiply((-1691519837), (0));
							TraceRt.ViewEnter((375327608));
							((BattleSetupData)(battleSetupData17)).BattleMode = (ePVEMode)(num16);
							TraceRt.ViewExit();
							if (<dungeonComp>5__4 != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_149a;
						}
						case 12:
						{
							(int, bool, byte[], byte[]) tuple = dungeonRecord2.teamDatas[0];
							TeamSaveData item11 = MemoryPackSerializeHelper.DeserializeFromBytes<TeamSaveData>((tuple.Item3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							VGame.Battle.Model.TeamExtraBuildData item12 = MemoryPackSerializeHelper.DeserializeFromBytes<VGame.Battle.Model.TeamExtraBuildData>((tuple.Item4), (((byte)(1))) != 0);
							BattleSetupData battleSetupData15 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple7 = (ExprUtility.Xor((-2097817526), (-2097817525)), (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, item11, item12);
							TraceRt.ViewEnter((2094061574 ^ 0x662A235B));
							((BattleSetupData)(battleSetupData15)).AddTeamData((valueTuple7));
							TraceRt.ViewExit();
							(int, bool, byte[], byte[]) tuple2 = dungeonRecord2.teamDatas[ExprUtility.Xor((-2097817526), (-2097817525))];
							item11 = MemoryPackSerializeHelper.DeserializeFromBytes<TeamSaveData>((tuple2.Item3), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
							item12 = MemoryPackSerializeHelper.DeserializeFromBytes<VGame.Battle.Model.TeamExtraBuildData>((tuple2.Item4), (((byte)(1))) != 0);
							BattleSetupData battleSetupData16 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple8 = (2, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0, item11, item12);
							TraceRt.ViewEnter((112430848));
							((BattleSetupData)(battleSetupData16)).AddTeamData((valueTuple8));
							TraceRt.ViewExit();
							goto IL_0b3f;
						}
						case 3:
						{
							Log.Warning((string)("存档版本或战斗补丁已变化，将重新开始战斗。"));
							BattleEntryData battleEntryData3 = <entry>5__2;
							int num15 = 0;
							TraceRt.ViewEnter((235571394));
							((BattleEntryData)(battleEntryData3)).IsReconnectMode = (((byte)num15)) != 0;
							TraceRt.ViewExit();
							dungeonRecord2 = null;
							goto IL_0ac9;
						}
						case 30:
							if (((BattleEntryData)(<entry>5__2)).IsReconnectMode)
							{
								num2 = 36;
								continue;
							}
							obj = null;
							break;
						case 26:
						{
							int onlyCharacterBoardID = TeamPresetComponent.OnlyCharacterBoardID;
							PVEDebugInfo pVEDebugInfo2 = ((DungeonComponent)(<dungeonComp>5__4)).GetPVEDebugInfo();
							TraceRt.ViewEnter((ExprUtility.Add((1933020854), (-1788495945))));
							PresetTeamData presetTeamData = PresetTeamData.CreateOnlyCharacterDefaultData((onlyCharacterBoardID), (PVEDebugInfo)(pVEDebugInfo2));
							TraceRt.ViewExit();
							PresetTeamData presetTeamData2 = presetTeamData;
							BattleSetupData battleSetupData13 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple5 = (1, (byte)(0) != 0, presetTeamData2.info, presetTeamData2.data);
							TraceRt.ViewEnter((207539942));
							((BattleSetupData)(battleSetupData13)).AddTeamData((valueTuple5));
							TraceRt.ViewExit();
							int onlyCharacterBoardID2 = TeamPresetComponent.OnlyCharacterBoardID;
							PVEDebugInfo pVEDebugInfo3 = ((DungeonComponent)(<dungeonComp>5__4)).GetPVEDebugInfo();
							TraceRt.ViewEnter((276562564));
							PresetTeamData presetTeamData3 = PresetTeamData.CreateOnlyCharacterDefaultData((onlyCharacterBoardID2), (PVEDebugInfo)(pVEDebugInfo3));
							TraceRt.ViewExit();
							PresetTeamData presetTeamData4 = presetTeamData3;
							BattleSetupData battleSetupData14 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple6 = (2, (byte)(1) != 0, presetTeamData4.info, presetTeamData2.data);
							TraceRt.ViewEnter((81225311));
							((BattleSetupData)(battleSetupData14)).AddTeamData((valueTuple6));
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 29:
							cSceneFeatureRandomGroup = ((TBSceneFeatureRandomGroup)(((Tables)(CfgManager.tables)).TBSceneFeatureRandomGroup)).GetOrDefault((((CDungeonConf)(cDungeonConf)).Explosion));
							if (cSceneFeatureRandomGroup != null)
							{
								num2 = 25;
								continue;
							}
							goto IL_149a;
						case 16:
						{
							BattleSetupData battleSetupData11 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple3 = (num13, (byte)(0) != 0, item7, item8);
							TraceRt.ViewEnter((467872094));
							((BattleSetupData)(battleSetupData11)).AddTeamData((valueTuple3));
							TraceRt.ViewExit();
							BattleSetupData battleSetupData12 = <setup>5__3;
							(int, bool, TeamSaveData, VGame.Battle.Model.TeamExtraBuildData) valueTuple4 = (num14, (byte)(1) != 0, item9, item10);
							TraceRt.ViewEnter((34559009));
							((BattleSetupData)(battleSetupData12)).AddTeamData((valueTuple4));
							TraceRt.ViewExit();
							goto IL_09bb;
						}
						case 7:
						{
							BattleSetupData battleSetupData8 = <setup>5__3;
							Dictionary<int, DungeonExplosionData> dictionary = ((DungeonComponent)(<dungeonComp>5__4)).GetRoundFeatures();
							TraceRt.ViewEnter((ExprUtility.Multiply((-2037845545), (1120305723))));
							((BattleSetupData)(battleSetupData8)).SetRoundFeature((Dictionary<int, DungeonExplosionData>)(dictionary));
							TraceRt.ViewExit();
							num2 = ((!((BattleSetupData)(<setup>5__3)).IsPvp) ? 30 : 34);
							continue;
						}
						case 36:
							obj = ((DungeonComponent)(<dungeonComp>5__4)).GetDungeonRecord();
							break;
						default:
						{
							<entry>5__2 = args.Entry;
							<setup>5__3 = ((BattleEntryData)(<entry>5__2)).Setup;
							<dungeonComp>5__4 = ((Entity)(scene)).DungeonComp();
							BattleSetupData battleSetupData7 = <setup>5__3;
							TraceRt.ViewEnter((413974675));
							((BattleSetupData)(battleSetupData7)).ClearTeamData();
							TraceRt.ViewExit();
							BattleEntryData battleEntryData2 = <entry>5__2;
							TraceRt.ViewEnter((ExprUtility.Xor((1666792545), (1762273263))));
							((BattleEntryData)(battleEntryData2)).DungeonRecord = (VGame.Battle.Model.DungeonRecord)(null);
							TraceRt.ViewExit();
							eTTask = ((ETTask<bool>)(BattleDomainHandler.PrepareFightPatch((Scene)(scene)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 5;
								continue;
							}
							goto IL_09af;
						}
						case 19:
							num2 = ((((DungeonComponent)(<dungeonComp>5__4)).GetDebugPVEMode() == ePVEMode.Normal) ? 7 : 35);
							continue;
						case 27:
							pVEDebugInfo = ((DungeonComponent)(<dungeonComp>5__4)).GetPVEDebugInfo();
							num5 = pVEDebugInfo.debugBattleID;
							num6 = (int)((DungeonComponent)(<dungeonComp>5__4)).GetDungeonType();
							num2 = ((!pVEDebugInfo.bUseFixedRSF) ? 38 : 8);
							continue;
						case 25:
							list = new List<int>();
							list2 = new List<(int, int)>();
							num4 = 1;
							goto IL_14e9;
						case 20:
						{
							BattleEntryData battleEntryData = <entry>5__2;
							VGame.Battle.Model.DungeonRecord dungeonRecord = dungeonRecord2;
							TraceRt.ViewEnter((142200912));
							((BattleEntryData)(battleEntryData)).DungeonRecord = (VGame.Battle.Model.DungeonRecord)(dungeonRecord);
							TraceRt.ViewExit();
							((BattleSetupData)(<setup>5__3)).battleSceneInfo.SceneRoundFeatureList.Clear();
							if (dungeonRecord2.roundFeature != null)
							{
								num2 = 33;
								continue;
							}
							goto IL_0b4b;
						}
						case 28:
						{
							SID sID = default;
							((SID*)((nint)(&sID)))->RoleIndex = (((ushort)ExprUtility.Xor((-2097817526), (-2097817525))));
							BattleSetupData battleSetupData = <setup>5__3;
							SID sID2 = sID;
							TraceRt.ViewEnter((309691751));
							((BattleSetupData)(battleSetupData)).MyTeamSid = (sID2);
							TraceRt.ViewExit();
							goto IL_11de;
						}
						case 9:
							{
								list.Add(0);
								list2.Clear();
								num3 = ExprUtility.Multiply((-1691519837), (0));
								List<SceneFeatureRandomData>.Enumerator enumerator = ((CSceneFeatureRandomGroup)(cSceneFeatureRandomGroup)).Data.GetEnumerator();
								try
								{
									while (true)
									{
										IL_131a:
										num2 = 1;
										while (true)
										{
											switch (num2)
											{
											default:
												current = enumerator.Current;
												if (((SceneFeatureRandomData)(current)).Round == num4)
												{
													num2 = 0;
													continue;
												}
												break;
											case 0:
												list2.Add((((SceneFeatureRandomData)(current)).PassiveId, ((SceneFeatureRandomData)(current)).Weight));
												num3 += ((SceneFeatureRandomData)(current)).Weight;
												break;
											case 1:
												if (enumerator.MoveNext())
												{
													num2 = 2;
													continue;
												}
												goto end_IL_1303;
											}
											goto IL_131a;
											continue;
											end_IL_1303:
											break;
										}
										break;
									}
								}
								finally
								{
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										default:
											if (num < 0)
											{
												goto IL_13af;
											}
											break;
										case 0:
											((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
											break;
										}
										break;
										IL_13af:
										num2 = 0;
									}
								}
								num2 = 9;
								goto IL_13e8;
							}
							IL_149a:
							num2 = 1;
							goto IL_13e8;
							IL_0ac9:
							num2 = ((dungeonRecord2 == null) ? 32 : 20);
							continue;
							IL_13e8:
							while (true)
							{
								switch (num2)
								{
								default:
									if (list2.Count > 0)
									{
										num2 = 0;
										continue;
									}
									goto IL_1450;
								case 7:
									break;
								case 4:
									goto IL_147a;
								case 2:
									num12 = ExprUtility.Subtract((num12), (list2[num11].Item2));
									num11 = ExprUtility.Add((num11), (1));
									goto IL_14dd;
								case 8:
									goto IL_1501;
								case 0:
									num12 = UnityEngine.Random.Range((0), (num3));
									num11 = 0;
									goto IL_14dd;
								case 5:
									list[num4 - (1)] = list2[num11].Item1;
									goto IL_1450;
								case 6:
									goto IL_15e8;
								case 3:
									goto IL_1618;
								case 1:
									{
										BattleSetupData battleSetupData2 = <setup>5__3;
										int num7 = num5;
										TraceRt.ViewEnter((92429232));
										((BattleSetupData)(battleSetupData2)).BattleId = (num7);
										TraceRt.ViewExit();
										BattleSetupData battleSetupData3 = <setup>5__3;
										uint num8 = num9;
										TraceRt.ViewEnter((272981548));
										((BattleSetupData)(battleSetupData3)).DungeonBattleId = (num8);
										TraceRt.ViewExit();
										BattleSetupData battleSetupData4 = <setup>5__3;
										int num10 = num6;
										TraceRt.ViewEnter((ExprUtility.Xor((-1460840272), (-1496800665))));
										((BattleSetupData)(battleSetupData4)).DungeonType = (num10);
										TraceRt.ViewExit();
										BattleSetupData battleSetupData5 = <setup>5__3;
										TraceRt.ViewEnter((139910819));
										((BattleSetupData)(battleSetupData5)).InitSceneFeature();
										TraceRt.ViewExit();
										goto end_IL_0030;
									}
									IL_14dd:
									num2 = 4;
									continue;
									IL_1450:
									num2 = 7;
									continue;
								}
								break;
								IL_1618:
								if (num4 >= 4)
								{
									num2 = 6;
									continue;
								}
								goto IL_0ae1;
								IL_147a:
								num2 = ((num12 < list2[num11].Item2) ? 5 : 2);
							}
							num4 += 1;
							goto IL_14e9;
							IL_0ae1:
							num2 = 9;
							continue;
							IL_09bb:
							num2 = 15;
							continue;
							IL_15e8:
							battleSetupData18 = <setup>5__3;
							list3 = list;
							TraceRt.ViewEnter((126415395));
							((BattleSetupData)(battleSetupData18)).SetRoundFeature((List<int>)(list3));
							TraceRt.ViewExit();
							goto IL_149a;
							IL_1501:
							battleRecord = BattleRecord.LoadData((string)(((DungeonComponent)(<dungeonComp>5__4)).GetPVEDebugInfo().recordFileName));
							battleSetupData19 = <setup>5__3;
							sceneRoundFeatureList = battleRecord.sceneRoundFeatureList;
							TraceRt.ViewEnter((82077869));
							((BattleSetupData)(battleSetupData19)).SetRoundFeature((List<int>)(sceneRoundFeatureList));
							TraceRt.ViewExit();
							battleEntryData4 = <entry>5__2;
							seed = battleRecord.seed;
							TraceRt.ViewEnter((90331258));
							((BattleEntryData)(battleEntryData4)).Seed = (seed);
							TraceRt.ViewExit();
							num5 = battleRecord.battleID;
							goto IL_149a;
							IL_0b3f:
							num2 = 23;
							continue;
							IL_0b4b:
							num2 = 4;
							continue;
							IL_09af:
							num2 = 11;
							continue;
							IL_14e9:
							num2 = 3;
							goto IL_13e8;
							IL_11de:
							num2 = 19;
							continue;
						}
						obj2 = obj;
						num2 = 6;
						continue;
						end_IL_0030:
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = -2;
					<entry>5__2 = null;
					<setup>5__3 = null;
					<dungeonComp>5__4 = null;
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<entry>5__2 = null;
				<setup>5__3 = null;
				<dungeonComp>5__4 = null;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		protected override bool IsEventLoaderPinned => (byte)(1) != 0;

		protected unsafe override void Init(Scene scene, ref Evt_SceneChangeLoadBattlePrepare a)
		{
			((EventWithRes<Evt_SceneChangeLoadBattlePrepare>)(this)).Init((Scene)(scene), ref a);
			((VGameAudioManager)(VGameAudioManager.Instance)).LoadingBeginFadeOutBGM();
		}

		protected override void GetDependentRes(Scene scene, Evt_SceneChangeLoadBattlePrepare evt, List<string> lstRes)
		{
			DungeonComponent dungeonComponent = default;
						goto __obf_state_320_default;
			__obf_state_320_1:
				{
					PVEDebugInfo pVEDebugInfo = ((DungeonComponent)(dungeonComponent)).GetPVEDebugInfo();
					lstRes.Add(PresetTeamData.GetConfLoadPath((string)(pVEDebugInfo.debugEnemyTeamName)));
					lstRes.Add(PresetTeamData.GetConfLoadPath((string)(pVEDebugInfo.debugPlayerTeamName)));
					return;
				}
			__obf_state_320_0:
				lstRes.Add("VGameUI/PVPOpeningMidMask/Prefabs/PVPOpeningMidMaskPanel.prefab");
				lstRes.Add("VGameUI/PVPOpeningSideMask/Prefabs/PVPOpeningSideMaskPanel.prefab");
				goto IL_00b7;
			__obf_state_320_3:
				dungeonComponent = ((Entity)(scene)).DungeonComp();
				if (((DungeonComponent)(dungeonComponent)).GetDebugPVEMode() == (ePVEMode)(1))
				{
					goto __obf_state_320_1;
				}
				return;
			__obf_state_320_default:
				{
					Evt_SceneChangeLoadBattlePrepare evt_SceneChangeLoadBattlePrepare = evt;
					TraceRt.ViewEnter((ExprUtility.Xor((820659758), (689608555))));
					((EventWithRes<Evt_SceneChangeLoadBattlePrepare>)(this)).GetDependentRes((Scene)(scene), (evt_SceneChangeLoadBattlePrepare), (List<string>)(lstRes));
					TraceRt.ViewExit();
					if (((BattleSetupData)(((BattleEntryData)(evt.Entry)).Setup)).IsPvp)
					{
						goto __obf_state_320_0;
					}
					goto IL_00b7;
				}
			IL_00b7:
				goto __obf_state_320_3;


		}

		protected unsafe override void GetDependentRes2(Scene scene, Evt_SceneChangeLoadBattlePrepare evt, List<string> lstRes)
		{
			int num = 1;
			BattleSetupData battleSetupData2 = default;
			TeamSaveData[] array = default;
			DungeonComponent dungeonComponent = default;
			TeamSaveData teamSaveData2 = default;
			TeamSaveData[] array2 = default;
			int num2 = default;
			List<int> list = default;
			CBoard cBoard = default;
			while (true)
			{
				BattleSetupData battleSetupData;
				switch (num)
				{
				case 12:
				{
					BattleSetupData battleSetupData3 = battleSetupData2;
					TraceRt.ViewEnter((268232574));
					((BattleSetupData)(battleSetupData3)).ClearTeamData();
					TraceRt.ViewExit();
					array = new TeamSaveData[2];
					num = ((((DungeonComponent)(dungeonComponent)).GetDebugPVEMode() != ePVEMode.Normal) ? 5 : 4);
					break;
				}
				case 3:
					battleSetupData = battleSetupData2;
					lstRes.Add(PathUtil.GetFakeSptPath((string)(((BattleEntryData)(evt.Entry)).InitFakeSptName)));
					goto IL_03d1;
				case 5:
					num = ((((DungeonComponent)(dungeonComponent)).GetDebugPVEMode() == (ePVEMode)(1)) ? 8 : 0);
					break;
				default:
					((EventWithRes2<Evt_SceneChangeLoadBattlePrepare>)(this)).GetDependentRes2((Scene)(scene), (evt), (List<string>)(lstRes));
					battleSetupData = ((BattleEntryData)(evt.Entry)).Setup;
					dungeonComponent = ((Entity)(scene)).DungeonComp();
					if (!string.IsNullOrEmpty(((BattleEntryData)(evt.Entry)).InitFakeSptName))
					{
						battleSetupData2 = battleSetupData;
						num = 3;
						break;
					}
					goto IL_03d1;
				case 11:
					teamSaveData2 = array2[num2];
					if (teamSaveData2 != null)
					{
						num = 7;
						break;
					}
					goto IL_0548;
				case 10:
					if (((DungeonComponent)(dungeonComponent)).GetDebugPVEMode() == (ePVEMode)3)
					{
						num = 6;
						break;
					}
					goto IL_0050;
				case 4:
					array[ExprUtility.Multiply((-1691519837), (0))] = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					array[1] = ((DungeonComponent)(dungeonComponent)).GetTeamSaveData((((byte)(0))) != 0);
					goto IL_0050;
				case 8:
				{
					PVEDebugInfo pVEDebugInfo2 = ((DungeonComponent)(dungeonComponent)).GetPVEDebugInfo();
					string debugPlayerTeamName = pVEDebugInfo2.debugPlayerTeamName;
					TeamSaveData[] array4 = array;
					int num4 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((ExprUtility.Xor((96729612), (378896639))));
					PresetTeamData presetTeamData2 = PresetTeamData.LoadData((string)(debugPlayerTeamName));
					TraceRt.ViewExit();
					array4[num4] = presetTeamData2.info;
					string debugEnemyTeamName = pVEDebugInfo2.debugEnemyTeamName;
					TeamSaveData[] array5 = array;
					int num5 = 1;
					TraceRt.ViewEnter((59578466));
					PresetTeamData presetTeamData3 = PresetTeamData.LoadData((string)(debugEnemyTeamName));
					TraceRt.ViewExit();
					array5[num5] = presetTeamData3.info;
					goto IL_0050;
				}
				case 0:
					num = ((((DungeonComponent)(dungeonComponent)).GetDebugPVEMode() == (ePVEMode)2) ? 9 : 10);
					break;
				case 9:
				{
					TeamSaveData[] array3 = array;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					int onlyCharacterBoardID = TeamPresetComponent.OnlyCharacterBoardID;
					PVEDebugInfo pVEDebugInfo = ((DungeonComponent)(dungeonComponent)).GetPVEDebugInfo();
					TraceRt.ViewEnter((41093465));
					PresetTeamData presetTeamData = PresetTeamData.CreateOnlyCharacterDefaultData((onlyCharacterBoardID), (PVEDebugInfo)(pVEDebugInfo));
					TraceRt.ViewExit();
					array3[num3] = presetTeamData.info;
					goto IL_0050;
				}
				case 2:
					array2 = array;
					num2 = 0;
					goto IL_0579;
				case 6:
				{
					BattleRecord battleRecord = BattleRecord.LoadData((string)(((DungeonComponent)(dungeonComponent)).GetPVEDebugInfo().recordFileName));
					array[0] = battleRecord.teamDatas[0].info;
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = battleRecord.teamDatas[1].info;
					goto IL_0050;
				}
				case 7:
					{
						VGame.Core.Pool.PooledObject<List<int>> pooledObject = VGame.Core.Pool.ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
						try
						{
							switch (0)
							{
							default:
							{
								TeamSaveData teamSaveData = teamSaveData2;
								List<int> list2 = list;
								TraceRt.ViewEnter((87350329));
								((TeamSaveData)(teamSaveData)).GetAllBoardList((List<int>)(list2));
								TraceRt.ViewExit();
								List<int>.Enumerator enumerator = list.GetEnumerator();
								try
								{
									while (true)
									{
										IL_045e:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 1:
												if (enumerator.MoveNext())
												{
													num = 2;
													continue;
												}
												goto end_IL_0449;
											case 0:
												lstRes.Add(BoardData.GetConfLoadPath((string)(((CBoard)(cBoard)).FileName)));
												break;
											default:
											{
												int current = enumerator.Current;
												cBoard = ((TbBoard)(((Tables)(CfgManager.tables)).TbBoard)).GetOrDefault((current));
												if (cBoard != null)
												{
													num = 0;
													continue;
												}
												break;
											}
											}
											goto IL_045e;
											continue;
											end_IL_0449:
											break;
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								break;
							}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						goto IL_0548;
					}
					IL_0579:
					num = 1;
					goto IL_0537;
					IL_0050:
					num = 2;
					break;
					IL_0548:
					num = 0;
					goto IL_0537;
					IL_0537:
					switch (num)
					{
					case 1:
						goto IL_056c;
					}
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0579;
					IL_056c:
					if (num2 < array2.Length)
					{
						num = 11;
						break;
					}
					return;
					IL_03d1:
					battleSetupData2 = battleSetupData;
					num = 12;
					break;
				}
			}
		}

		protected override void OnResLoading(float progress)
		{
			int num = 1;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((ProgressService)(progressService)).Report((ProgressSegment)(SceneSwitchProgress.Prepare), (progress));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 0;
				}
				else
				{
					progressService = progressService2;
					num = 2;
				}
			}
		}

		protected override void OnResLoading2(float progress)
		{
			int num = 1;
			ProgressService progressService = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((ProgressService)(progressService)).Report((ProgressSegment)(SceneSwitchProgress.Prepare), (progress));
					return;
				}
				ProgressService progressService2 = ET.Singleton<ProgressService>.Instance;
				if (progressService2 == null)
				{
					progressService = progressService2;
					num = 2;
				}
				else
				{
					progressService = progressService2;
					num = 0;
				}
			}
		}

		[AsyncStateMachine(typeof(<Run>d__7))]
		protected unsafe override ETTask Run(Scene scene, Evt_SceneChangeLoadBattlePrepare args)
		{
			<Run>d__7 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.scene = scene;
			obj.args = args;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(SceneChangeLoadBattlePerpareEvent.<Run>d__7*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}
	}
}
