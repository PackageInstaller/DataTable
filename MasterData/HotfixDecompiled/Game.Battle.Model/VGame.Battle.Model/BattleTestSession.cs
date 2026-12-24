namespace VGame.Battle.Model
{
	public sealed class BattleTestSession
	{
		public bool LoadComplete;

		public bool CancelRequested;

		public Action<BattleScriptComponent, string> Prepare;

		public Action<BattleScriptComponent> Tick;

		public Action<BattleTestFact> Observe;

		public Func<TeamEntity, IReadOnlyList<CAttackCombo>, int, int> ChooseCombo;

		public Func<Unit, Unit, long, cfg.skill.EAttackResult, cfg.skill.EAttackResult> ChooseResult;

		public Func<Entity, string, int, int, string, FP, FP?> OverrideProbability;

		public Func<Entity, string, int, int, string, int, int, int, int> ChooseBranch;

		public Func<Entity, string, IReadOnlyList<Unit>, int, int> ChooseCandidate;

		public System.Action ReleaseRandomControl;

		private readonly Dictionary<Unit, long> attacks;

		private readonly Dictionary<long, BattleTestAttack> attackSources;

		private long nextAttack;

		private long nextFact;

		public static BattleTestSession Current
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleTestSession battleTestSession = default;
				while (true)
				{
					BattleTestSession battleTestSession2;
					switch (num)
					{
					case 2:
						battleTestSession2 = battleTestSession;
						TraceRt.WO((battleTestSession2), (ExprUtility.Multiply((-1246575301), (1310618083))));
						goto IL_0057;
					default:
						battleTestSession2 = value;
						if (TraceRt.On)
						{
							battleTestSession = battleTestSession2;
							num = 2;
							break;
						}
						goto IL_0057;
					case 1:
						{
							field = battleTestSession;
							return;
						}
						IL_0057:
						battleTestSession = battleTestSession2;
						num = 1;
						break;
					}
				}
			}
		}

		public long RunId { get; }

		public Scene Scene
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 2;
				Scene scene = default;
				BattleTestSession battleTestSession = default;
				while (true)
				{
					BattleTestSession battleTestSession2;
					Scene scene2;
					switch (num)
					{
					default:
						battleTestSession2 = this;
						scene2 = value;
						if (TraceRt.On)
						{
							scene = scene2;
							battleTestSession = battleTestSession2;
							num = 1;
							break;
						}
						goto IL_004b;
					case 1:
						battleTestSession2 = battleTestSession;
						scene2 = scene;
						TraceRt.WO((scene2), (154972985));
						goto IL_004b;
					case 0:
						{
							battleTestSession.<Scene>k__BackingField = scene;
							return;
						}
						IL_004b:
						scene = scene2;
						battleTestSession = battleTestSession2;
						num = 0;
						break;
					}
				}
			}
		}

		public string Error
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 1;
				BattleTestSession battleTestSession = default;
				object obj = default;
				while (true)
				{
					BattleTestSession battleTestSession2;
					object obj2;
					switch (num)
					{
					case 2:
						battleTestSession2 = battleTestSession;
						obj2 = obj;
						TraceRt.WO((obj2), (480311279));
						goto IL_0051;
					default:
						battleTestSession2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							battleTestSession = battleTestSession2;
							num = 2;
							break;
						}
						goto IL_0051;
					case 0:
						{
							battleTestSession.<Error>k__BackingField = (string)obj;
							return;
						}
						IL_0051:
						obj = obj2;
						battleTestSession = battleTestSession2;
						num = 0;
						break;
					}
				}
			}
		}

		public bool ControlsEnabled
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				BattleTestSession battleTestSession = default;
				int num2 = default;
				while (true)
				{
					BattleTestSession battleTestSession2;
					int num3;
					switch (num)
					{
					case 1:
						battleTestSession2 = battleTestSession;
						num3 = TraceRt.WI((num2), (ExprUtility.Add((-1071467240), (1337591527))));
						goto IL_0059;
					default:
						battleTestSession2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							battleTestSession = battleTestSession2;
							num = 1;
							break;
						}
						goto IL_0059;
					case 2:
						{
							battleTestSession.<ControlsEnabled>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0059:
						num2 = num3;
						battleTestSession = battleTestSession2;
						num = 2;
						break;
					}
				}
			}
		}

		private BattleTestSession(long runId)
		{
			ControlsEnabled = (byte)(1) != 0;
			attacks = new Dictionary<Unit, long>();
			attackSources = new Dictionary<long, BattleTestAttack>();
			base..ctor();
			RunId = runId;
		}

		public static BattleTestSession Install(long runId)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_004d;
			IL_004d:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!BattleTestRuntimeContext.IsActiveRun((runId)))
					{
						goto IL_0045;
					}
					num = 2;
					continue;
				case 4:
					if (BattleTestSession.Current == null)
					{
						num = 1;
						continue;
					}
					goto IL_0045;
				case 3:
					throw new InvalidOperationException("测试场景上下文未激活或已被占用。");
				case 2:
					{
						BattleTestSession battleTestSession = new BattleTestSession(runId);
						BattleTestSession.Current = (BattleTestSession)(battleTestSession);
						return battleTestSession;
					}
					IL_0045:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((0x6DA385E0 ^ 1630203975), ((int)(runId ^ ExprUtility.ShiftRight((runId), (32)))));
			goto IL_004d;
		}

		public bool Claim(Scene scene)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0061;
			IL_0061:
			num = 4;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 6:
					if (!((Entity)(scene)).IsDisposed)
					{
						num = 5;
						continue;
					}
					goto IL_002c;
				case 5:
					if (((BattleTestSession)(this)).Scene != null)
					{
						num = 1;
						continue;
					}
					goto IL_0078;
				case 4:
					if (BattleTestRuntimeContext.IsActiveRun((((BattleTestSession)(this)).RunId)) && scene != null)
					{
						num = 6;
						continue;
					}
					goto IL_002c;
				case 1:
					if (((BattleTestSession)(this)).Scene != scene)
					{
						goto IL_002c;
					}
					goto IL_0078;
				case 2:
					{
						((BattleTestSession)(this)).Scene = (Scene)(scene);
						return (byte)(1) != 0;
					}
					IL_002c:
					num = 0;
					continue;
					IL_0078:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((474405605));
			goto IL_0061;
		}

		public bool Owns(Entity entity)
		{
			int num;
			if (entity != null)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00c6;
			IL_00c6:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleTestSession)(this)).Scene != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					if (!((Entity)(((BattleTestSession)(this)).Scene)).IsDisposed)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					return BattleTestRuntimeContext.IsActiveRun((((BattleTestSession)(this)).RunId));
				case 3:
					if (((Entity)(entity)).DomainScene() == ((BattleTestSession)(this)).Scene)
					{
						num = 2;
						continue;
					}
					break;
				default:
					if (!((Entity)(entity)).IsDisposed)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					return (byte)(0) != 0;
				}
				break;
			}
			goto IL_00c6;
		}

		public void Fault(Exception ex)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((BattleTestSession)(this)).Error = (string)(ex.Message);
				((BattleTestSession)(this)).DisableControls();
				return;
			}
			TraceRt.E0((ExprUtility.Xor((1010563451), (910819715))));
			goto IL_0049;
		}

		public void DisableControls()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0084;
			IL_0084:
			num = 19;
			goto IL_000b;
			IL_000b:
			BattleTestSession battleTestSession7 = default;
			object obj7 = default;
			object obj3 = default;
			BattleTestSession battleTestSession3 = default;
			BattleTestSession battleTestSession16 = default;
			object obj16 = default;
			BattleTestSession battleTestSession12 = default;
			object obj12 = default;
			BattleTestSession battleTestSession10 = default;
			object obj10 = default;
			System.Action action4 = default;
			System.Action action2 = default;
			BattleTestSession battleTestSession5 = default;
			object obj5 = default;
			BattleTestSession battleTestSession9 = default;
			object obj9 = default;
			BattleTestSession battleTestSession = default;
			object obj = default;
			while (true)
			{
				BattleTestSession battleTestSession2;
				object obj2;
				BattleTestSession battleTestSession15;
				object obj15;
				BattleTestSession battleTestSession11;
				object obj11;
				BattleTestSession battleTestSession13;
				object obj13;
				BattleTestSession battleTestSession6;
				object obj6;
				BattleTestSession battleTestSession8;
				object obj8;
				BattleTestSession battleTestSession14;
				object obj14;
				System.Action action;
				BattleTestSession battleTestSession4;
				object obj4;
				switch (num)
				{
				case 3:
					battleTestSession7.ChooseBranch = (Func<Entity, string, int, int, string, int, int, int, int>)obj7;
					battleTestSession2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj3 = obj2;
						battleTestSession3 = battleTestSession2;
						num = 14;
						continue;
					}
					goto IL_0367;
				case 7:
					battleTestSession15 = battleTestSession16;
					obj15 = obj16;
					TraceRt.WO((obj15), (ExprUtility.Add((-1358933163), (1571544813))));
					goto IL_032b;
				case 17:
					battleTestSession11 = battleTestSession12;
					obj11 = obj12;
					TraceRt.WO((obj11), (230227701));
					goto IL_030d;
				case 4:
					battleTestSession10.ChooseCombo = (Func<TeamEntity, IReadOnlyList<CAttackCombo>, int, int>)obj10;
					battleTestSession11 = this;
					obj11 = null;
					if (TraceRt.On)
					{
						obj12 = obj11;
						battleTestSession12 = battleTestSession11;
						num = 17;
						continue;
					}
					goto IL_030d;
				case 18:
					action4();
					goto case 16;
				case 12:
					battleTestSession13 = battleTestSession10;
					obj13 = obj10;
					TraceRt.WO((obj13), (ExprUtility.Multiply((883615479), (863433356))));
					goto IL_02ef;
				case 0:
				{
					System.Action action3 = action2;
					battleTestSession5.ReleaseRandomControl = (System.Action)obj5;
					if (action3 == null)
					{
						action4 = action3;
						num = 16;
					}
					else
					{
						action4 = action3;
						num = 18;
					}
					continue;
				}
				case 5:
					battleTestSession16.OverrideProbability = (Func<Entity, string, int, int, string, FP, FP?>)obj16;
					battleTestSession6 = this;
					obj6 = null;
					if (TraceRt.On)
					{
						obj7 = obj6;
						battleTestSession7 = battleTestSession6;
						num = 10;
						continue;
					}
					goto IL_0349;
				case 6:
					battleTestSession8 = battleTestSession9;
					obj8 = obj9;
					TraceRt.WO((obj8), (ExprUtility.Xor((1317537592), (1220859431))));
					goto IL_0385;
				case 8:
					battleTestSession12.ChooseResult = (Func<Unit, Unit, long, cfg.skill.EAttackResult, cfg.skill.EAttackResult>)obj12;
					battleTestSession15 = this;
					obj15 = null;
					if (TraceRt.On)
					{
						obj16 = obj15;
						battleTestSession16 = battleTestSession15;
						num = 7;
						continue;
					}
					goto IL_032b;
				case 11:
					battleTestSession14 = battleTestSession;
					obj14 = obj;
					TraceRt.WO((obj14), (30447395));
					goto IL_03a3;
				case 9:
					battleTestSession9.Prepare = (Action<BattleScriptComponent, string>)obj9;
					battleTestSession14 = this;
					obj14 = null;
					if (TraceRt.On)
					{
						obj = obj14;
						battleTestSession = battleTestSession14;
						num = 11;
						continue;
					}
					goto IL_03a3;
				case 15:
					action = action2;
					battleTestSession4 = battleTestSession5;
					obj4 = obj5;
					TraceRt.WO((obj4), (517613963));
					goto IL_02b8;
				case 2:
					battleTestSession13 = this;
					obj13 = null;
					if (TraceRt.On)
					{
						obj10 = obj13;
						battleTestSession10 = battleTestSession13;
						num = 12;
						continue;
					}
					goto IL_02ef;
				case 20:
					battleTestSession3.ChooseCandidate = (Func<Entity, string, IReadOnlyList<Unit>, int, int>)obj3;
					battleTestSession8 = this;
					obj8 = null;
					if (TraceRt.On)
					{
						obj9 = obj8;
						battleTestSession9 = battleTestSession8;
						num = 6;
						continue;
					}
					goto IL_0385;
				case 16:
					num = 2;
					continue;
				case 10:
					battleTestSession6 = battleTestSession7;
					obj6 = obj7;
					TraceRt.WO((obj6), (468972175));
					goto IL_0349;
				case 19:
					((BattleTestSession)(this)).ControlsEnabled = (((byte)(0))) != 0;
					action = ReleaseRandomControl;
					battleTestSession4 = this;
					obj4 = null;
					if (TraceRt.On)
					{
						obj5 = obj4;
						battleTestSession5 = battleTestSession4;
						action2 = action;
						num = 15;
						continue;
					}
					goto IL_02b8;
				case 14:
					battleTestSession2 = battleTestSession3;
					obj2 = obj3;
					TraceRt.WO((obj2), (487780002));
					goto IL_0367;
				case 13:
					{
						battleTestSession.Tick = (Action<BattleScriptComponent>)obj;
						return;
					}
					IL_0367:
					obj3 = obj2;
					battleTestSession3 = battleTestSession2;
					num = 20;
					continue;
					IL_02b8:
					obj5 = obj4;
					battleTestSession5 = battleTestSession4;
					action2 = action;
					num = 0;
					continue;
					IL_03a3:
					obj = obj14;
					battleTestSession = battleTestSession14;
					num = 13;
					continue;
					IL_030d:
					obj12 = obj11;
					battleTestSession12 = battleTestSession11;
					num = 8;
					continue;
					IL_0385:
					obj9 = obj8;
					battleTestSession9 = battleTestSession8;
					num = 9;
					continue;
					IL_0349:
					obj7 = obj6;
					battleTestSession7 = battleTestSession6;
					num = 3;
					continue;
					IL_032b:
					obj16 = obj15;
					battleTestSession16 = battleTestSession15;
					num = 5;
					continue;
					IL_02ef:
					obj10 = obj13;
					battleTestSession10 = battleTestSession13;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((176761300));
			goto IL_0084;
		}

		public void Release()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00e0;
			IL_00e0:
			num = 4;
			goto IL_000b;
			IL_000b:
			object obj2 = default;
			BattleTestSession battleTestSession2 = default;
			Dictionary<long, BattleTestAttack> dictionary2 = default;
			Dictionary<Unit, long> dictionary4 = default;
			while (true)
			{
				BattleTestSession battleTestSession;
				object obj;
				Dictionary<long, BattleTestAttack> dictionary;
				Dictionary<Unit, long> dictionary3;
				switch (num)
				{
				case 4:
					((BattleTestSession)(this)).DisableControls();
					battleTestSession = this;
					obj = null;
					if (TraceRt.On)
					{
						obj2 = obj;
						battleTestSession2 = battleTestSession;
						num = 8;
						continue;
					}
					goto IL_013e;
				case 7:
					dictionary2.Clear();
					if (BattleTestSession.Current == this)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					dictionary4.Clear();
					dictionary = attackSources;
					if (TraceRt.On)
					{
						dictionary2 = dictionary;
						num = 1;
						continue;
					}
					goto IL_0170;
				case 6:
					dictionary3 = dictionary4;
					TraceRt.WS((477333180));
					goto IL_0157;
				case 3:
					BattleTestSession.Current = (BattleTestSession)(null);
					return;
				case 5:
					battleTestSession2.Observe = (Action<BattleTestFact>)obj2;
					dictionary3 = attacks;
					if (TraceRt.On)
					{
						dictionary4 = dictionary3;
						num = 6;
						continue;
					}
					goto IL_0157;
				case 1:
					dictionary = dictionary2;
					TraceRt.WS((527666037));
					goto IL_0170;
				case 8:
					{
						battleTestSession = battleTestSession2;
						obj = obj2;
						TraceRt.WO((obj), (279712912));
						goto IL_013e;
					}
					IL_013e:
					obj2 = obj;
					battleTestSession2 = battleTestSession;
					num = 5;
					continue;
					IL_0157:
					dictionary4 = dictionary3;
					num = 2;
					continue;
					IL_0170:
					dictionary2 = dictionary;
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((181549515));
			goto IL_00e0;
		}

		public static bool Boundary(BattleScriptComponent battle, string phase)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006a;
			IL_006a:
			num = 3;
			goto IL_0008;
			IL_0008:
			BattleTestSession battleTestSession = default;
			Action<BattleScriptComponent, string> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession != null)
					{
						num = 0;
						continue;
					}
					goto IL_0028;
				case 5:
					return (byte)(0) != 0;
				case 0:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(battle)))
					{
						num = 4;
						continue;
					}
					goto IL_0028;
				case 4:
					if (!((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						num = 5;
						continue;
					}
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								num = 3;
								continue;
							case 1:
								action(battle, phase);
								goto case 0;
							case 3:
								return ((BattleTestSession)(battleTestSession)).Error == null;
							}
							Action<BattleScriptComponent, string> prepare = battleTestSession.Prepare;
							if (prepare == null)
							{
								action = prepare;
								num = 0;
							}
							else
							{
								action = prepare;
								num = 1;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
							return (byte)(0) != 0;
						}
						}
					}
				case 1:
					{
						return (byte)(1) != 0;
					}
					IL_0028:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((334139939));
			goto IL_006a;
		}

		public static void LogicTick(BattleScriptComponent battle)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleTestSession battleTestSession = default;
			Action<BattleScriptComponent> action = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (!((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						return;
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								return;
							case 1:
								action(battle);
								return;
							}
							Action<BattleScriptComponent> tick = battleTestSession.Tick;
							if (tick == null)
							{
								action = tick;
								num = 2;
							}
							else
							{
								action = tick;
								num = 1;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
						return;
					}
				case 2:
					if (!((BattleTestSession)(battleTestSession)).Owns((Entity)(battle)))
					{
						return;
					}
					num = 3;
					continue;
				case 0:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession == null)
					{
						return;
					}
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((522163178));
			goto IL_0020;
		}

		public static long AttackId(Unit attacker, bool begin = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_0125;
			IL_0125:
			num = 5;
			goto IL_000b;
			IL_000b:
			BattleTestSession battleTestSession = default;
			long value = default;
			Dictionary<Unit, long> dictionary2 = default;
			Unit unit2 = default;
			BattleTestSession battleTestSession3 = default;
			long num3 = default;
			Dictionary<Unit, long> dictionary4 = default;
			Unit unit4 = default;
			long num6 = default;
			long num4 = default;
			while (true)
			{
				Dictionary<Unit, long> dictionary;
				Unit unit;
				BattleTestSession battleTestSession2;
				long num2;
				Dictionary<Unit, long> dictionary3;
				Unit unit3;
				long num5;
				switch (num)
				{
				case 0:
					if (((battleTestSession.attacks.TryGetValue(attacker, out value) ? 1 : 0) == 0) | begin)
					{
						num = 2;
						continue;
					}
					goto IL_01e7;
				case 3:
					dictionary = dictionary2;
					unit = unit2;
					battleTestSession2 = battleTestSession3;
					num2 = TraceRt.WL((num3), (281713972));
					goto IL_01b2;
				case 9:
					return ExprUtility.Multiply((-1691519837), (0));
				case 4:
					dictionary3 = dictionary4;
					unit3 = unit4;
					num5 = num6;
					TraceRt.WS((460957330));
					goto IL_01d6;
				case 8:
					dictionary4[unit4] = num6;
					goto IL_01e7;
				case 1:
					dictionary3 = dictionary2;
					unit3 = unit2;
					battleTestSession3.nextAttack = num3;
					num5 = (value = num4);
					if (TraceRt.On)
					{
						num6 = num5;
						unit4 = unit3;
						dictionary4 = dictionary3;
						num = 4;
						continue;
					}
					goto IL_01d6;
				case 5:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession != null)
					{
						num = 6;
						continue;
					}
					goto IL_00f2;
				case 2:
					dictionary = battleTestSession.attacks;
					unit = attacker;
					battleTestSession2 = battleTestSession;
					num4 = battleTestSession2.nextAttack + ExprUtility.Xor((-2097817526), (-2097817525));
					num2 = num4;
					if (TraceRt.On)
					{
						num3 = num2;
						battleTestSession3 = battleTestSession2;
						unit2 = unit;
						dictionary2 = dictionary;
						num = 3;
						continue;
					}
					goto IL_01b2;
				case 6:
					{
						if (((BattleTestSession)(battleTestSession)).Owns((Entity)(attacker)))
						{
							num = 0;
							continue;
						}
						goto IL_00f2;
					}
					IL_01b2:
					num3 = num2;
					battleTestSession3 = battleTestSession2;
					unit2 = unit;
					dictionary2 = dictionary;
					num = 1;
					continue;
					IL_00f2:
					num = 9;
					continue;
					IL_01e7:
					return value;
					IL_01d6:
					num6 = num5;
					unit4 = unit3;
					dictionary4 = dictionary3;
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E1((92941458), (begin ? 1 : 0));
			goto IL_0125;
		}

		public static void BindAttack(Unit nativeActor, string kind, int source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0126;
			IL_0126:
			num = 3;
			goto IL_000b;
			IL_000b:
			Dictionary<long, BattleTestAttack> dictionary6 = default;
			long num10 = default;
			BattleTestAttack battleTestAttack10 = default;
			BattleTestAttack battleTestAttack9 = default;
			Unit unit2 = default;
			object obj2 = default;
			BattleTestAttack battleTestAttack14 = default;
			BattleTestAttack battleTestAttack12 = default;
			long num12 = default;
			Dictionary<long, BattleTestAttack> dictionary8 = default;
			BattleTestSession battleTestSession = default;
			long num3 = default;
			Dictionary<long, BattleTestAttack> dictionary3 = default;
			long num5 = default;
			BattleTestAttack battleTestAttack3 = default;
			BattleTestAttack battleTestAttack5 = default;
			int num7 = default;
			Dictionary<long, BattleTestAttack> dictionary = default;
			long num2 = default;
			BattleTestAttack battleTestAttack = default;
			while (true)
			{
				Dictionary<long, BattleTestAttack> dictionary7;
				long num11;
				BattleTestAttack battleTestAttack11;
				BattleTestAttack battleTestAttack13;
				object obj;
				Dictionary<long, BattleTestAttack> dictionary5;
				long num9;
				BattleTestAttack battleTestAttack7;
				BattleTestAttack battleTestAttack8;
				Unit unit;
				Dictionary<long, BattleTestAttack> dictionary2;
				long num4;
				BattleTestAttack battleTestAttack2;
				BattleTestAttack battleTestAttack4;
				int num6;
				Dictionary<long, BattleTestAttack> dictionary4;
				long num8;
				BattleTestAttack battleTestAttack6;
				switch (num)
				{
				case 4:
					dictionary7 = dictionary6;
					num11 = num10;
					battleTestAttack11 = battleTestAttack10;
					battleTestAttack9.actor = unit2;
					battleTestAttack13 = battleTestAttack11;
					obj = kind;
					if (TraceRt.On)
					{
						obj2 = obj;
						battleTestAttack14 = battleTestAttack13;
						battleTestAttack12 = battleTestAttack11;
						num12 = num11;
						dictionary8 = dictionary7;
						num = 13;
						continue;
					}
					goto IL_0267;
				case 1:
					dictionary5 = battleTestSession.attackSources;
					num9 = num3;
					battleTestAttack7 = new BattleTestAttack();
					battleTestAttack8 = battleTestAttack7;
					unit = nativeActor;
					if (TraceRt.On)
					{
						unit2 = unit;
						battleTestAttack9 = battleTestAttack8;
						battleTestAttack10 = battleTestAttack7;
						num10 = num9;
						dictionary6 = dictionary5;
						num = 5;
						continue;
					}
					goto IL_023e;
				case 8:
					dictionary2 = dictionary3;
					num4 = num5;
					battleTestAttack2 = battleTestAttack3;
					battleTestAttack4 = battleTestAttack5;
					num6 = TraceRt.WI((num7), (ExprUtility.Add((641076060), (-612404409))));
					goto IL_0291;
				case 5:
					dictionary5 = dictionary6;
					num9 = num10;
					battleTestAttack7 = battleTestAttack10;
					battleTestAttack8 = battleTestAttack9;
					unit = unit2;
					TraceRt.WO((unit), (411418797));
					goto IL_023e;
				case 0:
					dictionary2 = dictionary8;
					num4 = num12;
					battleTestAttack2 = battleTestAttack12;
					battleTestAttack14.kind = (string)obj2;
					battleTestAttack4 = battleTestAttack2;
					num6 = source;
					if (TraceRt.On)
					{
						num7 = num6;
						battleTestAttack5 = battleTestAttack4;
						battleTestAttack3 = battleTestAttack2;
						num5 = num4;
						dictionary3 = dictionary2;
						num = 8;
						continue;
					}
					goto IL_0291;
				case 7:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(nativeActor)))
					{
						num = 9;
						continue;
					}
					return;
				case 9:
					if (!((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						return;
					}
					num = 12;
					continue;
				case 10:
					dictionary4 = dictionary;
					num8 = num2;
					battleTestAttack6 = battleTestAttack;
					TraceRt.WS((0x725B9CA6 ^ 1951097179));
					goto IL_02b7;
				case 13:
					dictionary7 = dictionary8;
					num11 = num12;
					battleTestAttack11 = battleTestAttack12;
					battleTestAttack13 = battleTestAttack14;
					obj = obj2;
					TraceRt.WO((obj), (515128176));
					goto IL_0267;
				case 3:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession != null)
					{
						num = 7;
						continue;
					}
					return;
				case 11:
					dictionary4 = dictionary3;
					num8 = num5;
					battleTestAttack6 = battleTestAttack3;
					battleTestAttack5.sourceSkillId = num7;
					if (TraceRt.On)
					{
						battleTestAttack = battleTestAttack6;
						num2 = num8;
						dictionary = dictionary4;
						num = 10;
						continue;
					}
					goto IL_02b7;
				case 12:
					num3 = BattleTestSession.AttackId((Unit)(((Unit)(nativeActor)).RootUnit), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					if (battleTestSession.attackSources.ContainsKey(num3))
					{
						return;
					}
					num = 1;
					continue;
				case 6:
					{
						dictionary[num2] = battleTestAttack;
						return;
					}
					IL_0291:
					num7 = num6;
					battleTestAttack5 = battleTestAttack4;
					battleTestAttack3 = battleTestAttack2;
					num5 = num4;
					dictionary3 = dictionary2;
					num = 11;
					continue;
					IL_02b7:
					battleTestAttack = battleTestAttack6;
					num2 = num8;
					dictionary = dictionary4;
					num = 6;
					continue;
					IL_0267:
					obj2 = obj;
					battleTestAttack14 = battleTestAttack13;
					battleTestAttack12 = battleTestAttack11;
					num12 = num11;
					dictionary8 = dictionary7;
					num = 0;
					continue;
					IL_023e:
					unit2 = unit;
					battleTestAttack9 = battleTestAttack8;
					battleTestAttack10 = battleTestAttack7;
					num10 = num9;
					dictionary6 = dictionary5;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E1((418743855), (source));
			goto IL_0126;
		}

		public static BattleTestAttack GetAttack(long id)
		{
			BattleTestSession battleTestSession = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					if (!battleTestSession.attackSources.TryGetValue(id, out var value))
					{
						goto IL_0038;
					}
					return value;
				}
				default:
					{
						battleTestSession = BattleTestSession.Current;
						if (battleTestSession != null)
						{
							break;
						}
						goto IL_0038;
					}
					IL_0038:
					return null;
				}
				num = 0;
			}
		}

		public static void ClearAttack(Unit attacker)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0089;
			IL_0089:
			num = 0;
			goto IL_0008;
			IL_0008:
			BattleTestSession battleTestSession = default;
			Unit unit2 = default;
			Dictionary<Unit, long> dictionary2 = default;
			while (true)
			{
				Dictionary<Unit, long> dictionary;
				Unit unit;
				switch (num)
				{
				case 4:
					dictionary = battleTestSession.attacks;
					unit = attacker;
					if (TraceRt.On)
					{
						unit2 = unit;
						dictionary2 = dictionary;
						num = 1;
						continue;
					}
					goto IL_00cf;
				case 0:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession != null)
					{
						num = 5;
						continue;
					}
					return;
				case 5:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(attacker)))
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					dictionary2.Remove(unit2);
					return;
				case 1:
					{
						dictionary = dictionary2;
						unit = unit2;
						TraceRt.WS((235308835));
						goto IL_00cf;
					}
					IL_00cf:
					unit2 = unit;
					dictionary2 = dictionary;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((473865984));
			goto IL_0089;
		}

		public static int SelectCombo(TeamEntity team, IReadOnlyList<CAttackCombo> legal, int original)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0009;
			}
			goto IL_006d;
			IL_006d:
			num = 3;
			goto IL_0009;
			IL_0009:
			BattleTestSession battleTestSession = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (battleTestSession.ChooseCombo == null)
					{
						goto IL_0076;
					}
					try
					{
						num = 2;
												goto __obf_state_2496_1;
						__obf_state_2496_0:
							if (num2 < legal.Count)
							{
								goto __obf_state_2496_3;
							}
							goto IL_011b;
						__obf_state_2496_1:
							throw new InvalidOperationException("指定连招不在本次正式合法候选中。");
						__obf_state_2496_default:
							num2 = battleTestSession.ChooseCombo(team, legal, original);
							if (num2 >= 0)
							{
								goto __obf_state_2496_0;
							}
							goto IL_011b;
						__obf_state_2496_3:
							{
								return num2;
							}
						IL_011b:
							goto __obf_state_2496_1;


					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
							return original;
						}
						}
					}
				case 2:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(team)))
					{
						num = 1;
						continue;
					}
					goto IL_0076;
				case 1:
					if (((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						num = 0;
						continue;
					}
					goto IL_0076;
				case 3:
					{
						battleTestSession = BattleTestSession.Current;
						if (battleTestSession != null)
						{
							num = 2;
							continue;
						}
						goto IL_0076;
					}
					IL_0076:
					return original;
				}
				break;
			}
			TraceRt.E1((392887232), (original));
			goto IL_006d;
		}

		public static cfg.skill.EAttackResult Result(Unit attacker, Unit defender, cfg.skill.EAttackResult original)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0055;
			IL_0055:
			num = 2;
			goto IL_0009;
			IL_0009:
			BattleTestSession battleTestSession = default;
			cfg.skill.EAttackResult eAttackResult = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (battleTestSession.ChooseResult == null)
					{
						goto IL_0026;
					}
					try
					{
						num = 1;
												goto __obf_state_2497_default;
						__obf_state_2497_2:
							if (eAttackResult != (cfg.skill.EAttackResult)5)
							{
								goto __obf_state_2497_0;
							}
							goto IL_0165;
						__obf_state_2497_4:
							if (eAttackResult != (cfg.skill.EAttackResult)3)
							{
								goto __obf_state_2497_5;
							}
							goto IL_0165;
						__obf_state_2497_5:
							if (eAttackResult != (cfg.skill.EAttackResult)(4))
							{
								goto __obf_state_2497_2;
							}
							goto IL_0165;
						__obf_state_2497_default:
							eAttackResult = battleTestSession.ChooseResult(attacker, defender, BattleTestSession.AttackId((Unit)(attacker), (((byte)(0))) != 0), original);
							if (eAttackResult != (cfg.skill.EAttackResult)(1))
							{
								goto __obf_state_2497_6;
							}
							goto IL_0165;
						__obf_state_2497_0:
							throw new InvalidOperationException("测试只能选择普通攻击圆桌结果。");
						__obf_state_2497_6:
							if (eAttackResult != (cfg.skill.EAttackResult)2)
							{
								goto __obf_state_2497_4;
							}
							goto IL_0165;
						__obf_state_2497_3:
							{
								return eAttackResult;
							}
						IL_0165:
							goto __obf_state_2497_3;


					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
							return original;
						}
						}
					}
				case 2:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession != null)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(attacker)))
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 3:
					{
						if (((BattleTestSession)(battleTestSession)).ControlsEnabled)
						{
							num = 4;
							continue;
						}
						goto IL_0026;
					}
					IL_0026:
					return original;
				}
				break;
			}
			TraceRt.E0((427580532));
			goto IL_0055;
		}

		public static FP? ProbabilityOverride(Entity owner, string purpose, int source, int level, string site, FP probability)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_00e8;
			IL_00e8:
			num = 4;
			goto IL_0009;
			IL_0009:
			BattleTestSession battleTestSession = default;
			FP? result = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(owner)))
					{
						num = 3;
						continue;
					}
					goto IL_0043;
				case 5:
					return null;
				case 1:
					if (battleTestSession.OverrideProbability == null)
					{
						goto IL_0043;
					}
					try
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								result = battleTestSession.OverrideProbability(owner, purpose, source, level, site, probability);
								if (result.HasValue)
								{
									num = 4;
									break;
								}
								goto IL_015b;
							case 4:
								if (!(result.Value) < (FP.Zero))
								{
									num = 3;
									break;
								}
								goto IL_0192;
							case 2:
								throw new InvalidOperationException("临时触发概率必须在 0%~100% 之间。");
							case 3:
								if (!(result.Value) > (FP.One))
								{
									goto IL_015b;
								}
								goto IL_0192;
							case 1:
								{
									return result;
								}
								IL_015b:
								num = 1;
								break;
								IL_0192:
								num = 2;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
							return null;
						}
						}
					}
				case 3:
					if (((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						num = 1;
						continue;
					}
					goto IL_0043;
				case 4:
					{
						battleTestSession = BattleTestSession.Current;
						if (battleTestSession != null)
						{
							num = 0;
							continue;
						}
						goto IL_0043;
					}
					IL_0043:
					num = 5;
					continue;
				}
				break;
			}
			int num2 = ExprUtility.Multiply((2096360559), (1133573963));
			long serializedValue = probability._serializedValue;
			TraceRt.E3((num2), (source), (level), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_00e8;
		}

		public static string RandomSite(Node node)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_010b;
			IL_010b:
			num = 3;
			goto IL_0009;
			IL_0009:
			BattleTestSession battleTestSession5 = default;
			object obj6 = default;
			HashSet<Graph> hashSet3 = default;
			Graph graph = default;
			Graph graph2 = default;
			HashSet<Graph> hashSet = default;
			object obj7 = default;
			string text = default;
			MacroNodeWrapper macroNodeWrapper = default;
			MacroNodeWrapper macroNodeWrapper2 = default;
			BuffGraph buffGraph = default;
			BattleTestSession battleTestSession2 = default;
			BattleTestSession battleTestSession3 = default;
			SimpleBuff simpleBuff = default;
			object result = default;
			object obj4 = default;
			object obj = default;
			while (true)
			{
				object obj3;
				object obj2;
				BattleTestSession battleTestSession4;
				object obj5;
				switch (num)
				{
				case 2:
					obj3 = "";
					goto IL_01a4;
				case 11:
					if (!((BattleTestSession)(battleTestSession5)).Owns((Entity)(obj6)))
					{
						goto IL_00c3;
					}
					try
					{
						num = 6;
						while (true)
						{
							HashSet<Graph> hashSet2;
							Graph graph3;
							object obj8;
							switch (num)
							{
							case 0:
								throw new InvalidOperationException("随机节点的宏调用路径无效。");
							case 7:
								hashSet2 = hashSet3;
								graph3 = graph;
								if (TraceRt.On)
								{
									graph2 = graph3;
									hashSet = hashSet2;
									num = 1;
									continue;
								}
								break;
							case 5:
								if (obj7 != null)
								{
									num = 7;
									continue;
								}
								goto IL_0215;
							case 2:
								if (((HashSet<Graph>)(hashSet)).Add((Graph)(graph2)))
								{
									num = 4;
									continue;
								}
								goto IL_0215;
							case 3:
								obj8 = ((Graph)(graph)).parentGraph;
								goto IL_0291;
							case 1:
								hashSet2 = hashSet;
								graph3 = graph2;
								TraceRt.WS((39918061));
								break;
							default:
								text = node._UID;
								graph = ((Node)(node)).graph;
								hashSet3 = new HashSet<Graph>();
								goto IL_040e;
							case 4:
								{
									macroNodeWrapper = null;
									List<Node>.Enumerator enumerator = ((Graph)(((Graph)(graph)).parentGraph)).allNodes.GetEnumerator();
									try
									{
										while (true)
										{
											IL_030c:
											num = 3;
											while (true)
											{
												switch (num)
												{
												default:
													macroNodeWrapper2 = enumerator.Current as MacroNodeWrapper;
													if (macroNodeWrapper2 != null)
													{
														num = 2;
														continue;
													}
													break;
												case 2:
													if (((MacroNodeWrapper)(macroNodeWrapper2)).macro == graph)
													{
														if (macroNodeWrapper != null)
														{
															num = 0;
															continue;
														}
														macroNodeWrapper = macroNodeWrapper2;
													}
													break;
												case 3:
													if (enumerator.MoveNext())
													{
														num = 1;
														continue;
													}
													goto end_IL_02ea;
												case 0:
													throw new InvalidOperationException("随机宏实例被多个调用点共享，无法准确定位。");
												}
												goto IL_030c;
												continue;
												end_IL_02ea:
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
									num = ((macroNodeWrapper != null) ? 2 : 1);
									goto IL_03ac;
								}
								IL_0291:
								obj7 = obj8;
								num = 5;
								continue;
								IL_040e:
								num = 0;
								goto IL_03ac;
								IL_03ac:
								while (true)
								{
									switch (num)
									{
									case 2:
										break;
									case 0:
										goto IL_03eb;
									default:
										throw new InvalidOperationException("找不到随机宏节点的实际调用点。");
									case 3:
										return text;
									}
									break;
									IL_03eb:
									if (graph == buffGraph)
									{
										num = 3;
										continue;
									}
									goto IL_024b;
								}
								text = ZString.Concat((string)(macroNodeWrapper._UID), (string)("/"), (string)(text));
								graph = ((Graph)(graph)).parentGraph;
								goto IL_040e;
								IL_024b:
								if (graph != null)
								{
									num = 3;
									continue;
								}
								obj8 = null;
								goto IL_0291;
								IL_0215:
								num = 0;
								continue;
							}
							graph2 = graph3;
							hashSet = hashSet2;
							num = 2;
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((BattleTestSession)(battleTestSession2)).Fault((Exception)(ex2));
							return "";
						}
						}
					}
				case 3:
					battleTestSession2 = BattleTestSession.Current;
					if (battleTestSession2 != null)
					{
						num = 7;
						continue;
					}
					goto IL_00c3;
				case 7:
					if (!((BattleTestSession)(battleTestSession2)).ControlsEnabled)
					{
						goto IL_00c3;
					}
					if (node != null)
					{
						num = 6;
						continue;
					}
					obj2 = null;
					goto IL_014a;
				case 9:
					battleTestSession4 = battleTestSession3;
					obj5 = null;
					goto IL_0178;
				case 0:
					battleTestSession4 = battleTestSession3;
					obj5 = simpleBuff.owner;
					goto IL_0178;
				case 5:
					return (string)result;
				case 8:
				{
					BattleTestSession battleTestSession = battleTestSession2;
					SimpleBuff buff = buffGraph.buff;
					if (buff == null)
					{
						simpleBuff = buff;
						battleTestSession3 = battleTestSession;
						num = 9;
					}
					else
					{
						simpleBuff = buff;
						battleTestSession3 = battleTestSession;
						num = 0;
					}
					continue;
				}
				case 6:
					obj2 = ((Node)(node)).rootGraph;
					goto IL_014a;
				case 10:
					obj3 = obj4;
					if (obj3 == null)
					{
						result = obj3;
						num = 2;
						continue;
					}
					goto IL_01a4;
				case 4:
					{
						buffGraph = obj as BuffGraph;
						if (buffGraph != null)
						{
							num = 8;
							continue;
						}
						goto IL_00c3;
					}
					IL_014a:
					obj = obj2;
					num = 4;
					continue;
					IL_01a4:
					result = obj3;
					num = 5;
					continue;
					IL_0178:
					obj6 = obj5;
					battleTestSession5 = battleTestSession4;
					num = 11;
					continue;
					IL_00c3:
					obj4 = node?._UID;
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((426482706));
			goto IL_010b;
		}

		public static int Branch(Entity owner, string purpose, int source, int level, string site, int minInclusive, int maxExclusive, int original)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000c;
			}
			goto IL_009a;
			IL_009a:
			num = 0;
			goto IL_000c;
			IL_000c:
			BattleTestSession battleTestSession = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(owner)))
					{
						num = 2;
						continue;
					}
					goto IL_0029;
				case 2:
					if (((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						num = 3;
						continue;
					}
					goto IL_0029;
				case 3:
					if (battleTestSession.ChooseBranch == null)
					{
						goto IL_0029;
					}
					try
					{
						num = 2;
						while (true)
						{
							switch (num)
							{
							default:
								num2 = battleTestSession.ChooseBranch(owner, purpose, source, level, site, minInclusive, maxExclusive, original);
								if (num2 >= minInclusive)
								{
									num = 1;
									break;
								}
								goto IL_0113;
							case 1:
								if (num2 >= maxExclusive)
								{
									goto IL_0113;
								}
								num = 0;
								break;
							case 3:
								throw new InvalidOperationException("随机分支超出合法范围。");
							case 0:
								{
									return num2;
								}
								IL_0113:
								num = 3;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						default:
						{
							Exception ex2 = ex;
							((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
							return original;
						}
						}
					}
				case 0:
					{
						battleTestSession = BattleTestSession.Current;
						if (battleTestSession != null)
						{
							num = 4;
							continue;
						}
						goto IL_0029;
					}
					IL_0029:
					return original;
				}
				break;
			}
			TraceRt.E5((277528533), (source), (level), (minInclusive), (maxExclusive), (original));
			goto IL_009a;
		}

		public static int Candidate(Entity owner, string purpose, IReadOnlyList<Unit> candidates, int original)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_00a0;
			IL_00a0:
			num = 4;
			goto IL_0009;
			IL_0009:
			BattleTestSession battleTestSession = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((BattleTestSession)(battleTestSession)).Owns((Entity)(owner)))
					{
						num = 2;
						continue;
					}
					goto IL_0047;
				case 2:
					if (((BattleTestSession)(battleTestSession)).ControlsEnabled)
					{
						num = 3;
						continue;
					}
					goto IL_0047;
				case 4:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession != null)
					{
						num = 1;
						continue;
					}
					goto IL_0047;
				case 3:
					{
						if (battleTestSession.ChooseCandidate == null)
						{
							goto IL_0047;
						}
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									throw new InvalidOperationException("所选对象未通过本次正式资格检查。");
								case 2:
									if (num2 < candidates.Count)
									{
										num = 3;
										break;
									}
									goto IL_00e9;
								default:
									num2 = battleTestSession.ChooseCandidate(owner, purpose, candidates, original);
									if (num2 >= 0)
									{
										num = 2;
										break;
									}
									goto IL_00e9;
								case 3:
									{
										return num2;
									}
									IL_00e9:
									num = 0;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							switch (0)
							{
							default:
							{
								Exception ex2 = ex;
								((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
								return original;
							}
							}
						}
					}
					IL_0047:
					return original;
				}
				break;
			}
			TraceRt.E1((459094208), (original));
			goto IL_00a0;
		}

		public static void Emit(Entity target, string name, int id = 0, FP value = default(FP), Entity other = null, int source = 0, long attack = 0L, FP before = default(FP), FP after = default(FP), string detail = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0093;
			IL_0093:
			num = 2;
			goto IL_000b;
			IL_000b:
			BattleTestSession battleTestSession = default;
			Action<BattleTestFact> action18 = default;
			BattleTestFact battleTestFact32 = default;
			BattleTestFact battleTestFact34 = default;
			Action<BattleTestFact> action20 = default;
			BattleTestFact battleTestFact36 = default;
			BattleTestFact battleTestFact37 = default;
			long num14 = default;
			Action<BattleTestFact> action26 = default;
			BattleTestFact battleTestFact48 = default;
			BattleTestFact battleTestFact50 = default;
			object obj5 = default;
			object obj2 = default;
			BattleTestFact battleTestFact2 = default;
			BattleTestFact battleTestFact = default;
			Action<BattleTestFact> action2 = default;
			Action<BattleTestFact> action21 = default;
			BattleTestFact battleTestFact40 = default;
			BattleTestFact battleTestFact39 = default;
			int num16 = default;
			Action<BattleTestFact> action13 = default;
			BattleTestFact battleTestFact23 = default;
			BattleTestFact battleTestFact24 = default;
			int num11 = default;
			long num3 = default;
			BattleTestFact battleTestFact6 = default;
			BattleTestFact battleTestFact4 = default;
			Action<BattleTestFact> action4 = default;
			Action<BattleTestFact> action8 = default;
			BattleTestFact battleTestFact15 = default;
			BattleTestFact battleTestFact13 = default;
			long num8 = default;
			Action<BattleTestFact> action11 = default;
			BattleTestFact battleTestFact18 = default;
			BattleTestFact battleTestFact19 = default;
			long num10 = default;
			Action<BattleTestFact> action28 = default;
			BattleTestFact battleTestFact52 = default;
			BattleTestFact battleTestFact54 = default;
			FP fP6 = default;
			FP fP2 = default;
			BattleTestFact battleTestFact28 = default;
			BattleTestFact battleTestFact26 = default;
			Action<BattleTestFact> action15 = default;
			Action<BattleTestFact> action32 = default;
			BattleTestFact battleTestFact61 = default;
			BattleTestFact battleTestFact60 = default;
			long num19 = default;
			Action<BattleTestFact> action6 = default;
			BattleTestFact battleTestFact8 = default;
			BattleTestFact battleTestFact10 = default;
			long num5 = default;
			Action<BattleTestFact> action24 = default;
			BattleTestFact battleTestFact44 = default;
			BattleTestFact battleTestFact46 = default;
			FP fP4 = default;
			Action<BattleTestFact> action12 = default;
			BattleTestFact battleTestFact22 = default;
			BattleTestFact battleTestFact21 = default;
			object obj4 = default;
			Action<BattleTestFact> action7 = default;
			BattleTestFact battleTestFact11 = default;
			BattleTestFact battleTestFact12 = default;
			BattleTestSession battleTestSession2 = default;
			long num6 = default;
			long num7 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!((BattleTestSession)(battleTestSession)).Owns((Entity)(target)))
					{
						return;
					}
					num = 3;
					continue;
				case 3:
					if (battleTestSession.Observe == null)
					{
						return;
					}
					try
					{
						num = 5;
						while (true)
						{
							Action<BattleTestFact> action17;
							BattleTestFact battleTestFact31;
							BattleTestFact battleTestFact33;
							long num13;
							Action<BattleTestFact> action33;
							BattleTestFact battleTestFact62;
							BattleTestFact battleTestFact63;
							long num20;
							Action<BattleTestFact> action30;
							BattleTestFact battleTestFact56;
							BattleTestFact battleTestFact57;
							object obj6;
							Action<BattleTestFact> action25;
							BattleTestFact battleTestFact47;
							BattleTestFact battleTestFact49;
							string text;
							Action<BattleTestFact> action19;
							BattleTestFact battleTestFact35;
							BattleTestFact battleTestFact38;
							int num15;
							Action<BattleTestFact> action3;
							BattleTestFact battleTestFact3;
							BattleTestFact battleTestFact5;
							long num2;
							Action<BattleTestFact> action9;
							BattleTestFact battleTestFact16;
							BattleTestFact battleTestFact14;
							long num9;
							Action<BattleTestFact> action31;
							BattleTestFact battleTestFact58;
							BattleTestFact battleTestFact59;
							long num18;
							Action<BattleTestFact> action14;
							BattleTestFact battleTestFact25;
							BattleTestFact battleTestFact27;
							FP fP;
							Action<BattleTestFact> action27;
							BattleTestFact battleTestFact51;
							BattleTestFact battleTestFact53;
							FP fP5;
							Action<BattleTestFact> action23;
							BattleTestFact battleTestFact43;
							BattleTestFact battleTestFact45;
							FP fP3;
							Action<BattleTestFact> action10;
							BattleTestFact battleTestFact17;
							BattleTestFact battleTestFact20;
							object obj3;
							Action<BattleTestFact> action16;
							BattleTestFact battleTestFact29;
							BattleTestFact battleTestFact30;
							int num12;
							Action<BattleTestFact> action22;
							BattleTestFact battleTestFact41;
							BattleTestFact battleTestFact42;
							BattleTestSession battleTestSession3;
							long num17;
							Action<BattleTestFact> action5;
							BattleTestFact battleTestFact7;
							BattleTestFact battleTestFact9;
							long num4;
							switch (num)
							{
							case 27:
								action17 = action18;
								battleTestFact31 = battleTestFact32;
								battleTestFact33 = battleTestFact34;
								num13 = 0;
								goto IL_0625;
							case 20:
								action33 = action20;
								battleTestFact62 = battleTestFact36;
								battleTestFact63 = battleTestFact37;
								num20 = TraceRt.WL((num14), (282479588));
								goto IL_064b;
							case 4:
								action30 = action26;
								battleTestFact56 = battleTestFact48;
								battleTestFact57 = battleTestFact50;
								obj6 = obj5;
								if (TraceRt.On)
								{
									obj2 = obj6;
									battleTestFact2 = battleTestFact57;
									battleTestFact = battleTestFact56;
									action2 = action30;
									num = 23;
									break;
								}
								goto IL_077b;
							case 23:
								action30 = action2;
								battleTestFact56 = battleTestFact;
								battleTestFact57 = battleTestFact2;
								obj6 = obj2;
								TraceRt.WO((obj6), (260019958));
								goto IL_077b;
							case 22:
								action25 = action26;
								battleTestFact47 = battleTestFact48;
								battleTestFact49 = battleTestFact50;
								text = "";
								goto IL_0755;
							case 7:
								action19 = action21;
								battleTestFact35 = battleTestFact40;
								battleTestFact38 = battleTestFact39;
								num15 = TraceRt.WI((num16), (11504594));
								goto IL_0671;
							case 12:
								action3 = action13;
								battleTestFact3 = battleTestFact23;
								battleTestFact24.sourceSkillId = num11;
								battleTestFact5 = battleTestFact3;
								num2 = attack;
								if (TraceRt.On)
								{
									num3 = num2;
									battleTestFact6 = battleTestFact5;
									battleTestFact4 = battleTestFact3;
									action4 = action3;
									num = 21;
									break;
								}
								goto IL_06e3;
							case 1:
								action9 = action8;
								battleTestFact16 = battleTestFact15;
								battleTestFact14 = battleTestFact13;
								num9 = TraceRt.WL((num8), (372267407));
								goto IL_05f0;
							case 30:
								action31 = action11;
								battleTestFact58 = battleTestFact18;
								battleTestFact59 = battleTestFact19;
								num18 = TraceRt.WL((num10), (399487567));
								goto IL_05a4;
							case 24:
								action25 = action28;
								battleTestFact47 = battleTestFact52;
								battleTestFact54.after = fP6;
								battleTestFact49 = battleTestFact47;
								text = detail;
								if (text == null)
								{
									obj5 = text;
									battleTestFact50 = battleTestFact49;
									battleTestFact48 = battleTestFact47;
									action26 = action25;
									num = 22;
									break;
								}
								goto IL_0755;
							case 9:
								action14 = action21;
								battleTestFact25 = battleTestFact40;
								battleTestFact39.id = num16;
								battleTestFact27 = battleTestFact25;
								fP = value;
								if (TraceRt.On)
								{
									fP2 = fP;
									battleTestFact28 = battleTestFact27;
									battleTestFact26 = battleTestFact25;
									action15 = action14;
									num = 28;
									break;
								}
								goto IL_0697;
							case 19:
								action33 = action32;
								battleTestFact62 = battleTestFact61;
								battleTestFact63 = battleTestFact60;
								num20 = num19;
								if (TraceRt.On)
								{
									num14 = num20;
									battleTestFact37 = battleTestFact63;
									battleTestFact36 = battleTestFact62;
									action20 = action33;
									num = 20;
									break;
								}
								goto IL_064b;
							case 0:
								action31 = action6;
								battleTestFact58 = battleTestFact8;
								battleTestFact10.sequence = num5;
								battleTestFact59 = battleTestFact58;
								num18 = ((BattleTestSession)(battleTestSession)).RunId;
								if (TraceRt.On)
								{
									num10 = num18;
									battleTestFact19 = battleTestFact59;
									battleTestFact18 = battleTestFact58;
									action11 = action31;
									num = 30;
									break;
								}
								goto IL_05a4;
							case 29:
							{
								Action<BattleTestFact> action29 = action8;
								BattleTestFact battleTestFact55 = battleTestFact15;
								battleTestFact13.targetId = num8;
								if (other == null)
								{
									battleTestFact34 = battleTestFact55;
									battleTestFact32 = battleTestFact55;
									action18 = action29;
									num = 27;
								}
								else
								{
									battleTestFact34 = battleTestFact55;
									battleTestFact32 = battleTestFact55;
									action18 = action29;
									num = 11;
								}
								break;
							}
							case 15:
								action27 = action24;
								battleTestFact51 = battleTestFact44;
								battleTestFact46.before = fP4;
								battleTestFact53 = battleTestFact51;
								fP5 = after;
								if (TraceRt.On)
								{
									fP6 = fP5;
									battleTestFact54 = battleTestFact53;
									battleTestFact52 = battleTestFact51;
									action28 = action27;
									num = 8;
									break;
								}
								goto IL_072f;
							case 11:
								action17 = action18;
								battleTestFact31 = battleTestFact32;
								battleTestFact33 = battleTestFact34;
								num13 = ((Entity)(other)).Id;
								goto IL_0625;
							case 8:
								action27 = action28;
								battleTestFact51 = battleTestFact52;
								battleTestFact53 = battleTestFact54;
								fP5 = __TraceHelpers.W_FP((fP6), (118642669));
								goto IL_072f;
							case 2:
								action23 = action4;
								battleTestFact43 = battleTestFact4;
								battleTestFact6.attackId = num3;
								battleTestFact45 = battleTestFact43;
								fP3 = before;
								if (TraceRt.On)
								{
									fP4 = fP3;
									battleTestFact46 = battleTestFact45;
									battleTestFact44 = battleTestFact43;
									action24 = action23;
									num = 25;
									break;
								}
								goto IL_0709;
							case 18:
								action10 = action12;
								battleTestFact17 = battleTestFact22;
								battleTestFact20 = battleTestFact21;
								obj3 = obj4;
								TraceRt.WO((obj3), (263464932));
								goto IL_05ca;
							case 26:
								action16 = action13;
								battleTestFact29 = battleTestFact23;
								battleTestFact30 = battleTestFact24;
								num12 = TraceRt.WI((num11), (421843376));
								goto IL_06bd;
							case 16:
								action22 = action7;
								battleTestFact41 = battleTestFact11;
								battleTestFact42 = battleTestFact12;
								battleTestSession3 = battleTestSession2;
								num17 = TraceRt.WL((num6), (166897030));
								goto IL_0556;
							case 25:
								action23 = action24;
								battleTestFact43 = battleTestFact44;
								battleTestFact45 = battleTestFact46;
								fP3 = __TraceHelpers.W_FP((fP4), (137634036));
								goto IL_0709;
							case 6:
								action9 = action12;
								battleTestFact16 = battleTestFact22;
								battleTestFact21.eventName = (string)obj4;
								battleTestFact14 = battleTestFact16;
								num9 = ((Entity)(target)).Id;
								if (TraceRt.On)
								{
									num8 = num9;
									battleTestFact13 = battleTestFact14;
									battleTestFact15 = battleTestFact16;
									action8 = action9;
									num = 1;
									break;
								}
								goto IL_05f0;
							default:
								action22 = battleTestSession.Observe;
								battleTestFact41 = new BattleTestFact();
								battleTestFact42 = battleTestFact41;
								battleTestSession3 = battleTestSession;
								num7 = battleTestSession3.nextFact + (1);
								num17 = num7;
								if (TraceRt.On)
								{
									num6 = num17;
									battleTestSession2 = battleTestSession3;
									battleTestFact12 = battleTestFact42;
									battleTestFact11 = battleTestFact41;
									action7 = action22;
									num = 16;
									break;
								}
								goto IL_0556;
							case 14:
								action19 = action20;
								battleTestFact35 = battleTestFact36;
								battleTestFact37.otherId = num14;
								battleTestFact38 = battleTestFact35;
								num15 = id;
								if (TraceRt.On)
								{
									num16 = num15;
									battleTestFact39 = battleTestFact38;
									battleTestFact40 = battleTestFact35;
									action21 = action19;
									num = 7;
									break;
								}
								goto IL_0671;
							case 17:
								action16 = action15;
								battleTestFact29 = battleTestFact26;
								battleTestFact28.value = fP2;
								battleTestFact30 = battleTestFact29;
								num12 = source;
								if (TraceRt.On)
								{
									num11 = num12;
									battleTestFact24 = battleTestFact30;
									battleTestFact23 = battleTestFact29;
									action13 = action16;
									num = 26;
									break;
								}
								goto IL_06bd;
							case 28:
								action14 = action15;
								battleTestFact25 = battleTestFact26;
								battleTestFact27 = battleTestFact28;
								fP = __TraceHelpers.W_FP((fP2), (ExprUtility.Add((654264913), (-187815283))));
								goto IL_0697;
							case 13:
								action10 = action11;
								battleTestFact17 = battleTestFact18;
								battleTestFact19.runId = num10;
								battleTestFact20 = battleTestFact17;
								obj3 = name;
								if (TraceRt.On)
								{
									obj4 = obj3;
									battleTestFact21 = battleTestFact20;
									battleTestFact22 = battleTestFact17;
									action12 = action10;
									num = 18;
									break;
								}
								goto IL_05ca;
							case 10:
								action5 = action7;
								battleTestFact7 = battleTestFact11;
								battleTestFact9 = battleTestFact12;
								battleTestSession2.nextFact = num6;
								num4 = num7;
								if (TraceRt.On)
								{
									num5 = num4;
									battleTestFact10 = battleTestFact9;
									battleTestFact8 = battleTestFact7;
									action6 = action5;
									num = 3;
									break;
								}
								goto IL_057e;
							case 3:
								action5 = action6;
								battleTestFact7 = battleTestFact8;
								battleTestFact9 = battleTestFact10;
								num4 = TraceRt.WL((num5), (223793582));
								goto IL_057e;
							case 21:
								action3 = action4;
								battleTestFact3 = battleTestFact4;
								battleTestFact5 = battleTestFact6;
								num2 = TraceRt.WL((num3), (250277686));
								goto IL_06e3;
							case 31:
								{
									Action<BattleTestFact> action = action2;
									BattleTestFact obj = battleTestFact;
									battleTestFact2.detail = (string)obj2;
									action(obj);
									return;
								}
								IL_05f0:
								num8 = num9;
								battleTestFact13 = battleTestFact14;
								battleTestFact15 = battleTestFact16;
								action8 = action9;
								num = 29;
								break;
								IL_057e:
								num5 = num4;
								battleTestFact10 = battleTestFact9;
								battleTestFact8 = battleTestFact7;
								action6 = action5;
								num = 0;
								break;
								IL_06e3:
								num3 = num2;
								battleTestFact6 = battleTestFact5;
								battleTestFact4 = battleTestFact3;
								action4 = action3;
								num = 2;
								break;
								IL_0671:
								num16 = num15;
								battleTestFact39 = battleTestFact38;
								battleTestFact40 = battleTestFact35;
								action21 = action19;
								num = 9;
								break;
								IL_0556:
								num6 = num17;
								battleTestSession2 = battleTestSession3;
								battleTestFact12 = battleTestFact42;
								battleTestFact11 = battleTestFact41;
								action7 = action22;
								num = 10;
								break;
								IL_06bd:
								num11 = num12;
								battleTestFact24 = battleTestFact30;
								battleTestFact23 = battleTestFact29;
								action13 = action16;
								num = 12;
								break;
								IL_05ca:
								obj4 = obj3;
								battleTestFact21 = battleTestFact20;
								battleTestFact22 = battleTestFact17;
								action12 = action10;
								num = 6;
								break;
								IL_0709:
								fP4 = fP3;
								battleTestFact46 = battleTestFact45;
								battleTestFact44 = battleTestFact43;
								action24 = action23;
								num = 15;
								break;
								IL_0755:
								obj5 = text;
								battleTestFact50 = battleTestFact49;
								battleTestFact48 = battleTestFact47;
								action26 = action25;
								num = 4;
								break;
								IL_072f:
								fP6 = fP5;
								battleTestFact54 = battleTestFact53;
								battleTestFact52 = battleTestFact51;
								action28 = action27;
								num = 24;
								break;
								IL_0625:
								num19 = num13;
								battleTestFact60 = battleTestFact33;
								battleTestFact61 = battleTestFact31;
								action32 = action17;
								num = 19;
								break;
								IL_077b:
								obj2 = obj6;
								battleTestFact2 = battleTestFact57;
								battleTestFact = battleTestFact56;
								action2 = action30;
								num = 31;
								break;
								IL_0697:
								fP2 = fP;
								battleTestFact28 = battleTestFact27;
								battleTestFact26 = battleTestFact25;
								action15 = action14;
								num = 17;
								break;
								IL_064b:
								num14 = num20;
								battleTestFact37 = battleTestFact63;
								battleTestFact36 = battleTestFact62;
								action20 = action33;
								num = 14;
								break;
								IL_05a4:
								num10 = num18;
								battleTestFact19 = battleTestFact59;
								battleTestFact18 = battleTestFact58;
								action11 = action31;
								num = 13;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception ex2 = ex;
						((BattleTestSession)(battleTestSession)).Fault((Exception)(ex2));
						return;
					}
				case 2:
					battleTestSession = BattleTestSession.Current;
					if (battleTestSession == null)
					{
						return;
					}
					num = 0;
					continue;
				}
				break;
			}
			int num21 = 516600770;
			long serializedValue = value._serializedValue;
			int num22 = (int)ExprUtility.Xor((serializedValue), (serializedValue >> 32));
			int num23 = (int)(attack ^ (attack >> 32));
			long serializedValue2 = before._serializedValue;
			int num24 = (int)ExprUtility.Xor((serializedValue2), (ExprUtility.ShiftRight((serializedValue2), (32))));
			long serializedValue3 = after._serializedValue;
			TraceRt.E6((num21), (id), (num22), (source), (num23), (num24), ((int)(serializedValue3 ^ (serializedValue3 >> 32))));
			goto IL_0093;
		}
	}
}
