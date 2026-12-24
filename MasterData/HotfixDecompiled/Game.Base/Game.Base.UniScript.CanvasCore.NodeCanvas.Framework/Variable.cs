namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[fsUninitialized]
	[SpoofAOT]
	public abstract class Variable
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass49_0
		{
			public Variable <>4__this;

			public Func<object, object> converter;

			internal object <GetGetConverter>b__0()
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
				switch (num)
				{
				case 0:
					return ((Variable)(<>4__this)).value;
				}
				TraceRt.E0((5071771));
				goto IL_0020;
			}

			internal object <GetGetConverter>b__1()
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					return converter(((Variable)(<>4__this)).value);
				}
				TraceRt.E0((460451482));
				goto IL_002f;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass51_0
		{
			public Variable <>4__this;

			public Func<object, object> converter;

			internal void <GetSetConverter>b__0(object x)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((Variable)(<>4__this)).value = (x);
					return;
				}
				TraceRt.E0((288493951));
				goto IL_003a;
			}

			internal void <GetSetConverter>b__1(object x)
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
				switch (num)
				{
				case 0:
					((Variable)(<>4__this)).value = (converter(x));
					return;
				}
				TraceRt.E0((ExprUtility.Xor((348663471), (2603907))));
				goto IL_0020;
			}
		}

		[fsSerializeAs("_name")]
		[MemoryPackOrder(-20)]
		public string _name;

		[fsSerializeAs("_isPublic")]
		[MemoryPackOrder(-19)]
		public bool _isPublic;

		[DevOnly]
		[fsSerializeAs("_debugBoundValue")]
		[MemoryPackOrder(-18)]
		public bool _debugBoundValue;

		[fsSerializeAs("isReadonly")]
		[MemoryPackOrder(-17)]
		public bool isReadonly;

		[fsSerializeAs("isSkillID")]
		[MemoryPackOrder(-16)]
		public bool isSkillID;

		[CompilerGenerated]
		private Action<string> m_onNameChanged;

		[CompilerGenerated]
		private Action<object> m_onValueChanged;

		[CompilerGenerated]
		private Action m_onDestroy;

		public string name
		{
			get
			{
				return _name;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 4;
					goto IL_0008;
				}
				goto IL_0080;
				IL_0080:
				num = 2;
				goto IL_0008;
				IL_0008:
				Variable variable = default;
				object obj = default;
				while (true)
				{
					Variable variable2;
					object obj2;
					switch (num)
					{
					case 2:
						if (_name != value)
						{
							num = 5;
							continue;
						}
						return;
					case 0:
						variable2 = variable;
						obj2 = obj;
						TraceRt.WO((obj2), (397068203));
						goto IL_00cd;
					case 3:
						this.m_onNameChanged(value);
						return;
					case 5:
						variable2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							variable = variable2;
							num = 0;
							continue;
						}
						goto IL_00cd;
					case 1:
						{
							variable._name = (string)obj;
							if (this.m_onNameChanged != null)
							{
								num = 3;
								continue;
							}
							return;
						}
						IL_00cd:
						obj = obj2;
						variable = variable2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((80201978));
				goto IL_0080;
			}
		}

		public string ID => _name;

		public object value
		{
			get
			{
				return ((Variable)(this)).GetValueBoxed();
			}
			set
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
				switch (num)
				{
				case 0:
					((Variable)(this)).SetValueBoxed((value));
					return;
				}
				TraceRt.E0((ExprUtility.Multiply((1702425677), (-775115006))));
				goto IL_0020;
			}
		}

		public bool isExposedPublic
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (((Variable)(this)).isPropertyBound ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!_isPublic) ? 0 : 2);
				}
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_006e;
				IL_006e:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Variable variable = default;
				while (true)
				{
					Variable variable2;
					int num3;
					switch (num)
					{
					case 0:
						variable2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							variable = variable2;
							num = 2;
							continue;
						}
						goto IL_0080;
					case 2:
						variable2 = variable;
						num3 = TraceRt.WI((num2), (164532279));
						goto IL_0080;
					case 1:
						{
							variable._isPublic = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						variable = variable2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((315390567), (value ? 1 : 0));
				goto IL_006e;
			}
		}

		public bool debugBoundValue
		{
			get
			{
				return _debugBoundValue;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_003a;
				IL_003a:
				num = 3;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				Variable variable = default;
				while (true)
				{
					Variable variable2;
					int num3;
					switch (num)
					{
					case 3:
						variable2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							variable = variable2;
							num = 0;
							continue;
						}
						goto IL_0074;
					case 0:
						variable2 = variable;
						num3 = TraceRt.WI((num2), (447020011));
						goto IL_0074;
					case 1:
						{
							variable._debugBoundValue = (byte)num2 != 0;
							return;
						}
						IL_0074:
						num2 = num3;
						variable = variable2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((347701172), (value ? 1 : 0));
				goto IL_003a;
			}
		}

		public bool isPropertyBound => (string.IsNullOrEmpty(((Variable)(this)).propertyPath) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0));

		public abstract bool isDataBound { get; }

		public abstract Type varType { get; }

		public abstract string propertyPath { get; set; }

		public event Action<string> onNameChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<string> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onNameChanged;
						break;
					case 1:
					{
						Action<string> action = action2;
						Action<string> action3 = (Action<string>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onNameChanged, action3, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<string> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onNameChanged;
						break;
					case 0:
					{
						Action<string> action = action2;
						Action<string> action3 = (Action<string>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onNameChanged, action3, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event Action<object> onValueChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<object> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onValueChanged;
						break;
					case 1:
					{
						Action<object> action = action2;
						Action<object> action3 = (Action<object>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onValueChanged, action3, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<object> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<object> action2 = action;
						Action<object> action3 = (Action<object>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onValueChanged, action3, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onValueChanged;
						break;
					}
					num = 0;
				}
			}
		}

		public event Action onDestroy
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onDestroy;
						break;
					case 0:
					{
						Action action = action2;
						Action action3 = (Action)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onDestroy, action3, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action action2 = action;
						Action action3 = (Action)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onDestroy, action3, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onDestroy;
						break;
					}
					num = 1;
				}
			}
		}

		public abstract void BindProperty(MemberInfo prop);

		public abstract void UnBind();

		public abstract object GetValueBoxed();

		public abstract void SetValueBoxed(object value);

		public Variable()
		{
		}

		public Variable(string name, string ID)
		{
			_name = name;
		}

		internal void OnDestroy()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (this.m_onDestroy != null)
					{
						goto IL_0035;
					}
					return;
				case 2:
					this.m_onDestroy();
					return;
				}
				break;
				IL_0035:
				num = 2;
			}
			TraceRt.E0((380838253));
			goto IL_0046;
		}

		public Variable Duplicate(IBlackboard targetBB)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0093;
			IL_0093:
			num = 4;
			goto IL_0008;
			IL_0008:
			Variable variable = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					variable = ((IBlackboard)(targetBB)).AddVariable((string)(text), (Type)(((Variable)(this)).varType));
					if (variable != null)
					{
						num = 5;
						continue;
					}
					goto IL_0117;
				case 0:
					text += ".";
					goto IL_0028;
				case 5:
					((Variable)(variable)).value = (((Variable)(this)).value);
					((Variable)(variable)).propertyPath = (string)(((Variable)(this)).propertyPath);
					((Variable)(variable)).isExposedPublic = ((((Variable)(this)).isExposedPublic ? ((byte)1) : ((byte)0))) != 0;
					goto IL_0117;
				case 3:
					num = (((IBlackboard)(targetBB)).variables.ContainsKey(text) ? 0 : 1);
					continue;
				case 4:
					{
						text = ((Variable)(this)).name;
						goto IL_0028;
					}
					IL_0117:
					return variable;
					IL_0028:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((488524806));
			goto IL_0093;
		}

		public virtual Variable CopyTo(IBlackboard targetBB)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00c1;
			IL_00c1:
			num = 2;
			goto IL_0008;
			IL_0008:
			Variable variable = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Variable)(variable)).value = (((Variable)(this)).value);
					((Variable)(variable)).propertyPath = (string)(((Variable)(this)).propertyPath);
					((Variable)(variable)).isExposedPublic = ((((Variable)(this)).isExposedPublic ? ((byte)1) : ((byte)0))) != 0;
					goto IL_00cc;
				case 2:
					{
						variable = ((IBlackboard)(targetBB)).AddVariable((string)(((Variable)(this)).name), (Type)(((Variable)(this)).varType));
						if (variable != null)
						{
							goto IL_001c;
						}
						goto IL_00cc;
					}
					IL_00cc:
					return variable;
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((376414939));
			goto IL_00c1;
		}

		protected bool HasValueChangeEvent()
		{
			return this.m_onValueChanged != null;
		}

		protected void TryInvokeValueChangeEvent(object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (this.m_onValueChanged != null)
					{
						goto IL_0024;
					}
					return;
				case 2:
					this.m_onValueChanged(value);
					return;
				}
				break;
				IL_0024:
				num = 2;
			}
			TraceRt.E0((222775126));
			goto IL_001c;
		}

		public bool CanConvertTo(Type toType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0037;
			IL_0037:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((Variable)(this)).GetGetConverter((Type)(toType)) != null;
			}
			TraceRt.E0((483611421));
			goto IL_0037;
		}

		public Func<object> GetGetConverter(Type toType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_000b;
			IL_000b:
			<>c__DisplayClass49_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					obj.converter = Game.Base.UniScript.CanvasCore.TypeConverter.Get((Type)(((Variable)(this)).varType), (Type)(toType));
					if (obj.converter != null)
					{
						num = 2;
						continue;
					}
					return null;
				case 0:
					obj = new <>c__DisplayClass49_0();
					obj.<>4__this = this;
					num = (((Type)(toType)).RTIsAssignableFrom((Type)(((Variable)(this)).varType)) ? 4 : 3);
					continue;
				case 4:
					return obj.<GetGetConverter>b__0;
				case 2:
					return obj.<GetGetConverter>b__1;
				}
				break;
			}
			TraceRt.E0((513846098));
			goto IL_002f;
		}

		public bool CanConvertFrom(Type fromType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((Variable)(this)).GetSetConverter((Type)(fromType)) != null;
			}
			TraceRt.E0((184598298));
			goto IL_003a;
		}

		public Action<object> GetSetConverter(Type fromType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00d8;
			IL_00d8:
			num = 2;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass51_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					return obj.<GetSetConverter>b__1;
				case 0:
					return obj.<GetSetConverter>b__0;
				case 2:
					obj = new <>c__DisplayClass51_0();
					obj.<>4__this = this;
					num = (((Type)(((Variable)(this)).varType)).RTIsAssignableFrom((Type)(fromType)) ? 0 : 3);
					continue;
				case 3:
					obj.converter = Game.Base.UniScript.CanvasCore.TypeConverter.Get((Type)(fromType), (Type)(((Variable)(this)).varType));
					if (obj.converter != null)
					{
						num = 4;
						continue;
					}
					return null;
				}
				break;
			}
			TraceRt.E0((226161066));
			goto IL_00d8;
		}

		public override string ToString()
		{
			return ((Variable)(this)).name;
		}
	}
}
