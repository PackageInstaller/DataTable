namespace VGame.Model
{
	public class CultivationAssistCardData
	{
		[CompilerGenerated]
		private sealed class <GetEffectBaseList>d__5 : IEnumerable<CultivationEffectBase>, IEnumerable, IEnumerator<CultivationEffectBase>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationEffectBase <>2__current;

			private int <>l__initialThreadId;

			public CultivationAssistCardData <>4__this;

			private List<CultivationEffectData>.Enumerator <>7__wrap1;

			private List<CultivationEffectBase>.Enumerator <>7__wrap2;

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
			public <GetEffectBaseList>d__5(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				switch (num - ExprUtility.Multiply((907275039), (-252658556)))
				{
				case 1:
				case 5:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((CultivationAssistCardData.<GetEffectBaseList>d__5)(this)).<>m__Finally1();
							break;
						}
					}
				case 0:
				case 6:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((CultivationAssistCardData.<GetEffectBaseList>d__5)(this)).<>m__Finally2();
							break;
						}
					}
				case 2:
				case 3:
				case 4:
					break;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 3;
					CultivationEffectBase current = default;
					CultivationAssistCardData cultivationAssistCardData = default;
					while (true)
					{
						switch (num)
						{
						case 7:
							<>2__current = current;
							<>1__state = 2;
							return (byte)(1) != 0;
						case 10:
						{
							CultivationEffectData current2 = <>7__wrap1.Current;
							<>2__current = current2.Effect;
							<>1__state = 1;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						case 5:
							<>1__state = -1;
							<>7__wrap1 = cultivationAssistCardData._additionalEffects.GetEnumerator();
							<>1__state = -3;
							goto IL_0135;
						case 9:
							num = (<>7__wrap1.MoveNext() ? 10 : 0);
							break;
						case 0:
							((CultivationAssistCardData.<GetEffectBaseList>d__5)(this)).<>m__Finally1();
							<>7__wrap1 = default;
							<>7__wrap2 = cultivationAssistCardData._originEffects.GetEnumerator();
							<>1__state = -4;
							goto IL_0226;
						case 8:
							num = (<>7__wrap2.MoveNext() ? 6 : 1);
							break;
						case 2:
							return (byte)(0) != 0;
						case 11:
							<>1__state = -4;
							goto IL_0226;
						case 6:
							current = <>7__wrap2.Current;
							if (((CultivationEffectBase)(current)).AddStatusEffetInfo == null)
							{
								num = 7;
								break;
							}
							goto IL_0226;
						case 4:
							<>1__state = -3;
							goto IL_0135;
						default:
						{
							int num2 = <>1__state;
							cultivationAssistCardData = <>4__this;
							num = num2 switch
							{
								2 => 11, 
								0 => 5, 
								1 => 4, 
								_ => 2, 
							};
							break;
						}
						case 1:
							{
								((CultivationAssistCardData.<GetEffectBaseList>d__5)(this)).<>m__Finally2();
								<>7__wrap2 = default;
								return (byte)(0) != 0;
							}
							IL_0135:
							num = 9;
							break;
							IL_0226:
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

			private void <>m__Finally2()
			{
				<>1__state = -1;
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
				int num = 0;
				<GetEffectBaseList>d__5 result;
				while (true)
				{
					switch (num)
					{
					case 3:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 1;
							continue;
						}
						goto IL_005b;
					default:
						if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
						{
							num = 3;
							continue;
						}
						goto IL_005b;
					case 2:
						result = new <GetEffectBaseList>d__5(0)
						{
							<>4__this = <>4__this
						};
						break;
					case 1:
						{
							<>1__state = ExprUtility.Multiply((-1691519837), (0));
							result = this;
							break;
						}
						IL_005b:
						num = 2;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationEffectBase>)(this)).GetEnumerator();
			}
		}

		private List<CultivationEffectBase> _originEffects;

		private List<CultivationEffectData> _additionalEffects;

		public int ID;

		public bool ShouldPush;

		public long ActiveTimestamp;

		[IteratorStateMachine(typeof(<GetEffectBaseList>d__5))]
		public IEnumerable<CultivationEffectBase> GetEffectBaseList()
		{
			return new <GetEffectBaseList>d__5(-2)
			{
				<>4__this = this
			};
		}
	}
}
