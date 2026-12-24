namespace VGame.Function
{
	public static class CultivationCharacterExtensions
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<CultivationEffectBase, bool> <>9__15_0;

			internal bool <CanFollowSchedule>b__15_0(CultivationEffectBase x)
			{
				return ((CultivationEffectBase)(x)).MustNotFollowSchedule != null;
			}
		}

		[CompilerGenerated]
		private sealed class <GetArrangedSchedules>d__25 : IEnumerable<(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID)>, IEnumerable, IEnumerator<(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID)>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private (cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID) <>2__current;

			private int <>l__initialThreadId;

			private CultivationCharacterData self;

			public CultivationCharacterData <>3__self;

			private Dictionary<int, int>.Enumerator <>7__wrap1;

			(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID) IEnumerator<(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID)>.Current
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
			public <GetArrangedSchedules>d__25(int <>1__state)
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
					case 0:
						if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							goto IL_0051;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0051;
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
								((CultivationCharacterExtensions.<GetArrangedSchedules>d__25)(this)).<>m__Finally1();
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
					int num = 12;
					Dictionary<int, int> dictionary = default;
					int num5 = default;
					int item = default;
					int num4 = default;
					object obj2 = default;
					CultivationCharacterArrangeData cultivationCharacterArrangeData = default;
					while (true)
					{
						object obj;
						switch (num)
						{
						case 3:
							<>7__wrap1 = dictionary.GetEnumerator();
							<>1__state = -3;
							goto IL_0174;
						default:
							num5 = <>1__state;
							num = ((num5 == 0) ? 5 : 4);
							break;
						case 1:
							<>2__current = (ScheduleType: (cfg.Cultivation.ECharacterScheduleType)item, ScheduleID: num4);
							<>1__state = 1;
							return (byte)(1) != 0;
						case 9:
							dictionary = (Dictionary<int, int>)obj2;
							num = ((dictionary == null) ? 8 : 3);
							break;
						case 6:
							obj = cultivationCharacterArrangeData.Schedules;
							goto IL_0200;
						case 5:
						{
							<>1__state = -1;
							CultivationCharacterArrangeData arrangeData = self.ArrangeData;
							if (arrangeData == null)
							{
								cultivationCharacterArrangeData = arrangeData;
								num = 0;
							}
							else
							{
								cultivationCharacterArrangeData = arrangeData;
								num = 6;
							}
							break;
						}
						case 4:
							num = ((num5 != (1)) ? 7 : 11);
							break;
						case 11:
							<>1__state = -3;
							goto IL_0174;
						case 13:
							(item, num4) = <>7__wrap1.Current;
							if (num4 != 0)
							{
								num = 1;
								break;
							}
							goto IL_0174;
						case 0:
							obj = null;
							goto IL_0200;
						case 8:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 2:
							num = (<>7__wrap1.MoveNext() ? 13 : 10);
							break;
						case 7:
							return (byte)(0) != 0;
						case 10:
							{
								((CultivationCharacterExtensions.<GetArrangedSchedules>d__25)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0200:
							obj2 = obj;
							num = 9;
							break;
							IL_0174:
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
			IEnumerator<(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID)> IEnumerable<(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID)>.GetEnumerator()
			{
				<GetArrangedSchedules>d__25 obj = default;
								goto __obf_state_66_default;
				__obf_state_66_4:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_0063;
				__obf_state_66_2:
					obj = new <GetArrangedSchedules>d__25(0);
					goto IL_0063;
				__obf_state_66_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_66_4;
					}
					goto IL_0097;
				__obf_state_66_default:
					if (<>1__state == -2)
					{
						goto __obf_state_66_1;
					}
					goto IL_0097;
				__obf_state_66_3:
					{
						obj.self = <>3__self;
						return obj;
					}
				IL_0063:
					goto __obf_state_66_3;
				IL_0097:
					goto __obf_state_66_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<(cfg.Cultivation.ECharacterScheduleType, int)>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetStatusEffectList>d__14 : IEnumerable<CultivationEffectBase>, IEnumerable, IEnumerator<CultivationEffectBase>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationEffectBase <>2__current;

			private int <>l__initialThreadId;

			private CultivationCharacterData self;

			public CultivationCharacterData <>3__self;

			private Func<CultivationCharacterStatusData, bool> statusFilter;

			public Func<CultivationCharacterStatusData, bool> <>3__statusFilter;

			private Func<CultivationEffectBase, bool> effectFilter;

			public Func<CultivationEffectBase, bool> <>3__effectFilter;

			private List<CultivationCharacterStatusData>.Enumerator <>7__wrap1;

			private List<CultivationEffectData>.Enumerator <>7__wrap2;

			CultivationEffectBase IEnumerator<CultivationEffectBase>.Current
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
			public <GetStatusEffectList>d__14(int <>1__state)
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
						if ((uint)(num2 - -4) > (uint)(1))
						{
							break;
						}
						goto IL_005d;
					case 1:
						{
							if (num2 == (1))
							{
								goto IL_005d;
							}
							return;
						}
						IL_005d:
						try
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (num2 != (1))
									{
										return;
									}
									break;
								default:
									if (num2 != -4)
									{
										goto IL_0073;
									}
									break;
								}
								break;
								IL_0073:
								num = 1;
							}
							try
							{
								return;
							}
							finally
							{
								switch (0)
								{
								default:
									((CultivationCharacterExtensions.<GetStatusEffectList>d__14)(this)).<>m__Finally2();
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationCharacterExtensions.<GetStatusEffectList>d__14)(this)).<>m__Finally1();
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
					int num = 3;
					int num2 = default;
					CultivationEffectData current2 = default;
					CultivationCharacterStatusData current = default;
					while (true)
					{
						switch (num)
						{
						case 9:
							((CultivationCharacterExtensions.<GetStatusEffectList>d__14)(this)).<>m__Finally2();
							<>7__wrap2 = default;
							goto IL_00d7;
						case 7:
							num = ((num2 == (1)) ? 4 : 1);
							break;
						case 5:
							if (!effectFilter(current2.Effect))
							{
								goto IL_007a;
							}
							goto IL_01a7;
						case 1:
							return (byte)(0) != 0;
						case 14:
							current = <>7__wrap1.Current;
							if (statusFilter != null)
							{
								num = 0;
								break;
							}
							goto IL_0071;
						case 13:
							current2 = <>7__wrap2.Current;
							if (effectFilter != null)
							{
								num = 5;
								break;
							}
							goto IL_01a7;
						case 10:
							<>2__current = current2.Effect;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						case 0:
							if (statusFilter(current))
							{
								goto IL_0071;
							}
							goto IL_00d7;
						case 12:
							<>1__state = -1;
							<>7__wrap1 = self.Statuses.GetEnumerator();
							<>1__state = -3;
							goto IL_00d7;
						case 8:
							num = ((!<>7__wrap2.MoveNext()) ? 9 : 13);
							break;
						case 4:
							<>1__state = -4;
							goto IL_007a;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 12 : 7);
							break;
						case 6:
							<>7__wrap2 = current.EffectList.GetEnumerator();
							<>1__state = -4;
							goto IL_007a;
						case 2:
							num = (<>7__wrap1.MoveNext() ? 14 : 11);
							break;
						case 11:
							{
								((CultivationCharacterExtensions.<GetStatusEffectList>d__14)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_0071:
							num = 6;
							break;
							IL_01a7:
							num = 10;
							break;
							IL_007a:
							num = 8;
							break;
							IL_00d7:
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

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationEffectBase> IEnumerable<CultivationEffectBase>.GetEnumerator()
			{
				<GetStatusEffectList>d__14 obj = default;
								goto __obf_state_67_default;
				__obf_state_67_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_67_3;
					}
					goto IL_0022;
				__obf_state_67_3:
					<>1__state = 0;
					obj = this;
					goto IL_002a;
				__obf_state_67_4:
					obj = new <GetStatusEffectList>d__14(0);
					goto IL_002a;
				__obf_state_67_default:
					if (<>1__state == -2)
					{
						goto __obf_state_67_2;
					}
					goto IL_0022;
				__obf_state_67_1:
					{
						obj.self = <>3__self;
						obj.statusFilter = <>3__statusFilter;
						obj.effectFilter = <>3__effectFilter;
						return obj;
					}
				IL_0022:
					goto __obf_state_67_4;
				IL_002a:
					goto __obf_state_67_1;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationEffectBase>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetStatusList>d__9 : IEnumerable<CultivationCharacterStatusData>, IEnumerable, IEnumerator<CultivationCharacterStatusData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterStatusData <>2__current;

			private int <>l__initialThreadId;

			private CultivationCharacterData self;

			public CultivationCharacterData <>3__self;

			private Func<CultivationCharacterStatusData, bool> predicate;

			public Func<CultivationCharacterStatusData, bool> <>3__predicate;

			private List<CultivationCharacterStatusData>.Enumerator <>7__wrap1;

			CultivationCharacterStatusData IEnumerator<CultivationCharacterStatusData>.Current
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
			public <GetStatusList>d__9(int <>1__state)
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
					case 0:
						if (num2 == ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							goto IL_0051;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0051;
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
								((CultivationCharacterExtensions.<GetStatusList>d__9)(this)).<>m__Finally1();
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
					int num = 0;
					CultivationCharacterStatusData current = default;
					int num2 = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							current = <>7__wrap1.Current;
							if (predicate != null)
							{
								num = 5;
								break;
							}
							goto IL_0039;
						case 6:
							return (byte)(0) != 0;
						case 9:
							<>1__state = -1;
							<>7__wrap1 = self.Statuses.GetEnumerator();
							<>1__state = -3;
							goto IL_011e;
						case 8:
							<>1__state = -3;
							goto IL_011e;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 9 : 3);
							break;
						case 5:
							if (predicate(current))
							{
								goto IL_0039;
							}
							goto IL_011e;
						case 1:
							num = ((!<>7__wrap1.MoveNext()) ? 4 : 2);
							break;
						case 3:
							num = ((num2 != (1)) ? 6 : 8);
							break;
						case 7:
							<>2__current = current;
							<>1__state = 1;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						case 4:
							{
								((CultivationCharacterExtensions.<GetStatusList>d__9)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_011e:
							num = 1;
							break;
							IL_0039:
							num = 7;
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
			IEnumerator<CultivationCharacterStatusData> IEnumerable<CultivationCharacterStatusData>.GetEnumerator()
			{
				<GetStatusList>d__9 obj = default;
								goto __obf_state_68_default;
				__obf_state_68_2:
					obj = new <GetStatusList>d__9(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_0022;
				__obf_state_68_default:
					if (<>1__state == -2)
					{
						goto __obf_state_68_1;
					}
					goto IL_004e;
				__obf_state_68_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_68_4;
					}
					goto IL_004e;
				__obf_state_68_4:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_0022;
				__obf_state_68_3:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_0022:
					goto __obf_state_68_3;
				IL_004e:
					goto __obf_state_68_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterStatusData>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetStatusListByEffect>d__10 : IEnumerable<CultivationCharacterStatusData>, IEnumerable, IEnumerator<CultivationCharacterStatusData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterStatusData <>2__current;

			private int <>l__initialThreadId;

			private CultivationCharacterData self;

			public CultivationCharacterData <>3__self;

			private Func<CultivationEffectBase, bool> predicate;

			public Func<CultivationEffectBase, bool> <>3__predicate;

			private List<CultivationCharacterStatusData>.Enumerator <>7__wrap1;

			private List<CultivationEffectData>.Enumerator <>7__wrap2;

			CultivationCharacterStatusData IEnumerator<CultivationCharacterStatusData>.Current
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
			public <GetStatusListByEffect>d__10(int <>1__state)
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
						if ((uint)(num2 - ExprUtility.Multiply((907275039), (-252658556))) > (uint)ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							break;
						}
						goto IL_006f;
					case 0:
						{
							if (num2 == (1))
							{
								goto IL_006f;
							}
							return;
						}
						IL_006f:
						try
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								default:
									if (num2 != -4)
									{
										goto IL_008d;
									}
									break;
								case 0:
									if (num2 != (1))
									{
										return;
									}
									break;
								}
								break;
								IL_008d:
								num = 0;
							}
							try
							{
								return;
							}
							finally
							{
								switch (0)
								{
								default:
									((CultivationCharacterExtensions.<GetStatusListByEffect>d__10)(this)).<>m__Finally2();
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((CultivationCharacterExtensions.<GetStatusListByEffect>d__10)(this)).<>m__Finally1();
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
					int num = 7;
					CultivationEffectData current2 = default;
					int num2 = default;
					CultivationCharacterStatusData current = default;
					while (true)
					{
						switch (num)
						{
						case 3:
							((CultivationCharacterExtensions.<GetStatusListByEffect>d__10)(this)).<>m__Finally2();
							<>7__wrap2 = default;
							goto IL_01f9;
						case 9:
							return (byte)(0) != 0;
						case 12:
							current2 = <>7__wrap2.Current;
							if (predicate != null)
							{
								num = 5;
								break;
							}
							goto IL_0195;
						case 8:
							num = ((num2 == (1)) ? 6 : 9);
							break;
						case 10:
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						case 5:
							if (!predicate(current2.Effect))
							{
								goto IL_0144;
							}
							goto IL_0195;
						case 11:
							if (!<>7__wrap2.MoveNext())
							{
								goto IL_011d;
							}
							num = 12;
							break;
						case 1:
							num = ((!<>7__wrap1.MoveNext()) ? 0 : 4);
							break;
						case 4:
							current = <>7__wrap1.Current;
							<>7__wrap2 = current.EffectList.GetEnumerator();
							<>1__state = -4;
							goto IL_0144;
						default:
							num2 = <>1__state;
							num = ((num2 == 0) ? 2 : 8);
							break;
						case 2:
							<>1__state = -1;
							<>7__wrap1 = self.Statuses.GetEnumerator();
							<>1__state = -3;
							goto IL_01f9;
						case 6:
							<>1__state = -4;
							goto IL_011d;
						case 0:
							{
								((CultivationCharacterExtensions.<GetStatusListByEffect>d__10)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)(0) != 0;
							}
							IL_01f9:
							num = 1;
							break;
							IL_011d:
							num = 3;
							break;
							IL_0195:
							num = 10;
							break;
							IL_0144:
							num = 11;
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

			private void <>m__Finally2()
			{
				<>1__state = -3;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationCharacterStatusData> IEnumerable<CultivationCharacterStatusData>.GetEnumerator()
			{
				<GetStatusListByEffect>d__10 obj = default;
								goto __obf_state_69_default;
				__obf_state_69_2:
					obj = new <GetStatusListByEffect>d__10(ExprUtility.Multiply((-1691519837), (0)));
					goto IL_004e;
				__obf_state_69_1:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_69_3;
					}
					goto IL_0065;
				__obf_state_69_3:
					<>1__state = 0;
					obj = this;
					goto IL_004e;
				__obf_state_69_default:
					if (<>1__state == -2)
					{
						goto __obf_state_69_1;
					}
					goto IL_0065;
				__obf_state_69_4:
					{
						obj.self = <>3__self;
						obj.predicate = <>3__predicate;
						return obj;
					}
				IL_004e:
					goto __obf_state_69_4;
				IL_0065:
					goto __obf_state_69_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterStatusData>)(this)).GetEnumerator();
			}
		}

		public static bool IsVisible(this CultivationCharacterData self)
		{
			return ((self.FormInTeam == (cfg.Cultivation.EFormInTeam)2) ? 1 : 0) == 0;
		}

		public static bool IsInteractable(this CultivationCharacterData self)
		{
			return self.FormInTeam == (cfg.Cultivation.EFormInTeam)(0);
		}

		public static bool IsDayAvailable(this CultivationCharacterData self)
		{
			return self.FormInTeam == (cfg.Cultivation.EFormInTeam)(0);
		}

		public static bool IsStatusBonusAvailable(this CultivationCharacterData self)
		{
			return ((self.FormInTeam == (cfg.Cultivation.EFormInTeam)2) ? 1 : 0) == 0;
		}

		public static bool IsPressureReachMax(this CultivationCharacterData self, int estimatedPressureChange = 0, bool strictMatch = true)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return num2 > self.PressureMax;
				case 0:
					return ((num2 < self.PressureMax) ? 1 : 0) == 0;
				}
				num2 = self.Pressure + estimatedPressureChange;
				num = ((!strictMatch) ? 1 : 0);
			}
		}

		public static bool HasOverPressureStatus(this CultivationCharacterData self)
		{
			object obj = self?.Statuses;
			int num = 2;
			object obj4 = default;
			CultivationCharacterStatusData current = default;
			CultivationEffectBase cultivationEffectBase = default;
			CultivationEffectData cultivationEffectData = default;
			object obj3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((obj != null) ? 1 : 0);
					break;
				case 1:
				{
					List<CultivationCharacterStatusData>.Enumerator enumerator = self.Statuses.GetEnumerator();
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
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (obj4 != null)
										{
											num = 1;
											continue;
										}
										break;
									default:
										current = enumerator.Current;
										obj4 = current?.EffectList;
										num = 0;
										continue;
									case 1:
									{
										List<CultivationEffectData>.Enumerator enumerator2 = current.EffectList.GetEnumerator();
										try
										{
											while (true)
											{
												IL_0182:
												num = 1;
												while (true)
												{
													object obj2;
													switch (num)
													{
													case 1:
														if (!enumerator2.MoveNext())
														{
															goto end_IL_00eb;
														}
														num = 4;
														continue;
													case 0:
														obj2 = null;
														break;
													case 6:
														obj2 = ((CultivationEffectBase)(cultivationEffectBase)).OverPressure;
														break;
													case 5:
													{
														CultivationEffectBase effect = cultivationEffectData.Effect;
														if (effect == null)
														{
															cultivationEffectBase = effect;
															num = 0;
														}
														else
														{
															cultivationEffectBase = effect;
															num = 6;
														}
														continue;
													}
													case 3:
														obj2 = null;
														break;
													case 7:
														return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
													default:
													{
														CultivationEffectData current2 = enumerator2.Current;
														if (current2 == null)
														{
															cultivationEffectData = current2;
															num = 3;
														}
														else
														{
															cultivationEffectData = current2;
															num = 5;
														}
														continue;
													}
													case 2:
														goto IL_018e;
													}
													obj3 = obj2;
													num = 2;
													continue;
													IL_018e:
													if (obj3 != null)
													{
														num = 7;
														continue;
													}
													goto IL_0182;
													continue;
													end_IL_00eb:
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
					return 0 switch
					{
						_ => (byte)(0) != 0, 
					};
				}
				}
			}
		}

		public static int GetAttribute(this CultivationCharacterData self, cfg.Cultivation.EAttributeType attributeType)
		{
			int num = 0;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return 0;
				case 2:
					return dictionary.GetValueOrDefault((int)attributeType);
				}
				Dictionary<int, int> attributes = self.Attributes;
				if (attributes == null)
				{
					dictionary = attributes;
					num = 1;
				}
				else
				{
					dictionary = attributes;
					num = 2;
				}
			}
		}

		public static int GetSpeciality(this CultivationCharacterData self, cfg.Cultivation.ESpecialityType specialityType)
		{
			int num = 1;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return 0;
				case 2:
					return dictionary.GetValueOrDefault((int)specialityType);
				}
				Dictionary<int, int> specialities = self.Specialities;
				if (specialities == null)
				{
					dictionary = specialities;
					num = 0;
				}
				else
				{
					dictionary = specialities;
					num = 2;
				}
			}
		}

		public static void GetStatusList(this CultivationCharacterData self, List<CultivationCharacterStatusData> statusList, Func<CultivationCharacterStatusData, bool> predicate = null)
		{
			switch ((statusList == null) ? 1 : 0)
			{
			default:
				Log.LogError((string)("[Cultivation] 待填充的状态列表为空"));
				break;
			case 0:
			{
				statusList.Clear();
				using IEnumerator<CultivationCharacterStatusData> enumerator = ((CultivationCharacterData)(self)).GetStatusList((Func<CultivationCharacterStatusData, bool>)(predicate)).GetEnumerator();
				while (true)
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (!enumerator.MoveNext())
							{
								return;
							}
							num = 1;
							continue;
						}
						break;
					}
					CultivationCharacterStatusData current = enumerator.Current;
					statusList.Add(current);
				}
			}
			}
		}

		[IteratorStateMachine(typeof(<GetStatusList>d__9))]
		public static IEnumerable<CultivationCharacterStatusData> GetStatusList(this CultivationCharacterData self, Func<CultivationCharacterStatusData, bool> predicate = null)
		{
			return new <GetStatusList>d__9(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		[IteratorStateMachine(typeof(<GetStatusListByEffect>d__10))]
		public static IEnumerable<CultivationCharacterStatusData> GetStatusListByEffect(this CultivationCharacterData self, Func<CultivationEffectBase, bool> predicate = null)
		{
			return new <GetStatusListByEffect>d__10(-2)
			{
				<>3__self = self,
				<>3__predicate = predicate
			};
		}

		public static CultivationCharacterStatusData GetStatus(this CultivationCharacterData self, Func<CultivationCharacterStatusData, bool> predicate = null)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationCharacterStatusData> enumerator = ((CultivationCharacterData)(self)).GetStatusList((Func<CultivationCharacterStatusData, bool>)(predicate)).GetEnumerator())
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

		public static CultivationCharacterStatusData GetStatus(this CultivationCharacterData self, int statusID)
		{
			return ((CultivationCharacterData)(self)).GetStatus((Func<CultivationCharacterStatusData, bool>)((Func<CultivationCharacterStatusData, bool>)((CultivationCharacterStatusData x) => x.ID == statusID)));
		}

		public static CultivationEffectBase GetStatusEffect(this CultivationCharacterData self, Func<CultivationCharacterStatusData, bool> statusFilter, Func<CultivationEffectBase, bool> effectFilter)
		{
			switch (0)
			{
			default:
			{
				using (IEnumerator<CultivationEffectBase> enumerator = ((CultivationCharacterData)(self)).GetStatusEffectList((Func<CultivationCharacterStatusData, bool>)(statusFilter), (Func<CultivationEffectBase, bool>)(effectFilter)).GetEnumerator())
				{
					int num = 0;
					while (true)
					{
						switch (num)
						{
						default:
							return enumerator.Current;
						case 0:
							if (!enumerator.MoveNext())
							{
								break;
							}
							num = 1;
							continue;
						}
						break;
					}
				}
				return null;
			}
			}
		}

		[IteratorStateMachine(typeof(<GetStatusEffectList>d__14))]
		public static IEnumerable<CultivationEffectBase> GetStatusEffectList(this CultivationCharacterData self, Func<CultivationCharacterStatusData, bool> statusFilter, Func<CultivationEffectBase, bool> effectFilter)
		{
			return new <GetStatusEffectList>d__14(-2)
			{
				<>3__self = self,
				<>3__statusFilter = statusFilter,
				<>3__effectFilter = effectFilter
			};
		}

		public static bool CanFollowSchedule(this CultivationCharacterData self, bool allDisable)
		{
			int num = ((!allDisable) ? 0 : 3);
			Func<CultivationEffectBase, bool> func = default;
			object obj = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				CultivationCharacterData cultivationCharacterData2;
				object obj2;
				Func<CultivationEffectBase, bool> func2;
				switch (num)
				{
				default:
					Log.Error((string)("[Cultivation]配置有误 所有角色无法跟随日程"));
					return self.IsLeader;
				case 0:
					cultivationCharacterData2 = self;
					obj2 = null;
					func2 = <>c.<>9__15_0;
					if (func2 == null)
					{
						func = func2;
						obj = obj2;
						cultivationCharacterData = cultivationCharacterData2;
						num = 2;
						break;
					}
					goto IL_007e;
				case 2:
					cultivationCharacterData2 = cultivationCharacterData;
					obj2 = obj;
					func2 = (<>c.<>9__15_0 = (CultivationEffectBase x) => ((CultivationEffectBase)(x)).MustNotFollowSchedule != null);
					goto IL_007e;
				case 1:
					{
						return ((CultivationCharacterData)(cultivationCharacterData)).GetStatusEffect((Func<CultivationCharacterStatusData, bool>)(obj), (Func<CultivationEffectBase, bool>)(func)) == null;
					}
					IL_007e:
					func = func2;
					obj = obj2;
					cultivationCharacterData = cultivationCharacterData2;
					num = 1;
					break;
				}
			}
		}

		public static CultivationCharacterRelationData GetRelationToCharacter(this CultivationCharacterData self, cfg.ip_character.IPCharacterEnum targetCharacterIP)
		{
			int num = 0;
			CultivationCharacterRelationData value;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					Dictionary<int, CultivationCharacterRelationData> relationToCharacters = self.RelationToCharacters;
					CultivationCharacterRelationData cultivationCharacterRelationData = new CultivationCharacterRelationData
					{
						RelationValue = 0,
						RelationGrade = (cfg.Cultivation.ERelationGradeType)(1)
					};
					value = cultivationCharacterRelationData;
					relationToCharacters[(int)targetCharacterIP] = cultivationCharacterRelationData;
					break;
				}
				default:
					if (!self.RelationToCharacters.TryGetValue((int)targetCharacterIP, out value))
					{
						goto IL_0055;
					}
					break;
				}
				break;
				IL_0055:
				num = 1;
			}
			return value;
		}

		public static bool IsScheduledAny(this CultivationCharacterData self)
		{
			int num = 0;
			Dictionary<int, int> dictionary = default;
			object obj2 = default;
			CultivationCharacterArrangeData cultivationCharacterArrangeData = default;
			while (true)
			{
				object obj;
				switch (num)
				{
				case 1:
					dictionary = (Dictionary<int, int>)obj2;
					num = ((dictionary != null) ? 3 : 4);
					break;
				case 2:
					obj = null;
					goto IL_008c;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
				{
					CultivationCharacterArrangeData arrangeData = self.ArrangeData;
					if (arrangeData == null)
					{
						cultivationCharacterArrangeData = arrangeData;
						num = 2;
					}
					else
					{
						cultivationCharacterArrangeData = arrangeData;
						num = 5;
					}
					break;
				}
				case 5:
					obj = cultivationCharacterArrangeData.Schedules;
					goto IL_008c;
				case 3:
					{
						Dictionary<int, int>.ValueCollection.Enumerator enumerator = dictionary.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00e2:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 2:
										return (byte)(1) != 0;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_00ad;
									}
									if (enumerator.Current != 0)
									{
										num = 2;
										continue;
									}
									goto IL_00e2;
									continue;
									end_IL_00ad:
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
							_ => (byte)(0) != 0, 
						};
					}
					IL_008c:
					obj2 = obj;
					num = 1;
					break;
				}
			}
		}

		public static bool IsScheduledTarget(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			return (uint)((CultivationCharacterData)(self)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType)) > (uint)(0);
		}

		public static bool IsScheduledTarget(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleID)
		{
			return ((CultivationCharacterData)(self)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType)) == scheduleID;
		}

		public static int GetScheduleID(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 5;
			CultivationCharacterArrangeData cultivationCharacterArrangeData = default;
			Dictionary<int, int> dictionary = default;
			int? num3 = default;
			while (true)
			{
				int? num4;
				switch (num)
				{
				case 4:
				{
					Dictionary<int, int> schedules = cultivationCharacterArrangeData.Schedules;
					if (schedules == null)
					{
						dictionary = schedules;
						num = 2;
					}
					else
					{
						dictionary = schedules;
						num = 3;
					}
					break;
				}
				case 0:
					num4 = null;
					goto IL_0096;
				case 3:
					num4 = dictionary.GetValueOrDefault((int)scheduleType);
					goto IL_0096;
				case 2:
					num4 = null;
					goto IL_0096;
				default:
				{
					CultivationCharacterArrangeData arrangeData = self.ArrangeData;
					if (arrangeData == null)
					{
						cultivationCharacterArrangeData = arrangeData;
						num = 0;
					}
					else
					{
						cultivationCharacterArrangeData = arrangeData;
						num = 4;
					}
					break;
				}
				case 1:
					{
						int? num2 = num3;
						return num2.GetValueOrDefault();
					}
					IL_0096:
					num3 = num4;
					num = 1;
					break;
				}
			}
		}

		public static int GetServerScheduleID(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType)
		{
			int num = 2;
			Dictionary<int, int> dictionary = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					return dictionary.GetValueOrDefault((int)scheduleType);
				}
				Dictionary<int, int> serverScheduleIDs = self.ServerScheduleIDs;
				if (serverScheduleIDs == null)
				{
					dictionary = serverScheduleIDs;
					num = 0;
				}
				else
				{
					dictionary = serverScheduleIDs;
					num = 1;
				}
			}
		}

		internal static void SetScheduleID(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType, int scheduleID)
		{
			int num = 0;
			CultivationCharacterArrangeData arrangeData = default;
			CultivationCharacterData cultivationCharacterData = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					arrangeData.Schedules = new Dictionary<int, int>();
					goto IL_007a;
				default:
					cultivationCharacterData = self;
					if (cultivationCharacterData.ArrangeData == null)
					{
						num = 1;
						break;
					}
					goto IL_00b1;
				case 2:
					self.ArrangeData.Schedules.Remove((int)scheduleType);
					return;
				case 1:
					cultivationCharacterData.ArrangeData = new CultivationCharacterArrangeData
					{
						Schedules = new Dictionary<int, int>()
					};
					goto IL_00b1;
				case 5:
					arrangeData = self.ArrangeData;
					if (arrangeData.Schedules == null)
					{
						num = 3;
						break;
					}
					goto IL_007a;
				case 4:
					{
						self.ArrangeData.Schedules[(int)scheduleType] = scheduleID;
						return;
					}
					IL_007a:
					num = ((scheduleID == 0) ? 2 : 4);
					break;
					IL_00b1:
					num = 5;
					break;
				}
			}
		}

		public static bool GetLiveHostFlag(this CultivationCharacterData self)
		{
			int num = 2;
			CultivationCharacterArrangeData cultivationCharacterArrangeData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				case 1:
					return cultivationCharacterArrangeData.IsLiveHost;
				}
				CultivationCharacterArrangeData arrangeData = self.ArrangeData;
				if (arrangeData == null)
				{
					cultivationCharacterArrangeData = arrangeData;
					num = 0;
				}
				else
				{
					cultivationCharacterArrangeData = arrangeData;
					num = 1;
				}
			}
		}

		public static void SetLiveHostFlag(this CultivationCharacterData self, bool isLiveHost)
		{
			CultivationCharacterData cultivationCharacterData = default;
						goto __obf_state_70_default;
			__obf_state_70_2:
				cultivationCharacterData.ArrangeData = new CultivationCharacterArrangeData
				{
					Schedules = new Dictionary<int, int>()
				};
				goto IL_002a;
			__obf_state_70_default:
				cultivationCharacterData = self;
				if (cultivationCharacterData.ArrangeData == null)
				{
					goto __obf_state_70_2;
				}
				goto IL_002a;
			__obf_state_70_0:
				{
					self.ArrangeData.IsLiveHost = isLiveHost;
					return;
				}
			IL_002a:
				goto __obf_state_70_0;


		}

		[IteratorStateMachine(typeof(<GetArrangedSchedules>d__25))]
		public static IEnumerable<(cfg.Cultivation.ECharacterScheduleType ScheduleType, int ScheduleID)> GetArrangedSchedules(this CultivationCharacterData self)
		{
			return new <GetArrangedSchedules>d__25(-2)
			{
				<>3__self = self
			};
		}

		public static cfg.Cultivation.ECharacterScheduleType GetArrangedScheduleTypes(this CultivationCharacterData self)
		{
			switch (0)
			{
			default:
			{
				cfg.Cultivation.ECharacterScheduleType eCharacterScheduleType = (cfg.Cultivation.ECharacterScheduleType)ExprUtility.Xor((-2097817526), (-2097817525));
				int num;
				using (IEnumerator<(cfg.Cultivation.ECharacterScheduleType, int)> enumerator = ((CultivationCharacterData)(self)).GetArrangedSchedules().GetEnumerator())
				{
					while (true)
					{
						IL_007e:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0048;
								}
								num = 0;
								continue;
							}
							cfg.Cultivation.ECharacterScheduleType item = enumerator.Current.Item1;
							eCharacterScheduleType |= item;
							goto IL_007e;
							continue;
							end_IL_0048:
							break;
						}
						break;
					}
				}
				num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (eCharacterScheduleType != (cfg.Cultivation.ECharacterScheduleType)(1))
						{
							goto IL_00ac;
						}
						break;
					case 0:
						eCharacterScheduleType = (cfg.Cultivation.ECharacterScheduleType)ExprUtility.Xor(((int)eCharacterScheduleType), (1));
						break;
					}
					break;
					IL_00ac:
					num = 0;
				}
				return eCharacterScheduleType;
			}
			}
		}

		public unsafe static bool CanSelectSchedule(this CultivationCharacterData self)
		{
			CultivationCharacterScheduleLockData cultivationCharacterScheduleLockData = default;
						goto __obf_state_71_default;
			__obf_state_71_3:
				return ((CultivationCharacterData)(self)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(8), out *(CultivationCharacterScheduleLockData*)((UIntPtr)(&cultivationCharacterScheduleLockData)));
			__obf_state_71_1:
				if (!((CultivationCharacterData)(self)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(ExprUtility.Add((2018297415), (-2018297411))), out *(CultivationCharacterScheduleLockData*)((UIntPtr)(&cultivationCharacterScheduleLockData))))
				{
					goto __obf_state_71_3;
				}
				goto IL_0039;
			__obf_state_71_default:
				if (!((CultivationCharacterData)(self)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)(2), out *(CultivationCharacterScheduleLockData*)((UIntPtr)(&cultivationCharacterScheduleLockData))))
				{
					goto __obf_state_71_1;
				}
				goto IL_0039;
			__obf_state_71_0:
				{
					return (byte)(1) != 0;
				}
			IL_0039:
				goto __obf_state_71_0;


		}

		public unsafe static bool CanSelectSchedule(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType, out CultivationCharacterScheduleLockData data)
		{
			return ((CultivationCharacterData)(self)).CanSelectSchedule((cfg.Cultivation.ECharacterScheduleType)((int)scheduleType), (-1), out data);
		}

		public static bool CanSelectSchedule(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType, int subScheduleType, out CultivationCharacterScheduleLockData data)
		{
						goto __obf_state_72_default;
			__obf_state_72_1:
				return (byte)(1) != 0;
			__obf_state_72_default:
				data = null;
				if (self.ScheduleLocks != null)
				{
					goto __obf_state_72_2;
				}
				goto IL_002a;
			__obf_state_72_2:
				if (self.ScheduleLocks.TryGetValue((scheduleType, subScheduleType), out data))
				{
					goto __obf_state_72_0;
				}
				goto IL_002a;
			__obf_state_72_0:
				{
					return ((data.LockType == (cfg.Cultivation.ECharacterScheduleLockType)(1)) ? 1 : 0) == 0;
				}
			IL_002a:
				goto __obf_state_72_1;


		}

		public static bool CanCancelSchedule(this CultivationCharacterData self, cfg.Cultivation.ECharacterScheduleType scheduleType, int subScheduleType, out CultivationCharacterScheduleLockData data)
		{
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((data.LockType == (cfg.Cultivation.ECharacterScheduleLockType)2) ? 4 : 3);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				default:
					data = null;
					if (self.ScheduleLocks != null)
					{
						num = 0;
						break;
					}
					goto IL_0026;
				case 3:
					return ((data.LockType == (cfg.Cultivation.ECharacterScheduleLockType)(4)) ? 1 : 0) == 0;
				case 0:
					if (self.ScheduleLocks.TryGetValue((scheduleType, subScheduleType), out data))
					{
						num = 2;
						break;
					}
					goto IL_0026;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0026:
					num = 1;
					break;
				}
			}
		}

		public unsafe static bool TryGetRequiredLiveLock(this CultivationCharacterData self, out CultivationCharacterScheduleLockData data)
		{
			int num = 1;
			CultivationCharacterScheduleLockData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(1) != 0;
				default:
					data = null;
					num = ((self.ScheduleLocks == null) ? 4 : 0);
					break;
				case 0:
					num = (((CultivationCharacterData)(self)).CanCancelSchedule((cfg.Cultivation.ECharacterScheduleType)(2), (-1), out data) ? 3 : 2);
					break;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
				{
					Dictionary<(cfg.Cultivation.ECharacterScheduleType, int), CultivationCharacterScheduleLockData>.ValueCollection.Enumerator enumerator = self.ScheduleLocks.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0156:
							num = 4;
							while (true)
							{
								switch (num)
								{
								case 4:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_00ae;
								case 2:
									if (current.ScheduleType == (cfg.Cultivation.ECharacterScheduleType)2)
									{
										num = 1;
										continue;
									}
									break;
								case 1:
									if (current.LockType != (cfg.Cultivation.ECharacterScheduleLockType)2)
									{
										num = 0;
										continue;
									}
									goto IL_0161;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 0:
									if (current.LockType != (cfg.Cultivation.ECharacterScheduleLockType)(4))
									{
										break;
									}
									goto IL_0161;
								case 5:
									{
										data = current;
										return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
									}
									IL_0161:
									num = 5;
									continue;
								}
								goto IL_0156;
								continue;
								end_IL_00ae:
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
					switch (0)
					{
					default:
						data = null;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
				}
			}
		}

		public static bool IsSwitchingLive(this CultivationCharacterData self, int targetLiveID)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((num2 == targetLiveID) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				num2 = ((CultivationCharacterData)(self)).GetScheduleID((cfg.Cultivation.ECharacterScheduleType)(2));
				num = ((num2 == 0 || targetLiveID == 0) ? 2 : 1);
			}
		}

		public static CultivationCharacterBriefData ToBriefData(this CultivationCharacterData self)
		{
			return new CultivationCharacterBriefData
			{
				IP = self.IP,
				StoryCharacterID = self.StoryCharacterID,
				IsLeader = self.IsLeader,
				Position = self.Position,
				FormInTeam = self.FormInTeam,
				PendantUnlocked = self.PendantUnlocked
			};
		}
	}
}
