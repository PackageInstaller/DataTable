namespace VGame.Function
{
	[FriendOf(typeof(CultivationScriptComponent))]
	public static class CultivationScriptComponentSystem
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationEffectData, bool> <>9__8_0;

			public static Func<CultivationEffectData, bool> <>9__9_0;

			public static Comparison<CultivationCharacterData> <>9__10_0;

			public static Func<CultivationCharacterData, bool> <>9__19_0;

			public static Func<CultivationCharacterData, bool> <>9__20_0;

			public static Func<CultivationCharacterData, bool> <>9__22_0;

			public static Func<CultivationCharacterData, bool> <>9__23_0;

			public static Func<CultivationCharacterData, bool> <>9__28_0;

			public static Func<CultivationCharacterData, bool> <>9__29_0;

			public static Func<CultivationCharacterData, bool> <>9__30_0;

			public static Func<CultivationCharacterData, bool> <>9__31_0;

			public static Func<CultivationEffectBase, bool> <>9__37_0;

			public static Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType ScheduleType, int SubScheduleType)> <>9__46_0;

			public static Func<ZoneCultivateCharacterLikeInfo, int> <>9__46_1;

			public static Comparison<CultivationCharacterStatusData> <>9__48_0;

			internal bool <TryGetHealingMeetingEffect>b__8_0(CultivationEffectData x)
			{
				int num = 1;
				CultivationEffectBase cultivationEffectBase = default;
				object obj = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 3:
						obj2 = null;
						goto IL_0055;
					case 2:
						obj2 = ((CultivationEffectBase)(cultivationEffectBase)).HealingMeeting;
						goto IL_0055;
					case 0:
						{
							return obj != null;
						}
						IL_0055:
						obj = obj2;
						num = 0;
						continue;
					}
					CultivationEffectBase effect = x.Effect;
					if (effect == null)
					{
						cultivationEffectBase = effect;
						num = 3;
					}
					else
					{
						cultivationEffectBase = effect;
						num = 2;
					}
				}
			}

			internal bool <GetGainMercenaryEffect>b__9_0(CultivationEffectData x)
			{
				return ((CultivationEffectBase)(x.Effect)).GainMercenaryBeforeStart != null;
			}

			internal int <RebuildCharacters>b__10_0(CultivationCharacterData lhs, CultivationCharacterData rhs)
			{
				return lhs.Position.CompareTo(rhs.Position);
			}

			internal bool <GetLiveHostCharacter>b__19_0(CultivationCharacterData x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CultivationCharacterData)(x)).GetLiveHostFlag();
					case 2:
						return (byte)(0) != 0;
					}
					num = ((!((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2))) ? 2 : 1);
				}
			}

			internal bool <GetDateCharacter>b__20_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16));
			}

			internal bool <GetNextLiveCharacter>b__22_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2));
			}

			internal bool <GetNextUnconfirmedCharacter>b__23_0(CultivationCharacterData x)
			{
				return (x.IsScheduleConfirmed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
			}

			internal bool <GetInteractableCharacters>b__28_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsInteractable();
			}

			internal bool <GetVisibleCharacters>b__29_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsVisible();
			}

			internal bool <GetDayCharacters>b__30_0(CultivationCharacterData x)
			{
				return ((CultivationCharacterData)(x)).IsDayAvailable();
			}

			internal bool <GetCanScheduleCharacters>b__31_0(CultivationCharacterData x)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CultivationCharacterData)(x)).CanSelectSchedule();
					case 2:
						return (byte)(0) != 0;
					}
					num = (((CultivationCharacterData)(x)).IsDayAvailable() ? 1 : 2);
				}
			}

			internal bool <IsAnyCharacterOverPressure>b__37_0(CultivationEffectBase x)
			{
				return ((CultivationEffectBase)(x)).OverPressure != null;
			}

			internal (cfg.Cultivation.ECharacterScheduleType ScheduleType, int SubScheduleType) <GetCharacterDataFromServer>b__46_0(CultivationCharacterScheduleLockData x)
			{
				return (ScheduleType: x.ScheduleType, SubScheduleType: x.SubScheduleType);
			}

			internal int <GetCharacterDataFromServer>b__46_1(ZoneCultivateCharacterLikeInfo x)
			{
				return ((ZoneCultivateCharacterLikeInfo)(x)).ToIpId;
			}

			internal int <GetDefaultStatusComparer>b__48_0(CultivationCharacterStatusData lhs, CultivationCharacterStatusData rhs)
			{
				return lhs.StartTimestamp.CompareTo(rhs.StartTimestamp);
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public ZoneCultivateInfoBoardAssistCardInfo info;

			internal bool <ToAssistCardData>b__0(CAssistStarCfg x)
			{
				return ((CAssistStarCfg)(x)).Star == ((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(info)).CardInfo)).Star;
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass5_0
		{
			public Func<Item_AssistCardData, bool> assistFilter;

			public bool mustBeCertainProbability;

			public Func<CultivationEffectData, bool> effectFilter;
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass7_0
		{
			public CultivationScriptComponent self;

			internal bool <GetLiveSupportAssistCardEffect>b__0(CultivationEffectData x)
			{
				int num = 2;
				CultivationEffectBase cultivationEffectBase = default;
				object obj2 = default;
				while (true)
				{
					object obj;
					switch (num)
					{
					case 3:
						return ((LiveGuestAssistEffect)(((CultivationEffectBase)(x.Effect)).LiveGuestAssistEffect)).IpId == (Cfg.IpCharacter.IPCharacterEnum)((CultivationScheduleComponent)(((CultivationScriptComponent)(self)).ScheduleComp())).GetLiveGuestCharacterIP();
					case 1:
						obj = ((CultivationEffectBase)(cultivationEffectBase)).LiveGuestAssistEffect;
						goto IL_00b2;
					case 4:
						num = ((obj2 == null) ? 5 : 3);
						continue;
					case 0:
						obj = null;
						goto IL_00b2;
					case 5:
						{
							return (byte)(0) != 0;
						}
						IL_00b2:
						obj2 = obj;
						num = 4;
						continue;
					}
					CultivationEffectBase effect = x.Effect;
					if (effect == null)
					{
						cultivationEffectBase = effect;
						num = 0;
					}
					else
					{
						cultivationEffectBase = effect;
						num = 1;
					}
				}
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <EnsureCultivateInfoBoard>d__3 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder<bool> <>t__builder;

			public CultivationScriptComponent self;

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
					int num2 = ((num == 0) ? 3 : 5);
					ETTask<bool> eTTask = default;
					while (true)
					{
						switch (num2)
						{
						default:
							num2 = ((self.DungeonBoard == null) ? 2 : 4);
							continue;
						case 2:
							eTTask = ((ETTask<bool>)(((CultivationNetworkComponent)(((CultivationScriptComponent)(self)).NetworkComp())).RequestCultivateInfoBoard())).GetAwaiter();
							if (!((ETTask<bool>)(eTTask)).IsCompleted)
							{
								num2 = 1;
								continue;
							}
							goto IL_00fe;
						case 1:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask<bool>*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 4:
							flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							break;
						case 3:
							eTTask = (ETTask<bool>)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_00fe;
						case 0:
							{
								flag = ((ETTask<bool>)(eTTask)).GetResult();
								break;
							}
							IL_00fe:
							num2 = 0;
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
					<>1__state = -2;
					((ETAsyncTaskMethodBuilder<bool>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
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

		[CompilerGenerated]
		private sealed class <GetActiveAssistCardEffects>d__5 : IEnumerable<CultivationEffectData>, IEnumerable, IEnumerator<CultivationEffectData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationEffectData <>2__current;

			private int <>l__initialThreadId;

			private Func<Item_AssistCardData, bool> assistFilter;

			public Func<Item_AssistCardData, bool> <>3__assistFilter;

			private bool mustBeCertainProbability;

			public bool <>3__mustBeCertainProbability;

			private Func<CultivationEffectData, bool> effectFilter;

			public Func<CultivationEffectData, bool> <>3__effectFilter;

			private CultivationScriptComponent self;

			public CultivationScriptComponent <>3__self;

			private <>c__DisplayClass5_0 <>8__1;

			private CultivationDungeonBoardData <board>5__2;

			private PooledObject<HashSet<int>> <_>5__3;

			private HashSet<int> <cards>5__4;

			private List<Item_AssistCardData>.Enumerator <>7__wrap4;

			private List<AssistCardEffectData>.Enumerator <>7__wrap5;

			private List<CultivationEffectData>.Enumerator <>7__wrap6;

			CultivationEffectData IEnumerator<CultivationEffectData>.Current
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
			public <GetActiveAssistCardEffects>d__5(int <>1__state)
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
						if ((uint)ExprUtility.Subtract((num2), (ExprUtility.Multiply((1374690939), (448232040)))) > (uint)5)
						{
							break;
						}
						goto IL_0087;
					case 1:
						{
							if ((uint)(num2 - ExprUtility.Xor((-2097817526), (-2097817525))) <= (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0087;
							}
							return;
						}
						IL_0087:
						try
						{
							switch (0)
							{
							}
							switch (num2 - -8)
							{
							case 2:
							case 3:
							case 4:
							case 9:
								try
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											if (num2 != (1))
											{
												return;
											}
											break;
										default:
											if ((uint)ExprUtility.Subtract((num2), (-6)) > (uint)(1))
											{
												goto IL_00fd;
											}
											break;
										}
										break;
										IL_00fd:
										num = 0;
									}
									try
									{
										num = 1;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (num2 != (1))
												{
													return;
												}
												break;
											default:
												if (num2 != -6)
												{
													goto IL_015d;
												}
												break;
											}
											break;
											IL_015d:
											num = 0;
										}
										try
										{
											break;
										}
										finally
										{
											switch (0)
											{
											default:
												((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally4();
												break;
											}
										}
									}
									finally
									{
										switch (0)
										{
										default:
											((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally3();
											break;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally2();
										break;
									}
								}
							case 0:
							case 1:
							case 10:
								try
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											if (num2 != ExprUtility.Multiply((1374690939), (448232040)))
											{
												goto IL_022f;
											}
											break;
										case 0:
											if (num2 != 2)
											{
												return;
											}
											break;
										}
										break;
										IL_022f:
										num = 0;
									}
									try
									{
										break;
									}
									finally
									{
										switch (0)
										{
										default:
											((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally6();
											break;
										}
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally5();
										break;
									}
								}
							case 5:
							case 6:
							case 7:
							case 8:
								break;
							}
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally1();
								break;
							}
						}
					}
					num = 1;
				}
			}

			private unsafe bool MoveNext()
			{
				bool result;
				try
				{
					int num = 30;
					Item_AssistCardData current5 = default;
					Item_AssistCardData current2 = default;
					List<CultivationEffectData> effects = default;
					CultivationEffectData current4 = default;
					CultivationEffectData current3 = default;
					AssistCardEffectData current = default;
					while (true)
					{
						switch (num)
						{
						case 24:
							if (<board>5__2.SkillAssistCards != null)
							{
								num = 21;
								continue;
							}
							goto IL_038d;
						case 17:
							((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally6();
							<>7__wrap6 = default;
							goto IL_068c;
						case 35:
							num = ((!<>7__wrap4.MoveNext()) ? 14 : 18);
							continue;
						case 20:
							num = ((!<>7__wrap5.MoveNext()) ? 8 : 34);
							continue;
						case 14:
							((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally2();
							<>7__wrap4 = default;
							goto IL_00fe;
						case 9:
							if (current5.CardEffects != null)
							{
								num = 29;
								continue;
							}
							goto IL_068c;
						case 8:
							((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally3();
							<>7__wrap5 = default;
							goto IL_0263;
						case 0:
							if (current2.CardEffects != null)
							{
								num = 7;
								continue;
							}
							goto IL_0263;
						case 25:
							result = (byte)(0) != 0;
							break;
						case 10:
							num = ((!<>7__wrap6.MoveNext()) ? 3 : 33);
							continue;
						case 26:
							<_>5__3 = HashSetPool<int>.Get(out <cards>5__4);
							<>1__state = -3;
							if (<board>5__2.AssistCards != null)
							{
								num = 27;
								continue;
							}
							goto IL_00fe;
						default:
							num = <>1__state switch
							{
								0 => 11, 
								2 => 28, 
								1 => 31, 
								_ => 25, 
							};
							continue;
						case 2:
							<>7__wrap6 = effects.GetEnumerator();
							<>1__state = ExprUtility.Multiply((1374690939), (448232040));
							goto IL_0407;
						case 27:
							<>7__wrap4 = <board>5__2.AssistCards.GetEnumerator();
							<>1__state = -4;
							goto IL_0263;
						case 23:
							current5 = <>7__wrap4.Current;
							if (!((HashSet<int>)(<cards>5__4)).Contains((current5.id)))
							{
								num = 19;
								continue;
							}
							goto IL_068c;
						case 29:
							if (current5.CardEffects.Count != 0)
							{
								num = 13;
								continue;
							}
							goto IL_068c;
						case 19:
							if (FilterAssist((Item_AssistCardData)(current5), ref <>8__1))
							{
								num = 9;
								continue;
							}
							goto IL_068c;
						case 4:
							current4 = <>7__wrap6.Current;
							if (FilterEffect((CultivationEffectData)(current4), ref <>8__1))
							{
								num = 16;
								continue;
							}
							goto IL_0407;
						case 18:
							current2 = <>7__wrap4.Current;
							((HashSet<int>)(<cards>5__4)).Add((current2.id));
							if (FilterAssist((Item_AssistCardData)(current2), ref <>8__1))
							{
								num = 0;
								continue;
							}
							goto IL_0263;
						case 6:
							num = ((!<>7__wrap4.MoveNext()) ? 5 : 23);
							continue;
						case 31:
							<>1__state = -6;
							goto IL_03d7;
						case 22:
							<>2__current = current3;
							<>1__state = 1;
							result = (byte)(1) != 0;
							break;
						case 28:
							<>1__state = ExprUtility.Multiply((1374690939), (448232040));
							goto IL_0407;
						case 5:
							((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally5();
							<>7__wrap4 = default;
							goto IL_038d;
						case 3:
							((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally4();
							<>7__wrap6 = default;
							goto IL_0213;
						case 13:
							effects = current5.CardEffects[0].Effects;
							if (effects != null)
							{
								num = 2;
								continue;
							}
							goto IL_068c;
						case 11:
							<>1__state = -1;
							<>8__1.assistFilter = assistFilter;
							<>8__1.mustBeCertainProbability = mustBeCertainProbability;
							<>8__1.effectFilter = effectFilter;
							<board>5__2 = ((CultivationScriptComponent)(self)).GetDungeonBoard();
							num = ((<board>5__2 == null) ? 1 : 26);
							continue;
						case 16:
							<>2__current = current4;
							<>1__state = 2;
							result = (byte)(1) != 0;
							break;
						case 15:
							<>7__wrap6 = current.Effects.GetEnumerator();
							<>1__state = -6;
							goto IL_03d7;
						case 33:
							current3 = <>7__wrap6.Current;
							if (FilterEffect((CultivationEffectData)(current3), ref <>8__1))
							{
								num = 22;
								continue;
							}
							goto IL_03d7;
						case 21:
							<>7__wrap4 = <board>5__2.SkillAssistCards.GetEnumerator();
							<>1__state = 0x78B8FD02 ^ -2025389317;
							goto IL_068c;
						case 7:
							<>7__wrap5 = current2.CardEffects.GetEnumerator();
							<>1__state = ExprUtility.Xor((256574580), (-256574577));
							goto IL_0213;
						case 12:
							num = ((!<>7__wrap6.MoveNext()) ? 17 : 4);
							continue;
						case 1:
							result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							break;
						case 34:
							current = <>7__wrap5.Current;
							if (current.Effects != null)
							{
								num = 15;
								continue;
							}
							goto IL_0213;
						case 32:
							{
								result = (byte)(0) != 0;
								((CultivationScriptComponentSystem.<GetActiveAssistCardEffects>d__5)(this)).<>m__Finally1();
								break;
							}
							IL_068c:
							num = 6;
							continue;
							IL_0213:
							num = 20;
							continue;
							IL_03d7:
							num = 10;
							continue;
							IL_0263:
							num = 35;
							continue;
							IL_038d:
							num = 32;
							continue;
							IL_00fe:
							num = 24;
							continue;
							IL_0407:
							num = 12;
							continue;
						}
						break;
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
				return result;
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<_>5__3/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap4/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally3()
			{
				<>1__state = -4;
				((IDisposable)<>7__wrap5/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally4()
			{
				<>1__state = 0xF4B0474 ^ -256574577;
				((IDisposable)<>7__wrap6/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally5()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap4/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally6()
			{
				<>1__state = 0x78B8FD02 ^ -2025389317;
				((IDisposable)<>7__wrap6/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationEffectData> IEnumerable<CultivationEffectData>.GetEnumerator()
			{
				<GetActiveAssistCardEffects>d__5 obj = default;
								goto __obf_state_73_default;
				__obf_state_73_2:
					<>1__state = 0;
					obj = this;
					goto IL_0073;
				__obf_state_73_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_73_2;
					}
					goto IL_0037;
				__obf_state_73_default:
					if (<>1__state == -2)
					{
						goto __obf_state_73_1;
					}
					goto IL_0037;
				__obf_state_73_0:
					obj = new <GetActiveAssistCardEffects>d__5(0);
					goto IL_0073;
				__obf_state_73_3:
					{
						obj.self = <>3__self;
						obj.mustBeCertainProbability = <>3__mustBeCertainProbability;
						obj.effectFilter = <>3__effectFilter;
						obj.assistFilter = <>3__assistFilter;
						return obj;
					}
				IL_0073:
					goto __obf_state_73_3;
				IL_0037:
					goto __obf_state_73_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationEffectData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetCharacters>d__25 : IEnumerable<CultivationCharacterData>, IEnumerable, IEnumerator<CultivationCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterData <>2__current;

			private int <>l__initialThreadId;

			private CultivationScriptComponent self;

			public CultivationScriptComponent <>3__self;

			private Func<CultivationCharacterData, bool> predicate;

			public Func<CultivationCharacterData, bool> <>3__predicate;

			private List<CultivationCharacterData>.Enumerator <>7__wrap1;

			CultivationCharacterData IEnumerator<CultivationCharacterData>.Current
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
			public <GetCharacters>d__25(int <>1__state)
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
						goto IL_0051;
					case 0:
						{
							if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								goto IL_0051;
							}
							return;
						}
						IL_0051:
						try
						{
							return;
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationScriptComponentSystem.<GetCharacters>d__25)(this)).<>m__Finally1();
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
					int num2 = default;
					CultivationCharacterData current = default;
					List<CultivationCharacterData> characters = default;
					while (true)
					{
						switch (num)
						{
						case 11:
							<>1__state = -3;
							goto IL_00f6;
						case 0:
							Log.LogInfo((string)("[Cultivation] 角色列表为空"));
							return (byte)(0) != 0;
						case 8:
							num = (<>7__wrap1.MoveNext() ? 2 : 9);
							break;
						case 6:
							num = ((num2 == (1)) ? 11 : 10);
							break;
						case 2:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 4;
								break;
							}
							goto IL_00ac;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 7 : 6);
							break;
						case 4:
							if (predicate(current))
							{
								goto IL_00ac;
							}
							goto IL_00f6;
						case 1:
							<>2__current = current;
							<>1__state = 1;
							return (byte)(1) != 0;
						case 7:
							<>1__state = -1;
							characters = self.Characters;
							num = ((characters == null) ? 0 : 3);
							break;
						case 10:
							return (byte)(0) != 0;
						case 3:
							<>7__wrap1 = characters.GetEnumerator();
							<>1__state = -3;
							goto IL_00f6;
						case 9:
							{
								((CultivationScriptComponentSystem.<GetCharacters>d__25)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_00f6:
							num = 8;
							break;
							IL_00ac:
							num = 1;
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
			IEnumerator<CultivationCharacterData> IEnumerable<CultivationCharacterData>.GetEnumerator()
			{
				<GetCharacters>d__25 obj = default;
								goto __obf_state_74_default;
				__obf_state_74_0:
					obj = new <GetCharacters>d__25(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0032;
				__obf_state_74_3:
					<>1__state = 0;
					obj = this;
					goto IL_0032;
				__obf_state_74_default:
					if (<>1__state == -2)
					{
						goto __obf_state_74_1;
					}
					goto IL_002a;
				__obf_state_74_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_74_3;
					}
					goto IL_002a;
				__obf_state_74_4:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0032:
					goto __obf_state_74_4;
				IL_002a:
					goto __obf_state_74_0;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterData>)(this)).GetEnumerator();
			}
		}

		internal static void SyncFromCultivateInfoBoard(this CultivationScriptComponent self, ZoneCultivateInfoBoardResp info, int difficulty)
		{
			int num = 1;
			object obj4 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData = default;
			ZoneCultivateInfoBoardAssistCardInfo current = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 2:
					if (obj4 != null)
					{
						num = 0;
						continue;
					}
					break;
				default:
					cultivationDungeonBoardData = new CultivationDungeonBoardData
					{
						AssistCards = new List<Item_AssistCardData>(),
						SkillAssistCards = new List<Item_AssistCardData>(),
						MemoryCards = new List<MemoryCardBriefData>(),
						ChessCards = new List<ReflectionBagCardData>(),
						Difficulty = difficulty
					};
					if (info != null)
					{
						num = 3;
						continue;
					}
					obj3 = null;
					goto IL_0095;
				case 3:
					obj3 = ((ZoneCultivateInfoBoardResp)(info)).AssistCardList;
					goto IL_0095;
				case 0:
					{
						using (IEnumerator<ZoneCultivateInfoBoardAssistCardInfo> enumerator = ((ZoneCultivateInfoBoardResp)(info)).AssistCardList.GetEnumerator())
						{
							while (true)
							{
								IL_01cd:
								num = 7;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 7:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c0;
										}
										num = 2;
										continue;
									case 4:
										if (((ZoneCultivateInfoBoardAssistCardInfo)(current)).CardOrigin == ExprUtility.Xor((-2097817526), (-2097817525)))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										cultivationDungeonBoardData.SkillAssistCards.Add(CultivationScriptComponentSystem.ToAssistCardData((ZoneCultivateInfoBoardAssistCardInfo)(current)));
										break;
									case 1:
										if (((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(current)).CardInfo)).Id != 0)
										{
											num = 6;
											continue;
										}
										break;
									case 6:
										num = ((((ZoneCultivateInfoBoardAssistCardInfo)(current)).CardOrigin == 2) ? 8 : 4);
										continue;
									case 3:
										if (obj2 != null)
										{
											num = 1;
											continue;
										}
										break;
									case 8:
										cultivationDungeonBoardData.AssistCards.Add(CultivationScriptComponentSystem.ToAssistCardData((ZoneCultivateInfoBoardAssistCardInfo)(current)));
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 5;
											continue;
										}
										obj = null;
										goto IL_020d;
									case 5:
										{
											obj = ((ZoneCultivateInfoBoardAssistCardInfo)(current)).CardInfo;
											goto IL_020d;
										}
										IL_020d:
										obj2 = obj;
										num = 3;
										continue;
									}
									goto IL_01cd;
									continue;
									end_IL_00c0:
									break;
								}
								break;
							}
						}
						break;
					}
					IL_0095:
					obj4 = obj3;
					num = 2;
					continue;
				}
				break;
			}
			if (info != null)
			{
				num = 0;
				goto IL_0234;
			}
			object obj5 = null;
			goto IL_0279;
			IL_0234:
			object obj6 = default;
			ZoneMemoryCardBriefInfo current2 = default;
			object obj8 = default;
			ZoneCultivateInfoBoardChessCardInfo current3 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData11 = default;
			ReflectionBagData reflectionBagData17 = default;
			ReflectionBagData reflectionBagData18 = default;
			object bagName = default;
			ReflectionBagData reflectionBagData19 = default;
			ReflectionBagData reflectionBagData20 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData12 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData14 = default;
			ReflectionBagData reflectionBagData22 = default;
			ReflectionBagData reflectionBagData24 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData4 = default;
			ReflectionBagData reflectionBagData6 = default;
			ReflectionBagData reflectionBagData5 = default;
			ZoneChessBagBagInfo zoneChessBagBagInfo2 = default;
			object obj11 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData3 = default;
			ReflectionBagData reflectionBagData2 = default;
			ReflectionBagData reflectionBagData4 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData9 = default;
			ReflectionBagData reflectionBagData15 = default;
			ReflectionBagData reflectionBagData14 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData15 = default;
			ReflectionBagData reflectionBagData26 = default;
			ReflectionBagData reflectionBagData25 = default;
			ZoneChessBagBagInfo zoneChessBagBagInfo4 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData20 = default;
			ReflectionBagData reflectionBagData34 = default;
			ReflectionBagData reflectionBagData33 = default;
			object obj13 = default;
			CultivationDungeonBoardData cultivationDungeonBoardData5 = default;
			ReflectionBagData reflectionBagData9 = default;
			ReflectionBagData reflectionBagData7 = default;
			int bagID = default;
			CultivationDungeonBoardData cultivationDungeonBoardData17 = default;
			ReflectionBagData reflectionBagData28 = default;
			ReflectionBagData reflectionBagData29 = default;
			int isPrivilegeBag = default;
			while (true)
			{
				object obj7;
				switch (num)
				{
				case 1:
					if (obj6 != null)
					{
						goto IL_0270;
					}
					goto IL_034d;
				case 2:
					{
						using (IEnumerator<ZoneMemoryCardBriefInfo> enumerator2 = ((ZoneCultivateInfoBoardResp)(info)).MatchRecordList.GetEnumerator())
						{
							while (true)
							{
								IL_02e1:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										cultivationDungeonBoardData.MemoryCards.Add(ServerDataConverter.GetMemoryCardBriefData((ZoneMemoryCardBriefInfo)(current2)));
										break;
									case 0:
										if (!enumerator2.MoveNext())
										{
											goto end_IL_029e;
										}
										num = 1;
										continue;
									default:
										current2 = enumerator2.Current;
										if (current2 != null)
										{
											num = 2;
											continue;
										}
										break;
									}
									goto IL_02e1;
									continue;
									end_IL_029e:
									break;
								}
								break;
							}
						}
						goto IL_034d;
					}
					IL_034d:
					if (info != null)
					{
						num = 0;
						goto IL_031a;
					}
					obj7 = null;
					goto IL_035f;
					IL_031a:
					while (true)
					{
						object obj9;
						switch (num)
						{
						case 1:
							if (obj8 != null)
							{
								goto IL_0338;
							}
							goto IL_0555;
						case 2:
							{
								using (IEnumerator<ZoneCultivateInfoBoardChessCardInfo> enumerator3 = ((ZoneCultivateInfoBoardResp)(info)).ChessCardList.GetEnumerator())
								{
									while (true)
									{
										IL_03b3:
										num = 2;
										while (true)
										{
											switch (num)
											{
											default:
												current3 = enumerator3.Current;
												if (current3 != null)
												{
													num = 1;
													continue;
												}
												break;
											case 0:
											{
												ReflectionBagCardData reflectionBagCardData = new ReflectionBagCardData
												{
													ChessID = ((ZoneCultivateInfoBoardChessCardInfo)(current3)).CardId,
													Level = ((ZoneCultivateInfoBoardChessCardInfo)(current3)).Level
												};
												CultivationScriptComponentSystem.FillChessCardConfig((ReflectionBagCardData)(reflectionBagCardData));
												cultivationDungeonBoardData.ChessCards.Add(reflectionBagCardData);
												break;
											}
											case 2:
												if (enumerator3.MoveNext())
												{
													num = 3;
													continue;
												}
												goto end_IL_0388;
											case 1:
												if (((ZoneCultivateInfoBoardChessCardInfo)(current3)).CardId != 0)
												{
													num = 0;
													continue;
												}
												break;
											}
											goto IL_03b3;
											continue;
											end_IL_0388:
											break;
										}
										break;
									}
								}
								goto IL_0555;
							}
							IL_0555:
							if (info == null)
							{
								obj9 = null;
								goto IL_06be;
							}
							num = 2;
							goto IL_0461;
							IL_0461:
							while (true)
							{
								CultivationDungeonBoardData cultivationDungeonBoardData21;
								ReflectionBagData reflectionBagData35;
								ReflectionBagData reflectionBagData36;
								int num3;
								CultivationDungeonBoardData cultivationDungeonBoardData18;
								ReflectionBagData reflectionBagData30;
								ReflectionBagData reflectionBagData31;
								object obj12;
								CultivationDungeonBoardData cultivationDungeonBoardData7;
								ReflectionBagData reflectionBagData11;
								ReflectionBagData reflectionBagData12;
								object obj10;
								CultivationDungeonBoardData cultivationDungeonBoardData6;
								ReflectionBagData reflectionBagData10;
								ReflectionBagData reflectionBagData8;
								int num2;
								switch (num)
								{
								case 4:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData10 = cultivationDungeonBoardData11;
									ReflectionBagData reflectionBagData16 = reflectionBagData17;
									reflectionBagData18.BagName = (string)bagName;
									if (info == null)
									{
										reflectionBagData19 = reflectionBagData16;
										reflectionBagData20 = reflectionBagData16;
										cultivationDungeonBoardData12 = cultivationDungeonBoardData10;
										num = 1;
									}
									else
									{
										reflectionBagData19 = reflectionBagData16;
										reflectionBagData20 = reflectionBagData16;
										cultivationDungeonBoardData12 = cultivationDungeonBoardData10;
										num = 13;
									}
									continue;
								}
								case 13:
									cultivationDungeonBoardData21 = cultivationDungeonBoardData12;
									reflectionBagData35 = reflectionBagData20;
									reflectionBagData36 = reflectionBagData19;
									num3 = (((ZoneCultivateInfoBoardResp)(info)).IsPrivilegeChessBag ? 1 : 0);
									goto IL_0788;
								case 15:
									cultivationDungeonBoardData18 = cultivationDungeonBoardData14;
									reflectionBagData30 = reflectionBagData22;
									reflectionBagData31 = reflectionBagData24;
									obj12 = null;
									goto IL_07e8;
								case 0:
									cultivationDungeonBoardData7 = cultivationDungeonBoardData4;
									reflectionBagData11 = reflectionBagData6;
									reflectionBagData12 = reflectionBagData5;
									obj10 = ((ZoneChessBagBagInfo)(zoneChessBagBagInfo2)).Name;
									goto IL_0750;
								case 11:
									if (obj11 != null)
									{
										num = 9;
										continue;
									}
									goto IL_089b;
								case 18:
									cultivationDungeonBoardData7 = cultivationDungeonBoardData3;
									reflectionBagData11 = reflectionBagData2;
									reflectionBagData12 = reflectionBagData4;
									obj10 = null;
									goto IL_0750;
								case 3:
									cultivationDungeonBoardData6 = cultivationDungeonBoardData9;
									reflectionBagData10 = reflectionBagData15;
									reflectionBagData8 = reflectionBagData14;
									num2 = ExprUtility.Multiply((-1691519837), (0));
									goto IL_06f0;
								case 1:
									cultivationDungeonBoardData21 = cultivationDungeonBoardData12;
									reflectionBagData35 = reflectionBagData20;
									reflectionBagData36 = reflectionBagData19;
									num3 = 0;
									goto IL_0788;
								case 12:
									cultivationDungeonBoardData18 = cultivationDungeonBoardData15;
									reflectionBagData30 = reflectionBagData26;
									reflectionBagData31 = reflectionBagData25;
									obj12 = ((ZoneChessBagBagInfo)(zoneChessBagBagInfo4)).ChessList;
									goto IL_07e8;
								case 17:
									cultivationDungeonBoardData18 = cultivationDungeonBoardData15;
									reflectionBagData30 = reflectionBagData26;
									reflectionBagData31 = reflectionBagData25;
									obj12 = null;
									goto IL_07e8;
								case 14:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData22 = cultivationDungeonBoardData20;
									ReflectionBagData chessBagData = reflectionBagData34;
									reflectionBagData33.ChessInfoList = ServerDataConverter.GetReflectionBagChessListDataList((RepeatedField<ZoneChessBagChessInfo>)(obj13), (((TbChessBagConf)(((Tables)(CfgManager.tables)).TbChessBagConf)).DataList.Count));
									cultivationDungeonBoardData22.ChessBagData = chessBagData;
									if (cultivationDungeonBoardData.ChessBagData.ChessInfoList != null)
									{
										num = 7;
										continue;
									}
									goto IL_089b;
								}
								case 5:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData19 = cultivationDungeonBoardData5;
									ReflectionBagData reflectionBagData32 = reflectionBagData9;
									reflectionBagData7.BagID = bagID;
									reflectionBagData32.State = 0;
									if (info == null)
									{
										reflectionBagData4 = reflectionBagData32;
										reflectionBagData2 = reflectionBagData32;
										cultivationDungeonBoardData3 = cultivationDungeonBoardData19;
										num = 18;
									}
									else
									{
										reflectionBagData4 = reflectionBagData32;
										reflectionBagData2 = reflectionBagData32;
										cultivationDungeonBoardData3 = cultivationDungeonBoardData19;
										num = 16;
									}
									continue;
								}
								case 6:
									cultivationDungeonBoardData6 = cultivationDungeonBoardData9;
									reflectionBagData10 = reflectionBagData15;
									reflectionBagData8 = reflectionBagData14;
									num2 = ((ZoneCultivateInfoBoardResp)(info)).ChessBagId;
									goto IL_06f0;
								case 10:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData16 = cultivationDungeonBoardData17;
									ReflectionBagData reflectionBagData27 = reflectionBagData28;
									reflectionBagData29.IsPrivilegeBag = (byte)isPrivilegeBag != 0;
									if (info == null)
									{
										reflectionBagData24 = reflectionBagData27;
										reflectionBagData22 = reflectionBagData27;
										cultivationDungeonBoardData14 = cultivationDungeonBoardData16;
										num = 15;
									}
									else
									{
										reflectionBagData24 = reflectionBagData27;
										reflectionBagData22 = reflectionBagData27;
										cultivationDungeonBoardData14 = cultivationDungeonBoardData16;
										num = 19;
									}
									continue;
								}
								case 19:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData13 = cultivationDungeonBoardData14;
									ReflectionBagData reflectionBagData21 = reflectionBagData22;
									ReflectionBagData reflectionBagData23 = reflectionBagData24;
									ZoneChessBagBagInfo zoneChessBagBagInfo3 = ((ZoneCultivateInfoBoardResp)(info)).ChessBagInfo;
									if (zoneChessBagBagInfo3 == null)
									{
										zoneChessBagBagInfo4 = zoneChessBagBagInfo3;
										reflectionBagData25 = reflectionBagData23;
										reflectionBagData26 = reflectionBagData21;
										cultivationDungeonBoardData15 = cultivationDungeonBoardData13;
										num = 17;
									}
									else
									{
										zoneChessBagBagInfo4 = zoneChessBagBagInfo3;
										reflectionBagData25 = reflectionBagData23;
										reflectionBagData26 = reflectionBagData21;
										cultivationDungeonBoardData15 = cultivationDungeonBoardData13;
										num = 12;
									}
									continue;
								}
								case 9:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData8 = cultivationDungeonBoardData;
									ReflectionBagData reflectionBagData13 = new ReflectionBagData();
									if (info == null)
									{
										reflectionBagData14 = reflectionBagData13;
										reflectionBagData15 = reflectionBagData13;
										cultivationDungeonBoardData9 = cultivationDungeonBoardData8;
										num = 3;
									}
									else
									{
										reflectionBagData14 = reflectionBagData13;
										reflectionBagData15 = reflectionBagData13;
										cultivationDungeonBoardData9 = cultivationDungeonBoardData8;
										num = 6;
									}
									continue;
								}
								case 8:
									cultivationDungeonBoardData7 = cultivationDungeonBoardData4;
									reflectionBagData11 = reflectionBagData6;
									reflectionBagData12 = reflectionBagData5;
									obj10 = null;
									goto IL_0750;
								case 16:
								{
									CultivationDungeonBoardData cultivationDungeonBoardData2 = cultivationDungeonBoardData3;
									ReflectionBagData reflectionBagData = reflectionBagData2;
									ReflectionBagData reflectionBagData3 = reflectionBagData4;
									ZoneChessBagBagInfo zoneChessBagBagInfo = ((ZoneCultivateInfoBoardResp)(info)).ChessBagInfo;
									if (zoneChessBagBagInfo == null)
									{
										zoneChessBagBagInfo2 = zoneChessBagBagInfo;
										reflectionBagData5 = reflectionBagData3;
										reflectionBagData6 = reflectionBagData;
										cultivationDungeonBoardData4 = cultivationDungeonBoardData2;
										num = 8;
									}
									else
									{
										zoneChessBagBagInfo2 = zoneChessBagBagInfo;
										reflectionBagData5 = reflectionBagData3;
										reflectionBagData6 = reflectionBagData;
										cultivationDungeonBoardData4 = cultivationDungeonBoardData2;
										num = 0;
									}
									continue;
								}
								case 7:
									{
										List<ReflectionBagCardData>.Enumerator enumerator4 = cultivationDungeonBoardData.ChessBagData.ChessInfoList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0828:
												num = 1;
												while (true)
												{
													switch (num)
													{
													case 1:
														if (!enumerator4.MoveNext())
														{
															goto end_IL_0817;
														}
														num = 0;
														continue;
													}
													CultivationScriptComponentSystem.FillChessCardConfig((ReflectionBagCardData)(enumerator4.Current));
													goto IL_0828;
													continue;
													end_IL_0817:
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
												((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
												break;
											}
										}
										goto IL_089b;
									}
									IL_06f0:
									bagID = num2;
									reflectionBagData7 = reflectionBagData8;
									reflectionBagData9 = reflectionBagData10;
									cultivationDungeonBoardData5 = cultivationDungeonBoardData6;
									num = 5;
									continue;
									IL_089b:
									switch (0)
									{
									}
									self.DungeonBoard = cultivationDungeonBoardData;
									return;
									IL_0750:
									bagName = obj10;
									reflectionBagData18 = reflectionBagData12;
									reflectionBagData17 = reflectionBagData11;
									cultivationDungeonBoardData11 = cultivationDungeonBoardData7;
									num = 4;
									continue;
									IL_07e8:
									obj13 = obj12;
									reflectionBagData33 = reflectionBagData31;
									reflectionBagData34 = reflectionBagData30;
									cultivationDungeonBoardData20 = cultivationDungeonBoardData18;
									num = 14;
									continue;
									IL_0788:
									isPrivilegeBag = num3;
									reflectionBagData29 = reflectionBagData36;
									reflectionBagData28 = reflectionBagData35;
									cultivationDungeonBoardData17 = cultivationDungeonBoardData21;
									num = 10;
									continue;
								}
								break;
							}
							obj9 = ((ZoneCultivateInfoBoardResp)(info)).ChessBagInfo;
							goto IL_06be;
							IL_06be:
							obj11 = obj9;
							num = 11;
							goto IL_0461;
						}
						break;
						IL_0338:
						num = 2;
					}
					obj7 = ((ZoneCultivateInfoBoardResp)(info)).ChessCardList;
					goto IL_035f;
					IL_035f:
					obj8 = obj7;
					num = 1;
					goto IL_031a;
				}
				break;
				IL_0270:
				num = 2;
			}
			obj5 = ((ZoneCultivateInfoBoardResp)(info)).MatchRecordList;
			goto IL_0279;
			IL_0279:
			obj6 = obj5;
			num = 1;
			goto IL_0234;
		}

		private static void FillChessCardConfig(ReflectionBagCardData card)
		{
			if (card == null)
			{
				return;
			}
			int num = 0;
			cfg.Board.CChess cChess = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					Log.LogError((string)("[Cultivation][InfoBoard] 找不到心得卡配置 ChessID:{0}"), (card.ChessID));
					return;
				case 1:
					cChess = ItemHelper.GetChessCfgByItemID((card.ChessID));
					num = ((cChess != null) ? 2 : 3);
					continue;
				case 2:
					((ReflectionBagCardData)(card)).SetData((cfg.Board.CChess)(cChess));
					return;
				}
				if (card.ChessID > 0)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private static Item_AssistCardData ToAssistCardData(ZoneCultivateInfoBoardAssistCardInfo info)
		{
			int num = 5;
			CAssistConf cAssistConf2 = default;
			List<CAssistStarCfg> list = default;
			<>c__DisplayClass2_0 obj = default;
			Tables tables = default;
			CAssistStarCfg cAssistStarCfg = default;
			object obj3 = default;
			Item_AssistCardData item_AssistCardData7 = default;
			Item_AssistCardData item_AssistCardData5 = default;
			TbAssistConf tbAssistConf = default;
			Item_AssistCardData item_AssistCardData2 = default;
			Item_AssistCardData item_AssistCardData3 = default;
			int equipCostEnergy = default;
			while (true)
			{
				object obj2;
				Item_AssistCardData item_AssistCardData4;
				Item_AssistCardData item_AssistCardData6;
				int num2;
				switch (num)
				{
				case 4:
				{
					List<CAssistStarCfg> list2 = ((CAssistConf)(cAssistConf2)).AssistStarList;
					if (list2 == null)
					{
						list = list2;
						num = 6;
					}
					else
					{
						list = list2;
						num = 7;
					}
					break;
				}
				case 6:
					obj2 = null;
					goto IL_023c;
				case 7:
					obj2 = list.Find(obj.<ToAssistCardData>b__0);
					goto IL_023c;
				case 10:
					obj2 = null;
					goto IL_023c;
				case 12:
				{
					Tables tables2 = CfgManager.tables;
					if (tables2 == null)
					{
						tables = tables2;
						num = 10;
					}
					else
					{
						tables = tables2;
						num = 0;
					}
					break;
				}
				case 8:
				{
					cAssistStarCfg = (CAssistStarCfg)obj3;
					Item_AssistCardData item_AssistCardData8 = new Item_AssistCardData
					{
						id = ((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(obj.info)).CardInfo)).Id,
						level = ((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(obj.info)).CardInfo)).Level,
						exp = ((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(obj.info)).CardInfo)).Exp,
						star = ((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(obj.info)).CardInfo)).Star
					};
					if (cAssistStarCfg == null)
					{
						item_AssistCardData7 = item_AssistCardData8;
						item_AssistCardData5 = item_AssistCardData8;
						num = 2;
					}
					else
					{
						item_AssistCardData7 = item_AssistCardData8;
						item_AssistCardData5 = item_AssistCardData8;
						num = 9;
					}
					break;
				}
				default:
					obj = new <>c__DisplayClass2_0();
					obj.info = info;
					if (obj.info == null)
					{
						return null;
					}
					num = 12;
					break;
				case 1:
					obj2 = null;
					goto IL_023c;
				case 11:
					obj2 = null;
					goto IL_023c;
				case 9:
					item_AssistCardData4 = item_AssistCardData5;
					item_AssistCardData6 = item_AssistCardData7;
					num2 = ((CAssistStarCfg)(cAssistStarCfg)).EquipCostEnergy;
					goto IL_0267;
				case 0:
				{
					TbAssistConf tbAssistConf2 = ((Tables)(tables)).TbAssistConf;
					if (tbAssistConf2 == null)
					{
						tbAssistConf = tbAssistConf2;
						num = 1;
					}
					else
					{
						tbAssistConf = tbAssistConf2;
						num = 3;
					}
					break;
				}
				case 2:
					item_AssistCardData4 = item_AssistCardData5;
					item_AssistCardData6 = item_AssistCardData7;
					num2 = 0;
					goto IL_0267;
				case 3:
				{
					CAssistConf cAssistConf = ((TbAssistConf)(tbAssistConf)).GetOrDefault((((ZoneAssistCardCardInfo)(((ZoneCultivateInfoBoardAssistCardInfo)(obj.info)).CardInfo)).Id));
					if (cAssistConf == null)
					{
						cAssistConf2 = cAssistConf;
						num = 11;
					}
					else
					{
						cAssistConf2 = cAssistConf;
						num = 4;
					}
					break;
				}
				case 13:
					{
						Item_AssistCardData item_AssistCardData = item_AssistCardData2;
						item_AssistCardData3.EquipCostEnergy = equipCostEnergy;
						item_AssistCardData.isHave = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						item_AssistCardData.CardEffects = ServerDataConverter.ToList((IEnumerable<ZoneCultivateAssistEffectItemInfo>)(((ZoneCultivateInfoBoardAssistCardInfo)(obj.info)).EffectList), (Func<ZoneCultivateAssistEffectItemInfo, AssistCardEffectData>)(new Func<ZoneCultivateAssistEffectItemInfo, AssistCardEffectData>(ServerDataConverter.GetAssistCardEffectData)));
						return item_AssistCardData;
					}
					IL_023c:
					obj3 = obj2;
					num = 8;
					break;
					IL_0267:
					equipCostEnergy = num2;
					item_AssistCardData3 = item_AssistCardData6;
					item_AssistCardData2 = item_AssistCardData4;
					num = 13;
					break;
				}
			}
		}

		[AsyncStateMachine(typeof(<EnsureCultivateInfoBoard>d__3))]
		public unsafe static ETTask<bool> EnsureCultivateInfoBoard(this CultivationScriptComponent self)
		{
			<EnsureCultivateInfoBoard>d__3 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder<bool>.Create();
			obj.self = self;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Start(ref *(CultivationScriptComponentSystem.<EnsureCultivateInfoBoard>d__3*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder<bool>*)((nint)(&obj.<>t__builder)))->Task;
		}

		public static CultivationDungeonBoardData GetDungeonBoard(this CultivationScriptComponent self)
		{
			return self.DungeonBoard;
		}

		[IteratorStateMachine(typeof(<GetActiveAssistCardEffects>d__5))]
		public static IEnumerable<CultivationEffectData> GetActiveAssistCardEffects(this CultivationScriptComponent self, bool mustBeCertainProbability, Func<CultivationEffectData, bool> effectFilter, Func<Item_AssistCardData, bool> assistFilter = null)
		{
			return new <GetActiveAssistCardEffects>d__5(-2)
			{
				<>3__self = self,
				<>3__mustBeCertainProbability = mustBeCertainProbability,
				<>3__effectFilter = effectFilter,
				<>3__assistFilter = assistFilter
			};
		}

		public static CultivationEffectData GetActiveAssistCardEffect(this CultivationScriptComponent self, bool mustBeActive, Func<CultivationEffectData, bool> effectFilter, Func<Item_AssistCardData, bool> assistFilter = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationEffectData> enumerator = ((CultivationScriptComponent)(self)).GetActiveAssistCardEffects(((mustBeActive ? ((byte)1) : ((byte)0))) != 0, (Func<CultivationEffectData, bool>)(effectFilter), (Func<Item_AssistCardData, bool>)(assistFilter)).GetEnumerator())
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 1:
							if (!enumerator.MoveNext())
							{
								break;
							}
							num = 0;
							continue;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		public static LiveGuestAssistEffect GetLiveSupportAssistCardEffect(this CultivationScriptComponent self)
		{
			int num = 1;
			<>c__DisplayClass7_0 obj = default;
			CultivationEffectData cultivationEffectData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					CultivationEffectData cultivationEffectData2 = ((CultivationScriptComponent)(obj.self)).GetActiveAssistCardEffect((((byte)(1))) != 0, (Func<CultivationEffectData, bool>)(new Func<CultivationEffectData, bool>(obj.<GetLiveSupportAssistCardEffect>b__0)), (Func<Item_AssistCardData, bool>)(null));
					if (cultivationEffectData2 == null)
					{
						cultivationEffectData = cultivationEffectData2;
						num = 3;
					}
					else
					{
						cultivationEffectData = cultivationEffectData2;
						num = 2;
					}
					break;
				}
				case 3:
					return null;
				default:
					obj = new <>c__DisplayClass7_0();
					obj.self = self;
					if (((CultivationScheduleComponent)(((CultivationScriptComponent)(obj.self)).ScheduleComp())).GetLiveGuestCharacterIP() != cfg.ip_character.IPCharacterEnum.None)
					{
						num = 0;
						break;
					}
					return null;
				case 2:
					return ((CultivationEffectBase)(cultivationEffectData.Effect)).LiveGuestAssistEffect;
				}
			}
		}

		public static bool TryGetHealingMeetingEffect(this CultivationScriptComponent self, out int effectID, out HealingMeeting effect)
		{
			int num = 2;
			CultivationEffectData cultivationEffectData = default;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			int num3 = default;
			Func<CultivationEffectData, bool> func2 = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent;
				int num2;
				Func<CultivationEffectData, bool> func;
				switch (num)
				{
				case 0:
					cultivationEffectData = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetActiveAssistCardEffect((((byte)num3)) != 0, (Func<CultivationEffectData, bool>)(func2), (Func<Item_AssistCardData, bool>)(null));
					num = ((cultivationEffectData != null) ? 4 : 1);
					break;
				default:
					cultivationScriptComponent = self;
					num2 = 0;
					func = <>c.<>9__8_0;
					if (func == null)
					{
						func2 = func;
						num3 = num2;
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 3;
						break;
					}
					goto IL_00b3;
				case 3:
					cultivationScriptComponent = cultivationScriptComponent2;
					num2 = num3;
					func = (<>c.<>9__8_0 = (CultivationEffectData x) =>
					{
						int num4 = 1;
						CultivationEffectBase cultivationEffectBase = default;
						object obj = default;
						while (true)
						{
							object obj2;
							switch (num4)
							{
							case 3:
								obj2 = null;
								goto IL_0055;
							case 2:
								obj2 = ((CultivationEffectBase)(cultivationEffectBase)).HealingMeeting;
								goto IL_0055;
							default:
							{
								CultivationEffectBase effect2 = x.Effect;
								if (effect2 == null)
								{
									cultivationEffectBase = effect2;
									num4 = 3;
								}
								else
								{
									cultivationEffectBase = effect2;
									num4 = 2;
								}
								break;
							}
							case 0:
								{
									return obj != null;
								}
								IL_0055:
								obj = obj2;
								num4 = 0;
								break;
							}
						}
					});
					goto IL_00b3;
				case 1:
					effectID = 0;
					effect = null;
					return (byte)(0) != 0;
				case 4:
					{
						effect = ((CultivationEffectBase)(cultivationEffectData.Effect)).HealingMeeting;
						effectID = cultivationEffectData.ID;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00b3:
					func2 = func;
					num3 = num2;
					cultivationScriptComponent2 = cultivationScriptComponent;
					num = 0;
					break;
				}
			}
		}

		public static GainMercenaryBeforeStart GetGainMercenaryEffect(this CultivationScriptComponent self)
		{
			int num = 0;
			Func<CultivationEffectData, bool> func2 = default;
			int num3 = default;
			CultivationScriptComponent cultivationScriptComponent2 = default;
			CultivationEffectData cultivationEffectData = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent;
				int num2;
				Func<CultivationEffectData, bool> func;
				switch (num)
				{
				default:
					cultivationScriptComponent = self;
					num2 = 1;
					func = <>c.<>9__9_0;
					if (func == null)
					{
						func2 = func;
						num3 = num2;
						cultivationScriptComponent2 = cultivationScriptComponent;
						num = 4;
						break;
					}
					goto IL_007f;
				case 3:
					return null;
				case 1:
				{
					CultivationEffectData cultivationEffectData2 = ((CultivationScriptComponent)(cultivationScriptComponent2)).GetActiveAssistCardEffect((((byte)num3)) != 0, (Func<CultivationEffectData, bool>)(func2), (Func<Item_AssistCardData, bool>)(null));
					if (cultivationEffectData2 == null)
					{
						cultivationEffectData = cultivationEffectData2;
						num = 3;
					}
					else
					{
						cultivationEffectData = cultivationEffectData2;
						num = 2;
					}
					break;
				}
				case 4:
					cultivationScriptComponent = cultivationScriptComponent2;
					num2 = num3;
					func = (<>c.<>9__9_0 = (CultivationEffectData x) => ((CultivationEffectBase)(x.Effect)).GainMercenaryBeforeStart != null);
					goto IL_007f;
				case 2:
					{
						return ((CultivationEffectBase)(cultivationEffectData.Effect)).GainMercenaryBeforeStart;
					}
					IL_007f:
					func2 = func;
					num3 = num2;
					cultivationScriptComponent2 = cultivationScriptComponent;
					num = 1;
					break;
				}
			}
		}

		internal static void RebuildCharacters(this CultivationScriptComponent self)
		{
			int num = 3;
			Comparison<CultivationCharacterData> comparison2 = default;
			List<CultivationCharacterData> list2 = default;
			int num2 = default;
			while (true)
			{
				List<CultivationCharacterData> list;
				Comparison<CultivationCharacterData> comparison;
				switch (num)
				{
				default:
					list = self.Characters;
					comparison = <>c.<>9__10_0;
					if (comparison == null)
					{
						comparison2 = comparison;
						list2 = list;
						num = 1;
						continue;
					}
					break;
				case 2:
					list2.Sort(Comparer<CultivationCharacterData>.Create(comparison2));
					self.CharacterIPIndexMap = new Dictionary<int, int>();
					self.CharacterPositionIndexMap = new Dictionary<int, int>();
					self.CharacterStoryIDIndexMap = new Dictionary<int, int>();
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0022;
				case 4:
					if (num2 >= self.Characters.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
				{
					CultivationCharacterData cultivationCharacterData = self.Characters[num2];
					self.CharacterIPIndexMap[(int)cultivationCharacterData.IP] = num2;
					self.CharacterPositionIndexMap[cultivationCharacterData.Position] = num2;
					self.CharacterStoryIDIndexMap[cultivationCharacterData.StoryCharacterID] = num2;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0022;
				}
				case 1:
					{
						list = list2;
						comparison = (<>c.<>9__10_0 = (CultivationCharacterData lhs, CultivationCharacterData rhs) => lhs.Position.CompareTo(rhs.Position));
						break;
					}
					IL_0022:
					num = 4;
					continue;
				}
				comparison2 = comparison;
				list2 = list;
				num = 2;
			}
		}

		public static CultivationCharacterData GetCharacterByIP(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			Dictionary<int, int> characterIPIndexMap = default;
			int value = default;
						goto __obf_state_75_default;
			__obf_state_75_default:
				characterIPIndexMap = self.CharacterIPIndexMap;
				if (characterIPIndexMap != null)
				{
					goto __obf_state_75_0;
				}
				goto IL_002a;
			__obf_state_75_0:
				if (!characterIPIndexMap.TryGetValue((int)characterIP, out value))
				{
					goto IL_002a;
				}
				goto __obf_state_75_1;
			__obf_state_75_1:
				{
					return CultivationScriptComponentSystem.GetCharacterByIndex((CultivationScriptComponent)(self), (value));
				}
			IL_002a:
				return null;


		}

		private static CultivationCharacterData GetCharacterByIndex(this CultivationScriptComponent self, int characterIndex)
		{
			int num = 1;
			List<CultivationCharacterData> characters = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (characterIndex >= characters.Count)
					{
						goto IL_0039;
					}
					num = 4;
					break;
				default:
					characters = self.Characters;
					num = ((characters != null) ? 3 : 0);
					break;
				case 0:
					Log.LogInfo((string)("[Cultivation] 角色列表为空"));
					return null;
				case 3:
					if (characterIndex >= 0)
					{
						num = 2;
						break;
					}
					goto IL_0039;
				case 4:
					{
						return characters[characterIndex];
					}
					IL_0039:
					return null;
				}
			}
		}

		public static CultivationCharacterData GetScheduleWatchingCharacter(this CultivationScriptComponent self)
		{
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = ((CultivationScheduleComponent)(((CultivationScriptComponent)(self)).ScheduleComp())).GetScheduleWatchingCharacterIP();
			return ((CultivationScriptComponent)(self)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
		}

		public static CultivationCharacterData GetNightHealingCharacter(this CultivationScriptComponent self)
		{
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = ((CultivationScheduleComponent)(((CultivationScriptComponent)(self)).ScheduleComp())).GetNightHealingCharacterIP();
			return ((CultivationScriptComponent)(self)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
		}

		public static CultivationCharacterData GetCharacterByStoryID(this CultivationScriptComponent self, int storyCharacterID)
		{
			Dictionary<int, int> characterStoryIDIndexMap = default;
			int value = default;
						goto __obf_state_76_default;
			__obf_state_76_default:
				characterStoryIDIndexMap = self.CharacterStoryIDIndexMap;
				if (characterStoryIDIndexMap != null)
				{
					goto __obf_state_76_2;
				}
				goto IL_001a;
			__obf_state_76_2:
				if (characterStoryIDIndexMap.TryGetValue(storyCharacterID, out value))
				{
					goto __obf_state_76_0;
				}
				goto IL_001a;
			__obf_state_76_0:
				{
					return CultivationScriptComponentSystem.GetCharacterByIndex((CultivationScriptComponent)(self), (value));
				}
			IL_001a:
				return null;


		}

		public static CultivationCharacterData GetCharacterByPosition(this CultivationScriptComponent self, int characterPosition)
		{
			Dictionary<int, int> characterPositionIndexMap = default;
			int value = default;
						goto __obf_state_77_default;
			__obf_state_77_1:
				if (!characterPositionIndexMap.TryGetValue(characterPosition, out value))
				{
					goto IL_0033;
				}
				goto __obf_state_77_0;
			__obf_state_77_default:
				characterPositionIndexMap = self.CharacterPositionIndexMap;
				if (characterPositionIndexMap != null)
				{
					goto __obf_state_77_1;
				}
				goto IL_0033;
			__obf_state_77_0:
				{
					return CultivationScriptComponentSystem.GetCharacterByIndex((CultivationScriptComponent)(self), (value));
				}
			IL_0033:
				return null;


		}

		public static CultivationCharacterData GetCharacterByCondition(this CultivationScriptComponent self, Func<CultivationCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(predicate)).GetEnumerator())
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

		public static CultivationCharacterData GetEditingCharacter(this CultivationScriptComponent self)
		{
			int num = ((CultivationScheduleComponent)(((CultivationScriptComponent)(self)).ScheduleComp())).GetEditingCharacterPosition();
			return ((CultivationScriptComponent)(self)).GetCharacterByPosition((num));
		}

		public static CultivationCharacterData GetLiveHostCharacter(this CultivationScriptComponent self)
		{
			int num = 0;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 2:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__19_0 = (CultivationCharacterData x) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return ((CultivationCharacterData)(x)).GetLiveHostFlag();
							default:
								num2 = ((!((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2))) ? 2 : 1);
								break;
							case 2:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_0052;
				default:
					cultivationScriptComponent2 = self;
					func2 = <>c.<>9__19_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 2;
						break;
					}
					goto IL_0052;
				case 1:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(func));
					}
					IL_0052:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
					break;
				}
			}
		}

		public static CultivationCharacterData GetDateCharacter(this CultivationScriptComponent self)
		{
			int num = 2;
			Func<CultivationCharacterData, bool> func = default;
			CultivationScriptComponent cultivationScriptComponent = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				default:
					cultivationScriptComponent2 = self;
					func2 = <>c.<>9__20_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 1;
						break;
					}
					goto IL_0052;
				case 1:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__20_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(16)));
					goto IL_0052;
				case 0:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByCondition((Func<CultivationCharacterData, bool>)(func));
					}
					IL_0052:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
					break;
				}
			}
		}

		public static CultivationCharacterData GetNextCharacterByCondition(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum characterIP, Func<CultivationCharacterData, bool> predicate = null)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			List<CultivationCharacterData> characters = default;
			CultivationCharacterData cultivationCharacterData = default;
			Dictionary<int, int> characterIPIndexMap = default;
			int value = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (num2 < num3 + characters.Count - (1))
					{
						num = 4;
						break;
					}
					return null;
				case 6:
					if (!predicate(cultivationCharacterData))
					{
						num = 1;
						break;
					}
					goto IL_0034;
				case 2:
					if (characterIPIndexMap.TryGetValue((int)characterIP, out value))
					{
						num = 3;
						break;
					}
					goto IL_0072;
				default:
					characters = self.Characters;
					num = ((characters == null) ? 5 : 8);
					break;
				case 4:
					cultivationCharacterData = characters[num2 % characters.Count];
					if (predicate != null)
					{
						num = 6;
						break;
					}
					goto IL_0034;
				case 3:
					num3 = ExprUtility.Add((value), (1));
					num2 = num3;
					goto IL_0074;
				case 1:
					num2 += 1;
					goto IL_0074;
				case 5:
					Log.LogInfo((string)("[Cultivation] 角色列表为空"));
					return null;
				case 8:
					{
						characterIPIndexMap = self.CharacterIPIndexMap;
						if (characterIPIndexMap != null)
						{
							num = 2;
							break;
						}
						goto IL_0072;
					}
					IL_0072:
					return null;
					IL_0074:
					num = 7;
					break;
					IL_0034:
					return cultivationCharacterData;
				}
			}
		}

		public static CultivationCharacterData GetNextLiveCharacter(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			int num2 = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				int num3;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 2:
					cultivationScriptComponent2 = cultivationScriptComponent;
					num3 = num2;
					func2 = (<>c.<>9__22_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)(2)));
					goto IL_0055;
				default:
					cultivationScriptComponent2 = self;
					num3 = (int)characterIP;
					func2 = <>c.<>9__22_0;
					if (func2 == null)
					{
						func = func2;
						num2 = num3;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 2;
						break;
					}
					goto IL_0055;
				case 0:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetNextCharacterByCondition((cfg.ip_character.IPCharacterEnum)(num2), (Func<CultivationCharacterData, bool>)(func));
					}
					IL_0055:
					func = func2;
					num2 = num3;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
					break;
				}
			}
		}

		public static CultivationCharacterData GetNextUnconfirmedCharacter(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			int num2 = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				int num3;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 2:
					cultivationScriptComponent2 = cultivationScriptComponent;
					num3 = num2;
					func2 = (<>c.<>9__23_0 = (CultivationCharacterData x) => (x.IsScheduleConfirmed ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0055;
				default:
					cultivationScriptComponent2 = self;
					num3 = (int)characterIP;
					func2 = <>c.<>9__23_0;
					if (func2 == null)
					{
						func = func2;
						num2 = num3;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 2;
						break;
					}
					goto IL_0055;
				case 0:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetNextCharacterByCondition((cfg.ip_character.IPCharacterEnum)(num2), (Func<CultivationCharacterData, bool>)(func));
					}
					IL_0055:
					func = func2;
					num2 = num3;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
					break;
				}
			}
		}

		public static List<cfg.ip_character.IPCharacterEnum> GetCharacterIPList(this CultivationScriptComponent self)
		{
			switch (0)
			{
			default:
			{
				List<cfg.ip_character.IPCharacterEnum> list = new List<cfg.ip_character.IPCharacterEnum>();
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator();
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							return list;
						}
						break;
					}
					CultivationCharacterData current = enumerator.Current;
					list.Add(current.IP);
				}
			}
			}
		}

		[IteratorStateMachine(typeof(<GetCharacters>d__25))]
		public static IEnumerable<CultivationCharacterData> GetCharacters(this CultivationScriptComponent self, Func<CultivationCharacterData, bool> predicate = null)
		{
			return new <GetCharacters>d__25(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static void GetCharacters(this CultivationScriptComponent self, List<CultivationCharacterData> characters, Func<CultivationCharacterData, bool> predicate = null)
		{
			switch ((characters == null) ? 0 : 1)
			{
			default:
				Log.LogError((string)("[Cultivation] 待填充的角色列表为空"));
				break;
			case 1:
				characters.Clear();
				characters.AddRange(((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(predicate)));
				break;
			}
		}

		public static bool IsCharacterInteractable(this CultivationScriptComponent self, CultivationCharacterData character)
		{
			int num = ((character != null) ? 5 : 0);
			cfg.Cultivation.EActionStage eActionStage = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((CultivationCharacterData)(character)).IsInteractable();
				case 3:
					return ((CultivationCharacterData)(character)).IsVisible();
				case 1:
					num = ((eActionStage != (cfg.Cultivation.EActionStage)2) ? 2 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					eActionStage = CultivationUtil.GetActionStage((cfg.Cultivation.EScheduleStageType)((int)((CultivationComponent)(((CultivationScriptComponent)(self)).CultivationComp())).GetScheduleStage()));
					num = ((eActionStage == (cfg.Cultivation.EActionStage)ExprUtility.Xor((-2097817526), (-2097817525))) ? 4 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				}
			}
		}

		public static IEnumerable<CultivationCharacterData> GetInteractableCharacters(this CultivationScriptComponent self)
		{
			int num = 0;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 1:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__28_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsInteractable());
					goto IL_0052;
				default:
					cultivationScriptComponent2 = self;
					func2 = <>c.<>9__28_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 1;
						break;
					}
					goto IL_0052;
				case 2:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func));
					}
					IL_0052:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
					break;
				}
			}
		}

		public static IEnumerable<CultivationCharacterData> GetVisibleCharacters(this CultivationScriptComponent self)
		{
			int num = 0;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 2:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__29_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsVisible());
					goto IL_0052;
				default:
					cultivationScriptComponent2 = self;
					func2 = <>c.<>9__29_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 2;
						break;
					}
					goto IL_0052;
				case 1:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func));
					}
					IL_0052:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 1;
					break;
				}
			}
		}

		public static IEnumerable<CultivationCharacterData> GetDayCharacters(this CultivationScriptComponent self)
		{
			int num = 2;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 1:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__30_0 = (CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsDayAvailable());
					goto IL_0052;
				default:
					cultivationScriptComponent2 = self;
					func2 = <>c.<>9__30_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 1;
						break;
					}
					goto IL_0052;
				case 0:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func));
					}
					IL_0052:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 0;
					break;
				}
			}
		}

		public static IEnumerable<CultivationCharacterData> GetCanScheduleCharacters(this CultivationScriptComponent self)
		{
			int num = 1;
			CultivationScriptComponent cultivationScriptComponent = default;
			Func<CultivationCharacterData, bool> func = default;
			while (true)
			{
				CultivationScriptComponent cultivationScriptComponent2;
				Func<CultivationCharacterData, bool> func2;
				switch (num)
				{
				case 0:
					cultivationScriptComponent2 = cultivationScriptComponent;
					func2 = (<>c.<>9__31_0 = (CultivationCharacterData x) =>
					{
						int num2 = 0;
						while (true)
						{
							switch (num2)
							{
							case 1:
								return ((CultivationCharacterData)(x)).CanSelectSchedule();
							default:
								num2 = (((CultivationCharacterData)(x)).IsDayAvailable() ? 1 : 2);
								break;
							case 2:
								return (byte)(0) != 0;
							}
						}
					});
					goto IL_0052;
				default:
					cultivationScriptComponent2 = self;
					func2 = <>c.<>9__31_0;
					if (func2 == null)
					{
						func = func2;
						cultivationScriptComponent = cultivationScriptComponent2;
						num = 0;
						break;
					}
					goto IL_0052;
				case 2:
					{
						return ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacters((Func<CultivationCharacterData, bool>)(func));
					}
					IL_0052:
					func = func2;
					cultivationScriptComponent = cultivationScriptComponent2;
					num = 2;
					break;
				}
			}
		}

		public static IEnumerable<CultivationCharacterData> GetScheduledCharacters(this CultivationScriptComponent self, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			return ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)((Func<CultivationCharacterData, bool>)((CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType)))));
		}

		public static IEnumerable<CultivationCharacterData> GetMaxPressureCharacters(this CultivationScriptComponent self, bool scheduleIncluded)
		{
			return ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)((Func<CultivationCharacterData, bool>)((CultivationCharacterData x) => ((CultivationScriptComponent)(self)).IsPressureReachMax((CultivationCharacterData)(x), ((scheduleIncluded ? ((byte)1) : ((byte)0))) != 0, (((byte)(1))) != 0))));
		}

		public static int GetCharacterCount(this CultivationScriptComponent self, Func<CultivationCharacterData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(predicate)).GetEnumerator();
				while (true)
				{
					int num2 = 1;
					while (true)
					{
						switch (num2)
						{
						case 1:
							if (enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							return num;
						}
						break;
					}
					_ = enumerator.Current;
					num += ExprUtility.Xor((-2097817526), (-2097817525));
				}
			}
			}
		}

		public static bool IsPressureReachMax(this CultivationScriptComponent self, CultivationCharacterData character, bool scheduleInclude, bool strictMatch = true)
		{
			int num = ((character != null) ? 2 : 0);
			int num2 = default;
			CultivationScheduleComponent cultivationScheduleComponent = default;
						goto __obf_state_78_default;
			__obf_state_78_1:
				num2 = ExprUtility.Add((num2), (((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduledPressureChange((CultivationCharacterData)(character))));
				goto IL_0020;
			__obf_state_78_2:
				cultivationScheduleComponent = ((CultivationScriptComponent)(self)).ScheduleComp();
				num2 = 0;
				if (scheduleInclude)
				{
					goto __obf_state_78_1;
				}
				goto IL_0020;
			__obf_state_78_default:
				return (byte)(0) != 0;
			__obf_state_78_3:
				{
					return ((CultivationCharacterData)(character)).IsPressureReachMax((num2), ((strictMatch ? ((byte)1) : ((byte)0))) != 0);
				}
			IL_0020:
				goto __obf_state_78_3;


		}

		public unsafe static bool IsPressureReachMaxWhenSchedule(this CultivationScriptComponent self, CultivationCharacterData character, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 5;
			<>c__DisplayClass36_0 obj = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (scheduleType != (cfg.Cultivation.ECharacterScheduleType)8)
					{
						goto IL_00b8;
					}
					num = 3;
					break;
				case 8:
					num = ((scheduleType == (cfg.Cultivation.ECharacterScheduleType)(4)) ? 2 : 9);
					break;
				case 0:
					num = ((scheduleType == (cfg.Cultivation.ECharacterScheduleType)2) ? 4 : 8);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					obj.character = character;
					num = ((obj.character != null) ? 1 : 7);
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (GetSchedulePressure((cfg.Cultivation.ECharacterScheduleType)(2), ref *(CultivationScriptComponentSystem.<>c__DisplayClass36_0*)((UIntPtr)(&obj)))));
					goto IL_00b8;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num2 += GetSchedulePressure((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))), ref *(CultivationScriptComponentSystem.<>c__DisplayClass36_0*)((UIntPtr)(&obj)));
					goto IL_00b8;
				case 1:
					obj.scheduleComp = ((CultivationScriptComponent)(self)).ScheduleComp();
					num2 = 0;
					if (((CultivationCharacterData)(obj.character)).IsScheduledAny())
					{
						num = 0;
						break;
					}
					goto IL_00b8;
				case 6:
					{
						return ((CultivationCharacterData)(obj.character)).IsPressureReachMax((num2), (((byte)(1))) != 0);
					}
					IL_00b8:
					num = 6;
					break;
				}
			}
		}

		public static bool IsAnyCharacterOverPressure(this CultivationScriptComponent self)
		{
			switch (0)
			{
			default:
			{
				int num = ((CultivationComponent)(((CultivationScriptComponent)(self)).CultivationComp())).GetScheduleID();
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
				{
					Func<CultivationEffectBase, bool> func2 = default;
					CultivationCharacterData cultivationCharacterData2 = default;
					while (true)
					{
						switch (0)
						{
						default:
						{
							if (!enumerator.MoveNext())
							{
								break;
							}
							int num2 = 1;
							while (true)
							{
								CultivationCharacterData cultivationCharacterData;
								Func<CultivationEffectBase, bool> func;
								switch (num2)
								{
								default:
									cultivationCharacterData = enumerator.Current;
									func = <>c.<>9__37_0;
									if (func == null)
									{
										func2 = func;
										cultivationCharacterData2 = cultivationCharacterData;
										num2 = 0;
										continue;
									}
									goto IL_00ab;
								case 0:
									cultivationCharacterData = cultivationCharacterData2;
									func = (<>c.<>9__37_0 = (CultivationEffectBase x) => ((CultivationEffectBase)(x)).OverPressure != null);
									goto IL_00ab;
								case 2:
									break;
									IL_00ab:
									func2 = func;
									cultivationCharacterData2 = cultivationCharacterData;
									num2 = 2;
									continue;
								}
								break;
							}
							using (IEnumerator<CultivationCharacterStatusData> enumerator2 = ((CultivationCharacterData)(cultivationCharacterData2)).GetStatusListByEffect((Func<CultivationEffectBase, bool>)(func2)).GetEnumerator())
							{
								while (true)
								{
									IL_011d:
									num2 = 1;
									while (true)
									{
										switch (num2)
										{
										case 0:
											return (byte)(1) != 0;
										case 1:
											if (enumerator2.MoveNext())
											{
												num2 = 2;
												continue;
											}
											goto end_IL_00d5;
										}
										if (enumerator2.Current.StartScheduleID == num)
										{
											num2 = 0;
											continue;
										}
										goto IL_011d;
										continue;
										end_IL_00d5:
										break;
									}
									break;
								}
							}
							continue;
						}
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

		public static int GetRelationToPlayer(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum characterIP)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 1:
					return cultivationCharacterData.RelationToPlayer;
				}
				cultivationCharacterData = ((CultivationScriptComponent)(self)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)characterIP));
				num = ((cultivationCharacterData != null) ? 1 : 0);
			}
		}

		public static CultivationCharacterRelationData GetRelationToCharacter(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((srcCharacterIP == dstCharacterIP) ? 1 : 3);
					break;
				case 4:
					return new CultivationCharacterRelationData
					{
						RelationValue = 0,
						RelationGrade = (cfg.Cultivation.ERelationGradeType)(1)
					};
				case 3:
					cultivationCharacterData = ((CultivationScriptComponent)(self)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP));
					num = ((cultivationCharacterData == null) ? 4 : 0);
					break;
				case 1:
					return new CultivationCharacterRelationData
					{
						RelationValue = 0,
						RelationGrade = (cfg.Cultivation.ERelationGradeType)(1)
					};
				case 0:
					return ((CultivationCharacterData)(cultivationCharacterData)).GetRelationToCharacter((cfg.ip_character.IPCharacterEnum)((int)dstCharacterIP));
				}
			}
		}

		public static bool IsTargetCharacterRelationBetween(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum srcCharacterIP, cfg.ip_character.IPCharacterEnum dstCharacterIP, int minRelation, int maxRelation)
		{
			int num = 2;
			CultivationCharacterRelationData cultivationCharacterRelationData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((srcCharacterIP == dstCharacterIP) ? 0 : 1);
					break;
				case 1:
					cultivationCharacterRelationData = ((CultivationScriptComponent)(self)).GetRelationToCharacter((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP), (cfg.ip_character.IPCharacterEnum)((int)dstCharacterIP));
					num = ((minRelation > cultivationCharacterRelationData.RelationValue) ? 3 : 4);
					break;
				case 4:
					return ((cultivationCharacterRelationData.RelationValue > maxRelation) ? 1 : 0) == 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		public static bool IsAnyCharacterRelationBetween(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
				{
					CultivationCharacterData current = default;
					while (true)
					{
						IL_004c:
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)(1) != 0;
							default:
								current = enumerator.Current;
								if (srcCharacterIP != current.IP)
								{
									num = 0;
									continue;
								}
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0034;
							case 0:
								if (((CultivationScriptComponent)(self)).IsTargetCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (minRelation), (maxRelation)))
								{
									num = 1;
									continue;
								}
								break;
							}
							goto IL_004c;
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

		public static bool IsAllCharacterRelationBetween(this CultivationScriptComponent self, cfg.ip_character.IPCharacterEnum srcCharacterIP, int minRelation, int maxRelation)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetCharacters((Func<CultivationCharacterData, bool>)(null)).GetEnumerator())
				{
					CultivationCharacterData current = default;
					while (true)
					{
						IL_0065:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								return (byte)(0) != 0;
							case 1:
								if (!((CultivationScriptComponent)(self)).IsTargetCharacterRelationBetween((cfg.ip_character.IPCharacterEnum)((int)srcCharacterIP), (cfg.ip_character.IPCharacterEnum)((int)current.IP), (minRelation), (maxRelation)))
								{
									num = 3;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (srcCharacterIP != current.IP)
								{
									num = 1;
									continue;
								}
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0034;
							}
							goto IL_0065;
							continue;
							end_IL_0034:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		public static bool IsAllCharacterBanFollowSchedule(this CultivationScriptComponent self)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterData> enumerator = ((CultivationScriptComponent)(self)).GetVisibleCharacters().GetEnumerator())
				{
					while (true)
					{
						IL_005b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0033;
							case 1:
								return (byte)(0) != 0;
							}
							if (((CultivationCharacterData)(enumerator.Current)).CanFollowSchedule((((byte)(0))) != 0))
							{
								num = 1;
								continue;
							}
							goto IL_005b;
							continue;
							end_IL_0033:
							break;
						}
						break;
					}
				}
				return 0 switch
				{
					_ => (byte)(1) != 0, 
				};
			}
			}
		}

		internal static void SyncFromCultivateInfo(this CultivationScriptComponent self, ZoneCultivateInfo info)
		{
			self.StartCount = ((ZoneCultivateInfo)(info)).StartCount;
			self.ScheduleRegionID = ((ZoneCultivateInfo)(info)).RegionId;
			self.Characters = ServerDataConverter.ToList((IEnumerable<ZoneCultivateCharacterInfo>)(((ZoneCultivateInfo)(info)).CharacterList), (Func<ZoneCultivateCharacterInfo, CultivationCharacterData>)(new Func<ZoneCultivateCharacterInfo, CultivationCharacterData>(GetCharacterDataFromServer)));
			CultivationScriptComponentSystem.ApplyInquiryInfo((CultivationScriptComponent)(self), (CultivationInquiryInfo)(ServerDataConverter.GetCultivationInquiryInfo((ZoneCultivateInquiryInfo)(((ZoneCultivateInfo)(info)).InquiryInfo))), (ExprUtility.Multiply((-1691519837), (0))));
			self.WinningPoints = ((ZoneCultivateInfo)(info)).ScoreMatchCurScore;
			self.WinningPointsThreshold = ((ZoneCultivateInfo)(info)).ScoreMatchPassThreshold;
		}

		public static void SyncFromCultivateNotify(this CultivationScriptComponent self, ZoneCultivateInquiryInfo info, int cmdId)
		{
			CultivationScriptComponentSystem.ApplyInquiryInfo((CultivationScriptComponent)(self), (CultivationInquiryInfo)(ServerDataConverter.GetCultivationInquiryInfo((ZoneCultivateInquiryInfo)(info))), (cmdId));
		}

		private static CultivationCharacterData GetCharacterDataFromServer(ZoneCultivateCharacterInfo info)
		{
			int num = 2;
			CultivationCharacterData cultivationCharacterData19 = default;
			CultivationCharacterData cultivationCharacterData18 = default;
			object name = default;
			Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType, int)> func2 = default;
			Func<ZoneCultivateScheduleLockStateInfo, CultivationCharacterScheduleLockData> func = default;
			RepeatedField<ZoneCultivateScheduleLockStateInfo> repeatedField = default;
			CultivationCharacterData cultivationCharacterData7 = default;
			CultivationCharacterData cultivationCharacterData6 = default;
			CultivationCharacterData cultivationCharacterData14 = default;
			CultivationCharacterData cultivationCharacterData16 = default;
			cfg.ip_character.CIPCharacter cIPCharacter = default;
			CultivationCharacterData cultivationCharacterData10 = default;
			CultivationCharacterData cultivationCharacterData9 = default;
			RepeatedField<ZoneCultivateCharacterLikeInfo> repeatedField3 = default;
			Func<ZoneCultivateCharacterLikeInfo, CultivationCharacterRelationData> func6 = default;
			Func<ZoneCultivateCharacterLikeInfo, int> func5 = default;
			CultivationCharacterData cultivationCharacterData2 = default;
			CultivationCharacterData cultivationCharacterData4 = default;
			CultivationCharacterData cultivationCharacterData = default;
			int isScheduleConfirmed = default;
			while (true)
			{
				CultivationCharacterData cultivationCharacterData12;
				CultivationCharacterData cultivationCharacterData11;
				RepeatedField<ZoneCultivateScheduleLockStateInfo> repeatedField4;
				Func<ZoneCultivateScheduleLockStateInfo, CultivationCharacterScheduleLockData> func8;
				Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType ScheduleType, int SubScheduleType)> func7;
				CultivationCharacterData cultivationCharacterData13;
				CultivationCharacterData cultivationCharacterData15;
				string text;
				CultivationCharacterData cultivationCharacterData5;
				CultivationCharacterData cultivationCharacterData8;
				RepeatedField<ZoneCultivateCharacterLikeInfo> repeatedField2;
				Func<ZoneCultivateCharacterLikeInfo, CultivationCharacterRelationData> func3;
				Func<ZoneCultivateCharacterLikeInfo, int> func4;
				CultivationCharacterData cultivationCharacterData3;
				int num2;
				switch (num)
				{
				case 7:
					cultivationCharacterData12 = cultivationCharacterData19;
					cultivationCharacterData18.Name = (string)name;
					cultivationCharacterData12.IsLeader = (uint)((ZoneCultivateCharacterInfo)(info)).IsLeader > (uint)(0);
					cultivationCharacterData12.Position = ((ZoneCultivateCharacterInfo)(info)).ShowPos;
					cultivationCharacterData12.FormInTeam = (cfg.Cultivation.EFormInTeam)((ZoneCultivateCharacterInfo)(info)).FormInTeam;
					cultivationCharacterData12.LogicLevel = ((ZoneCultivateCharacterInfo)(info)).LogicLevel;
					cultivationCharacterData12.StarLevel = ((ZoneCultivateCharacterInfo)(info)).StarLevel;
					cultivationCharacterData12.FavorLevel = ((ZoneCultivateCharacterInfo)(info)).FavorLevel;
					cultivationCharacterData12.Pressure = ((ZoneCultivateCharacterInfo)(info)).Pressure;
					cultivationCharacterData12.PressureMax = ((ZoneCultivateCharacterInfo)(info)).PressureMax;
					cultivationCharacterData12.OverPressureTimes = ((ZoneCultivateCharacterInfo)(info)).OverPressureTimes;
					cultivationCharacterData12.HasLocalEvent = (uint)((ZoneCultivateCharacterInfo)(info)).HasLocalHappening > (uint)(0);
					cultivationCharacterData12.Attributes = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateCharacterInfo)(info)).AttrList));
					cultivationCharacterData12.Specialities = ServerDataConverter.ToMap((IEnumerable<IntKV>)(((ZoneCultivateCharacterInfo)(info)).SpecialList));
					cultivationCharacterData12.Statuses = ServerDataConverter.ToSortedList((IEnumerable<ZoneCultivateCharacterStatusInfo>)(((ZoneCultivateCharacterInfo)(info)).StatusList), (Func<ZoneCultivateCharacterStatusInfo, CultivationCharacterStatusData>)(new Func<ZoneCultivateCharacterStatusInfo, CultivationCharacterStatusData>(GetStatusDataFromServer)), (Comparer<CultivationCharacterStatusData>)(CultivationScriptComponentSystem.GetDefaultStatusComparer()));
					cultivationCharacterData12.BattleCharacters = ServerDataConverter.ToList((IEnumerable<PlayerVtuberBattleCharacterInfoMsg>)(((ZoneCultivateCharacterInfo)(info)).BattleCharacterList), (Func<PlayerVtuberBattleCharacterInfoMsg, BattleCharacterData>)(new Func<PlayerVtuberBattleCharacterInfoMsg, BattleCharacterData>(ServerDataConverter.GetBattleCharacterData)));
					cultivationCharacterData11 = cultivationCharacterData12;
					repeatedField4 = ((ZoneCultivateCharacterInfo)(info)).ScheduleLockStateList;
					func8 = GetScheduleLockDataFromServer;
					func7 = <>c.<>9__46_0;
					if (func7 == null)
					{
						func2 = func7;
						func = func8;
						repeatedField = repeatedField4;
						cultivationCharacterData7 = cultivationCharacterData11;
						cultivationCharacterData6 = cultivationCharacterData12;
						num = 9;
						break;
					}
					goto IL_04d4;
				case 8:
					cultivationCharacterData13 = cultivationCharacterData14;
					cultivationCharacterData15 = cultivationCharacterData16;
					text = ((cfg.ip_character.CIPCharacter)(cIPCharacter)).Name;
					goto IL_04ae;
				case 0:
				{
					CultivationCharacterData cultivationCharacterData20 = cultivationCharacterData10;
					cultivationCharacterData9.RelationToCharacters = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateCharacterLikeInfo>)(repeatedField3), (Func<ZoneCultivateCharacterLikeInfo, CultivationCharacterRelationData>)(func6), (Func<ZoneCultivateCharacterLikeInfo, int>)(func5));
					cultivationCharacterData20.DormNumericSkillID = ((ZoneCultivateCharacterInfo)(info)).VtuberNumericSkillId;
					cultivationCharacterData20.ArrangeData = new CultivationCharacterArrangeData
					{
						Schedules = new Dictionary<int, int>(),
						IsLiveHost = ((uint)((ZoneCultivateCharacterInfo)(info)).IsHost > (uint)(0))
					};
					cultivationCharacterData2 = cultivationCharacterData20;
					((CultivationCharacterData)(cultivationCharacterData2)).SetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2), (((ZoneCultivateCharacterInfo)(info)).LiveId));
					((CultivationCharacterData)(cultivationCharacterData2)).SetScheduleID((cfg.Cultivation.ECharacterScheduleType)(4), (((ZoneCultivateCharacterInfo)(info)).TrainId));
					((CultivationCharacterData)(cultivationCharacterData2)).SetScheduleID((cfg.Cultivation.ECharacterScheduleType)(8), (((ZoneCultivateCharacterInfo)(info)).RestId));
					((CultivationCharacterData)(cultivationCharacterData2)).SetScheduleID((cfg.Cultivation.ECharacterScheduleType)(16), (((ZoneCultivateCharacterInfo)(info)).DateId));
					cultivationCharacterData2.ServerScheduleIDs = new Dictionary<int, int>
					{
						{
							2,
							((ZoneCultivateCharacterInfo)(info)).LiveId
						},
						{
							4,
							((ZoneCultivateCharacterInfo)(info)).TrainId
						},
						{
							8,
							((ZoneCultivateCharacterInfo)(info)).RestId
						},
						{
							16,
							((ZoneCultivateCharacterInfo)(info)).DateId
						}
					};
					CultivationCharacterData cultivationCharacterData21 = cultivationCharacterData2;
					if (!((CultivationCharacterData)(cultivationCharacterData2)).IsScheduledAny())
					{
						cultivationCharacterData4 = cultivationCharacterData21;
						num = 3;
					}
					else
					{
						cultivationCharacterData4 = cultivationCharacterData21;
						num = 6;
					}
					break;
				}
				default:
				{
					cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((ZoneCultivateCharacterInfo)(info)).IpId;
					cIPCharacter = ((cfg.ip_character.TbIPCharacter)(((Tables)(CfgManager.tables)).TbIPCharacter)).GetOrDefault((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
					CultivationCharacterData cultivationCharacterData17 = new CultivationCharacterData
					{
						IP = iPCharacterEnum,
						StoryCharacterID = ((ZoneCultivateCharacterInfo)(info)).StoryId,
						PendantUnlocked = ((uint)((ZoneCultivateCharacterInfo)(info)).PendantUnlocked > (uint)(0))
					};
					if (cIPCharacter == null)
					{
						cultivationCharacterData16 = cultivationCharacterData17;
						cultivationCharacterData14 = cultivationCharacterData17;
						num = 4;
					}
					else
					{
						cultivationCharacterData16 = cultivationCharacterData17;
						cultivationCharacterData14 = cultivationCharacterData17;
						num = 8;
					}
					break;
				}
				case 4:
					cultivationCharacterData13 = cultivationCharacterData14;
					cultivationCharacterData15 = cultivationCharacterData16;
					text = string.Empty;
					goto IL_04ae;
				case 1:
					cultivationCharacterData5 = cultivationCharacterData10;
					cultivationCharacterData8 = cultivationCharacterData9;
					repeatedField2 = repeatedField3;
					func3 = func6;
					func4 = (<>c.<>9__46_1 = (ZoneCultivateCharacterLikeInfo x) => ((ZoneCultivateCharacterLikeInfo)(x)).ToIpId);
					goto IL_04fe;
				case 9:
					cultivationCharacterData12 = cultivationCharacterData6;
					cultivationCharacterData11 = cultivationCharacterData7;
					repeatedField4 = repeatedField;
					func8 = func;
					func7 = (<>c.<>9__46_0 = (CultivationCharacterScheduleLockData x) => (ScheduleType: x.ScheduleType, SubScheduleType: x.SubScheduleType));
					goto IL_04d4;
				case 3:
					cultivationCharacterData3 = cultivationCharacterData4;
					num2 = (((((CultivationCharacterData)(cultivationCharacterData2)).CanSelectSchedule() ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_052d;
				case 10:
					cultivationCharacterData5 = cultivationCharacterData6;
					cultivationCharacterData7.ScheduleLocks = ServerDataConverter.ToMap((IEnumerable<ZoneCultivateScheduleLockStateInfo>)(repeatedField), (Func<ZoneCultivateScheduleLockStateInfo, CultivationCharacterScheduleLockData>)(func), (Func<CultivationCharacterScheduleLockData, (cfg.Cultivation.ECharacterScheduleType, int)>)(func2));
					cultivationCharacterData5.RelationToPlayer = ((ZoneCultivateCharacterInfo)(info)).LikeToOwner;
					cultivationCharacterData8 = cultivationCharacterData5;
					repeatedField2 = ((ZoneCultivateCharacterInfo)(info)).LikeToCharacterList;
					func3 = GetRelationDataFromServer;
					func4 = <>c.<>9__46_1;
					if (func4 == null)
					{
						func5 = func4;
						func6 = func3;
						repeatedField3 = repeatedField2;
						cultivationCharacterData9 = cultivationCharacterData8;
						cultivationCharacterData10 = cultivationCharacterData5;
						num = 1;
						break;
					}
					goto IL_04fe;
				case 6:
					cultivationCharacterData3 = cultivationCharacterData4;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_052d;
				case 5:
					{
						cultivationCharacterData.IsScheduleConfirmed = (byte)isScheduleConfirmed != 0;
						((CultivationCharacterData)(cultivationCharacterData2)).CacheServerRecord();
						return cultivationCharacterData2;
					}
					IL_04d4:
					func2 = func7;
					func = func8;
					repeatedField = repeatedField4;
					cultivationCharacterData7 = cultivationCharacterData11;
					cultivationCharacterData6 = cultivationCharacterData12;
					num = 10;
					break;
					IL_052d:
					isScheduleConfirmed = num2;
					cultivationCharacterData = cultivationCharacterData3;
					num = 5;
					break;
					IL_04fe:
					func5 = func4;
					func6 = func3;
					repeatedField3 = repeatedField2;
					cultivationCharacterData9 = cultivationCharacterData8;
					cultivationCharacterData10 = cultivationCharacterData5;
					num = 0;
					break;
					IL_04ae:
					name = text;
					cultivationCharacterData18 = cultivationCharacterData15;
					cultivationCharacterData19 = cultivationCharacterData13;
					num = 7;
					break;
				}
			}
		}

		internal static CultivationCharacterStatusData GetStatusDataFromServer(ZoneCultivateCharacterStatusInfo info)
		{
			return new CultivationCharacterStatusData
			{
				ID = ((ZoneCultivateCharacterStatusInfo)(info)).Id,
				StartScheduleID = ((ZoneCultivateCharacterStatusInfo)(info)).ScheduleId,
				StartScheduleStage = ((ZoneCultivateCharacterStatusInfo)(info)).Stage,
				StartTimestamp = ((ZoneCultivateCharacterStatusInfo)(info)).TimeStamp,
				RemainingDays = ((ZoneCultivateCharacterStatusInfo)(info)).RemainSchedule,
				IsStatusVisible = (((ZoneCultivateCharacterStatusInfo)(info)).Invisible == 0),
				IsDurationVisible = (((ZoneCultivateCharacterStatusInfo)(info)).InvisibleRemain == ExprUtility.Multiply((-1691519837), (0))),
				EffectList = ServerDataConverter.ToList((IEnumerable<CCultivationEffectInfo>)(((ZoneCultivateCharacterStatusInfo)(info)).EffectList), (Func<CCultivationEffectInfo, CultivationEffectData>)(new Func<CCultivationEffectInfo, CultivationEffectData>(ServerDataConverter.GetCultivationEffectData))),
				StatusBuffType = (cfg.Cultivation.EStatusBuffType)((ZoneCultivateCharacterStatusInfo)(info)).StatusBuffType
			};
		}

		internal static Comparer<CultivationCharacterStatusData> GetDefaultStatusComparer()
		{
			int num = 0;
			Comparison<CultivationCharacterStatusData> comparison = default;
			while (true)
			{
				Comparison<CultivationCharacterStatusData> comparison2;
				switch (num)
				{
				case 1:
					comparison2 = (<>c.<>9__48_0 = (CultivationCharacterStatusData lhs, CultivationCharacterStatusData rhs) => lhs.StartTimestamp.CompareTo(rhs.StartTimestamp));
					goto IL_004f;
				default:
					comparison2 = <>c.<>9__48_0;
					if (comparison2 == null)
					{
						comparison = comparison2;
						num = 1;
						break;
					}
					goto IL_004f;
				case 2:
					{
						return Comparer<CultivationCharacterStatusData>.Create(comparison);
					}
					IL_004f:
					comparison = comparison2;
					num = 2;
					break;
				}
			}
		}

		internal static CultivationCharacterScheduleLockData GetScheduleLockDataFromServer(ZoneCultivateScheduleLockStateInfo info)
		{
			return new CultivationCharacterScheduleLockData
			{
				ScheduleType = (cfg.Cultivation.ECharacterScheduleType)((ZoneCultivateScheduleLockStateInfo)(info)).ScheduleType,
				SubScheduleType = ((ZoneCultivateScheduleLockStateInfo)(info)).ScheduleSubtype,
				LockType = (cfg.Cultivation.ECharacterScheduleLockType)((ZoneCultivateScheduleLockStateInfo)(info)).LockStatus,
				LockReason = (cfg.Cultivation.ECharacterScheduleLockReason)((ZoneCultivateScheduleLockStateInfo)(info)).LockReason,
				LockReasonID = ((ZoneCultivateScheduleLockStateInfo)(info)).LockReasonId
			};
		}

		internal static CultivationCharacterRelationData GetRelationDataFromServer(ZoneCultivateCharacterLikeInfo info)
		{
			return new CultivationCharacterRelationData
			{
				RelationValue = ((ZoneCultivateCharacterLikeInfo)(info)).LikeValue,
				RelationGrade = (cfg.Cultivation.ERelationGradeType)((ZoneCultivateCharacterLikeInfo)(info)).LikeGrade
			};
		}

		public static int GetGlobalStartCount(this CultivationScriptComponent self)
		{
			return self.StartCount;
		}

		public static int GetScheduleRegionID(this CultivationScriptComponent self)
		{
			return self.ScheduleRegionID;
		}

		public static void SetPreviousEnemyInfoUnlockStatus(this CultivationScriptComponent self, EBattleIntelType unlockStatus)
		{
			self.PreviousEnemyInfoUnlockStatus = unlockStatus;
		}

		public static (EBattleIntelType, int) GetPreviousEnemyInfoUnlockStatus(this CultivationScriptComponent self)
		{
			int num = 0;
			EBattleIntelType eBattleIntelType = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((self.PreviousEnemyInfoUnlockStatus != (EBattleIntelType)-1) ? 2 : 1);
					break;
				case 1:
					return ((EBattleIntelType)-1, 9);
				case 2:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					IEnumerator enumerator = Enum.GetValues(typeof(EBattleIntelType)).GetEnumerator();
					try
					{
						while (true)
						{
							IL_00e5:
							num = 3;
							while (true)
							{
								switch (num)
								{
								default:
									eBattleIntelType = (EBattleIntelType)enumerator.Current;
									if (eBattleIntelType != EBattleIntelType.None)
									{
										num = 1;
										continue;
									}
									break;
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0089;
									}
									num = 2;
									continue;
								case 0:
									num2 += 1;
									break;
								case 1:
									if ((self.PreviousEnemyInfoUnlockStatus & eBattleIntelType) == eBattleIntelType)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00e5;
								continue;
								end_IL_0089:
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
							if (enumerator is IDisposable disposable)
							{
								disposable.Dispose();
							}
							break;
						}
					}
					return 0 switch
					{
						_ => (self.PreviousEnemyInfoUnlockStatus, num2), 
					};
				}
				}
			}
		}

		public static int GetWinningPoints(this CultivationScriptComponent self)
		{
			return self.WinningPoints;
		}

		public static int GetWinningPointsThreshold(this CultivationScriptComponent self)
		{
			return self.WinningPointsThreshold;
		}

		public static CultivationInquiryInfo GetInquiryInfo(this CultivationScriptComponent self)
		{
			return self.InquiryInfo;
		}

		public static CultivationInquiryBigStoryInfo GetCurrentInvestigateStoryInfo(this CultivationScriptComponent self)
		{
			int num = 6;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			object obj = default;
			CultivationInquiryBigStoryInfo current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				default:
				{
					CultivationInquiryInfo inquiryInfo = self.InquiryInfo;
					if (inquiryInfo == null)
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 5;
					}
					else
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 3;
					}
					break;
				}
				case 3:
				{
					CultivationInquiryStoryInfo storyInfo = cultivationInquiryInfo.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 1;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 0;
					}
					break;
				}
				case 0:
					obj2 = cultivationInquiryStoryInfo.BigStoryInfo;
					goto IL_00a9;
				case 1:
					obj2 = null;
					goto IL_00a9;
				case 5:
					obj2 = null;
					goto IL_00a9;
				case 2:
					list = (List<CultivationInquiryBigStoryInfo>)obj;
					if (list != null)
					{
						num = 4;
						break;
					}
					return null;
				case 4:
					{
						List<CultivationInquiryBigStoryInfo>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0118:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00c7;
										}
										num = 0;
										continue;
									case 1:
										return current;
									}
									current = enumerator.Current;
									if (current.Status == (1))
									{
										num = 1;
										continue;
									}
									goto IL_0118;
									continue;
									end_IL_00c7:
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
						return null;
					}
					IL_00a9:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		private static int GetCultivationInquiryCount(this CultivationScriptComponent self)
		{
			int num = 1;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			object obj = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			CultivationInquiryBigStoryInfo current = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					obj2 = cultivationInquiryStoryInfo.BigStoryInfo;
					goto IL_00c3;
				case 4:
					obj2 = null;
					goto IL_00c3;
				case 5:
					list = (List<CultivationInquiryBigStoryInfo>)obj;
					num = ((list != null) ? 6 : 7);
					break;
				case 2:
					obj2 = null;
					goto IL_00c3;
				case 7:
					return 0;
				case 3:
				{
					CultivationInquiryStoryInfo storyInfo = cultivationInquiryInfo.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 4;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 0;
					}
					break;
				}
				default:
				{
					CultivationInquiryInfo inquiryInfo = self.InquiryInfo;
					if (inquiryInfo == null)
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 2;
					}
					else
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 3;
					}
					break;
				}
				case 6:
					{
						int num2 = 0;
						List<CultivationInquiryBigStoryInfo>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								switch (0)
								{
								}
								if (enumerator.MoveNext())
								{
									num = 1;
									while (true)
									{
										switch (num)
										{
										default:
											current = enumerator.Current;
											if (current.Status == ExprUtility.Xor((-2097817526), (-2097817525)))
											{
												goto IL_0130;
											}
											break;
										case 0:
										{
											List<CultivationInquiryLittleStoryInfo>.Enumerator enumerator2 = current.StoryChapters.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0169:
													num = 0;
													while (true)
													{
														switch (num)
														{
														default:
															if (enumerator2.Current.Complete != ExprUtility.Xor((-2097817526), (-2097817525)))
															{
																num = 2;
																continue;
															}
															break;
														case 2:
															num2 = ExprUtility.Add((num2), (1));
															break;
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 1;
																continue;
															}
															goto end_IL_0154;
														}
														goto IL_0169;
														continue;
														end_IL_0154:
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
										IL_0130:
										num = 0;
									}
									continue;
								}
								return num2;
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
					IL_00c3:
					obj = obj2;
					num = 5;
					break;
				}
			}
		}

		public static int GetCurrentCompleteInvestigateStoryCount(this CultivationScriptComponent self)
		{
			int num = 0;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 1:
					obj2 = null;
					goto IL_00cc;
				case 3:
					obj2 = cultivationInquiryStoryInfo.BigStoryInfo;
					goto IL_00cc;
				default:
				{
					CultivationInquiryInfo inquiryInfo = self.InquiryInfo;
					if (inquiryInfo == null)
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 1;
					}
					else
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 6;
					}
					break;
				}
				case 6:
				{
					CultivationInquiryStoryInfo storyInfo = cultivationInquiryInfo.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 7;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 3;
					}
					break;
				}
				case 5:
					return ExprUtility.Multiply((-1691519837), (0));
				case 7:
					obj2 = null;
					goto IL_00cc;
				case 2:
					list = (List<CultivationInquiryBigStoryInfo>)obj;
					num = ((list == null) ? 5 : 4);
					break;
				case 4:
					{
						int num2 = 0;
						List<CultivationInquiryBigStoryInfo>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										if (enumerator.Current.Status >= 2)
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										if (enumerator.MoveNext())
										{
											num = 2;
											continue;
										}
										return num2;
									case 0:
										num2 += 1;
										break;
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
					IL_00cc:
					obj = obj2;
					num = 2;
					break;
				}
			}
		}

		public static bool GetCurrentInvestigateStoryComplete(this CultivationScriptComponent self)
		{
			int num = 2;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationInquiryBigStoryInfo = ((CultivationScriptComponent)(self)).GetCurrentInvestigateStoryInfo();
					num = ((cultivationInquiryBigStoryInfo == null) ? 0 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 1:
				{
					int num2 = ExprUtility.Multiply((-1691519837), (0));
					List<CultivationInquiryLittleStoryInfo>.Enumerator enumerator = cultivationInquiryBigStoryInfo.StoryChapters.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00cb:
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									if (enumerator.Current.Complete == ExprUtility.Xor((-2097817526), (-2097817525)))
									{
										num = 0;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0078;
								case 0:
									num2 = ExprUtility.Add((num2), (1));
									break;
								}
								goto IL_00cb;
								continue;
								end_IL_0078:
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
					return 0 switch
					{
						_ => num2 + ExprUtility.Xor((-2097817526), (-2097817525)) == cultivationInquiryBigStoryInfo.StoryChapters.Count, 
					};
				}
				}
			}
		}

		public static int GetCurrentInvestigateStoryCount(this CultivationScriptComponent self)
		{
			int num = 4;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			CultivationInquiryInfo cultivationInquiryInfo = default;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				case 7:
				{
					List<CultivationInquiryBigStoryInfo> bigStoryInfo = cultivationInquiryStoryInfo.BigStoryInfo;
					if (bigStoryInfo == null)
					{
						list = bigStoryInfo;
						num = 0;
					}
					else
					{
						list = bigStoryInfo;
						num = 2;
					}
					break;
				}
				case 6:
					num4 = null;
					goto IL_00e0;
				case 3:
					num4 = null;
					goto IL_00e0;
				case 0:
					num4 = null;
					goto IL_00e0;
				case 5:
				{
					CultivationInquiryStoryInfo storyInfo = cultivationInquiryInfo.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 6;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 7;
					}
					break;
				}
				default:
				{
					CultivationInquiryInfo inquiryInfo = self.InquiryInfo;
					if (inquiryInfo == null)
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 3;
					}
					else
					{
						cultivationInquiryInfo = inquiryInfo;
						num = 5;
					}
					break;
				}
				case 2:
					num4 = list.Count;
					goto IL_00e0;
				case 1:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_00e0:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		public static (int count, bool expired) GetInvestigateRedDotCount(this CultivationScriptComponent self)
		{
			int num = 0;
			int item2 = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			CultivationInquiryLittleStoryInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (count: item2, expired: (byte)(0) != 0);
				default:
					item2 = CultivationScriptComponentSystem.GetCultivationInquiryCount((CultivationScriptComponent)(self));
					cultivationInquiryBigStoryInfo = ((CultivationScriptComponent)(self)).GetCurrentInvestigateStoryInfo();
					num = ((cultivationInquiryBigStoryInfo == null) ? 2 : 1);
					break;
				case 1:
				{
					bool item = (byte)(0) != 0;
					bool flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					List<CultivationInquiryLittleStoryInfo>.Enumerator enumerator = cultivationInquiryBigStoryInfo.StoryChapters.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00d1:
							num = 3;
							while (true)
							{
								switch (num)
								{
								case 2:
									flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									break;
								case 1:
									if (current.Status != (1))
									{
										num = 0;
										continue;
									}
									goto IL_00e3;
								default:
									current = enumerator.Current;
									if (current.Complete != (1) && !flag)
									{
										num = 1;
										continue;
									}
									break;
								case 0:
									item = (byte)(1) != 0;
									goto IL_00e3;
								case 3:
									{
										if (enumerator.MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_009d;
									}
									IL_00e3:
									num = 2;
									continue;
								}
								goto IL_00d1;
								continue;
								end_IL_009d:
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
					return 0 switch
					{
						_ => (count: item2, expired: item), 
					};
				}
				}
			}
		}

		public static (int days, bool show) GetSingleInquiryInfo(this CultivationScriptComponent self)
		{
			int num = 2;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			CultivationInquiryLittleStoryInfo current = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return (days: -1, show: (byte)(0) != 0);
				case 1:
					return (days: -1, show: (byte)(0) != 0);
				default:
					num = ((self.InquiryInfo != null) ? 3 : 1);
					break;
				case 3:
					cultivationInquiryBigStoryInfo = ((CultivationScriptComponent)(self)).GetCurrentInvestigateStoryInfo();
					num = ((cultivationInquiryBigStoryInfo == null) ? 4 : 0);
					break;
				case 0:
				{
					int item = -1;
					bool item2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					bool flag = (byte)(0) != 0;
					List<CultivationInquiryLittleStoryInfo>.Enumerator enumerator = cultivationInquiryBigStoryInfo.StoryChapters.GetEnumerator();
					try
					{
						while (true)
						{
							IL_013f:
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 5:
									if (current.Status == (1))
									{
										num = 3;
										continue;
									}
									goto IL_012c;
								case 0:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00db;
									}
									num = 1;
									continue;
								case 4:
									item = current.RemainTime;
									goto IL_012c;
								case 3:
									item2 = (byte)(1) != 0;
									if (current.TimeLimit == (1))
									{
										num = 4;
										continue;
									}
									goto IL_012c;
								case 2:
									flag = (byte)(1) != 0;
									break;
								default:
									{
										current = enumerator.Current;
										if (current.Complete != (1) && !flag)
										{
											num = 5;
											continue;
										}
										break;
									}
									IL_012c:
									num = 2;
									continue;
								}
								goto IL_013f;
								continue;
								end_IL_00db:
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
					return 0 switch
					{
						_ => (days: item, show: item2), 
					};
				}
				}
			}
		}

		private static void ApplyInquiryInfo(this CultivationScriptComponent self, CultivationInquiryInfo info, int cmdId = 0)
		{
			int num = 1;
			CultivationComponent cultivationComponent = default;
			List<CultivationInquiryBigStoryInfo> list = default;
			object obj4 = default;
			List<CultivationInquiryBigStoryInfo> list2 = default;
			int num2 = default;
			CultivationInquiryInfo inquiryInfo = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo2 = default;
			int num4 = default;
			CultivationInquiryStoryInfo cultivationInquiryStoryInfo = default;
			object obj = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
			CultivationInquiryBigStoryInfo current = default;
			cfg.Cultivation.CInquiryStory cInquiryStory = default;
			while (true)
			{
				int num3;
				object obj2;
				object obj3;
				switch (num)
				{
				case 7:
					num3 = ((CultivationComponent)(cultivationComponent)).GetScriptID((((byte)(1))) != 0);
					goto IL_0243;
				case 3:
					list = (List<CultivationInquiryBigStoryInfo>)obj4;
					if (list2 == null || list == null)
					{
						return;
					}
					num = 16;
					break;
				case 9:
					if (num2 != inquiryInfo.StoryInfo.ScriptID)
					{
						return;
					}
					goto IL_01cb;
				case 6:
				{
					CultivationInquiryStoryInfo storyInfo2 = info.StoryInfo;
					if (storyInfo2 == null)
					{
						cultivationInquiryStoryInfo2 = storyInfo2;
						num = 8;
					}
					else
					{
						cultivationInquiryStoryInfo2 = storyInfo2;
						num = 0;
					}
					break;
				}
				case 13:
					num2 = num4;
					goto IL_00e5;
				case 2:
				{
					CultivationComponent cultivationComponent2 = ((Entity)(self)).GetParent<CultivationComponent>();
					if (cultivationComponent2 == null)
					{
						cultivationComponent = cultivationComponent2;
						num = 11;
					}
					else
					{
						cultivationComponent = cultivationComponent2;
						num = 7;
					}
					break;
				}
				case 8:
					obj2 = null;
					goto IL_0219;
				case 4:
					if (inquiryInfo.StoryInfo.ScriptID != 0)
					{
						num = 9;
						break;
					}
					goto IL_01cb;
				case 0:
					obj2 = cultivationInquiryStoryInfo2.BigStoryInfo;
					goto IL_0219;
				case 16:
					num2 = info.StoryInfo.ScriptID;
					if (num2 != 0)
					{
						num = 4;
						break;
					}
					goto IL_01cb;
				default:
					inquiryInfo = self.InquiryInfo;
					self.InquiryInfo = info;
					if (inquiryInfo != null)
					{
						num = 15;
						break;
					}
					obj3 = null;
					goto IL_01ef;
				case 15:
				{
					CultivationInquiryStoryInfo storyInfo = inquiryInfo.StoryInfo;
					if (storyInfo == null)
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 14;
					}
					else
					{
						cultivationInquiryStoryInfo = storyInfo;
						num = 12;
					}
					break;
				}
				case 11:
					num3 = 0;
					goto IL_0243;
				case 12:
					obj3 = cultivationInquiryStoryInfo.BigStoryInfo;
					goto IL_01ef;
				case 14:
					obj3 = null;
					goto IL_01ef;
				case 5:
					list2 = (List<CultivationInquiryBigStoryInfo>)obj;
					if (info != null)
					{
						num = 6;
						break;
					}
					obj2 = null;
					goto IL_0219;
				case 10:
					{
						List<CultivationInquiryBigStoryInfo>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 4:
										cultivationInquiryBigStoryInfo = CultivationScriptComponentSystem.FindBigStoryInfo((List<CultivationInquiryBigStoryInfo>)(list2), (current.InquiryStoryID));
										if (CultivationScriptComponentSystem.IsInquiryAvailable((CultivationInquiryBigStoryInfo)(current)))
										{
											num = 1;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 5;
										continue;
									case 0:
									{
										EventSystem eventSystem = Singleton<EventSystem>.Instance;
										Scene scene = ((Entity)(self)).ClientScene();
										Evt_CultivationNewInquiryUnlocked evt_CultivationNewInquiryUnlocked = new Evt_CultivationNewInquiryUnlocked
										{
											ScriptID = num2,
											InquiryStoryID = current.InquiryStoryID,
											StoryTextID = ((cfg.Cultivation.CInquiryStory)(cInquiryStory)).StoryTextID,
											CmdId = cmdId
										};
										TraceRt.ViewEnter((199516459));
										((EventSystem)(eventSystem)).Publish((Scene)(scene), (evt_CultivationNewInquiryUnlocked));
										TraceRt.ViewExit();
										break;
									}
									case 3:
										cInquiryStory = ((cfg.Cultivation.TbInquiryStory)(((Tables)(CfgManager.tables)).TbInquiryStory)).Get((num2), (current.InquiryStoryID));
										if (cInquiryStory != null)
										{
											num = 0;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										if (current != null)
										{
											num = 4;
											continue;
										}
										break;
									case 1:
										if (!CultivationScriptComponentSystem.IsInquiryAvailable((CultivationInquiryBigStoryInfo)(cultivationInquiryBigStoryInfo)))
										{
											num = 3;
											continue;
										}
										break;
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
					IL_00e5:
					if (num2 == 0)
					{
						return;
					}
					num = 10;
					break;
					IL_0243:
					num4 = num3;
					num = 13;
					break;
					IL_01ef:
					obj = obj3;
					num = 5;
					break;
					IL_01cb:
					if (num2 == 0)
					{
						num = 2;
						break;
					}
					goto IL_00e5;
					IL_0219:
					obj4 = obj2;
					num = 3;
					break;
				}
			}
		}

		private static bool IsInquiryAvailable(CultivationInquiryBigStoryInfo story)
		{
			int num;
			if (story != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_006c;
			IL_006c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return story.CompletePrepositionStory == ExprUtility.Xor((-2097817526), (-2097817525));
				case 0:
					return (byte)(0) != 0;
				}
				if (story.Status != ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					break;
				}
				num = 2;
			}
			goto IL_006c;
		}

		private static CultivationInquiryBigStoryInfo FindBigStoryInfo(List<CultivationInquiryBigStoryInfo> bigStories, int inquiryStoryID)
		{
			int num2 = default;
			CultivationInquiryBigStoryInfo cultivationInquiryBigStoryInfo = default;
						goto __obf_state_79_default;
			__obf_state_79_3:
				if (num2 < bigStories.Count)
				{
					goto __obf_state_79_0;
				}
				return null;
			__obf_state_79_4:
				num2 += 1;
				goto IL_007f;
			__obf_state_79_default:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_007f;
			__obf_state_79_2:
				if (cultivationInquiryBigStoryInfo.InquiryStoryID == inquiryStoryID)
				{
					return cultivationInquiryBigStoryInfo;
				}
				goto IL_003d;
			__obf_state_79_0:
				{
					cultivationInquiryBigStoryInfo = bigStories[num2];
					if (cultivationInquiryBigStoryInfo != null)
					{
						goto __obf_state_79_2;
					}
					goto IL_003d;
				}
			IL_007f:
				goto __obf_state_79_3;
			IL_003d:
				goto __obf_state_79_4;


		}
	}
}
