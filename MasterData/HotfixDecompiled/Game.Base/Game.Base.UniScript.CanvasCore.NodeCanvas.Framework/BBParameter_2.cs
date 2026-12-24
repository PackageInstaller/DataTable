namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BBParameter<T> : BBParameter, IMemoryPackable<BBParameter<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BBParameterFormatter : MemoryPackFormatter<BBParameter<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BBParameter<T> value)
			{
				BBParameter<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref BBParameter<T> value)
			{
				BBParameter<T>.Deserialize(ref reader, ref value);
			}
		}

		public T _value;

		public new T value
		{
			get
			{
				if (getter != null)
				{
					return getter();
				}
				if (Threader.applicationIsPlaying && ((BBParameter)(this)).varRef == null && ((BBParameter)(this)).bb != null && !string.IsNullOrEmpty(((BBParameter)(this)).name))
				{
					((BBParameter)(this)).varRef = (Variable)(((IBlackboard)(((BBParameter)(this)).bb)).GetVariable((string)(((BBParameter)(this)).name), (Type)(typeof(T))));
					if (getter == null)
					{
						return default;
					}
					return getter();
				}
				return _value;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((348114274));
				}
				if (setter != null)
				{
					setter(value);
				}
				else
				{
					if (((BBParameter)(this)).isNone)
					{
						return;
					}
					if (((BBParameter)(this)).varRef == null && ((BBParameter)(this)).bb != null && !string.IsNullOrEmpty(((BBParameter)(this)).name))
					{
						if (((BBParameter)(this)).isPresumedDynamic)
						{
							((BBParameter)(this)).varRef = (Variable)(((BBParameter)(this)).PromoteToVariable((IBlackboard)(((BBParameter)(this)).bb)));
							if (setter != null)
							{
								setter(value);
							}
						}
					}
					else
					{
						if (TraceRt.On)
						{
							TraceRt.WS((ExprUtility.Add((276828898), (93294839))));
						}
						_value = value;
					}
				}
			}
		}

		public override Type varType => typeof(T);

		private event Func<T> getter;

		private event Action<T> setter;

		public override int GetValueHash()
		{
			return _value.GetHashCode();
		}

		[MemoryPackConstructor]
		public BBParameter()
		{
		}

		public BBParameter(T value)
		{
			_value = value;
		}

		public override object GetValueBoxed()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((307300846));
			}
			return value;
		}

		public override void SetValueBoxed(object newValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((416276011));
			}
			value = (T)newValue;
		}

		public T GetValue()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((135325586));
			}
			return value;
		}

		public void SetValue(T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((1693372650), (1847737931))));
			}
			this.value = value;
		}

		protected override void SetDefaultValue()
		{
			_value = default;
		}

		protected override void Bind(Variable variable)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((447331704));
			}
			_value = default;
			if (variable == null)
			{
				if (TraceRt.On)
				{
					TraceRt.WO((null), (503390175));
				}
				getter = null;
				if (TraceRt.On)
				{
					TraceRt.WO((null), (ExprUtility.Add((1066262001), (-652706163))));
				}
				setter = null;
			}
			else
			{
				BindGetter(variable);
				BindSetter(variable);
			}
		}

		private bool BindGetter(Variable variable)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((346264561));
			}
			if (variable is Variable<T>)
			{
				Func<T> func = (variable as Variable<T>).GetValue;
				if (TraceRt.On)
				{
					TraceRt.WO((func), (400842649));
				}
				getter = func;
				return (byte)(1) != 0;
			}
			Func<object> convertFunc = ((Variable)(variable)).GetGetConverter((Type)(((BBParameter)(this)).varType));
			if (convertFunc != null)
			{
				Func<T> func2 = () =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((120704834));
					}
					return (T)convertFunc();
				};
				if (TraceRt.On)
				{
					TraceRt.WO((func2), (ExprUtility.Xor((-1513649591), (-1551933057))));
				}
				getter = func2;
				return (byte)(1) != 0;
			}
			return (byte)(0) != 0;
		}

		private bool BindSetter(Variable variable)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((387394949));
			}
			if (variable is Variable<T>)
			{
				Action<T> action = (variable as Variable<T>).SetValue;
				if (TraceRt.On)
				{
					TraceRt.WO((action), (256192331));
				}
				setter = action;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			Action<object> convertFunc = ((Variable)(variable)).GetSetConverter((Type)(((BBParameter)(this)).varType));
			if (convertFunc != null)
			{
				Action<T> action2 = (T value) =>
				{
					if (TraceRt.On)
					{
						TraceRt.E0((84071407));
					}
					convertFunc(value);
				};
				if (TraceRt.On)
				{
					TraceRt.WO((action2), (ExprUtility.Multiply((5953023), (1864997771))));
				}
				setter = action2;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			Action<T> action3 = (T value) =>
			{
			};
			if (TraceRt.On)
			{
				TraceRt.WO((action3), (42492073));
			}
			setter = action3;
			return (byte)(0) != 0;
		}

		public static implicit operator BBParameter<T>(T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((68257179));
			}
			return new BBParameter<T>
			{
				value = value
			};
		}

		static BBParameter()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<BBParameter<T>>())
			{
				MemoryPackFormatterProvider.Register(new BBParameterFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<BBParameter<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<BBParameter<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BBParameter<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BBParameter<T>? obj = value;
			if (obj != null)
			{
				((BBParameter)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteString(value._targetVariableID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BBParameter<T>? value)
		{
			byte b = default;
			string text;
			string text2;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? 2 : 2);
				if (b == b2)
				{
					if (value != null)
					{
						text = value._name;
						text2 = value._targetVariableID;
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						goto IL_0135;
					}
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BBParameter<T>)), ((b2)), ((b)));
						goto IL_01a3;
					}
					if (value == null)
					{
						text = null;
						text2 = null;
					}
					else
					{
						text = value._name;
						text2 = value._targetVariableID;
					}
					if (b != 0)
					{
						if (!MemoryPackSerializer.release)
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 2)
								{
								}
							}
						}
						else
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								_ = 2;
							}
						}
					}
					if (value != null)
					{
						goto IL_0135;
					}
				}
				value = new BBParameter<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._name = text;
					}
					if (2 <= b)
					{
						value._targetVariableID = text2;
					}
				}
				else
				{
					if ((1) <= b)
					{
						value._name = text;
					}
					if (2 <= b)
					{
						value._targetVariableID = text2;
					}
				}
			}
			goto IL_01a3;
			IL_0135:
			value._name = text;
			value._targetVariableID = text2;
			goto IL_01a3;
			IL_01a3:
			BBParameter<T>? obj = value;
			if (obj != null)
			{
				((BBParameter)(obj)).OnAfterDeserialize();
			}
		}
	}
}
