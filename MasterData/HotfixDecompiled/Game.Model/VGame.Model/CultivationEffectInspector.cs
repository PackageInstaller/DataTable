namespace VGame.Model
{
	public class CultivationEffectInspector : ICultivationEffectInspector, IDisposable
	{
		[CompilerGenerated]
		private sealed class <IsChanged>d__4 : IEnumerable<CultivationEffectSource>, IEnumerable, IEnumerator<CultivationEffectSource>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationEffectSource <>2__current;

			private int <>l__initialThreadId;

			public CultivationEffectInspector <>4__this;

			private ECultivationEffectInspectType inspectTypes;

			public ECultivationEffectInspectType <>3__inspectTypes;

			private Dictionary<CultivationEffectSource, ECultivationEffectInspectType>.Enumerator <>7__wrap1;

			CultivationEffectSource IEnumerator<CultivationEffectSource>.Current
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
			public <IsChanged>d__4(int <>1__state)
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
					case 1:
						if (num2 == (1))
						{
							goto IL_0048;
						}
						return;
					default:
						{
							num2 = <>1__state;
							if (num2 != -3)
							{
								break;
							}
							goto IL_0048;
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
								((CultivationEffectInspector.<IsChanged>d__4)(this)).<>m__Finally1();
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
					int num = 8;
					CultivationEffectSource cultivationEffectSource2 = default;
					int num2 = default;
					CultivationEffectInspector cultivationEffectInspector = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							<>1__state = -3;
							goto IL_0144;
						case 0:
							<>2__current = cultivationEffectSource2;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						default:
							num2 = <>1__state;
							cultivationEffectInspector = <>4__this;
							num = ((num2 == 0) ? 3 : 5);
							break;
						case 6:
							return (byte)(0) != 0;
						case 4:
						{
							ECultivationEffectInspectType eCultivationEffectInspectType2;
							(cultivationEffectSource2, eCultivationEffectInspectType2) = <>7__wrap1.Current;
							if (((CultivationEffectInspector)(cultivationEffectInspector)).AnyChanged((ECultivationEffectInspectType)((int)inspectTypes), (ECultivationEffectInspectType)((int)eCultivationEffectInspectType2)))
							{
								num = 0;
								break;
							}
							goto IL_0144;
						}
						case 3:
							<>1__state = -1;
							<>7__wrap1 = cultivationEffectInspector._changes.GetEnumerator();
							<>1__state = -3;
							goto IL_0144;
						case 1:
							num = (<>7__wrap1.MoveNext() ? 4 : 7);
							break;
						case 5:
							num = ((num2 == (1)) ? 2 : 6);
							break;
						case 7:
							{
								((CultivationEffectInspector.<IsChanged>d__4)(this)).<>m__Finally1();
								<>7__wrap1 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0144:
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
			IEnumerator<CultivationEffectSource> IEnumerable<CultivationEffectSource>.GetEnumerator()
			{
				<IsChanged>d__4 obj = default;
								goto __obf_state_1185_default;
				__obf_state_1185_3:
					<>1__state = 0;
					obj = this;
					goto IL_003f;
				__obf_state_1185_4:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_1185_3;
					}
					goto IL_009a;
				__obf_state_1185_2:
					obj = new <IsChanged>d__4(0)
					{
						<>4__this = <>4__this
					};
					goto IL_003f;
				__obf_state_1185_default:
					if (<>1__state == -2)
					{
						goto __obf_state_1185_4;
					}
					goto IL_009a;
				__obf_state_1185_1:
					{
						obj.inspectTypes = <>3__inspectTypes;
						return obj;
					}
				IL_003f:
					goto __obf_state_1185_1;
				IL_009a:
					goto __obf_state_1185_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationEffectSource>)(this)).GetEnumerator();
			}
		}

		private readonly Dictionary<CultivationEffectSource, ECultivationEffectInspectType> _changes;

		private readonly List<ECultivationEffectInspectType> _types;

		private readonly ECultivationEffectInspectType _all;

		public CultivationEffectInspector()
		{
			switch (0)
			{
			default:
			{
				base..ctor();
				_changes = new Dictionary<CultivationEffectSource, ECultivationEffectInspectType>();
				_types = new List<ECultivationEffectInspectType>();
				_all = (ECultivationEffectInspectType)(0);
				IEnumerator enumerator = Enum.GetValues(typeof(ECultivationEffectInspectType)).GetEnumerator();
				try
				{
					ECultivationEffectInspectType eCultivationEffectInspectType = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								_types.Add(eCultivationEffectInspectType);
								_all |= eCultivationEffectInspectType;
								break;
							default:
								eCultivationEffectInspectType = (ECultivationEffectInspectType)enumerator.Current;
								if (eCultivationEffectInspectType != ECultivationEffectInspectType.None)
								{
									num = 2;
									continue;
								}
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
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
						if (enumerator is IDisposable disposable)
						{
							disposable.Dispose();
						}
						break;
					}
				}
			}
			}
		}

		[IteratorStateMachine(typeof(<IsChanged>d__4))]
		public IEnumerable<CultivationEffectSource> IsChanged(ECultivationEffectInspectType inspectTypes)
		{
			return new <IsChanged>d__4(-2)
			{
				<>4__this = this,
				<>3__inspectTypes = inspectTypes
			};
		}

		public void Validate(CultivationEffectSourceType effectSource, cfg.ip_character.IPCharacterEnum characterIP, IEnumerable<CultivationEffectData> effects)
		{
			if (effects == null)
			{
				return;
			}
			int num = 0;
			CultivationEffectSource cultivationEffectSource = default;
			ECultivationEffectInspectType current2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					cultivationEffectSource = new CultivationEffectSource(effectSource, characterIP);
					if (((CultivationEffectInspector)(this)).CanStopValidate((cultivationEffectSource)))
					{
						return;
					}
					break;
				case 1:
				{
					using IEnumerator<CultivationEffectData> enumerator = effects.GetEnumerator();
					do
					{
						num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
							{
								if (!enumerator.MoveNext())
								{
									return;
								}
								switch (0)
								{
								}
								CultivationEffectData current = enumerator.Current;
								List<ECultivationEffectInspectType>.Enumerator enumerator2 = _types.GetEnumerator();
								try
								{
									while (true)
									{
										IL_00d2:
										num = 3;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!_changes.TryAdd(cultivationEffectSource, current2))
												{
													num = 2;
													continue;
												}
												break;
											case 2:
												_changes[cultivationEffectSource] |= current2;
												break;
											default:
												current2 = enumerator2.Current;
												if (CultivationEffectSnapshotUtil.ShouldInspectEffect((ECultivationEffectInspectType)((int)current2), (CultivationEffectBase)(current.Effect)))
												{
													num = 0;
													continue;
												}
												break;
											case 3:
												if (enumerator2.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_0093;
											}
											goto IL_00d2;
											continue;
											end_IL_0093:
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
								num = 1;
								continue;
							}
							}
							break;
						}
					}
					while (!((CultivationEffectInspector)(this)).CanStopValidate((cultivationEffectSource)));
					return;
				}
				}
				num = 1;
			}
		}

		private bool AnyChanged(ECultivationEffectInspectType inspectTypes, ECultivationEffectInspectType changedTypes)
		{
			switch (0)
			{
			default:
			{
				List<ECultivationEffectInspectType>.Enumerator enumerator = _types.GetEnumerator();
				try
				{
					ECultivationEffectInspectType current = default;
					while (true)
					{
						IL_0095:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (changedTypes.HasFlag(current))
								{
									num = 0;
									continue;
								}
								break;
							default:
								current = enumerator.Current;
								if (inspectTypes.HasFlag(current))
								{
									num = 3;
									continue;
								}
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_002e;
								}
								num = 1;
								continue;
							case 0:
								return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							goto IL_0095;
							continue;
							end_IL_002e:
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
			}
		}

		private ECultivationEffectInspectType GetChangeDetail(ECultivationEffectInspectType inspectTypes, ECultivationEffectInspectType changedTypes)
		{
			switch (0)
			{
			default:
			{
				ECultivationEffectInspectType eCultivationEffectInspectType = (ECultivationEffectInspectType)(0);
				List<ECultivationEffectInspectType>.Enumerator enumerator = _types.GetEnumerator();
				try
				{
					ECultivationEffectInspectType current = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
								current = enumerator.Current;
								if (inspectTypes.HasFlag(current))
								{
									num = 1;
									continue;
								}
								break;
							case 3:
								eCultivationEffectInspectType |= current;
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return eCultivationEffectInspectType;
							case 1:
								if (changedTypes.HasFlag(current))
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
			}
		}

		private bool CanStopValidate(CultivationEffectSource source)
		{
			int num = 2;
			ECultivationEffectInspectType value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return value == _all;
				case 0:
					return (byte)(0) != 0;
				}
				num = ((!_changes.TryGetValue(source, out value)) ? 0 : 1);
			}
		}

		public void Dispose()
		{
			_changes.Clear();
			_types.Clear();
		}
	}
}
