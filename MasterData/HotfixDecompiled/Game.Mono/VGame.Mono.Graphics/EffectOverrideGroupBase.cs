namespace VGame.Mono.Graphics
{
	[Serializable]
	public abstract class EffectOverrideGroupBase
	{
		[CompilerGenerated]
		private sealed class <GetMaterialTypeDropdown>d__2 : IEnumerable<ValueDropdownItem<CharMaterialController.MaterialType>>, IEnumerable, IEnumerator<ValueDropdownItem<CharMaterialController.MaterialType>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<CharMaterialController.MaterialType> <>2__current;

			private int <>l__initialThreadId;

			public EffectOverrideGroupBase <>4__this;

			private IEnumerator<ValueDropdownItem<CharMaterialController.MaterialType>> <>7__wrap1;

			ValueDropdownItem<CharMaterialController.MaterialType> IEnumerator<ValueDropdownItem<CharMaterialController.MaterialType>>.Current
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
			public <GetMaterialTypeDropdown>d__2(int <>1__state)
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
								((EffectOverrideGroupBase.<GetMaterialTypeDropdown>d__2)(this)).<>m__Finally1();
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
					int num = 5;
					int num2 = default;
					EffectOverrideGroupBase effectOverrideGroupBase = default;
					while (true)
					{
						switch (num)
						{
						case 1:
						{
							ValueDropdownItem<CharMaterialController.MaterialType> current = <>7__wrap1.Current;
							<>2__current = current;
							<>1__state = 1;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						case 4:
							num = ((!<>7__wrap1.MoveNext()) ? 6 : 1);
							break;
						case 8:
							<>1__state = -3;
							goto IL_0104;
						case 0:
							num = ((num2 != (1)) ? 3 : 8);
							break;
						case 2:
							<>1__state = -1;
							num = ((UnityEngine.Object)(effectOverrideGroupBase.Owner) == (UnityEngine.Object)(null) ? 9 : 7);
							break;
						case 9:
							return (byte)(0) != 0;
						default:
							num2 = <>1__state;
							effectOverrideGroupBase = <>4__this;
							num = ((num2 != 0) ? 0 : 2);
							break;
						case 3:
							return (byte)(0) != 0;
						case 7:
							<>7__wrap1 = ((CharMaterialController)(effectOverrideGroupBase.Owner)).GetMaterialTypeDropdownFor().GetEnumerator();
							<>1__state = -3;
							goto IL_0104;
						case 6:
							{
								((EffectOverrideGroupBase.<GetMaterialTypeDropdown>d__2)(this)).<>m__Finally1();
								<>7__wrap1 = null;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_0104:
							num = 4;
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						<>1__state = -1;
						if (<>7__wrap1 != null)
						{
							break;
						}
						return;
					case 1:
						<>7__wrap1.Dispose();
						return;
					}
					num = 1;
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<CharMaterialController.MaterialType>> IEnumerable<ValueDropdownItem<CharMaterialController.MaterialType>>.GetEnumerator()
			{
				int num = 3;
				<GetMaterialTypeDropdown>d__2 result;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 2;
							continue;
						}
						goto IL_005a;
					default:
						if (<>1__state == -2)
						{
							num = 0;
							continue;
						}
						goto IL_005a;
					case 2:
						<>1__state = 0;
						result = this;
						break;
					case 1:
						{
							result = new <GetMaterialTypeDropdown>d__2(ExprUtility.Multiply((-1691519837), (0)))
							{
								<>4__this = <>4__this
							};
							break;
						}
						IL_005a:
						num = 1;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<CharMaterialController.MaterialType>>)(this)).GetEnumerator();
			}
		}

		[SerializeField]
		public List<CharMaterialController.MaterialType> TargetMaterialTypes = new List<CharMaterialController.MaterialType>();

		[NonSerialized]
		public CharMaterialController Owner;

		[IteratorStateMachine(typeof(<GetMaterialTypeDropdown>d__2))]
		private IEnumerable<ValueDropdownItem<CharMaterialController.MaterialType>> GetMaterialTypeDropdown()
		{
			return new <GetMaterialTypeDropdown>d__2(ExprUtility.Multiply((-996003215), (1729716958)))
			{
				<>4__this = this
			};
		}

		private void OnTargetMaterialTypesChanged()
		{
			int num = 0;
			CharMaterialController charMaterialController = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					((CharMaterialController)(charMaterialController)).MarkOverrideBindingsDirty();
					return;
				}
				CharMaterialController owner = Owner;
				if ((object)owner == null)
				{
					charMaterialController = owner;
					num = 2;
				}
				else
				{
					charMaterialController = owner;
					num = 1;
				}
			}
		}
	}
}
