namespace VGame.Battle.Function
{
	[VKeyProcess(507)]
	[LogTrackIgnore]
	public class SyncErrorHandler : IVKeyHandler
	{
		private HashSet<int> reportedFrames;

		public unsafe void Handle(VKeyProcessorContext ctx, SyncFrame frame, SyncCmd cmd, TeamEntity team)
		{
			int num;
			if (TraceRt.On)
			{
				num = 23;
				goto IL_000c;
			}
			goto IL_016e;
			IL_016e:
			num = 4;
			goto IL_000c;
			IL_000c:
			ref Evt_PVPSaveTrack reference18 = default;
			List<int> roundFeatures = default;
			BattlePlayerComponent battlePlayerComp = default;
			ref Evt_PVPSaveTrack reference13 = default;
			Evt_PVPSaveTrack evt_PVPSaveTrack = default;
			ref Evt_PVPSaveTrack reference5 = default;
			BattleRecordSnapshot battleRecordSnapshot10 = default;
			BattleRecordSnapshot battleRecordSnapshot9 = default;
			int num6 = default;
			long num8 = default;
			BattleRecordSnapshot battleRecordSnapshot15 = default;
			BattleRecordSnapshot battleRecordSnapshot14 = default;
			ref Evt_PVPSaveTrack reference8 = default;
			HashSet<int> hashSet4 = default;
			SyncErrorHandler syncErrorHandler2 = default;
			ref Evt_PVPSaveTrack reference15 = default;
			ref Evt_PVPSaveTrack reference16 = default;
			object encodeTrace = default;
			int num3 = default;
			BattleRecordSnapshot battleRecordSnapshot4 = default;
			BattleRecordSnapshot battleRecordSnapshot2 = default;
			ref Evt_PVPSaveTrack reference2 = default;
			Evt_PVPSaveTrack incident = default;
			int num15 = default;
			ref Evt_PVPSaveTrack reference9 = default;
			BattleRecordSnapshot battleRecordSnapshot18 = default;
			BattleRecordSnapshot battleRecordSnapshot17 = default;
			List<DungeonFrameHash> list2 = default;
			ref Evt_PVPSaveTrack reference10 = default;
			BattleRecordSnapshot battleRecordSnapshot20 = default;
			BattleRecordSnapshot battleRecordSnapshot19 = default;
			int num9 = default;
			int num4 = default;
			BattleRecordSnapshot battleRecordSnapshot7 = default;
			BattleRecordSnapshot battleRecordSnapshot6 = default;
			ref Evt_PVPSaveTrack reference4 = default;
			int num14 = default;
			HashSet<int> hashSet2 = default;
			int num12 = default;
			while (true)
			{
				ref Evt_PVPSaveTrack reference11;
				BattleRecordSnapshot battleRecordSnapshot21;
				BattleRecordSnapshot battleRecordSnapshot22;
				long num11;
				SyncErrorHandler syncErrorHandler;
				HashSet<int> hashSet3;
				ref Evt_PVPSaveTrack reference14;
				List<int> list3;
				ref Evt_PVPSaveTrack reference;
				BattleRecordSnapshot battleRecordSnapshot;
				BattleRecordSnapshot battleRecordSnapshot3;
				int num2;
				ref Evt_PVPSaveTrack reference7;
				BattleRecordSnapshot battleRecordSnapshot13;
				BattleRecordSnapshot battleRecordSnapshot16;
				List<DungeonFrameHash> list;
				ref Evt_PVPSaveTrack reference6;
				BattleRecordSnapshot battleRecordSnapshot11;
				BattleRecordSnapshot battleRecordSnapshot12;
				int num7;
				HashSet<int> hashSet;
				int num13;
				ref Evt_PVPSaveTrack reference12;
				object obj;
				int num10;
				ref Evt_PVPSaveTrack reference3;
				BattleRecordSnapshot battleRecordSnapshot5;
				BattleRecordSnapshot battleRecordSnapshot8;
				int num5;
				switch (num)
				{
				case 15:
					reference18.roundFeatures = roundFeatures;
					if (!FrameSyncDebug.CanReadIncidentTrace((battlePlayerComp)))
					{
						reference13 = ref evt_PVPSaveTrack;
						num = 29;
					}
					else
					{
						reference13 = ref evt_PVPSaveTrack;
						num = 1;
					}
					continue;
				case 12:
					reference11 = ref reference5;
					battleRecordSnapshot21 = battleRecordSnapshot10;
					battleRecordSnapshot9.winGroup = num6;
					battleRecordSnapshot22 = battleRecordSnapshot21;
					num11 = (long)((BattlePlayerComponent)(battlePlayerComp)).RecordHash;
					if (TraceRt.On)
					{
						num8 = num11;
						battleRecordSnapshot15 = battleRecordSnapshot22;
						battleRecordSnapshot14 = battleRecordSnapshot21;
						reference8 = ref reference11;
						num = 30;
						continue;
					}
					goto IL_0669;
				case 27:
					syncErrorHandler = this;
					hashSet3 = new HashSet<int>();
					if (TraceRt.On)
					{
						hashSet4 = hashSet3;
						syncErrorHandler2 = syncErrorHandler;
						num = 17;
						continue;
					}
					goto IL_0545;
				case 2:
					reference14 = ref reference15;
					list3 = new List<int>(((BattleScriptComponent)(ctx.battleScriptComp)).SceneFeatureIds);
					goto IL_0591;
				case 5:
				{
					reference16.encodeTrace = (Func<string, byte[]>)encodeTrace;
					BattleRecordSnapshot battleRecordSnapshot23 = new BattleRecordSnapshot();
					if (num3 < ExprUtility.Multiply((-1691519837), (0)))
					{
						battleRecordSnapshot4 = battleRecordSnapshot23;
						battleRecordSnapshot2 = battleRecordSnapshot23;
						reference2 = ref evt_PVPSaveTrack;
						num = 24;
					}
					else
					{
						battleRecordSnapshot4 = battleRecordSnapshot23;
						battleRecordSnapshot2 = battleRecordSnapshot23;
						reference2 = ref evt_PVPSaveTrack;
						num = 13;
					}
					continue;
				}
				case 18:
					reference14 = ref reference15;
					list3 = new List<int>();
					goto IL_0591;
				case 17:
					syncErrorHandler = syncErrorHandler2;
					hashSet3 = hashSet4;
					TraceRt.WO((hashSet3), (25522964));
					goto IL_0545;
				case 30:
					reference11 = ref reference8;
					battleRecordSnapshot21 = battleRecordSnapshot14;
					battleRecordSnapshot22 = battleRecordSnapshot15;
					num11 = TraceRt.WL((num8), (384924713));
					goto IL_0669;
				case 24:
					reference = ref reference2;
					battleRecordSnapshot = battleRecordSnapshot2;
					battleRecordSnapshot3 = battleRecordSnapshot4;
					num2 = ((BattlePlayerComponent)(battlePlayerComp)).FrameIndex;
					goto IL_05f1;
				case 3:
					syncErrorHandler2.reportedFrames = hashSet4;
					goto IL_03ea;
				case 19:
					incident.logicHashes = ((BattleLogicWriteDigest)(((BattlePlayerComponent)(battlePlayerComp)).LogicWriteDigest)).CaptureFrames((num15), out *(int*)((UIntPtr)(&incident.logicHashFirstFrame)));
					goto IL_0464;
				case 4:
					battlePlayerComp = ctx.battlePlayerComp;
					if (cmd.args != null)
					{
						num = 16;
						continue;
					}
					goto IL_0304;
				case 32:
					reference7 = ref reference9;
					battleRecordSnapshot13 = battleRecordSnapshot18;
					battleRecordSnapshot16 = battleRecordSnapshot17;
					list = list2;
					TraceRt.WO((list), (21179896));
					goto IL_0691;
				case 14:
					reference6 = ref reference10;
					battleRecordSnapshot11 = battleRecordSnapshot20;
					battleRecordSnapshot12 = battleRecordSnapshot19;
					num7 = num9;
					if (TraceRt.On)
					{
						num4 = num7;
						battleRecordSnapshot7 = battleRecordSnapshot12;
						battleRecordSnapshot6 = battleRecordSnapshot11;
						reference4 = ref reference6;
						num = 0;
						continue;
					}
					goto IL_0619;
				case 10:
					hashSet = reportedFrames;
					num13 = num15;
					if (TraceRt.On)
					{
						num14 = num13;
						hashSet2 = hashSet;
						num = 7;
						continue;
					}
					goto IL_0565;
				case 26:
					num3 = ((BattlePlayerComponent)(battlePlayerComp)).RecordedEndFrame;
					evt_PVPSaveTrack = new Evt_PVPSaveTrack
					{
						errorFrameIndex = num15,
						sceneId = ((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComp)).BattleStateComp)).SceneId,
						battleId = ((BattleScriptComponent)(ctx.battleScriptComp)).BattleId,
						seed = ((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComp)).BattleStateComp)).Seed
					};
					if (((BattleScriptComponent)(ctx.battleScriptComp)).SceneFeatureIds != null)
					{
						reference15 = ref evt_PVPSaveTrack;
						num = 2;
					}
					else
					{
						reference15 = ref evt_PVPSaveTrack;
						num = 18;
					}
					continue;
				case 11:
					Log.Error((string)(ZString.Concat((string)("PVP 不同步通知的帧号无效 "), (num15))));
					return;
				case 29:
					reference12 = ref reference13;
					obj = null;
					goto IL_05bd;
				case 16:
					if (cmd.args.Length >= ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 33;
						continue;
					}
					goto IL_0304;
				case 6:
				{
					ref Evt_PVPSaveTrack reference17 = ref reference9;
					BattleRecordSnapshot record = battleRecordSnapshot18;
					battleRecordSnapshot17.frameHashes = list2;
					reference17.record = record;
					incident = evt_PVPSaveTrack;
					if (((BattlePlayerComponent)(battlePlayerComp)).LogicWriteDigest != null)
					{
						num = 19;
						continue;
					}
					goto IL_0464;
				}
				case 9:
					num15 = num12;
					num = ((num15 < ExprUtility.Xor((-2097817526), (-2097817525))) ? 11 : 21);
					continue;
				case 8:
					if (!((HashSet<int>)(hashSet2)).Add((num14)))
					{
						return;
					}
					num = 26;
					continue;
				case 1:
					reference12 = ref reference13;
					obj = new Func<string, byte[]>(TraceRt.FreezeIncident((num15)).Encode);
					goto IL_05bd;
				case 7:
					hashSet = hashSet2;
					num13 = num14;
					TraceRt.WS((307200359));
					goto IL_0565;
				case 28:
					num10 = frame.frameId;
					goto IL_0527;
				case 21:
					if (reportedFrames == null)
					{
						num = 27;
						continue;
					}
					goto IL_03ea;
				case 33:
					num10 = cmd.args[3];
					goto IL_0527;
				case 25:
					reference7 = ref reference8;
					battleRecordSnapshot13 = battleRecordSnapshot14;
					battleRecordSnapshot15.hash = (ulong)num8;
					battleRecordSnapshot16 = battleRecordSnapshot13;
					list = new List<DungeonFrameHash>(((BattlePlayerComponent)(battlePlayerComp)).GetFrameHashes());
					if (TraceRt.On)
					{
						list2 = list;
						battleRecordSnapshot17 = battleRecordSnapshot16;
						battleRecordSnapshot18 = battleRecordSnapshot13;
						reference9 = ref reference7;
						num = 32;
						continue;
					}
					goto IL_0691;
				case 20:
					reference3 = ref reference5;
					battleRecordSnapshot5 = battleRecordSnapshot10;
					battleRecordSnapshot8 = battleRecordSnapshot9;
					num5 = TraceRt.WI((num6), (2151236));
					goto IL_0641;
				case 0:
					reference6 = ref reference4;
					battleRecordSnapshot11 = battleRecordSnapshot6;
					battleRecordSnapshot12 = battleRecordSnapshot7;
					num7 = TraceRt.WI((num4), (480974666));
					goto IL_0619;
				case 31:
					reference3 = ref reference4;
					battleRecordSnapshot5 = battleRecordSnapshot6;
					battleRecordSnapshot7.frameIndex = num4;
					battleRecordSnapshot8 = battleRecordSnapshot5;
					num5 = ((BattlePlayerComponent)(battlePlayerComp)).winGroup;
					if (TraceRt.On)
					{
						num6 = num5;
						battleRecordSnapshot9 = battleRecordSnapshot8;
						battleRecordSnapshot10 = battleRecordSnapshot5;
						reference5 = ref reference3;
						num = 20;
						continue;
					}
					goto IL_0641;
				case 13:
					reference = ref reference2;
					battleRecordSnapshot = battleRecordSnapshot2;
					battleRecordSnapshot3 = battleRecordSnapshot4;
					num2 = num3;
					goto IL_05f1;
				case 22:
					{
						((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(battlePlayerComp)).DomainScene()), (new Evt_PVPSyncError
						{
							incident = incident
						}));
						return;
					}
					IL_0641:
					num6 = num5;
					battleRecordSnapshot9 = battleRecordSnapshot8;
					battleRecordSnapshot10 = battleRecordSnapshot5;
					reference5 = ref reference3;
					num = 12;
					continue;
					IL_05f1:
					num9 = num2;
					battleRecordSnapshot19 = battleRecordSnapshot3;
					battleRecordSnapshot20 = battleRecordSnapshot;
					reference10 = ref reference;
					num = 14;
					continue;
					IL_0527:
					num12 = num10;
					num = 9;
					continue;
					IL_05bd:
					encodeTrace = obj;
					reference16 = ref reference12;
					num = 5;
					continue;
					IL_0591:
					roundFeatures = list3;
					reference18 = ref reference14;
					num = 15;
					continue;
					IL_0565:
					num14 = num13;
					hashSet2 = hashSet;
					num = 8;
					continue;
					IL_0669:
					num8 = num11;
					battleRecordSnapshot15 = battleRecordSnapshot22;
					battleRecordSnapshot14 = battleRecordSnapshot21;
					reference8 = ref reference11;
					num = 25;
					continue;
					IL_0619:
					num4 = num7;
					battleRecordSnapshot7 = battleRecordSnapshot12;
					battleRecordSnapshot6 = battleRecordSnapshot11;
					reference4 = ref reference6;
					num = 31;
					continue;
					IL_0691:
					list2 = list;
					battleRecordSnapshot17 = battleRecordSnapshot16;
					battleRecordSnapshot18 = battleRecordSnapshot13;
					reference9 = ref reference7;
					num = 6;
					continue;
					IL_0545:
					hashSet4 = hashSet3;
					syncErrorHandler2 = syncErrorHandler;
					num = 3;
					continue;
					IL_0304:
					num = 28;
					continue;
					IL_0464:
					num = 22;
					continue;
					IL_03ea:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((0x1A29B090 ^ 67247911));
			goto IL_016e;
		}
	}
}
