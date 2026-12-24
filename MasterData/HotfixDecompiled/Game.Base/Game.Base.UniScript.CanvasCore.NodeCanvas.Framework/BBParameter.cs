namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[SpoofAOT]
	[fsAutoInstance(true)]
	[fsUninitialized]
	public abstract class BBParameter : ISerializationCollectable, IfsSerializationCallbackReceiver
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass13_0
		{
			public IBlackboard bb;

			internal void <SetBBFields>b__0(object o, fsData d)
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
					case 2:
						((BBParameter)(o as BBParameter)).bb = (IBlackboard)(bb);
						return;
					case 1:
						if (o is BBParameter)
						{
							goto IL_0024;
						}
						return;
					}
					break;
					IL_0024:
					num = 2;
				}
				TraceRt.E0((186845223));
				goto IL_001c;
			}
		}

		[fsSerializeAs("_name")]
		[MemoryPackOrder(-20)]
		public string _name;

		[fsSerializeAs("_targetVariableID")]
		[MemoryPackOrder(-19)]
		public string _targetVariableID;

		private IBlackboard _bb;

		private Variable _varRef;

		[CompilerGenerated]
		private Action<Variable> m_onVariableReferenceChanged;

		public string targetVariableID
		{
			get
			{
				return _targetVariableID;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_006f;
				IL_006f:
				num = 2;
				goto IL_0008;
				IL_0008:
				BBParameter bBParameter = default;
				object obj = default;
				while (true)
				{
					BBParameter bBParameter2;
					object obj2;
					switch (num)
					{
					case 0:
						bBParameter2 = bBParameter;
						obj2 = obj;
						TraceRt.WO((obj2), (237868080));
						goto IL_008c;
					case 2:
						bBParameter2 = this;
						obj2 = value;
						if (TraceRt.On)
						{
							obj = obj2;
							bBParameter = bBParameter2;
							num = 0;
							continue;
						}
						goto IL_008c;
					case 1:
						{
							bBParameter._targetVariableID = (string)obj;
							return;
						}
						IL_008c:
						obj = obj2;
						bBParameter = bBParameter2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Multiply((550527063), (-1883663700))));
				goto IL_006f;
			}
		}

		public Variable varRef
		{
			get
			{
				return _varRef;
			}
			protected set
			{
				int num;
				if (TraceRt.On)
				{
					num = 5;
					goto IL_0008;
				}
				goto IL_003f;
				IL_003f:
				num = 0;
				goto IL_0008;
				IL_0008:
				Variable variable = default;
				BBParameter bBParameter = default;
				while (true)
				{
					BBParameter bBParameter2;
					Variable variable2;
					switch (num)
					{
					case 4:
						bBParameter2 = this;
						variable2 = value;
						if (TraceRt.On)
						{
							variable = variable2;
							bBParameter = bBParameter2;
							num = 2;
							continue;
						}
						goto IL_00ce;
					case 3:
						this.m_onVariableReferenceChanged(value);
						return;
					case 2:
						bBParameter2 = bBParameter;
						variable2 = variable;
						TraceRt.WO((variable2), (231538791));
						goto IL_00ce;
					case 0:
						if (_varRef != value)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						{
							bBParameter._varRef = variable;
							((BBParameter)(this)).Bind((Variable)(value));
							if (this.m_onVariableReferenceChanged != null)
							{
								num = 3;
								continue;
							}
							return;
						}
						IL_00ce:
						variable = variable2;
						bBParameter = bBParameter2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((373914191));
				goto IL_003f;
			}
		}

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
					num = 6;
					goto IL_000b;
				}
				goto IL_009b;
				IL_009b:
				num = 5;
				goto IL_000b;
				IL_000b:
				BBParameter bBParameter5 = default;
				BBParameter bBParameter = default;
				object obj = default;
				object obj4 = default;
				BBParameter bBParameter4 = default;
				while (true)
				{
					BBParameter bBParameter2;
					object obj2;
					BBParameter bBParameter3;
					object obj3;
					switch (num)
					{
					case 3:
						bBParameter2 = bBParameter5;
						obj2 = ((BBParameter)(this)).ResolveReference((IBlackboard)(((BBParameter)(this)).bb), (((byte)(0))) != 0);
						goto IL_0171;
					case 8:
						((BBParameter)(bBParameter)).varRef = (Variable)(obj);
						return;
					case 2:
						bBParameter2 = bBParameter5;
						obj2 = null;
						goto IL_0171;
					case 1:
						bBParameter3 = this;
						obj3 = value;
						if (TraceRt.On)
						{
							obj4 = obj3;
							bBParameter4 = bBParameter3;
							num = 0;
							continue;
						}
						goto IL_014c;
					case 9:
						((BBParameter)(this)).varRef = (Variable)(null);
						((BBParameter)(this)).targetVariableID = (string)(null);
						return;
					case 7:
						if (value == null)
						{
							bBParameter5 = this;
							num = 2;
						}
						else
						{
							bBParameter5 = this;
							num = 3;
						}
						continue;
					case 4:
						bBParameter4._name = (string)obj4;
						num = ((!string.IsNullOrEmpty(value)) ? 7 : 9);
						continue;
					case 0:
						bBParameter3 = bBParameter4;
						obj3 = obj4;
						TraceRt.WO((obj3), (160093968));
						goto IL_014c;
					case 5:
						{
							if (_name != value)
							{
								num = 1;
								continue;
							}
							return;
						}
						IL_0171:
						obj = obj2;
						bBParameter = bBParameter2;
						num = 8;
						continue;
						IL_014c:
						obj4 = obj3;
						bBParameter4 = bBParameter3;
						num = 4;
						continue;
					}
					break;
				}
				TraceRt.E0((273552693));
				goto IL_009b;
			}
		}

		public IBlackboard bb
		{
			get
			{
				return _bb;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 7;
					goto IL_000b;
				}
				goto IL_0037;
				IL_0037:
				num = 4;
				goto IL_000b;
				IL_000b:
				BBParameter bBParameter5 = default;
				IBlackboard blackboard2 = default;
				BBParameter bBParameter3 = default;
				BBParameter bBParameter = default;
				object obj = default;
				while (true)
				{
					BBParameter bBParameter4;
					IBlackboard blackboard;
					BBParameter bBParameter2;
					object obj2;
					switch (num)
					{
					case 5:
						bBParameter5._bb = blackboard2;
						goto IL_0088;
					case 4:
						if (_bb != value)
						{
							num = 0;
							continue;
						}
						goto IL_0088;
					case 0:
						bBParameter4 = this;
						blackboard = value;
						if (TraceRt.On)
						{
							blackboard2 = blackboard;
							bBParameter5 = bBParameter4;
							num = 8;
							continue;
						}
						goto IL_0105;
					case 8:
						bBParameter4 = bBParameter5;
						blackboard = blackboard2;
						TraceRt.WO((blackboard), (521178127));
						goto IL_0105;
					case 3:
						if (value == null)
						{
							bBParameter3 = this;
							num = 1;
						}
						else
						{
							bBParameter3 = this;
							num = 6;
						}
						continue;
					case 6:
						bBParameter2 = bBParameter3;
						obj2 = ((BBParameter)(this)).ResolveReference((IBlackboard)(_bb), (((byte)(1))) != 0);
						goto IL_012a;
					case 1:
						bBParameter2 = bBParameter3;
						obj2 = null;
						goto IL_012a;
					case 2:
						{
							((BBParameter)(bBParameter)).varRef = (Variable)(obj);
							return;
						}
						IL_012a:
						obj = obj2;
						bBParameter = bBParameter2;
						num = 2;
						continue;
						IL_0088:
						num = 3;
						continue;
						IL_0105:
						blackboard2 = blackboard;
						bBParameter5 = bBParameter4;
						num = 5;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Xor((708364120), (775734119))));
				goto IL_0037;
			}
		}

		public bool useBlackboard
		{
			get
			{
				return ((BBParameter)(this)).name != null;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0067;
				IL_0067:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						((BBParameter)(this)).name = (string)(string.Empty);
						return;
					case 3:
						((BBParameter)(this)).name = (string)(null);
						((BBParameter)(this)).targetVariableID = (string)(null);
						((BBParameter)(this)).varRef = (Variable)(null);
						goto IL_00b9;
					case 4:
						if (((BBParameter)(this)).name == null)
						{
							num = 1;
							continue;
						}
						return;
					case 0:
						{
							if (!value)
							{
								num = 3;
								continue;
							}
							goto IL_00b9;
						}
						IL_00b9:
						if (value)
						{
							num = 4;
							continue;
						}
						return;
					}
					break;
				}
				TraceRt.E1((ExprUtility.Xor((-914945932), (-891120753))), (value ? 1 : 0));
				goto IL_0067;
			}
		}

		public bool isPresumedDynamic
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BBParameter)(this)).name.StartsWith("_");
					case 1:
						return (byte)(0) != 0;
					}
					num = ((((BBParameter)(this)).name == null) ? 1 : 0);
				}
			}
		}

		public bool isNone => ((BBParameter)(this)).name == string.Empty;

		public bool isNull => ObjectUtils.AnyEquals((((BBParameter)(this)).value), (null));

		public bool isNoneOrNull
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((BBParameter)(this)).isNull;
					case 2:
						return (byte)(1) != 0;
					}
					num = ((!((BBParameter)(this)).isNone) ? 0 : 2);
				}
			}
		}

		public bool isDefined => (string.IsNullOrEmpty(((BBParameter)(this)).name) ? 1 : 0) == 0;

		public Type refType
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((BBParameter)(this)).varRef == null)
						{
							return null;
						}
						break;
					case 0:
						return ((Variable)(((BBParameter)(this)).varRef)).varType;
					}
					num = 0;
				}
			}
		}

		public object value
		{
			get
			{
				return ((BBParameter)(this)).GetValueBoxed();
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0038;
				IL_0038:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((BBParameter)(this)).SetValueBoxed((value));
					return;
				}
				TraceRt.E0((0x5B1BAB38 ^ 1114416679));
				goto IL_0038;
			}
		}

		public abstract Type varType { get; }

		public event Action<Variable> onVariableReferenceChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<Variable> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onVariableReferenceChanged;
						break;
					case 0:
					{
						Action<Variable> action = action2;
						Action<Variable> action3 = (Action<Variable>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onVariableReferenceChanged, action3, action);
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
				Action<Variable> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onVariableReferenceChanged;
						break;
					case 1:
					{
						Action<Variable> action = action2;
						Action<Variable> action3 = (Action<Variable>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onVariableReferenceChanged, action3, action);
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
		}

		void IfsSerializationCallbackReceiver.OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((BBParameter)(this)).SetDefaultValue();
					return;
				case 2:
					if (((BBParameter)(this)).useBlackboard)
					{
						goto IL_002c;
					}
					return;
				}
				break;
				IL_002c:
				num = 1;
			}
			TraceRt.E0((0x277E1426 ^ 652478043));
			goto IL_001c;
		}

		void IfsSerializationCallbackReceiver.OnAfterDeserialize()
		{
		}

		[MemoryPackOnSerializing]
		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0069;
			IL_0069:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((BBParameter)(this)).useBlackboard)
					{
						goto IL_001c;
					}
					return;
				case 1:
					((BBParameter)(this)).SetDefaultValue();
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((493585567));
			goto IL_0069;
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_004b;
			IL_004b:
			num = 0;
			goto IL_000b;
			IL_000b:
			List<object> list = default;
			BBParameter bBParameter = default;
			while (true)
			{
				List<object> list2;
				BBParameter bBParameter2;
				switch (num)
				{
				case 3:
					list2 = list;
					bBParameter2 = bBParameter;
					TraceRt.WS((280353649));
					goto IL_00c7;
				case 0:
					if (SerializationContext.Current.allParameters != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					list2 = SerializationContext.Current.allParameters;
					bBParameter2 = this;
					if (TraceRt.On)
					{
						bBParameter = bBParameter2;
						list = list2;
						num = 3;
						continue;
					}
					goto IL_00c7;
				case 4:
					{
						list.Add(bBParameter);
						return;
					}
					IL_00c7:
					bBParameter = bBParameter2;
					list = list2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((1139228385), (-1901698937))));
			goto IL_004b;
		}

		public BBParameter()
		{
		}

		public static BBParameter CreateInstance(Type t, IBlackboard bb)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0054;
			IL_0054:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!(t == null))
					{
						goto IL_001c;
					}
					return null;
				case 0:
				{
					Type typeFromHandle = typeof(BBParameter<>);
					Type[] array = new Type[1];
					array[0] = t;
					BBParameter bBParameter = (BBParameter)Activator.CreateInstance(((Type)(typeFromHandle)).RTMakeGenericType((array)));
					((BBParameter)(bBParameter)).bb = (IBlackboard)(bb);
					return bBParameter;
				}
				}
				break;
				IL_001c:
				num = 0;
			}
			TraceRt.E0((368359475));
			goto IL_0054;
		}

		public static void SetBBFields(object target, IBlackboard bb)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 0;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass13_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					obj = new <>c__DisplayClass13_0();
					obj.bb = bb;
					if (target != null)
					{
						goto IL_004f;
					}
					return;
				case 2:
					JSONSerializer.SerializeAndExecuteNoCycles((Type)(target.GetType()), (target), (Action<object, fsData>)(new Action<object, fsData>(obj.<SetBBFields>b__0)));
					return;
				}
				break;
				IL_004f:
				num = 2;
			}
			TraceRt.E0((186583661));
			goto IL_0060;
		}

		protected abstract void SetDefaultValue();

		protected abstract void Bind(Variable data);

		public abstract object GetValueBoxed();

		public abstract void SetValueBoxed(object value);

		public abstract int GetValueHash();

		public void SetTargetVariable(IBlackboard targetBB, Variable targetVariable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0122;
			IL_0122:
			num = 1;
			goto IL_0008;
			IL_0008:
			object obj4 = default;
			BBParameter bBParameter4 = default;
			object obj2 = default;
			BBParameter bBParameter2 = default;
			while (true)
			{
				BBParameter bBParameter3;
				object obj3;
				BBParameter bBParameter;
				object obj;
				switch (num)
				{
				case 3:
					bBParameter3 = this;
					obj3 = ((Variable)(targetVariable)).ID;
					if (TraceRt.On)
					{
						obj4 = obj3;
						bBParameter4 = bBParameter3;
						num = 6;
						continue;
					}
					goto IL_0145;
				case 1:
					num = ((targetVariable == null) ? 2 : 3);
					continue;
				case 5:
					bBParameter4._targetVariableID = (string)obj4;
					bBParameter = this;
					obj = ((Variable)(targetVariable)).name;
					if (TraceRt.On)
					{
						obj2 = obj;
						bBParameter2 = bBParameter;
						num = 7;
						continue;
					}
					goto IL_0160;
				case 6:
					bBParameter3 = bBParameter4;
					obj3 = obj4;
					TraceRt.WO((obj3), (376186827));
					goto IL_0145;
				case 0:
					bBParameter2._name = (string)obj2;
					((BBParameter)(this)).varRef = (Variable)(((BBParameter)(this)).ResolveReference((IBlackboard)(((BBParameter)(this)).bb), (((byte)(1))) != 0));
					return;
				case 7:
					bBParameter = bBParameter2;
					obj = obj2;
					TraceRt.WO((obj), (ExprUtility.Add((101957778), (374484567))));
					goto IL_0160;
				case 2:
					{
						((BBParameter)(this)).targetVariableID = (string)(null);
						return;
					}
					IL_0145:
					obj4 = obj3;
					bBParameter4 = bBParameter3;
					num = 5;
					continue;
					IL_0160:
					obj2 = obj;
					bBParameter2 = bBParameter;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((339006400));
			goto IL_0122;
		}

		private Variable ResolveReference(IBlackboard targetBlackboard, bool useID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_00e1;
			IL_00e1:
			num = 0;
			goto IL_000b;
			IL_000b:
			Variable variable = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					variable = ((IBlackboard)(targetBlackboard)).GetVariableByID((string)(((BBParameter)(this)).targetVariableID));
					goto IL_0081;
				case 6:
					text = ((BBParameter)(this)).name;
					variable = null;
					if (targetBlackboard == null)
					{
						return null;
					}
					if (useID)
					{
						num = 2;
						continue;
					}
					goto IL_0081;
				case 1:
					if (!string.IsNullOrEmpty(text))
					{
						num = 4;
						continue;
					}
					goto IL_014e;
				case 0:
					if (string.IsNullOrEmpty(((BBParameter)(this)).name))
					{
						num = 3;
						continue;
					}
					goto IL_00ae;
				case 3:
					if (string.IsNullOrEmpty(((BBParameter)(this)).targetVariableID))
					{
						return null;
					}
					goto IL_00ae;
				case 4:
					variable = ((IBlackboard)(targetBlackboard)).GetVariable((string)(text), (Type)(((BBParameter)(this)).varType));
					goto IL_014e;
				case 2:
					{
						if (((BBParameter)(this)).targetVariableID != null)
						{
							num = 7;
							continue;
						}
						goto IL_0081;
					}
					IL_0081:
					if (variable == null)
					{
						num = 1;
						continue;
					}
					goto IL_014e;
					IL_00ae:
					num = 6;
					continue;
					IL_014e:
					return variable;
				}
				break;
			}
			TraceRt.E1((292955526), (useID ? 1 : 0));
			goto IL_00e1;
		}

		public Variable PromoteToVariable(IBlackboard targetBB)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_003f;
			IL_003f:
			num = 5;
			goto IL_0008;
			IL_0008:
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((BBParameter)(this)).varRef = (Variable)(null);
					return null;
				case 1:
					text = ((BBParameter)(this)).name;
					_ = string.Empty;
					num = ((targetBB != null) ? 4 : 0);
					continue;
				case 3:
					((BBParameter)(this)).varRef = (Variable)(null);
					return null;
				case 5:
					num = ((!string.IsNullOrEmpty(((BBParameter)(this)).name)) ? 1 : 3);
					continue;
				case 4:
					((BBParameter)(this)).varRef = (Variable)(((IBlackboard)(targetBB)).AddVariable((string)(text), (Type)(((BBParameter)(this)).varType)));
					((BBParameter)(this)).varRef;
					return ((BBParameter)(this)).varRef;
				}
				break;
			}
			TraceRt.E0((418134063));
			goto IL_003f;
		}

		public sealed override string ToString()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_0008;
			}
			goto IL_00c3;
			IL_00c3:
			num = 8;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (((BBParameter)(this)).isNull)
					{
						return "<b>NULL</b>";
					}
					num = 4;
					continue;
				case 0:
					num = (((BBParameter)(this)).useBlackboard ? 6 : 3);
					continue;
				case 4:
					if (!(((BBParameter)(this)).value is IList))
					{
						num = 5;
						continue;
					}
					goto IL_00b8;
				case 5:
					if (!(((BBParameter)(this)).value is IDictionary))
					{
						num = 1;
						continue;
					}
					goto IL_00b8;
				case 2:
					return ZString.Format((string)("<b>{0}</b>"), (string)(((Type)(((BBParameter)(this)).varType)).FriendlyName((((byte)(0))) != 0)));
				case 8:
					if (((BBParameter)(this)).isNone)
					{
						return "<b>NONE</b>";
					}
					num = 0;
					continue;
				case 6:
					return ZString.Format((string)("<b>${0}</b>"), (string)(((BBParameter)(this)).name));
				case 1:
					{
						return ZString.Format((string)("<b>{0}</b>"), (string)((((BBParameter)(this)).value).ToStringAdvanced()));
					}
					IL_00b8:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((398125212));
			goto IL_00c3;
		}
	}
}
