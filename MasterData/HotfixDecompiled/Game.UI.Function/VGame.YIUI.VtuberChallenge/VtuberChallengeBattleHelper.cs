namespace VGame.YIUI.VtuberChallenge
{
	public static class VtuberChallengeBattleHelper
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <PrepareBattleAndOpenTeamEditorAsync>d__0 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public ZoneAct2BatchInfo batchInfo;

			public ZoneAct2VtuberBrief selected;

			private GloryMemoryComponent <gloryMemory>5__2;

			private ActivityData <actData>5__3;

			private VtuberRegionIconContext <regionIconContext>5__4;

			private ETTask<ZoneActRunCmdResp> <enemyCellBoxTask>5__5;

			private GloryMemoryNetworkComponent <netComp>5__6;

			private int <teamId>5__7;

			private int <slotId>5__8;

			private GloryMemorySlotDetailData <slotDetail>5__9;

			private int <featureVtuberIpId>5__10;

			private DungeonComponent <dungeonComp>5__11;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				bool flag;
				try
				{
					int num2 = num switch
					{
						2 => 20, 
						0 => 3, 
						1 => 55, 
						_ => 46, 
					};
					ref <PrepareBattleAndOpenTeamEditorAsync>d__0 reference2 = default;
					ETTask<ZoneActRunCmdResp> eTTask2 = default;
					CellBoxTeamInfo cellBoxTeamInfo = default;
					object obj14 = default;
					DungeonComponent dungeonComponent4 = default;
					DungeonTeamData dungeonTeamData6 = default;
					DungeonTeamData dungeonTeamData8 = default;
					ETTask<bool> eTTask = default;
					ZoneAct2Output zoneAct2Output = default;
					object obj15 = default;
					DungeonComponent dungeonComponent2 = default;
					DungeonTeamData dungeonTeamData2 = default;
					DungeonTeamData dungeonTeamData4 = default;
					ZoneActRunCmdOutput zoneActRunCmdOutput2 = default;
					ZoneActRunCmdResp zoneActRunCmdResp2 = default;
					ref <PrepareBattleAndOpenTeamEditorAsync>d__0 reference4 = default;
					object obj7 = default;
					CDungeonConf cDungeonConf = default;
					object obj4 = default;
					int num3 = default;
					ActivityCenterComponent activityCenterComponent = default;
					DungeonComponent dungeonComponent11 = default;
					DungeonTeamData dungeonTeamData14 = default;
					DungeonTeamData dungeonTeamData13 = default;
					object extraBuildData = default;
					int num6 = default;
					int num5 = default;
					ZoneFightExplosionPointInfo zoneFightExplosionPointInfo = default;
					DungeonComponent dungeonComponent6 = default;
					ZoneAct2VtuberBrief zoneAct2VtuberBrief = default;
					object obj9 = default;
					DungeonComponent dungeonComponent8 = default;
					object obj11 = default;
					YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent = default;
					ref <PrepareBattleAndOpenTeamEditorAsync>d__0 reference5 = default;
					int num8 = default;
					DungeonComponent dungeonComponent9 = default;
					DungeonTeamData dungeonTeamData11 = default;
					DungeonTeamData dungeonTeamData10 = default;
					object saveData = default;
					GloryMemorySlotDetailData gloryMemorySlotDetailData = default;
					ref <PrepareBattleAndOpenTeamEditorAsync>d__0 reference3 = default;
					object obj10 = default;
					while (true)
					{
						ref <PrepareBattleAndOpenTeamEditorAsync>d__0 reference;
						object obj;
						DungeonComponent dungeonComponent3;
						DungeonTeamData dungeonTeamData5;
						DungeonTeamData dungeonTeamData7;
						object obj5;
						object obj13;
						DungeonComponent dungeonComponent;
						DungeonTeamData dungeonTeamData;
						DungeonTeamData dungeonTeamData3;
						object obj3;
						object obj12;
						int num4;
						ref <PrepareBattleAndOpenTeamEditorAsync>d__0 reference6;
						int num9;
						object obj2;
						bool flag2;
						object obj8;
						int num7;
						DungeonComponent dungeonComponent5;
						object obj6;
						switch (num2)
						{
						case 17:
							reference = ref reference2;
							obj = null;
							goto IL_0d1d;
						case 20:
							eTTask2 = (ETTask<ZoneActRunCmdResp>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0323;
						case 24:
							cellBoxTeamInfo = (CellBoxTeamInfo)obj14;
							num2 = ((cellBoxTeamInfo != null) ? 18 : 12);
							continue;
						case 57:
							dungeonComponent3 = dungeonComponent4;
							dungeonTeamData5 = dungeonTeamData6;
							dungeonTeamData7 = dungeonTeamData8;
							obj5 = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetTeamSaveDataFromSlotDetail((GloryMemorySlotDetailData)(<slotDetail>5__9), (((byte)(0))) != 0);
							goto IL_0da7;
						case 32:
							Log.LogError((string)("[VtuberChallenge][Challenge] 请求荣耀回忆简要信息失败"));
							flag = (byte)(0) != 0;
							break;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0908;
						case 30:
							Log.LogError((string)("[VtuberChallenge][Challenge] 批次数据为空"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 51:
							zoneAct2Output = (ZoneAct2Output)obj15;
							if (zoneAct2Output == null)
							{
								obj13 = null;
								goto IL_0e39;
							}
							num2 = 40;
							continue;
						case 54:
							num = (<>1__state = 2);
							<>u__1 = eTTask2;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask2, ref this);
							return;
						case 21:
							dungeonComponent = dungeonComponent2;
							dungeonTeamData = dungeonTeamData2;
							dungeonTeamData3 = dungeonTeamData4;
							obj3 = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetExtraBuildDataFromSlotDetail((GloryMemorySlotDetailData)(<slotDetail>5__9));
							goto IL_0ddf;
						case 47:
							obj12 = ((ZoneActRunCmdOutput)(zoneActRunCmdOutput2)).Act2Output;
							goto IL_0e2b;
						case 10:
						{
							ZoneActRunCmdOutput zoneActRunCmdOutput = ((ZoneActRunCmdResp)(zoneActRunCmdResp2)).CmdOutput;
							if (zoneActRunCmdOutput == null)
							{
								zoneActRunCmdOutput2 = zoneActRunCmdOutput;
								num2 = 56;
							}
							else
							{
								zoneActRunCmdOutput2 = zoneActRunCmdOutput;
								num2 = 47;
							}
							continue;
						}
						case 66:
							<slotDetail>5__9 = null;
							if (!VtuberChallengeRedDot.IsFinalBattleBatch((ZoneAct2BatchInfo)(batchInfo)))
							{
								reference4 = ref this;
								num2 = 50;
							}
							else
							{
								reference4 = ref this;
								num2 = 1;
							}
							continue;
						case 56:
							obj12 = null;
							goto IL_0e2b;
						case 39:
						{
							<dungeonComp>5__11 = ((Entity)(YIUIComponent.ClientScene)).DungeonComp();
							DungeonComponent dungeonComponent7 = <dungeonComp>5__11;
							DungeonTeamData dungeonTeamData9 = new DungeonTeamData();
							if (<slotDetail>5__9 != null)
							{
								dungeonTeamData8 = dungeonTeamData9;
								dungeonTeamData6 = dungeonTeamData9;
								dungeonComponent4 = dungeonComponent7;
								num2 = 57;
							}
							else
							{
								dungeonTeamData8 = dungeonTeamData9;
								dungeonTeamData6 = dungeonTeamData9;
								dungeonComponent4 = dungeonComponent7;
								num2 = 52;
							}
							continue;
						}
						case 26:
							if (obj7 == null)
							{
								num2 = 61;
								continue;
							}
							goto IL_03d8;
						case 38:
							num4 = ((CDungeonConf)(cDungeonConf)).LevelID;
							goto IL_0e63;
						case 61:
							<teamId>5__7 = ExprUtility.Multiply((-1691519837), (0));
							<slotId>5__8 = ExprUtility.Multiply((-1691519837), (0));
							<slotDetail>5__9 = null;
							goto IL_03d8;
						case 53:
							Log.LogError((string)(obj4), (num3));
							flag = (byte)(0) != 0;
							break;
						case 37:
							dungeonComponent = dungeonComponent2;
							dungeonTeamData = dungeonTeamData2;
							dungeonTeamData3 = dungeonTeamData4;
							obj3 = null;
							goto IL_0ddf;
						case 27:
							<teamId>5__7 = 0;
							<slotId>5__8 = 0;
							num2 = ((((ZoneAct2VtuberBrief)(selected)).LastUsedGloryTeamId != 0) ? 23 : 31);
							continue;
						case 34:
							reference = ref reference2;
							obj = ((ActivityCenterComponent)(activityCenterComponent)).FindActivityByType((EActShowType)(2));
							goto IL_0d1d;
						case 25:
							num = (<>1__state = ExprUtility.Multiply((-1691519837), (0)));
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 8:
						{
							DungeonComponent dungeonComponent13 = dungeonComponent11;
							DungeonTeamData dungeonTeamData15 = dungeonTeamData14;
							dungeonTeamData13.ExtraBuildData = (VGame.Battle.Model.TeamExtraBuildData)extraBuildData;
							((DungeonComponent)(dungeonComponent13)).SetDungeonTeamData((DungeonTeamData)(dungeonTeamData15), (((byte)(1))) != 0);
							<regionIconContext>5__4.TeamData = (<dungeonComp>5__11.PlayerTeamData.SaveData, <dungeonComp>5__11.PlayerTeamData.ExtraBuildData);
							eTTask2 = ((ETTask<ZoneActRunCmdResp>)(<enemyCellBoxTask>5__5)).GetAwaiter();
							if (!((ETTask<ZoneActRunCmdResp>)(eTTask2)).IsCompleted)
							{
								num2 = 54;
								continue;
							}
							goto IL_0323;
						}
						case 28:
						{
							int num10 = num6;
							((DungeonComponent)(<dungeonComp>5__11)).SetDungeonBasicData((num5), (EDungeonType)(8), (num10));
							((DungeonComponent)(<dungeonComp>5__11)).SetVtuberChallengeDungeonData((VtuberChallengeDungeonData)(new VtuberChallengeDungeonData
							{
								VtuberIpId = ((ZoneAct2VtuberBrief)(selected)).VtuberIpId,
								GloryTeamId = <teamId>5__7,
								GlorySlotId = <slotId>5__8,
								ActId = <actData>5__3.ActId,
								BatchId = ((ZoneAct2BatchInfo)(batchInfo)).BatchId
							}));
							DungeonComponent dungeonComponent12 = <dungeonComp>5__11;
							ZoneFightExplosionPointInfo zoneFightExplosionPointInfo2 = ((ZoneAct2Output)(zoneAct2Output)).ExplosionPointInfo;
							if (zoneFightExplosionPointInfo2 == null)
							{
								zoneFightExplosionPointInfo = zoneFightExplosionPointInfo2;
								dungeonComponent6 = dungeonComponent12;
								num2 = 43;
							}
							else
							{
								zoneFightExplosionPointInfo = zoneFightExplosionPointInfo2;
								dungeonComponent6 = dungeonComponent12;
								num2 = 22;
							}
							continue;
						}
						case 50:
							reference6 = ref reference4;
							num9 = ((ZoneAct2VtuberBrief)(selected)).VtuberIpId;
							goto IL_0d49;
						case 42:
						{
							ZoneAct2VtuberBrief zoneAct2VtuberBrief2 = selected;
							if (zoneAct2VtuberBrief2 == null)
							{
								zoneAct2VtuberBrief = zoneAct2VtuberBrief2;
								obj9 = "[VtuberChallenge][Challenge] 主播荣耀回忆数据为空，vtuberIpId={0}";
								num2 = 7;
							}
							else
							{
								zoneAct2VtuberBrief = zoneAct2VtuberBrief2;
								obj9 = "[VtuberChallenge][Challenge] 主播荣耀回忆数据为空，vtuberIpId={0}";
								num2 = 6;
							}
							continue;
						}
						case 49:
						{
							((DungeonComponent)(dungeonComponent8)).SetExplosionData((List<DungeonExplosionData>)(ServerDataConverter.ToList((IEnumerable<ZoneFightExplosionPointDetailInfo>)(obj11), (Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>)(new Func<ZoneFightExplosionPointDetailInfo, DungeonExplosionData>(ServerDataConverter.GetExplosionData)))));
							((DungeonComponent)(<dungeonComp>5__11)).SetDungeonTeamData((DungeonTeamData)(new DungeonTeamData
							{
								SaveData = ServerDataConverter.GetTeamSaveData((CellBoxInfoMsg)(((CellBoxTeamInfo)(cellBoxTeamInfo)).Info), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (ESaveDataSource)(2)),
								ExtraBuildData = ServerDataConverter.GetTeamExtraBuildData((Cfg.TeamExtraBuildData)(((CellBoxTeamInfo)(cellBoxTeamInfo)).TeamExtraBuildData))
							}), (((byte)(0))) != 0);
							YIUI_BattleTeamEditorComponent yIUI_BattleTeamEditorComponent2 = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleTeamEditorComponent>();
							if (yIUI_BattleTeamEditorComponent2 == null)
							{
								yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
								num2 = 63;
							}
							else
							{
								yIUI_BattleTeamEditorComponent = yIUI_BattleTeamEditorComponent2;
								num2 = 41;
							}
							continue;
						}
						case 29:
							Log.LogError((string)("[VtuberChallenge][Challenge] GloryMemoryComponent 为空"));
							flag = (byte)(0) != 0;
							break;
						case 33:
							num4 = 0;
							goto IL_0e63;
						case 23:
							<teamId>5__7 = ((ZoneAct2VtuberBrief)(selected)).LastUsedGloryTeamId;
							<slotId>5__8 = ((ZoneAct2VtuberBrief)(selected)).LastUsedGlorySlotId;
							goto IL_0c6b;
						case 60:
							obj2 = null;
							goto IL_0d75;
						case 59:
							num = (<>1__state = 1);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref eTTask, ref this);
							return;
						case 12:
							Log.LogError((string)("[VtuberChallenge][Challenge] 获取敌方芯盒失败，vtuberIpId={0}"), (((ZoneAct2VtuberBrief)(selected)).VtuberIpId));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 55:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0b06;
						case 1:
							reference6 = ref reference4;
							num9 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0d49;
						case 5:
							reference5.<featureVtuberIpId>5__10 = num8;
							flag2 = (uint)<teamId>5__7 > (uint)(0);
							if (flag2)
							{
								num2 = 44;
								continue;
							}
							goto IL_07eb;
						case 14:
							obj12 = null;
							goto IL_0e2b;
						case 63:
							num2 = 9;
							continue;
						case 0:
							if (selected != null)
							{
								num2 = 16;
								continue;
							}
							goto IL_0b1e;
						case 19:
						{
							DungeonComponent dungeonComponent10 = dungeonComponent9;
							DungeonTeamData dungeonTeamData12 = dungeonTeamData11;
							dungeonTeamData10.SaveData = (TeamSaveData)saveData;
							if (<slotDetail>5__9 != null)
							{
								dungeonTeamData4 = dungeonTeamData12;
								dungeonTeamData2 = dungeonTeamData12;
								dungeonComponent2 = dungeonComponent10;
								num2 = 21;
							}
							else
							{
								dungeonTeamData4 = dungeonTeamData12;
								dungeonTeamData2 = dungeonTeamData12;
								dungeonComponent2 = dungeonComponent10;
								num2 = 37;
							}
							continue;
						}
						case 48:
						{
							CDungeonConf cDungeonConf2 = ((TbDungeonConf)(((Tables)(CfgManager.tables)).TbDungeonConf)).GetOrDefault((num5));
							if (cDungeonConf2 == null)
							{
								cDungeonConf = cDungeonConf2;
								num2 = 33;
							}
							else
							{
								cDungeonConf = cDungeonConf2;
								num2 = 38;
							}
							continue;
						}
						case 6:
							obj8 = obj9;
							num7 = ((ZoneAct2VtuberBrief)(zoneAct2VtuberBrief)).VtuberIpId;
							goto IL_0cf1;
						case 44:
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<netComp>5__6)).EnsureTeamDetailAsync((<teamId>5__7), (((byte)(1))) != 0, (<featureVtuberIpId>5__10)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 59;
								continue;
							}
							goto IL_0b06;
						case 4:
							<slotDetail>5__9 = ((GloryMemoryComponent)(<gloryMemory>5__2)).GetSlotDetailDataByTeamIdAndThirdKey((<teamId>5__7), (<slotId>5__8));
							goto IL_02dd;
						case 65:
							Log.LogError((string)("[VtuberChallenge][Challenge] 活动中心不存在主播挑战活动，无法请求敌方芯盒"));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 41:
							((YIUI_BattleTeamEditorComponent)(yIUI_BattleTeamEditorComponent)).OpenVtuberChallengeTeamEditorPanel((VtuberChallengeEditorEntryData)(new VtuberChallengeEditorEntryData
							{
								TeamId = <teamId>5__7,
								SlotId = <slotId>5__8,
								VtuberIpId = <featureVtuberIpId>5__10,
								RegionIconContext = <regionIconContext>5__4
							}));
							goto case 63;
						case 40:
							obj13 = ((ZoneAct2Output)(zoneAct2Output)).CellBoxTeam;
							goto IL_0e39;
						case 36:
						{
							GloryMemorySlotDetailData gloryMemorySlotDetailData2 = <slotDetail>5__9;
							if (gloryMemorySlotDetailData2 == null)
							{
								gloryMemorySlotDetailData = gloryMemorySlotDetailData2;
								num2 = 60;
							}
							else
							{
								gloryMemorySlotDetailData = gloryMemorySlotDetailData2;
								num2 = 58;
							}
							continue;
						}
						case 22:
							dungeonComponent5 = dungeonComponent6;
							obj6 = ((ZoneFightExplosionPointInfo)(zoneFightExplosionPointInfo)).ExplosionPointList;
							goto IL_0e91;
						case 15:
							<gloryMemory>5__2 = ((Entity)(YIUIComponent.ClientScene)).GloryMemoryComp();
							num2 = ((<gloryMemory>5__2 != null) ? 62 : 29);
							continue;
						case 2:
							reference3.<actData>5__3 = (ActivityData)obj10;
							num2 = ((<actData>5__3 != null) ? 11 : 65);
							continue;
						case 7:
							obj8 = obj9;
							num7 = 0;
							goto IL_0cf1;
						case 31:
							VtuberChallengeBattleHelper.TryGetDefaultTeamSlot((GloryMemoryComponent)(<gloryMemory>5__2), out <teamId>5__7, out <slotId>5__8);
							goto IL_0c6b;
						case 18:
							num5 = ((CVtuberGloryMemory)(((ZoneAct2VtuberBrief)(selected)).GloryMemory)).BattleID;
							num2 = ((num5 > 0) ? 48 : 35);
							continue;
						case 43:
							dungeonComponent5 = dungeonComponent6;
							obj6 = null;
							goto IL_0e91;
						case 45:
						{
							ZoneActRunCmdResp zoneActRunCmdResp = ((ETTask<ZoneActRunCmdResp>)(eTTask2)).GetResult();
							if (zoneActRunCmdResp == null)
							{
								zoneActRunCmdResp2 = zoneActRunCmdResp;
								num2 = 14;
							}
							else
							{
								zoneActRunCmdResp2 = zoneActRunCmdResp;
								num2 = 10;
							}
							continue;
						}
						case 52:
							dungeonComponent3 = dungeonComponent4;
							dungeonTeamData5 = dungeonTeamData6;
							dungeonTeamData7 = dungeonTeamData8;
							obj5 = null;
							goto IL_0da7;
						case 64:
							flag2 = ((ETTask<bool>)(eTTask)).GetResult();
							goto IL_07eb;
						case 11:
							<regionIconContext>5__4 = new VtuberRegionIconContext(selected);
							<enemyCellBoxTask>5__5 = ((ActivityCenterComponent)(activityCenterComponent)).RequestVtuberCellBox((<actData>5__3.ActId), (((ZoneAct2VtuberBrief)(selected)).VtuberIpId));
							<netComp>5__6 = ((GloryMemoryComponent)(<gloryMemory>5__2)).NetworkComp();
							eTTask = ((ETTask<bool>)(((GloryMemoryNetworkComponent)(<netComp>5__6)).RequestAndSyncGloryMemoryBriefInfo((-1), (((byte)(0))) != 0, (IList<int>)(null)))).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 25;
								continue;
							}
							goto IL_0908;
						case 13:
							num2 = ((!((ETTask<bool>)(eTTask)).GetResult()) ? 32 : 27);
							continue;
						case 35:
							Log.LogError((string)("[VtuberChallenge][Challenge] 荣耀回忆缺少 BattleID，vtuberIpId={0}"), (((ZoneAct2VtuberBrief)(selected)).VtuberIpId));
							flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 62:
							activityCenterComponent = ((Entity)(YIUIComponent.ClientScene)).ActivityCenterComp();
							if (activityCenterComponent == null)
							{
								reference2 = ref this;
								num2 = 17;
							}
							else
							{
								reference2 = ref this;
								num2 = 34;
							}
							continue;
						case 58:
							obj2 = gloryMemorySlotDetailData.CellBox;
							goto IL_0d75;
						case 16:
							if (((ZoneAct2VtuberBrief)(selected)).GloryMemory != null)
							{
								num2 = 15;
								continue;
							}
							goto IL_0b1e;
						default:
							num2 = ((batchInfo != null) ? 0 : 30);
							continue;
						case 9:
							{
								flag = (byte)(1) != 0;
								break;
							}
							IL_0323:
							num2 = 45;
							continue;
							IL_0e63:
							num6 = num4;
							num2 = 28;
							continue;
							IL_0908:
							num2 = 13;
							continue;
							IL_03d8:
							num2 = 39;
							continue;
							IL_0e91:
							obj11 = obj6;
							dungeonComponent8 = dungeonComponent5;
							num2 = 49;
							continue;
							IL_0cf1:
							num3 = num7;
							obj4 = obj8;
							num2 = 53;
							continue;
							IL_0da7:
							saveData = obj5;
							dungeonTeamData10 = dungeonTeamData7;
							dungeonTeamData11 = dungeonTeamData5;
							dungeonComponent9 = dungeonComponent3;
							num2 = 19;
							continue;
							IL_0d1d:
							obj10 = obj;
							reference3 = ref reference;
							num2 = 2;
							continue;
							IL_0b1e:
							num2 = 42;
							continue;
							IL_07eb:
							if (flag2)
							{
								num2 = 4;
								continue;
							}
							goto IL_02dd;
							IL_0e2b:
							obj15 = obj12;
							num2 = 51;
							continue;
							IL_02dd:
							num2 = 36;
							continue;
							IL_0b06:
							num2 = 64;
							continue;
							IL_0d75:
							obj7 = obj2;
							num2 = 26;
							continue;
							IL_0c6b:
							num2 = 66;
							continue;
							IL_0ddf:
							extraBuildData = obj3;
							dungeonTeamData13 = dungeonTeamData3;
							dungeonTeamData14 = dungeonTeamData;
							dungeonComponent11 = dungeonComponent;
							num2 = 8;
							continue;
							IL_0d49:
							num8 = num9;
							reference5 = ref reference6;
							num2 = 5;
							continue;
							IL_0e39:
							obj14 = obj13;
							num2 = 24;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					<gloryMemory>5__2 = null;
					<actData>5__3 = null;
					<regionIconContext>5__4 = null;
					<enemyCellBoxTask>5__5 = null;
					<netComp>5__6 = null;
					<slotDetail>5__9 = null;
					<dungeonComp>5__11 = null;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				<gloryMemory>5__2 = null;
				<actData>5__3 = null;
				<regionIconContext>5__4 = null;
				<enemyCellBoxTask>5__5 = null;
				<netComp>5__6 = null;
				<slotDetail>5__9 = null;
				<dungeonComp>5__11 = null;
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult(((flag ? ((byte)1) : ((byte)0))) != 0);
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[AsyncStateMachine(typeof(<PrepareBattleAndOpenTeamEditorAsync>d__0))]
		public unsafe static ETTask<bool> PrepareBattleAndOpenTeamEditorAsync(ZoneAct2BatchInfo batchInfo, ZoneAct2VtuberBrief selected)
		{
			<PrepareBattleAndOpenTeamEditorAsync>d__0 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.batchInfo = batchInfo;
			obj.selected = selected;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref obj);
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		private static bool TryGetDefaultTeamSlot(GloryMemoryComponent gloryMemory, out int teamId, out int slotId)
		{
			int num = 0;
			GloryMemoryTeamBriefData gloryMemoryTeamBriefData = default;
			int num2 = default;
			GloryMemorySlotBriefData gloryMemorySlotBriefData = default;
			List<GloryMemoryTeamBriefData> teamBriefList = default;
			GloryMemoryTeamBriefData current = default;
			GloryMemorySlotBriefData current2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				default:
					teamId = 0;
					slotId = 0;
					gloryMemoryTeamBriefData = null;
					num2 = -2147483648;
					gloryMemorySlotBriefData = null;
					teamBriefList = gloryMemory.TeamBriefList;
					num = ((teamBriefList != null) ? 2 : 1);
					break;
				case 2:
				{
					List<GloryMemoryTeamBriefData>.Enumerator enumerator = teamBriefList.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							default:
								if (!enumerator.MoveNext())
								{
									break;
								}
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (current.SlotList != null)
										{
											num = 2;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 1;
											continue;
										}
										break;
									case 2:
									{
										List<GloryMemorySlotBriefData>.Enumerator enumerator2 = current.SlotList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0115:
												num = 3;
												while (true)
												{
													switch (num)
													{
													case 0:
														if (current2.Point > num2)
														{
															num = 2;
															continue;
														}
														break;
													default:
														current2 = enumerator2.Current;
														if (current2 != null)
														{
															num = 0;
															continue;
														}
														break;
													case 3:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_00f0;
														}
														num = 1;
														continue;
													case 2:
														num2 = current2.Point;
														gloryMemoryTeamBriefData = current;
														gloryMemorySlotBriefData = current2;
														break;
													}
													goto IL_0115;
													continue;
													end_IL_00f0:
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
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										break;
									}
									}
									break;
								}
								continue;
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
					switch ((gloryMemoryTeamBriefData != null && gloryMemorySlotBriefData != null) ? 1 : 0)
					{
					default:
						return (byte)(0) != 0;
					case 1:
						teamId = gloryMemoryTeamBriefData.TeamId;
						slotId = gloryMemorySlotBriefData.SlotId;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
				}
			}
		}
	}
}
