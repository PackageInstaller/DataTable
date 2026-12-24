namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[MemoryPackable(GenerateType.Object)]
	public class MemoryPackableVariable<T> : Variable<T>, IMemoryPackable<MemoryPackableVariable<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class MemoryPackableVariableFormatter : MemoryPackFormatter<MemoryPackableVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MemoryPackableVariable<T> value)
			{
				MemoryPackableVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref MemoryPackableVariable<T> value)
			{
				MemoryPackableVariable<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("_value")]
		[MemoryPackOrder(-10)]
		[MemoryPackInclude]
		internal T _value;

		public override bool isDataBound
		{
			get
			{
				if (getter == null)
				{
					return setter != null;
				}
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		public override T value
		{
			get
			{
				if (getter == null)
				{
					return _value;
				}
				return getter();
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((83095429));
				}
				if (((Variable)(this)).HasValueChangeEvent())
				{
					object obj = value;
					if (!ObjectUtils.AnyEquals((_value), (obj)))
					{
						if (TraceRt.On)
						{
							TraceRt.WS((282076591));
						}
						_value = value;
						if (setter != null)
						{
							setter(value);
						}
						((Variable)(this)).TryInvokeValueChangeEvent((obj));
					}
				}
				else
				{
					if (TraceRt.On)
					{
						TraceRt.WS((ExprUtility.Multiply((1380901477), (-574622929))));
					}
					_value = value;
					if (setter != null)
					{
						setter(value);
					}
				}
			}
		}

		protected event Func<T> getter;

		protected event Action<T> setter;

		public void BindGetSet(Func<T> _get, Action<T> _set)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((227910474));
			}
			if (TraceRt.On)
			{
				TraceRt.WO((_get), (412042264));
			}
			getter = _get;
			if (TraceRt.On)
			{
				TraceRt.WO((_set), (279340199));
			}
			setter = _set;
		}

		public override void UnBind()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((213265311));
			}
			if (TraceRt.On)
			{
				TraceRt.WO((null), (ExprUtility.Multiply((492000939), (1291684952))));
			}
			_propertyPath = null;
			if (TraceRt.On)
			{
				TraceRt.WO((null), (76165601));
			}
			getter = null;
			if (TraceRt.On)
			{
				TraceRt.WO((null), (184555424));
			}
			setter = null;
		}

		[MemoryPackConstructor]
		public MemoryPackableVariable()
		{
		}

		public MemoryPackableVariable(string name, string ID)
			: base(name, ID)
		{
		}

		static MemoryPackableVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<MemoryPackableVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new MemoryPackableVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<MemoryPackableVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<MemoryPackableVariable<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref MemoryPackableVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 7);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._isPublic);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value._debugBoundValue);
			}
			writer.WriteUnmanaged(in value.isReadonly, in value.isSkillID);
			writer.WriteValue(in value._value);
			writer.WriteString(value._propertyPath);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref MemoryPackableVariable<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 6 : 7);
			bool isPublic = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
			T val;
			string text;
			string text2;
			if (b == b2)
			{
				if (value != null)
				{
					text = value._name;
					isPublic = value._isPublic;
					flag = ((!MemoryPackSerializer.release) ? ((byte)(0) != 0) : value._debugBoundValue);
					flag2 = value.isReadonly;
					flag3 = value.isSkillID;
					val = value._value;
					text2 = value._propertyPath;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
					if (!MemoryPackSerializer.release)
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					reader.ReadValue(ref val);
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_0362;
				}
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
				if (MemoryPackSerializer.release)
				{
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				else
				{
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
				}
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)));
				val = reader.ReadValue<T>();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(MemoryPackableVariable<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					text = null;
					isPublic = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)(0) != 0;
					val = default;
					text2 = null;
				}
				else
				{
					text = value._name;
					isPublic = value._isPublic;
					flag = ((!MemoryPackSerializer.release) ? ((byte)(0) != 0) : value._debugBoundValue);
					flag2 = value.isReadonly;
					flag3 = value.isSkillID;
					val = value._value;
					text2 = value._propertyPath;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
							if (b != 2)
							{
								if (!MemoryPackSerializer.release)
								{
									((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
								}
								if (b != 3)
								{
									((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
										if (b != 5)
										{
											reader.ReadValue(ref val);
											if (b != 6)
											{
												text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
												if (b != 7)
												{
												}
											}
										}
									}
								}
							}
						}
					}
					else
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
							if (b != 2)
							{
								((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
								if (b != 3)
								{
									((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
									if (b != 4)
									{
										reader.ReadValue(ref val);
										if (b != 5)
										{
											text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
											_ = 6;
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_0362;
				}
			}
			value = new MemoryPackableVariable<T>();
			if (!MemoryPackSerializer.release)
			{
				if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value._name = text;
				}
				if (2 <= b)
				{
					value._isPublic = isPublic;
				}
				if (3 <= b)
				{
					value._debugBoundValue = flag;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value.isReadonly = flag2;
				}
				if (5 <= b)
				{
					value.isSkillID = flag3;
				}
				if (6 <= b)
				{
					value._value = val;
				}
				if (7 <= b)
				{
					value._propertyPath = text2;
				}
			}
			else
			{
				if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value._name = text;
				}
				if (2 <= b)
				{
					value._isPublic = isPublic;
				}
				if (3 <= b)
				{
					value.isReadonly = flag2;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value.isSkillID = flag3;
				}
				if (5 <= b)
				{
					value._value = val;
				}
				if (6 <= b)
				{
					value._propertyPath = text2;
				}
			}
			return;
			IL_0362:
			value._name = text;
			value._isPublic = isPublic;
			if (MemoryPackSerializer.release)
			{
				value._debugBoundValue = flag;
			}
			value.isReadonly = flag2;
			value.isSkillID = flag3;
			value._value = val;
			value._propertyPath = text2;
		}
	}
}
