namespace VGame.Function
{
	public static class CultivationScheduleHistoryExtensions
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationCharacterMatchHistoryData, bool> <>9__16_0;

			internal bool <GetMVPBattleCharacter>b__16_0(CultivationCharacterMatchHistoryData x)
			{
				return x.IsMVP;
			}
		}

		[CompilerGenerated]
		private sealed class <GetMatchHistories>d__10 : IEnumerable<CultivationCharacterMatchHistoryData>, IEnumerable, IEnumerator<CultivationCharacterMatchHistoryData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterMatchHistoryData <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleHistoryData self;

			public CultivationScheduleHistoryData <>3__self;

			private Func<CultivationCharacterMatchHistoryData, bool> predicate;

			public Func<CultivationCharacterMatchHistoryData, bool> <>3__predicate;

			private List<CultivationCharacterMatchHistoryData>.Enumerator <>7__wrap1;

			CultivationCharacterMatchHistoryData IEnumerator<CultivationCharacterMatchHistoryData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMatchHistories>d__10(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 0;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 1:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScheduleHistoryExtensions.<GetMatchHistories>d__10)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 9;
					CultivationCharacterMatchHistoryData current = default;
					int num2 = default;
					List<CultivationCharacterMatchHistoryData> characterMatchHistories = default;
					while (true)
					{
						switch (num)
						{
						case 1:
							<>1__state = -3;
							goto IL_019b;
						case 7:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 3;
								break;
							}
							goto IL_0053;
						case 11:
							return (byte)(0) != 0;
						case 8:
							num = (<>7__wrap1.MoveNext() ? 7 : 0);
							break;
						case 3:
							if (predicate(current))
							{
								goto IL_0053;
							}
							goto IL_019b;
						case 5:
							num = ((num2 == (1)) ? 1 : 4);
							break;
						case 6:
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 2 : 5);
							break;
						case 4:
							return (byte)(0) != 0;
						case 2:
							<>1__state = -1;
							characterMatchHistories = self.CharacterMatchHistories;
							num = ((characterMatchHistories == null) ? 11 : 10);
							break;
						case 10:
							<>7__wrap1 = characterMatchHistories.GetEnumerator();
							<>1__state = -3;
							goto IL_019b;
						case 0:
							{
								((CultivationScheduleHistoryExtensions.<GetMatchHistories>d__10)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0053:
							num = 6;
							break;
							IL_019b:
							num = 8;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationCharacterMatchHistoryData> IEnumerable<CultivationCharacterMatchHistoryData>.GetEnumerator()
			{
				<GetMatchHistories>d__10 obj = default;
								goto __obf_state_34_default;
				__obf_state_34_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_34_3;
					}
					goto IL_00a0;
				__obf_state_34_4:
					obj = new <GetMatchHistories>d__10(0);
					goto IL_005c;
				__obf_state_34_3:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_005c;
				__obf_state_34_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_34_1;
					}
					goto IL_00a0;
				__obf_state_34_0:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_00a0:
					goto __obf_state_34_4;
				IL_005c:
					goto __obf_state_34_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterMatchHistoryData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetScheduleHistories>d__6 : IEnumerable<CultivationCharacterScheduleHistoryData>, IEnumerable, IEnumerator<CultivationCharacterScheduleHistoryData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterScheduleHistoryData <>2__current;

			private int <>l__initialThreadId;

			private CultivationScheduleHistoryData self;

			public CultivationScheduleHistoryData <>3__self;

			private Func<CultivationCharacterScheduleHistoryData, bool> predicate;

			public Func<CultivationCharacterScheduleHistoryData, bool> <>3__predicate;

			private List<CultivationCharacterScheduleHistoryData>.Enumerator <>7__wrap1;

			CultivationCharacterScheduleHistoryData IEnumerator<CultivationCharacterScheduleHistoryData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetScheduleHistories>d__6(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = 1;
				int num2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						num2 = <>1__state;
						if (num2 != -3)
						{
							break;
						}
						goto IL_0048;
					case 0:
						{
							if (num2 == (1))
							{
								goto IL_0048;
							}
							return;
						}
						IL_0048:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScheduleHistoryExtensions.<GetScheduleHistories>d__6)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 0;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 5;
					List<CultivationCharacterScheduleHistoryData> characterScheduleHistories = default;
					int num2 = default;
					CultivationCharacterScheduleHistoryData current = default;
					while (true)
					{
						switch (num)
						{
						case 0:
							<>1__state = -3;
							goto IL_00fb;
						case 3:
							return (byte)(0) != 0;
						case 6:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 1:
							<>1__state = -1;
							characterScheduleHistories = self.CharacterScheduleHistories;
							num = ((characterScheduleHistories == null) ? 3 : 7);
							break;
						case 10:
							num = ((num2 == (1)) ? 0 : 6);
							break;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 1 : 10);
							break;
						case 8:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 11;
								break;
							}
							goto IL_0053;
						case 11:
							if (predicate(current))
							{
								goto IL_0053;
							}
							goto IL_00fb;
						case 7:
							<>7__wrap1 = characterScheduleHistories.GetEnumerator();
							<>1__state = -3;
							goto IL_00fb;
						case 2:
							num = ((!<>7__wrap1.MoveNext()) ? 9 : 8);
							break;
						case 4:
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 9:
							{
								((CultivationScheduleHistoryExtensions.<GetScheduleHistories>d__6)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0053:
							num = 4;
							break;
							IL_00fb:
							num = 2;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationCharacterScheduleHistoryData> IEnumerable<CultivationCharacterScheduleHistoryData>.GetEnumerator()
			{
				<GetScheduleHistories>d__6 obj = default;
								goto __obf_state_35_default;
				__obf_state_35_default:
					if (<>1__state == -2)
					{
						goto __obf_state_35_2;
					}
					goto IL_0066;
				__obf_state_35_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_35_4;
					}
					goto IL_0066;
				__obf_state_35_0:
					obj = new <GetScheduleHistories>d__6(0);
					goto IL_0022;
				__obf_state_35_4:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_0022;
				__obf_state_35_1:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0022:
					goto __obf_state_35_1;
				IL_0066:
					goto __obf_state_35_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterScheduleHistoryData>)(this)).GetEnumerator();
			}
		}

		internal static bool IsCharacterScheduled(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType = -1)
		{
			int num = 1;
			CultivationCharacterScheduleHistoryData cultivationCharacterScheduleHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((CultivationCharacterScheduleHistoryData)(cultivationCharacterScheduleHistoryData)).IsScheduled((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType));
				case 0:
					return (byte)(0) != 0;
				}
				cultivationCharacterScheduleHistoryData = ((CultivationScheduleHistoryData)(self)).GetScheduleHistoryByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				num = ((cultivationCharacterScheduleHistoryData == null) ? 0 : 2);
			}
		}

		internal unsafe static bool IsCharactersScheduled(this CultivationScheduleHistoryData self, List<cfg.ip_character.IPCharacterEnum> characters, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleSubType, bool strictMatch)
		{
			switch (0)
			{
			default:
			{
				HashSet<cfg.ip_character.IPCharacterEnum> hashSet = default;
				PooledObject<HashSet<cfg.ip_character.IPCharacterEnum>> pooledObject = HashSetPool<cfg.ip_character.IPCharacterEnum>.Get(out *(HashSet<cfg.ip_character.IPCharacterEnum>*)((UIntPtr)(&hashSet)));
				try
				{
					int num;
					switch (0)
					{
					default:
						{
							List<CultivationCharacterScheduleHistoryData>.Enumerator enumerator = self.CharacterScheduleHistories.GetEnumerator();
							try
							{
								CultivationCharacterScheduleHistoryData current = default;
								while (true)
								{
									IL_00b7:
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (((CultivationCharacterScheduleHistoryData)(current)).IsScheduled((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (scheduleSubType)))
											{
												num = 0;
												continue;
											}
											break;
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_005c;
											}
											num = 2;
											continue;
										case 0:
											((HashSet<cfg.ip_character.IPCharacterEnum>)(hashSet)).Add((cfg.ip_character.IPCharacterEnum)((int)current.CharacterIP));
											break;
										}
										goto IL_00b7;
										continue;
										end_IL_005c:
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
							if (strictMatch)
							{
								num = 1;
								goto IL_00ff;
							}
							goto IL_0126;
						}
						IL_0126:
						num = 2;
						goto IL_00ff;
						IL_00ff:
						while (true)
						{
							switch (num)
							{
							case 0:
								return (byte)(0) != 0;
							case 2:
							{
								int num2 = 0;
								List<cfg.ip_character.IPCharacterEnum>.Enumerator enumerator2 = characters.GetEnumerator();
								try
								{
									while (true)
									{
										IL_0192:
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 3:
												return (byte)(0) != 0;
											case 1:
												if (!enumerator2.MoveNext())
												{
													goto end_IL_0179;
												}
												num = 0;
												continue;
											default:
											{
												cfg.ip_character.IPCharacterEnum current2 = enumerator2.Current;
												num = (((HashSet<cfg.ip_character.IPCharacterEnum>)(hashSet)).Contains((cfg.ip_character.IPCharacterEnum)((int)current2)) ? 2 : 3);
												continue;
											}
											case 2:
												break;
											}
											num2 += 1;
											goto IL_0192;
											continue;
											end_IL_0179:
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
								return ((!strictMatch) ? 0 : 1) switch
								{
									0 => (byte)(1) != 0, 
									_ => num2 == characters.Count, 
								};
							}
							}
							if (((HashSet<cfg.ip_character.IPCharacterEnum>)(hashSet)).Count == characters.Count)
							{
								break;
							}
							num = 0;
						}
						goto IL_0126;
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
			}
			}
		}

		internal static bool IsCharacterWatched(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			return self.ScheduleWatchingCharacter == characterIP;
		}

		internal static bool IsCharacterHealed(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			return self.ScheduleWatchingCharacter == characterIP;
		}

		internal static EnumFightResult GetMatchResult(this CultivationScheduleHistoryData self)
		{
			return self.MatchResult;
		}

		internal static EnumFightResult GetMatchResult(this CultivationScheduleHistoryData self, int dungeonID)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (EnumFightResult)(0);
				case 0:
					return self.MatchResult;
				}
				num = ((self.DungeonID != dungeonID) ? 1 : 0);
			}
		}

		[IteratorStateMachine(typeof(<GetScheduleHistories>d__6))]
		internal static IEnumerable<CultivationCharacterScheduleHistoryData> GetScheduleHistories(this CultivationScheduleHistoryData self, Func<CultivationCharacterScheduleHistoryData, bool> predicate = null)
		{
			return new <GetScheduleHistories>d__6(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		internal static CultivationCharacterScheduleHistoryData GetScheduleHistory(this CultivationScheduleHistoryData self, Func<CultivationCharacterScheduleHistoryData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterScheduleHistoryData> enumerator = ((CultivationScheduleHistoryData)(self)).GetScheduleHistories((Func<CultivationCharacterScheduleHistoryData, bool>)(predicate)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							break;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		internal static CultivationCharacterScheduleHistoryData GetScheduleHistoryByIP(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			return ((CultivationScheduleHistoryData)(self)).GetScheduleHistory((Func<CultivationCharacterScheduleHistoryData, bool>)((Func<CultivationCharacterScheduleHistoryData, bool>)((CultivationCharacterScheduleHistoryData x) => x.CharacterIP == characterIP)));
		}

		internal static CultivationCharacterScheduleHistoryData GetScheduleHistoryByID(this CultivationScheduleHistoryData self, int storyCharacterID)
		{
			return ((CultivationScheduleHistoryData)(self)).GetScheduleHistory((Func<CultivationCharacterScheduleHistoryData, bool>)((Func<CultivationCharacterScheduleHistoryData, bool>)((CultivationCharacterScheduleHistoryData x) => x.StoryCharacterID == storyCharacterID)));
		}

		[IteratorStateMachine(typeof(<GetMatchHistories>d__10))]
		internal static IEnumerable<CultivationCharacterMatchHistoryData> GetMatchHistories(this CultivationScheduleHistoryData self, Func<CultivationCharacterMatchHistoryData, bool> predicate = null)
		{
			return new <GetMatchHistories>d__10(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		internal static CultivationCharacterMatchHistoryData GetMatchHistory(this CultivationScheduleHistoryData self, Func<CultivationCharacterMatchHistoryData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterMatchHistoryData> enumerator = ((CultivationScheduleHistoryData)(self)).GetMatchHistories((Func<CultivationCharacterMatchHistoryData, bool>)(predicate)).GetEnumerator())
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								break;
							}
							goto end_IL_0034;
						default:
							return enumerator.Current;
						}
						num = 0;
						continue;
						end_IL_0034:
						break;
					}
				}
				return null;
			}
			}
		}

		internal static IEnumerable<CultivationCharacterMatchHistoryData> GetMatchHistoriesByIP(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			return ((CultivationScheduleHistoryData)(self)).GetMatchHistories((Func<CultivationCharacterMatchHistoryData, bool>)((Func<CultivationCharacterMatchHistoryData, bool>)((CultivationCharacterMatchHistoryData x) => x.CharacterIP == characterIP)));
		}

		internal static CultivationCharacterMatchHistoryData GetMatchHistoryByID(this CultivationScheduleHistoryData self, int battleCharacterID)
		{
			return ((CultivationScheduleHistoryData)(self)).GetMatchHistory((Func<CultivationCharacterMatchHistoryData, bool>)((Func<CultivationCharacterMatchHistoryData, bool>)((CultivationCharacterMatchHistoryData x) => x.BattleCharacterID == battleCharacterID)));
		}

		internal static bool IsCharacterOnStage(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterMatchHistoryData> enumerator = ((CultivationScheduleHistoryData)(self)).GetMatchHistoriesByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP)).GetEnumerator())
				{
					while (true)
					{
						IL_005c:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0034;
								}
								num = 1;
								continue;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							if (enumerator.Current.IsOnStage)
							{
								num = 0;
								continue;
							}
							goto IL_005c;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				};
			}
			}
		}

		internal static bool IsCharacterOnStage(this CultivationScheduleHistoryData self, int battleCharacterID)
		{
			int num = 1;
			CultivationCharacterMatchHistoryData cultivationCharacterMatchHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return cultivationCharacterMatchHistoryData.IsOnStage;
				case 0:
					return (byte)(0) != 0;
				}
				cultivationCharacterMatchHistoryData = ((CultivationScheduleHistoryData)(self)).GetMatchHistoryByID((battleCharacterID));
				num = ((cultivationCharacterMatchHistoryData == null) ? 0 : 2);
			}
		}

		internal static int GetMVPBattleCharacter(this CultivationScheduleHistoryData self)
		{
			int num = 4;
			CultivationCharacterMatchHistoryData cultivationCharacterMatchHistoryData = default;
			CultivationScheduleHistoryData cultivationScheduleHistoryData2 = default;
			Func<CultivationCharacterMatchHistoryData, bool> func2 = default;
			while (true)
			{
				CultivationScheduleHistoryData cultivationScheduleHistoryData;
				Func<CultivationCharacterMatchHistoryData, bool> func;
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((-1691519837), (0));
				case 2:
					cultivationCharacterMatchHistoryData = ((CultivationScheduleHistoryData)(cultivationScheduleHistoryData2)).GetMatchHistory((Func<CultivationCharacterMatchHistoryData, bool>)(func2));
					num = ((cultivationCharacterMatchHistoryData != null) ? 3 : 1);
					break;
				case 0:
					cultivationScheduleHistoryData = cultivationScheduleHistoryData2;
					func = (<>c.<>9__16_0 = (CultivationCharacterMatchHistoryData x) => x.IsMVP);
					goto IL_0094;
				default:
					cultivationScheduleHistoryData = self;
					func = <>c.<>9__16_0;
					if (func == null)
					{
						func2 = func;
						cultivationScheduleHistoryData2 = cultivationScheduleHistoryData;
						num = 0;
						break;
					}
					goto IL_0094;
				case 3:
					{
						return cultivationCharacterMatchHistoryData.BattleCharacterID;
					}
					IL_0094:
					func2 = func;
					cultivationScheduleHistoryData2 = cultivationScheduleHistoryData;
					num = 2;
					break;
				}
			}
		}

		internal static bool IsCharacterMVP(this CultivationScheduleHistoryData self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterMatchHistoryData> enumerator = ((CultivationScheduleHistoryData)(self)).GetMatchHistoriesByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP)).GetEnumerator())
				{
					while (true)
					{
						IL_0082:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0034;
								}
								num = 2;
								continue;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							if (enumerator.Current.IsMVP)
							{
								num = 0;
								continue;
							}
							goto IL_0082;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		internal static bool IsCharacterMVP(this CultivationScheduleHistoryData self, int battleCharacterID)
		{
			int num = 2;
			CultivationCharacterMatchHistoryData cultivationCharacterMatchHistoryData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return cultivationCharacterMatchHistoryData.IsMVP;
				case 1:
					return (byte)(0) != 0;
				}
				cultivationCharacterMatchHistoryData = ((CultivationScheduleHistoryData)(self)).GetMatchHistoryByID((battleCharacterID));
				num = ((cultivationCharacterMatchHistoryData == null) ? 1 : 0);
			}
		}
	}
}
