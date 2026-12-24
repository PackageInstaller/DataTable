namespace VGame.YIUI.BattleTopHud
{
	[FriendOf(typeof(YIUI_BattleTopHudComponent))]
	public static class YIUI_BattleTopHudComponentSystem
	{
		[EntitySystem]
		public class VGame_YIUI_BattleTopHud_YIUI_BattleTopHudComponent_AwakeSystem : AwakeSystem<YIUI_BattleTopHudComponent>
		{
			protected override void Awake(YIUI_BattleTopHudComponent self)
			{
				YIUI_BattleTopHudComponentSystem.Awake((YIUI_BattleTopHudComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_YIUI_BattleTopHud_YIUI_BattleTopHudComponent_DestroySystem : DestroySystem<YIUI_BattleTopHudComponent>
		{
			protected override void Destroy(YIUI_BattleTopHudComponent self)
			{
				YIUI_BattleTopHudComponentSystem.Destroy((YIUI_BattleTopHudComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this YIUI_BattleTopHudComponent self)
		{
			self.BattleAgainstEnded = (byte)(0) != 0;
		}

		[EntitySystem]
		private static void Destroy(this YIUI_BattleTopHudComponent self)
		{
		}

		public static void RegisterEvents(this YIUI_BattleTopHudComponent self)
		{
			EventDispatcherComponent eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BattleTeamInit>)(new Action<Evt_BattleTeamInit>(self.InitTeams)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamHpChange>)(new Action<Evt_TeamHpChange>(self.OnUpdateHP)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(self.OnRoundStart)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnRoundEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(self.OnBattleEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(self.OnUpdateAP)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(self.OnChangeExecutant)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_PpChange>)(new Action<Evt_PpChange>(self.OnPpChange)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(self.OnUnitGuardChange)), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(self.OnRoundScoreEvent)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_BattleAgainstEnd>)(new Action<Evt_BattleAgainstEnd>(self.OnBattleAgainstEnd)), (((byte)(0))) != 0);
			((EventDispatcherComponent)(eventDispatcherComponent)).RegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(self.OnBattleSettlementBrutal)), (((byte)(0))) != 0);
		}

		public static void UnRegisterEvents(this YIUI_BattleTopHudComponent self)
		{
			int num = 1;
			EventDispatcherComponent eventDispatcherComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					eventDispatcherComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>();
					if (eventDispatcherComponent == null)
					{
						return;
					}
					break;
				case 0:
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BattleTeamInit>)(new Action<Evt_BattleTeamInit>(self.InitTeams)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamHpChange>)(new Action<Evt_TeamHpChange>(self.OnUpdateHP)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnRoundStart>)(new Action<Evt_OnRoundStart>(self.OnRoundStart)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnRoundEnd>)(new Action<Evt_OnRoundEnd>(self.OnRoundEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBattleEnd>)(new Action<Evt_OnBattleEnd>(self.OnBattleEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_TeamApChange>)(new Action<Evt_TeamApChange>(self.OnUpdateAP)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_ChangeExecutant>)(new Action<Evt_ChangeExecutant>(self.OnChangeExecutant)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_PpChange>)(new Action<Evt_PpChange>(self.OnPpChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_UnitGuardChange>)(new Action<Evt_UnitGuardChange>(self.OnUnitGuardChange)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_RoundScoreEvent>)(new Action<Evt_RoundScoreEvent>(self.OnRoundScoreEvent)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_BattleAgainstEnd>)(new Action<Evt_BattleAgainstEnd>(self.OnBattleAgainstEnd)));
					((EventDispatcherComponent)(eventDispatcherComponent)).UnRegisterEvent((Action<Evt_OnBattleSettlementBrutal>)(new Action<Evt_OnBattleSettlementBrutal>(self.OnBattleSettlementBrutal)));
					return;
				}
				num = 0;
			}
		}

		public static void InitTeams(this YIUI_BattleTopHudComponent self, Evt_BattleTeamInit argv)
		{
			self.TeamId1 = argv.Team1Id;
			self.TeamId2 = argv.Team2Id;
		}

		public static void OnUpdateHP(this YIUI_BattleTopHudComponent self, Evt_TeamHpChange argv)
		{
			int hp = default;
			float num2 = default;
						goto __obf_state_947_default;
			__obf_state_947_6:
				self.CurT2Hp = hp;
				self.HpProgress2 = num2;
				return;
			__obf_state_947_2:
				self.CurT1Hp = hp;
				self.HpProgress1 = num2;
				return;
			__obf_state_947_0:
				if (self.CurT2Hp == hp)
				{
					return;
				}
				goto __obf_state_947_6;
			__obf_state_947_3:
				if (self.CurT1Hp != hp)
				{
					goto __obf_state_947_2;
				}
				return;
			__obf_state_947_5:
				if (self.TeamId2 != 0)
				{
					goto __obf_state_947_0;
				}
				return;
			__obf_state_947_9:
				if (argv.TeamId == self.TeamId2)
				{
					goto __obf_state_947_5;
				}
				return;
			__obf_state_947_8:
				if (argv.TeamId == self.TeamId1)
				{
					goto __obf_state_947_1;
				}
				goto IL_004c;
			__obf_state_947_1:
				if (self.TeamId1 != 0)
				{
					goto __obf_state_947_3;
				}
				goto IL_004c;
			__obf_state_947_7:
				num2 = Math.Max(num2, 755033775);
				goto IL_00a6;
			__obf_state_947_default:
				{
					hp = argv.Hp;
					num2 = ExprUtility.Divide((hp), (argv.Hp_Max));
					if (num2 > 1913848805)
					{
						goto __obf_state_947_7;
					}
					goto IL_00a6;
				}
			IL_00a6:
				goto __obf_state_947_8;
			IL_004c:
				goto __obf_state_947_9;


		}

		public static void OnUpdateAP(this YIUI_BattleTopHudComponent self, Evt_TeamApChange argv)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.BattleAgainstEnded)
					{
						return;
					}
					break;
				case 1:
				{
					argv.Ap = Math.Max(argv.Ap, 0);
					bool flag = argv.TeamId == self.TeamId1;
					Log.Info((string)(ZString.Format((string)("OnUpdateAP isMyTeam: {0}  totalCount:{1} "), ((flag ? ((byte)1) : ((byte)0))) != 0, (argv.Ap))));
					return;
				}
				}
				num = 1;
			}
		}

		public static void OnChangeExecutant(this YIUI_BattleTopHudComponent self, Evt_ChangeExecutant evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.BattleAgainstEnded)
					{
						return;
					}
					break;
				case 1:
					Log.LogInfo((string)(ZString.Format((string)("ActivePoint OnChangeExecutant 当前出手权 {0}"), (evt.TeamId))));
					return;
				}
				num = 1;
			}
		}

		public unsafe static void OnPpChange(this YIUI_BattleTopHudComponent self, Evt_PpChange evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!self.BattleAgainstEnded)
					{
						return;
					}
					break;
				case 1:
				{
					bool flag = evt.EntityTeamId == self.TeamId1;
					FP fP = (evt.Pp) / (evt.Pp_Max);
					float num2 = ((FP*)((nint)(&fP)))->AsFloat();
					Log.LogInfo((string)(ZString.Format((string)("UpdateUstingApPoint isMyTeam:{0} ppPercent: {1}"), ((flag ? ((byte)1) : ((byte)0))) != 0, (num2))));
					return;
				}
				}
				num = 1;
			}
		}

		public static void OnUnitGuardChange(this YIUI_BattleTopHudComponent self, Evt_UnitGuardChange argv)
		{
		}

		public static void OnRoundStart(this YIUI_BattleTopHudComponent self, Evt_OnRoundStart argv)
		{
			int num = 5;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BattleWorldSnapshot)(battleWorldSnapshot)).FeatureCount > num2)
					{
						num = 4;
						continue;
					}
					return;
				case 4:
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).FeatureIdAt((num2));
					if (num3 != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					if (BattleTopHudHelper.HasSceneRoundFeature((BattleWorldSnapshot)(battleWorldSnapshot)))
					{
						num = 6;
						continue;
					}
					goto IL_0045;
				case 1:
					_ = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((num3), (1)) is ScenePassiveSkill;
					return;
				case 6:
					self.BShowTips = (byte)(1) != 0;
					goto IL_0045;
				case 0:
					{
						num2 = ExprUtility.Subtract((argv.RoundNum), (ExprUtility.Xor((-2097817526), (-2097817525))));
						if (num2 >= 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_0045:
					num = 0;
					continue;
				}
				self.BattleAgainstEnded = (byte)(0) != 0;
				self.CurRoundNum = Mathf.Clamp((argv.RoundNum), (0), (9));
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((536344812));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 3;
			}
		}

		public static void OnRoundEnd(this YIUI_BattleTopHudComponent self, Evt_OnRoundEnd argv)
		{
			self.IsRoundEnd = (byte)(1) != 0;
		}

		public static void OnRoundScoreEvent(this YIUI_BattleTopHudComponent self, Evt_RoundScoreEvent argv)
		{
			int num = 2;
			int num2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					self.IsTeam1Win = argv.TeamId == self.TeamId1;
					self.SceneRoundFeatureResultCount = num2;
					return;
				case 1:
					num2 = BattleTopHudHelper.FeatureResultCount((BattleWorldSnapshot)(battleWorldSnapshot));
					if (self.SceneRoundFeatureResultCount < num2)
					{
						num = 0;
						continue;
					}
					return;
				}
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((ExprUtility.Multiply((-1693013457), (-656554293))));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (battleWorldSnapshot == null)
				{
					return;
				}
				num = 1;
			}
		}

		public static float GetVsValue(this YIUI_BattleTopHudComponent self)
		{
			Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
			TraceRt.ViewEnter((0x10A5E6B1 ^ 195649423));
			BattleWorldSnapshot battleWorldSnapshot = BattleWorldView.Read((Scene)(scene));
			TraceRt.ViewExit();
			BattleWorldSnapshot battleWorldSnapshot2 = battleWorldSnapshot;
			return YIUI_BattleTopHudComponentSystem.GetVsValue((YIUI_BattleTopHudComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot2));
		}

		private unsafe static float GetVsValue(this YIUI_BattleTopHudComponent self, BattleWorldSnapshot snapshot)
		{
			if (snapshot == null)
			{
				return 1671585825;
			}
			int num = 2;
			FP fP = default;
			FP fP2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					self.BaseScore = ((fP) + (fP2)) * ((FP)(1527689884));
					self.BFirst = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0082;
				case 0:
					self.BaseScore = (FP)(0);
					if (self.BFirst)
					{
						num = 1;
						continue;
					}
					goto IL_0082;
				case 3:
					{
						fP = (fP) + (self.BaseScore);
						fP2 = (fP2) + (self.BaseScore);
						FP fP3 = (fP) / ((fP) + (fP2));
						return ((FP*)((nint)(&fP3)))->AsFloat();
					}
					IL_0082:
					num = 3;
					continue;
				}
				fP = YIUI_BattleTopHudComponentSystem.TeamRoundScore((BattleWorldSnapshot)(snapshot), (self.TeamId1));
				fP2 = YIUI_BattleTopHudComponentSystem.TeamRoundScore((BattleWorldSnapshot)(snapshot), (self.TeamId2));
				if (((fP) + (fP2)) == ((FP)(ExprUtility.Multiply((-1691519837), (0)))))
				{
					return 1671585825;
				}
				num = 0;
			}
		}

		private static FP TeamRoundScore(BattleWorldSnapshot snapshot, int teamId)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
					if (num2 < 0)
					{
						return FP.Zero;
					}
					break;
				case 1:
					return ((BattleWorldSnapshot)(snapshot)).TeamAt((num2)).RoundScore;
				}
				num = 1;
			}
		}

		public static void ResetVS(this YIUI_BattleTopHudComponent self)
		{
			int num = 4;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent2 = default;
			BattleWorldSnapshot battleWorldSnapshot = default;
			int num3 = default;
			YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent4 = default;
			int lastVsWinnerIdx = default;
			while (true)
			{
				YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent;
				int num2;
				YIUI_BattleTopHudComponent yIUI_BattleTopHudComponent3;
				switch (num)
				{
				case 1:
					yIUI_BattleTopHudComponent = yIUI_BattleTopHudComponent2;
					num2 = ((BattleWorldSnapshot)(battleWorldSnapshot)).FeatureResultAt((num3));
					goto IL_015f;
				case 2:
					YIUI_BattleTopHudComponentSystem.GetVsValue((YIUI_BattleTopHudComponent)(self), (BattleWorldSnapshot)(battleWorldSnapshot));
					return;
				case 0:
					self.BFirst = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					num3 = ((BattleWorldSnapshot)(battleWorldSnapshot)).CurRound - ExprUtility.Xor((-2097817526), (-2097817525));
					yIUI_BattleTopHudComponent3 = self;
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						yIUI_BattleTopHudComponent2 = yIUI_BattleTopHudComponent3;
						num = 3;
						continue;
					}
					goto IL_0147;
				case 5:
					yIUI_BattleTopHudComponent4.LastVsWinnerIdx = lastVsWinnerIdx;
					if (self.LastVsWinnerIdx == -1)
					{
						num = 2;
						continue;
					}
					return;
				case 3:
					yIUI_BattleTopHudComponent3 = yIUI_BattleTopHudComponent2;
					if (num3 >= ((BattleWorldSnapshot)(battleWorldSnapshot)).FeatureCount)
					{
						goto IL_0147;
					}
					yIUI_BattleTopHudComponent2 = yIUI_BattleTopHudComponent3;
					num = 1;
					continue;
				case 6:
					{
						yIUI_BattleTopHudComponent = yIUI_BattleTopHudComponent2;
						num2 = -1;
						goto IL_015f;
					}
					IL_015f:
					lastVsWinnerIdx = num2;
					yIUI_BattleTopHudComponent4 = yIUI_BattleTopHudComponent;
					num = 5;
					continue;
					IL_0147:
					yIUI_BattleTopHudComponent2 = yIUI_BattleTopHudComponent3;
					num = 6;
					continue;
				}
				Scene scene = ((Scene)(YIUIComponent.ClientScene)).CurrentScene();
				TraceRt.ViewEnter((23689779));
				BattleWorldSnapshot battleWorldSnapshot2 = BattleWorldView.Read((Scene)(scene));
				TraceRt.ViewExit();
				battleWorldSnapshot = battleWorldSnapshot2;
				if (!BattleTopHudHelper.HasSceneRoundFeature((BattleWorldSnapshot)(battleWorldSnapshot)))
				{
					return;
				}
				num = 0;
			}
		}

		public static void OnBattleEnd(this YIUI_BattleTopHudComponent self, Evt_OnBattleEnd argv)
		{
			self.OurExplosionPointIcon.Clear();
			self.EnemyExplosionPointIcon.Clear();
		}

		public static void OnBattleAgainstEnd(this YIUI_BattleTopHudComponent self, Evt_BattleAgainstEnd argv)
		{
			self.BattleAgainstEnded = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
		}

		public static void OnBattleSettlementBrutal(this YIUI_BattleTopHudComponent self, Evt_OnBattleSettlementBrutal argv)
		{
		}
	}
}
