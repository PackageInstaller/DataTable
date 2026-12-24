namespace VGame.Battle.Function
{
	public static class BattleWorldView
	{
		public readonly struct TokenTipsData
		{
			private readonly Dictionary<string, FP> blackboardValues;

			private readonly Dictionary<int, FP> modifierValues;

			public Tables Tables { get; }

			public string Name { get; }

			public string Desc { get; }

			internal TokenTipsData(Tables tables, string name, string desc, Dictionary<string, FP> blackboardValues, Dictionary<int, FP> modifierValues)
			{
				Tables = tables;
				Name = name;
				Desc = desc;
				this.blackboardValues = blackboardValues;
				this.modifierValues = modifierValues;
			}

			public FP? ReadLiveValue(string address)
			{
				int num = 6;
				int result = default;
				FP value = default;
				ReadOnlySpan<char> readOnlySpan2 = default;
				ReadOnlySpan<char> readOnlySpan = default;
				int num2 = default;
				char c = default;
				FP value2 = default;
				while (true)
				{
					switch (num)
					{
					case 13:
						if (!modifierValues.TryGetValue(result, out value))
						{
							goto IL_007a;
						}
						num = 2;
						break;
					case 5:
						readOnlySpan2 = address.AsSpan("live/modifier/".Length);
						readOnlySpan = readOnlySpan2;
						num2 = 0;
						goto IL_0068;
					case 0:
						if (!address.StartsWith("live/modifier/", (StringComparison)(4)))
						{
							goto IL_027d;
						}
						num = 5;
						break;
					case 18:
						if (address.StartsWith("live/bb/", (StringComparison)(4)))
						{
							num = 17;
							break;
						}
						goto IL_0163;
					case 16:
						if (c > 57)
						{
							goto IL_019f;
						}
						num = 10;
						break;
					case 8:
						return null;
					case 14:
						return value2;
					default:
						if (blackboardValues != null)
						{
							num = 18;
							break;
						}
						goto IL_0163;
					case 9:
						return null;
					case 15:
						if (modifierValues != null)
						{
							num = 0;
							break;
						}
						goto IL_027d;
					case 4:
						return null;
					case 1:
						if (int.TryParse(readOnlySpan2, (NumberStyles)(0), CultureInfo.InvariantCulture, out result))
						{
							num = 13;
							break;
						}
						goto IL_007a;
					case 12:
						num = ((num2 >= readOnlySpan.Length) ? 1 : 7);
						break;
					case 17:
						if (address.Length > "live/bb/".Length)
						{
							num = 3;
							break;
						}
						goto IL_0163;
					case 3:
						num = ((!blackboardValues.TryGetValue(address.Substring("live/bb/".Length), out value2)) ? 9 : 14);
						break;
					case 7:
						c = readOnlySpan[num2];
						if (c >= ExprUtility.Xor((2107430259), (2107430211)))
						{
							num = 16;
							break;
						}
						goto IL_019f;
					case 11:
						return null;
					case 10:
						num2 += 1;
						goto IL_0068;
					case 2:
						{
							return value;
						}
						IL_019f:
						num = 11;
						break;
						IL_0068:
						num = 12;
						break;
						IL_0163:
						num = 15;
						break;
						IL_027d:
						num = 8;
						break;
						IL_007a:
						num = 4;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public BattleExecutionContext context;

			public Scene scene;

			public int logicId;

			public int teamId;

			public ETokenType tokenType;

			public Action<TokenTipsData> completed;

			public long sceneInstanceId;

			internal void <RequestTokenTips>b__0()
			{
				int num = 1;
				TeamComponent teamComponent2 = default;
				UnitComponent unitComponent = default;
				Unit unit = default;
				object obj5 = default;
				<>c__DisplayClass14_1 obj2 = default;
				object obj = default;
				while (true)
				{
					object obj4;
					object obj3;
					switch (num)
					{
					case 11:
						obj4 = ((TeamComponent)(teamComponent2)).GetTeamByTeamID((teamId));
						goto IL_01e3;
					case 4:
					{
						UnitComponent unitComponent2 = ((Entity)(scene)).GetComponent<UnitComponent>();
						if (unitComponent2 == null)
						{
							unitComponent = unitComponent2;
							num = 3;
						}
						else
						{
							unitComponent = unitComponent2;
							num = 0;
						}
						break;
					}
					case 7:
						if (((BattleExecutionContext)(context)).WorkerThreadActive)
						{
							return;
						}
						num = 9;
						break;
					case 2:
						obj4 = null;
						goto IL_01e3;
					case 5:
					{
						BattleExecutionContext battleExecutionContext = BattleExecutionContext.Current;
						if (battleExecutionContext != context)
						{
							if (battleExecutionContext != null)
							{
								return;
							}
							num = 10;
							break;
						}
						goto IL_018b;
					}
					case 6:
					{
						unit = (Unit)obj5;
						TeamComponent teamComponent = ((Entity)(scene)).GetComponent<TeamComponent>();
						if (teamComponent == null)
						{
							teamComponent2 = teamComponent;
							num = 2;
						}
						else
						{
							teamComponent2 = teamComponent;
							num = 11;
						}
						break;
					}
					case 0:
						obj3 = ((UnitComponent)(unitComponent)).Get((logicId));
						goto IL_01b9;
					case 10:
						if (((BattleExecutionContext)(context)).State != (BattleExecutionContextState)(1))
						{
							return;
						}
						num = 7;
						break;
					case 9:
						if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
						{
							return;
						}
						goto IL_018b;
					default:
						obj2 = new <>c__DisplayClass14_1();
						obj2.CS$<>8__locals1 = this;
						if (IsCurrentBattle())
						{
							num = 5;
							break;
						}
						return;
					case 3:
						obj3 = null;
						goto IL_01b9;
					case 8:
						{
							TeamEntity teamEntity = (TeamEntity)obj;
							obj2.tips = BattleWorldView.CaptureTokenTips((Tables)((Tables)((BattleConfigSnapshot)(((BattleExecutionContext)(context)).Config)).Tables), (Unit)(unit), (TeamEntity)(teamEntity), (ETokenType)((int)tokenType));
							((MainThreadSynchronizationContext)(Singleton<MainThreadSynchronizationContext>.Instance)).Post((System.Action)(new System.Action(obj2.<RequestTokenTips>b__2)));
							return;
						}
						IL_018b:
						num = 4;
						break;
						IL_01b9:
						obj5 = obj3;
						num = 6;
						break;
						IL_01e3:
						obj = obj4;
						num = 8;
						break;
					}
				}
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_1
		{
			public TokenTipsData tips;

			public <>c__DisplayClass14_0 CS$<>8__locals1;

			internal void <RequestTokenTips>b__2()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (IsCurrentBattle())
						{
							break;
						}
						return;
					case 0:
						CS$<>8__locals1.completed(tips);
						return;
					}
					num = 0;
				}
			}
		}

		private const string TokenTipsBlackboardPrefix = "live/bb/";

		private const string TokenTipsModifierPrefix = "live/modifier/";

		public const int LeadSeconds = 3;

		public const int PreBattleLeadTicks = 0;

		public static BattleWorldSnapshot Current(BattleExecutionContext context)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return null;
				case 1:
					return ((BattleWorldChannel)(battleWorldChannel)).CurrentSnapshot;
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 0;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 1;
				}
			}
		}

		public static BattleWorldSnapshot CurrentFrame(Scene battleScene)
		{
			object obj;
			if (battleScene == null)
			{
				obj = null;
				goto IL_008e;
			}
			int num = 1;
			goto IL_0008;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent2 = default;
			object obj2 = default;
			BattleWorldSnapshot result = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot;
				switch (num)
				{
				case 0:
					obj = ((BattlePlayerComponent)(battlePlayerComponent2)).Context;
					break;
				case 2:
					battleWorldSnapshot = BattleWorldView.Current((BattleExecutionContext)(obj2));
					if (battleWorldSnapshot == null)
					{
						result = battleWorldSnapshot;
						num = 3;
						continue;
					}
					goto IL_00a6;
				case 3:
					battleWorldSnapshot = BattleWorldView.CurrentPreview((Scene)(battleScene));
					goto IL_00a6;
				case 4:
					obj = null;
					break;
				default:
				{
					BattlePlayerComponent battlePlayerComponent = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent == null)
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 4;
					}
					else
					{
						battlePlayerComponent2 = battlePlayerComponent;
						num = 0;
					}
					continue;
				}
				case 5:
					{
						return result;
					}
					IL_00a6:
					result = battleWorldSnapshot;
					num = 5;
					continue;
				}
				break;
			}
			goto IL_008e;
			IL_008e:
			obj2 = obj;
			num = 2;
			goto IL_0008;
		}

		public static BattleWorldSnapshot ReadFrame(Scene battleScene)
		{
			int num = 2;
			BattleWorldSnapshot result = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot;
				switch (num)
				{
				case 1:
					battleWorldSnapshot = BattleWorldView.CurrentPreview((Scene)(battleScene));
					goto IL_004a;
				default:
					battleWorldSnapshot = BattleWorldView.Read((Scene)(battleScene));
					if (battleWorldSnapshot == null)
					{
						result = battleWorldSnapshot;
						num = 1;
						break;
					}
					goto IL_004a;
				case 0:
					{
						return result;
					}
					IL_004a:
					result = battleWorldSnapshot;
					num = 0;
					break;
				}
			}
		}

		public static bool CatchingUp(BattleExecutionContext context)
		{
			int num = 0;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 2:
					return ((BattleWorldChannel)(battleWorldChannel)).InCatchUpWindow;
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 1;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 2;
				}
			}
		}

		public static bool IsExternallyPaused(BattleExecutionContext context)
		{
			int num = 0;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((BattleWorldChannel)(battleWorldChannel)).ExternalPaused;
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 2;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 1;
				}
			}
		}

		public static bool AreSnapshotUpdatesPaused(BattleExecutionContext context)
		{
			int num = 0;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					return ((BattleWorldChannel)(battleWorldChannel)).SnapshotUpdatesPaused;
				}
				BattleWorldChannel battleWorldChannel2 = BattleWorldChannel.Find((BattleExecutionContext)(context));
				if (battleWorldChannel2 == null)
				{
					battleWorldChannel = battleWorldChannel2;
					num = 2;
				}
				else
				{
					battleWorldChannel = battleWorldChannel2;
					num = 1;
				}
			}
		}

		public static BattleWorldSnapshot Read(Scene battleScene)
		{
			int num;
			if (battleScene != null)
			{
				num = 0;
				goto IL_0008;
			}
			object obj = null;
			goto IL_0064;
			IL_0008:
			BattlePlayerComponent battlePlayerComponent = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					BattlePlayerComponent battlePlayerComponent2 = ((Entity)(battleScene)).GetComponent<BattlePlayerComponent>();
					if (battlePlayerComponent2 == null)
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 3;
					}
					else
					{
						battlePlayerComponent = battlePlayerComponent2;
						num = 2;
					}
					continue;
				}
				case 3:
					obj = null;
					break;
				case 2:
					obj = ((BattlePlayerComponent)(battlePlayerComponent)).Context;
					break;
				case 1:
					return BattleWorldView.Read((BattleExecutionContext)(obj2));
				}
				break;
			}
			goto IL_0064;
			IL_0064:
			obj2 = obj;
			num = 1;
			goto IL_0008;
		}

		public static BattleWorldSnapshot ReadPreview(Scene battleScene)
		{
			if (battleScene != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!ThreadBoundary.IsWorkerThread())
						{
							num = 1;
							continue;
						}
						break;
					case 1:
						if (((Entity)(battleScene)).GetComponent<BattlePlayerComponent>() == null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						return BattleWorldChannel.CopyPreview((Scene)(battleScene));
					}
					break;
				}
			}
			return null;
		}

		public static BattleWorldSnapshot ReadAny(Scene battleScene)
		{
			int num = 1;
			BattleWorldSnapshot result = default;
			while (true)
			{
				BattleWorldSnapshot battleWorldSnapshot;
				switch (num)
				{
				case 2:
					battleWorldSnapshot = BattleWorldView.ReadPreview((Scene)(battleScene));
					goto IL_004a;
				default:
					battleWorldSnapshot = BattleWorldView.Read((Scene)(battleScene));
					if (battleWorldSnapshot == null)
					{
						result = battleWorldSnapshot;
						num = 2;
						break;
					}
					goto IL_004a;
				case 0:
					{
						return result;
					}
					IL_004a:
					result = battleWorldSnapshot;
					num = 0;
					break;
				}
			}
		}

		public static BattleWorldSnapshot CurrentPreview(Scene battleScene)
		{
			if (battleScene != null)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!ThreadBoundary.IsWorkerThread())
						{
							num = 0;
							continue;
						}
						break;
					case 0:
						if (((Entity)(battleScene)).GetComponent<BattlePlayerComponent>() == null)
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						return BattleWorldChannel.CurrentPreview((Scene)(battleScene));
					}
					break;
				}
			}
			return null;
		}

		public static BattleWorldSnapshot Read(BattleExecutionContext context)
		{
			if (context != null)
			{
				int num = 3;
				int num9 = default;
				int num8 = default;
				BattleWorldSnapshot battleWorldSnapshot = default;
				int num4 = default;
				BattleWorldChannel battleWorldChannel = default;
				int num3 = default;
				while (true)
				{
					int num6;
					int num7;
					int num5;
					switch (num)
					{
					case 13:
					{
						int num10 = num9;
						bool flag = (byte)num8 != 0;
						if (((uint)num10 | (flag ? 1u : 0u)) == 0)
						{
							num = 7;
							continue;
						}
						goto IL_0126;
					}
					case 4:
						if (((BattleExecutionContext)(context)).WorkerThreadActive || battleWorldSnapshot != null)
						{
							return battleWorldSnapshot;
						}
						num = 10;
						continue;
					case 5:
						num6 = num4;
						num7 = (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope ? 1 : 0);
						goto IL_021b;
					case 9:
						num5 = 1;
						goto IL_01f4;
					case 1:
						num5 = (((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsInLogicScope ? 1 : 0);
						goto IL_01f4;
					case 2:
						return ((BattleWorldChannel)(battleWorldChannel)).CopyOnMainThread();
					case 14:
						battleWorldSnapshot = ((BattleWorldChannel)(battleWorldChannel)).CurrentSnapshot;
						num = ((!((BattleExecutionContext)(context)).WorkerThreadActive) ? 6 : 8);
						continue;
					case 8:
						num5 = 0;
						goto IL_01f4;
					case 6:
						num = (((BattleExecutionContext)(context)).MainPresentationDeferred ? 1 : 9);
						continue;
					case 12:
						num6 = num4;
						num7 = 0;
						goto IL_021b;
					case 0:
						battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
						if (battleWorldChannel == null)
						{
							return null;
						}
						num = 14;
						continue;
					case 7:
						if (!((BattleWorldChannel)(battleWorldChannel)).ReplayingUncommitted)
						{
							num = 4;
							continue;
						}
						goto IL_0126;
					case 11:
					{
						int num2 = num3;
						if (BattleThreadHost.IsLogicBorrowedByCurrentThread)
						{
							num4 = num2;
							num = 5;
						}
						else
						{
							num4 = num2;
							num = 12;
						}
						continue;
					}
					case 10:
						{
							return ((BattleWorldChannel)(battleWorldChannel)).CopyOnMainThread();
						}
						IL_01f4:
						num3 = num5;
						num = 11;
						continue;
						IL_021b:
						num8 = num7;
						num9 = num6;
						num = 13;
						continue;
						IL_0126:
						num = 2;
						continue;
					}
					if (!((BattleThreadGuard)(((BattleExecutionContext)(context)).ThreadGuard)).IsMainThread)
					{
						break;
					}
					num = 0;
				}
			}
			return null;
		}

		public static bool RequestTokenTips(Scene scene, int logicId, int teamId, ETokenType tokenType, Action<TokenTipsData> completed)
		{
			int num = 0;
			int num3 = default;
			<>c__DisplayClass14_0 obj = default;
			BattleExecutionContext battleExecutionContext = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((num3 == 0) ? 3 : 7);
					break;
				default:
					obj = new <>c__DisplayClass14_0();
					obj.scene = scene;
					obj.logicId = logicId;
					obj.teamId = teamId;
					obj.tokenType = tokenType;
					obj.completed = completed;
					if (obj.scene != null)
					{
						num = 1;
						break;
					}
					goto IL_00f9;
				case 5:
				{
					obj.sceneInstanceId = ((Entity)(obj.scene)).InstanceId;
					obj.context = ((Entity)(obj.scene)).BattleContext();
					BattleExecutionContext battleExecutionContext2 = obj.context;
					if (battleExecutionContext2 == null)
					{
						battleExecutionContext = battleExecutionContext2;
						num = 2;
					}
					else
					{
						battleExecutionContext = battleExecutionContext2;
						num = 4;
					}
					break;
				}
				case 8:
					return (byte)(0) != 0;
				case 1:
					if (!((Entity)(obj.scene)).IsDisposed)
					{
						num = 5;
						break;
					}
					goto IL_00f9;
				case 4:
					num2 = (((((BattleExecutionContext)(battleExecutionContext)).CanEnterLogicScope ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0145;
				case 2:
					num2 = 1;
					goto IL_0145;
				case 3:
					{
						return LogicListenerGate.TryPost((Entity)(obj.scene), (System.Action)(new System.Action(obj.<RequestTokenTips>b__0)));
					}
					IL_0145:
					num3 = num2;
					num = 6;
					break;
					IL_00f9:
					num = 8;
					break;
				}
			}
		}

		internal static TokenTipsData CaptureTokenTips(Tables tables, Unit unit, TeamEntity team, ETokenType tokenType)
		{
			int num;
			if (unit != null)
			{
				num = 10;
				goto IL_000c;
			}
			goto IL_040d;
			IL_040d:
			num = 16;
			goto IL_000c;
			IL_000c:
			string text = default;
			CToken cToken = default;
			Dictionary<string, FP> blackboardValues = default;
			Entity entity2 = default;
			CToken cToken2 = default;
			BlackboardComponent blackboardComponent = default;
			Entity entity = default;
			int num2 = default;
			NumericComponent numericComponent = default;
			Dictionary<int, FP> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					text = ((CToken)(cToken)).Desc;
					blackboardValues = null;
					if (text != null)
					{
						num = 2;
						continue;
					}
					goto IL_00e5;
				default:
					if (!((Entity)(unit)).IsDisposed && team != null)
					{
						num = 5;
						continue;
					}
					break;
				case 2:
					if (text.IndexOf("live/bb/", (StringComparison)ExprUtility.Add((2018297415), (-2018297411))) >= 0)
					{
						num = 20;
						continue;
					}
					goto IL_00e5;
				case 3:
					if (!((TeamEntity)(team)).TeamMember.Contains(unit))
					{
						break;
					}
					num = 7;
					continue;
				case 19:
					entity2 = (((CToken)(cToken2)).IsTeamToken ? ((Entity)team) : ((Entity)unit));
					num = 18;
					continue;
				case 5:
					if (!((Entity)(team)).IsDisposed)
					{
						num = 3;
						continue;
					}
					break;
				case 20:
					blackboardComponent = ((Entity)(entity)).GetComponent<BlackboardComponent>();
					if (blackboardComponent != null)
					{
						num = 15;
						continue;
					}
					goto IL_00e5;
				case 9:
					Log.Error((string)(ZString.Format((string)("持有中的Token状态配置未找到, type: {0}, state: {1}, owner: {2}"), (ETokenType)((int)tokenType), (num2), (((Entity)(entity)).Id))));
					return default;
				case 11:
					if (text.IndexOf("live/modifier/", (StringComparison)(4)) >= 0)
					{
						num = 8;
						continue;
					}
					goto IL_018d;
				case 1:
					if ((((NumericComponent)(numericComponent)).GetFinalValue((ENumericId)((int)((CToken)(cToken2)).HoldNum))) <= (FP.Zero))
					{
						goto IL_0269;
					}
					num = 22;
					continue;
				case 23:
					dictionary = null;
					if (text != null)
					{
						num = 11;
						continue;
					}
					goto IL_018d;
				case 15:
					if (!((Entity)(blackboardComponent)).IsDisposed)
					{
						num = 21;
						continue;
					}
					goto IL_00e5;
				case 7:
					cToken2 = ((TbToken)(((Tables)(tables)).TbToken)).Get((ETokenType)((int)tokenType), (0));
					num = ((cToken2 == null) ? 6 : 19);
					continue;
				case 4:
					BattleWorldView.CopyTokenTipsModifiers((NumericComponent)(numericComponent), (CToken)(cToken), (Dictionary<int, FP>)(dictionary));
					goto IL_018d;
				case 22:
					num2 = ((NumericComponent)(numericComponent)).GetTokenState((ETokenType)((int)tokenType));
					cToken = ((TbToken)(((Tables)(tables)).TbToken)).Get((ETokenType)((int)tokenType), (num2));
					num = ((cToken == null) ? 9 : 12);
					continue;
				case 14:
					return default;
				case 21:
					blackboardValues = new Dictionary<string, FP>(blackboardComponent.FPValues, blackboardComponent.FPValues.Comparer);
					goto IL_00e5;
				case 6:
					return default;
				case 0:
					if (!((Entity)(numericComponent)).IsDisposed)
					{
						num = 1;
						continue;
					}
					goto IL_0269;
				case 13:
					BattleWorldView.CopyTokenTipsModifiers((NumericComponent)(((Entity)(unit)).GetComponent<NumericComponent>()), (CToken)(cToken), (Dictionary<int, FP>)(dictionary));
					goto IL_0375;
				case 18:
					entity = entity2;
					numericComponent = ((Entity)(entity)).GetComponent<NumericComponent>();
					if (numericComponent != null)
					{
						num = 0;
						continue;
					}
					goto IL_0269;
				case 8:
					dictionary = new Dictionary<int, FP>();
					if (((CToken)(cToken2)).IsTeamToken)
					{
						num = 13;
						continue;
					}
					goto IL_0375;
				case 16:
					return default;
				case 17:
					{
						return new TokenTipsData(tables, ((CToken)(cToken)).Name, text, blackboardValues, dictionary);
					}
					IL_018d:
					num = 17;
					continue;
					IL_0375:
					num = 4;
					continue;
					IL_00e5:
					num = 23;
					continue;
					IL_0269:
					num = 14;
					continue;
				}
				break;
			}
			goto IL_040d;
		}

		private unsafe static void CopyTokenTipsModifiers(NumericComponent numeric, CToken token, Dictionary<int, FP> values)
		{
			if (numeric == null)
			{
				return;
			}
			int num = 3;
			TokenNumericBuff value = default;
			NumericOp numericOp = default;
			ModifierList modifierList = default;
			int num2 = default;
			ModifierHandle modifierHandle = default;
			int num3 = default;
			List<ModifierHandle> list = default;
			ModifierList[] array = default;
			object obj2 = default;
			NumericInfo numericInfo = default;
			NumericComponent numericComponent = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Entity)(numeric)).IsDisposed)
					{
						return;
					}
					num = 2;
					break;
				case 2:
					if (!numeric.tokenModifiers.TryGetValue(((CToken)(token)).Type, out value))
					{
						return;
					}
					num = 1;
					break;
				case 1:
					if (((CToken)(value.Config)).State != ((CToken)(token)).State)
					{
						return;
					}
					num = 0;
					break;
				case 0:
				{
					Dictionary<NumericComponent, List<ModifierHandle>>.Enumerator enumerator = value.Targets.GetEnumerator();
					try
					{
						while (true)
						{
							num = 12;
							while (true)
							{
								object obj;
								NumericInfoArray numericInfoArray;
								switch (num)
								{
								case 12:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 8;
									continue;
								case 0:
									numericOp = ((ModifierList)(modifierList)).Get((num2));
									num = ((numericOp.Id != modifierHandle.Id) ? 17 : 14);
									continue;
								case 3:
									if (num3 >= list.Count)
									{
										break;
									}
									num = 18;
									continue;
								case 16:
									array = (ModifierList[])obj2;
									if (array != null)
									{
										num = 10;
										continue;
									}
									goto IL_0304;
								case 6:
									num2 = 0;
									goto IL_0310;
								case 11:
									obj = ((NumericInfo)(numericInfo)).ModifierList;
									goto IL_03d4;
								case 2:
									num3 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_01d5;
								case 17:
									num2 += 1;
									goto IL_0310;
								case 14:
									values.Add(num3, numericOp.Value);
									goto IL_0304;
								case 18:
									if (!values.ContainsKey(num3))
									{
										num = 4;
										continue;
									}
									goto IL_0304;
								case 9:
									obj = null;
									goto IL_03d4;
								default:
									(numericComponent, list) = enumerator.Current;
									if (!((Entity)(numericComponent)).IsDisposed)
									{
										num = 2;
										continue;
									}
									break;
								case 4:
									modifierHandle = list[num3];
									if (((ModifierHandle*)((nint)(&modifierHandle)))->IsValid)
									{
										num = 5;
										continue;
									}
									goto IL_0304;
								case 5:
								{
									ushort numericId = modifierHandle.NumericId;
									numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
									if (numericId < ((NumericInfoArray*)((nint)(&numericInfoArray)))->Length)
									{
										num = 1;
										continue;
									}
									goto IL_0304;
								}
								case 15:
									num3 += 1;
									goto IL_01d5;
								case 19:
									modifierList = array[modifierHandle.Part];
									if (modifierList != null)
									{
										num = 13;
										continue;
									}
									goto IL_0304;
								case 1:
								{
									numericInfoArray = ((NumericComponent)(numericComponent)).NumericInfos;
									NumericInfo numericInfo2 = (*(NumericInfoArray*)((nint)(&numericInfoArray)))[(modifierHandle.NumericId)];
									if (numericInfo2 == null)
									{
										numericInfo = numericInfo2;
										num = 9;
									}
									else
									{
										numericInfo = numericInfo2;
										num = 11;
									}
									continue;
								}
								case 7:
									if (num2 < ((ModifierList)(modifierList)).Count)
									{
										num = 0;
										continue;
									}
									goto IL_0304;
								case 13:
									if (((ModifierList)(modifierList)).Version == modifierHandle.Version)
									{
										num = 6;
										continue;
									}
									goto IL_0304;
								case 10:
									{
										if (modifierHandle.Part < array.Length)
										{
											num = 19;
											continue;
										}
										goto IL_0304;
									}
									IL_01d5:
									num = 3;
									continue;
									IL_03d4:
									obj2 = obj;
									num = 16;
									continue;
									IL_0310:
									num = 7;
									continue;
									IL_0304:
									num = 15;
									continue;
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
		}

		public static int SelfUnitOfUnit(BattleWorldSnapshot snapshot, int logicId)
		{
			int num;
			if (snapshot == null)
			{
				num = -1;
				goto IL_0125;
			}
			int num2 = 2;
			goto IL_000b;
			IL_000b:
			ref BattleWorldUnit reference = default;
			int num3 = default;
			int num4 = default;
			while (true)
			{
				switch (num2)
				{
				case 7:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					reference = ref ((BattleWorldSnapshot)(snapshot)).UnitAt((num3));
					num2 = ((reference.Type != (EEntityType)(4)) ? 0 : 3);
					continue;
				case 3:
					return reference.LogicId;
				case 0:
					num2 = ((((BattleWorldSnapshot)(snapshot)).UnitIndexOf((reference.RootLogicId)) < 0) ? 7 : 6);
					continue;
				case 5:
					num3 = num4;
					num2 = ((num3 < 0) ? 4 : 1);
					continue;
				case 6:
					return reference.RootLogicId;
				}
				break;
			}
			num = ((BattleWorldSnapshot)(snapshot)).UnitIndexOf((logicId));
			goto IL_0125;
			IL_0125:
			num4 = num;
			num2 = 5;
			goto IL_000b;
		}

		public static int EnemyMainOfUnit(BattleWorldSnapshot snapshot, int logicId)
		{
			return ((snapshot == null) ? 1 : 0) switch
			{
				0 => BattleWorldView.EnemyMainOfTeam((BattleWorldSnapshot)(snapshot), (((BattleWorldSnapshot)(snapshot)).TeamOfUnit((logicId)))), 
				_ => 0, 
			};
		}

		public static int EnemyMainOfTeam(BattleWorldSnapshot snapshot, int teamId)
		{
			return ((snapshot == null || teamId == 0) ? 1 : 0) switch
			{
				0 => ((BattleWorldSnapshot)(snapshot)).MainMemberOf((((BattleWorldSnapshot)(snapshot)).OtherTeamOf((teamId)))), 
				_ => 0, 
			};
		}

		public static int PresentationLeadTicks(Scene scene, long originalFixedDeltaRaw)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return 0;
				case 1:
					return BattleWorldView.LeadFrameCount((originalFixedDeltaRaw), (3));
				}
				num = ((!BattleWorldView.TurnResEnabled((Scene)(scene))) ? 2 : 1);
			}
		}

		public unsafe static int LeadFrameCount(long originalFixedDeltaRaw, int seconds = 3)
		{
			int num = 0;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					long num3 = seconds;
					FP one = FP.One;
					num2 = ExprUtility.Multiply((num3), (((FP*)((nint)(&one)))->RawValue)) / originalFixedDeltaRaw;
					num = ((num2 > ExprUtility.Multiply((-1691519837), (0))) ? 2 : 6);
					break;
				}
				case 6:
					return 0;
				case 3:
					return 2147483647;
				default:
					num = ((originalFixedDeltaRaw > ExprUtility.Multiply((-1691519837), (0))) ? 5 : 1);
					break;
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					num = ((num2 <= 2147483647) ? 4 : 3);
					break;
				case 4:
					return (int)num2;
				}
			}
		}

		public unsafe static long LogicFrameInterval(long originalFixedDeltaRaw)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return 1;
				case 1:
					return ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
				{
					long num2 = originalFixedDeltaRaw * Stopwatch.Frequency;
					FP one = FP.One;
					long num3 = ExprUtility.Divide((num2), (((FP*)((nint)(&one)))->RawValue));
					if (num3 <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					return num3;
				}
				default:
					num = ((originalFixedDeltaRaw <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					break;
				}
			}
		}

		public static bool TurnResEnabled(Scene battleScene)
		{
			int num = 1;
			BattleStateComponent battleStateComponent = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
					obj2 = ((Entity)(battleScene)).GetComponent<BattleStateComponent>();
					goto IL_00cf;
				default:
					if (BattleEntryRequest.Current.EnableTurnRes)
					{
						if (battleScene != null)
						{
							num = 6;
							break;
						}
						goto IL_008d;
					}
					num = 4;
					break;
				case 0:
					return (((BattleStateComponent)(battleStateComponent)).IsPvpAndNotRecord() ? 1 : 0) == 0;
				case 6:
					if (!((Entity)(battleScene)).IsDisposed)
					{
						num = 5;
						break;
					}
					goto IL_008d;
				case 3:
					battleStateComponent = (BattleStateComponent)obj;
					num = ((battleStateComponent == null) ? 2 : 0);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_008d:
					obj2 = null;
					goto IL_00cf;
					IL_00cf:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		public unsafe static bool TryPresentPhase(BattleExecutionContext context, out float phase)
		{
			int num = 2;
			BattleWorldChannel battleWorldChannel = default;
			long num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((BattleWorldChannel)(battleWorldChannel)).TryPresentPhase(out *(long*)((UIntPtr)(&num2)), out *(float*)((UIntPtr)Unsafe.AsPointer(ref phase)));
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				phase = 1913848805;
				battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
				num = ((battleWorldChannel == null) ? 0 : 1);
			}
		}

		public static void SetDelayTicks(BattleExecutionContext context, int ticks)
		{
			int num = 1;
			BattleWorldChannel battleWorldChannel = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BattleWorldChannel)(battleWorldChannel)).DelayTicks = (Math.Max(0, ticks));
					return;
				}
				battleWorldChannel = BattleWorldChannel.Find((BattleExecutionContext)(context));
				if (battleWorldChannel != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
