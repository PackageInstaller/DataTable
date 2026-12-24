namespace VGame.Battle.Function
{
	public static class CommandHelper
	{
		public const int TacticRejectIndexMismatch = 1;

		public const int TacticRejectNotDecisionPhase = 2;

		public unsafe static void NotifyLocalTacticRejected(VKeyProcessorContext ctx, SyncCmd cmd, int reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_0107;
			IL_0107:
			num = 5;
			goto IL_000c;
			IL_000c:
			BattleStateComponent battleStateComponent = default;
			object obj3 = default;
			Scene scene2 = default;
			BattlePlayerComponent battlePlayerComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 3:
				{
					int playerId = cmd.playerId;
					SID sID = ((BattleStateComponent)(battleStateComponent)).MyTeamSid;
					if (playerId != ((SID*)((nint)(&sID)))->RoleIndex)
					{
						return;
					}
					num = 4;
					continue;
				}
				case 5:
					obj3 = ctx?.battlePlayerComp;
					num = 7;
					continue;
				case 4:
					scene2 = ((Entity)(battlePlayerComponent)).ClientScene();
					if (scene2 == null)
					{
						return;
					}
					num = 1;
					continue;
				case 2:
					obj2 = ((BattlePlayerComponent)(battlePlayerComponent)).BattleStateComp;
					goto IL_0121;
				case 7:
					battlePlayerComponent = (BattlePlayerComponent)obj3;
					if (battlePlayerComponent == null)
					{
						obj2 = null;
						goto IL_0121;
					}
					num = 2;
					continue;
				case 0:
					battleStateComponent = (BattleStateComponent)obj;
					if (battlePlayerComponent == null || battleStateComponent == null)
					{
						return;
					}
					num = 3;
					continue;
				case 1:
					{
						EventSystem eventSystem = Singleton<EventSystem>.Instance;
						Scene scene = scene2;
						Evt_TacticChangeRejected evt_TacticChangeRejected = new Evt_TacticChangeRejected
						{
							VKey = cmd.vkey,
							Reason = reason
						};
						((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene), in *(Evt_TacticChangeRejected*)((UIntPtr)(&evt_TacticChangeRejected)));
						return;
					}
					IL_0121:
					obj = obj2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E1((242070960), (reason));
			goto IL_0107;
		}

		public static TeamEntity GetCommandTeam(BattlePlayerComponent comp, SyncCmd cmd)
		{
			int num = 0;
			TeamComponent teamComponent = default;
			object obj2 = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					obj = ((TeamComponent)(teamComponent)).GetTeamByTeamID((cmd.playerId));
					goto IL_009f;
				case 2:
				{
					TeamEntity teamEntity = (TeamEntity)obj2;
					if (teamEntity == null)
					{
						num = 4;
						continue;
					}
					return teamEntity;
				}
				case 4:
					Log.Warning((string)(ZString.Format((string)("Team not found for command: {0}"), (SyncCmd)(cmd))));
					return null;
				case 3:
					{
						obj = null;
						goto IL_009f;
					}
					IL_009f:
					obj2 = obj;
					num = 2;
					continue;
				}
				TeamComponent teamComponent2 = ((Entity)(((Entity)(comp)).DomainScene())).GetComponent<TeamComponent>();
				if (teamComponent2 == null)
				{
					teamComponent = teamComponent2;
					num = 3;
				}
				else
				{
					teamComponent = teamComponent2;
					num = 1;
				}
			}
		}

		public unsafe static bool IsMyTeam(BattlePlayerComponent comp, int roleIdx)
		{
			SID sID = ((BattleStateComponent)(((BattlePlayerComponent)(comp)).BattleStateComp)).MyTeamSid;
			return roleIdx == ((SID*)((nint)(&sID)))->RoleIndex;
		}

		public static bool EnsureDecisionPhase(VKeyProcessorContext ctx, string vkeyName, bool errorIfMissing)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					Log.Error((string)(ZString.Concat((string)(vkeyName), (string)(": 不在决策阶段"))));
					goto IL_0097;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					Log.Warning((string)(ZString.Concat((string)(vkeyName), (string)(": 不在决策阶段"))));
					goto IL_0097;
				case 1:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0097:
					num = 1;
					continue;
				}
				if (((BattleScriptComponent)(ctx.battleScriptComp)).DecisionCtx.battleState != (EBattleState)(1))
				{
					num = ((!errorIfMissing) ? 4 : 2);
				}
				else
				{
					num = 3;
				}
			}
		}

		public unsafe static void FinishTacticChange(VKeyProcessorContext ctx, int playerId, bool timeout)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000c;
			}
			goto IL_033b;
			IL_033b:
			num = 17;
			goto IL_000c;
			IL_000c:
			Scene scene6 = default;
			Scene scene2 = default;
			EventSystem eventSystem4 = default;
			Scene scene7 = default;
			ref Evt_SetGlobalTacticChangeStatus reference2 = default;
			BattleScriptComponent battleScriptComp = default;
			HashSet<int> hashSet4 = default;
			int num4 = default;
			bool flag = default;
			BattlePlayerComponent battlePlayerComp = default;
			HashSet<int> hashSet = default;
			Evt_SetGlobalTacticChangeStatus evt_SetGlobalTacticChangeStatus = default;
			BattleComponent battleComponent = default;
			EventSystem eventSystem2 = default;
			Scene scene4 = default;
			ref Evt_SetGlobalTacticChangeStatus reference = default;
			int status = default;
			while (true)
			{
				EventSystem eventSystem5;
				Scene scene8;
				ref Evt_SetGlobalTacticChangeStatus reference3;
				int num5;
				HashSet<int> hashSet3;
				int num3;
				Scene scene;
				HashSet<int> hashSet2;
				switch (num)
				{
				case 10:
					scene6 = scene2;
					if (scene6 != null)
					{
						num = 16;
						continue;
					}
					goto IL_0165;
				case 13:
					eventSystem5 = eventSystem4;
					scene8 = scene7;
					reference3 = ref reference2;
					num5 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_043c;
				case 9:
					if (((BattleScriptComponent)(battleScriptComp)).DecisionCtx.battleState != EBattleState.Fighting)
					{
						num = 8;
						continue;
					}
					goto IL_0133;
				case 19:
					hashSet3 = hashSet4;
					num3 = num4;
					TraceRt.WS((ExprUtility.Multiply((-951987055), (73416647))));
					goto IL_03d0;
				case 3:
					scene = ((Entity)(battleScriptComp)).CurrentScene();
					goto IL_040a;
				case 20:
					eventSystem5 = eventSystem4;
					scene8 = scene7;
					reference3 = ref reference2;
					num5 = 8;
					goto IL_043c;
				case 15:
					if (((BattleScriptComponent)(battleScriptComp)).DecisionCtx.battleState == EBattleState.Fighting)
					{
						num = 11;
						continue;
					}
					goto IL_019c;
				case 0:
					flag = ((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComp)).BattleStateComp)).IsTacticChangeComplete((HashSet<int>)(((BattlePlayerComponent)(battlePlayerComp)).PlayerSet));
					goto IL_0284;
				case 21:
					hashSet2 = hashSet;
					TraceRt.WS((409012689));
					goto IL_03ee;
				case 8:
					((DecisionContext)(((BattleScriptComponent)(battleScriptComp)).DecisionCtx)).EnterFightingPhase();
					Log.Info((string)("[PVP] 全员提前结束战术调整，直接开始下一回合"));
					goto IL_0133;
				case 16:
				{
					EventSystem eventSystem3 = Singleton<EventSystem>.Instance;
					Scene scene5 = scene6;
					evt_SetGlobalTacticChangeStatus = default;
					if (!flag)
					{
						reference2 = ref evt_SetGlobalTacticChangeStatus;
						scene7 = scene5;
						eventSystem4 = eventSystem3;
						num = 13;
					}
					else
					{
						reference2 = ref evt_SetGlobalTacticChangeStatus;
						scene7 = scene5;
						eventSystem4 = eventSystem3;
						num = 20;
					}
					continue;
				}
				case 12:
					hashSet3 = ((BattlePlayerComponent)(battlePlayerComp)).PlayerSet;
					num3 = playerId;
					if (TraceRt.On)
					{
						num4 = num3;
						hashSet4 = hashSet3;
						num = 19;
						continue;
					}
					goto IL_03d0;
				case 17:
					battlePlayerComp = ctx.battlePlayerComp;
					battleScriptComp = ctx.battleScriptComp;
					battleComponent = ((Entity)(((Entity)(battlePlayerComp)).Domain)).GetComponent<BattleComponent>();
					flag = timeout;
					if (!timeout)
					{
						num = 18;
						continue;
					}
					goto IL_0284;
				case 22:
				{
					EventSystem eventSystem = eventSystem2;
					Scene scene3 = scene4;
					reference.Status = (EGlobalTacticChangeStatus)status;
					evt_SetGlobalTacticChangeStatus.Timeout = timeout;
					((EventSystem)(eventSystem)).PublishPresentation((Scene)(scene3), in *(Evt_SetGlobalTacticChangeStatus*)((UIntPtr)(&evt_SetGlobalTacticChangeStatus)));
					goto IL_0165;
				}
				case 14:
					scene = ((Entity)(battlePlayerComp)).ClientScene();
					if (scene == null)
					{
						scene2 = scene;
						num = 3;
						continue;
					}
					goto IL_040a;
				case 1:
					((HashSet<int>)(hashSet4)).Add((num4));
					goto IL_0262;
				case 18:
					((BattleComponent)(battleComponent)).Pause();
					((BattleScriptComponent)(battleScriptComp)).StopTeamEdit((playerId));
					if (((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComp)).BattleStateComp)).IsFrameSyncClientRole((playerId)))
					{
						num = 12;
						continue;
					}
					goto IL_0262;
				case 11:
					((BattleScriptComponent)(battleScriptComp)).TryStartNextRoundFromHalfTime();
					goto IL_019c;
				case 5:
					hashSet2 = ((BattlePlayerComponent)(battlePlayerComp)).PlayerSet;
					if (TraceRt.On)
					{
						hashSet = hashSet2;
						num = 21;
						continue;
					}
					goto IL_03ee;
				case 4:
					((BattleComponent)(battleComponent)).Resume();
					goto IL_00ed;
				case 7:
					((HashSet<int>)(hashSet)).Clear();
					((BattleScriptComponent)(battleScriptComp)).ExitDecisionPhase();
					if (((BattleStateComponent)(((BattlePlayerComponent)(battlePlayerComp)).BattleStateComp)).IsPvp())
					{
						num = 9;
						continue;
					}
					goto IL_0133;
				case 2:
					{
						BattlePlayerComponent battlePlayerComponent = battlePlayerComp;
						int num2 = ((BattlePlayerComponent)(battlePlayerComponent)).TacticChangeIndex;
						((BattlePlayerComponent)(battlePlayerComponent)).TacticChangeIndex = (num2 + (1));
						return;
					}
					IL_040a:
					scene2 = scene;
					num = 10;
					continue;
					IL_0262:
					num = 0;
					continue;
					IL_03d0:
					num4 = num3;
					hashSet4 = hashSet3;
					num = 1;
					continue;
					IL_0165:
					if (flag)
					{
						num = 15;
						continue;
					}
					return;
					IL_0133:
					num = 4;
					continue;
					IL_03ee:
					hashSet = hashSet2;
					num = 7;
					continue;
					IL_0284:
					if (flag)
					{
						num = 5;
						continue;
					}
					goto IL_00ed;
					IL_043c:
					status = num5;
					reference = ref reference3;
					scene4 = scene8;
					eventSystem2 = eventSystem5;
					num = 22;
					continue;
					IL_00ed:
					num = 14;
					continue;
					IL_019c:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((ExprUtility.Add((881335863), (-729948899))), (playerId), (timeout ? 1 : 0));
			goto IL_033b;
		}
	}
}
