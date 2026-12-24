namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[MemoryPackable(GenerateType.Object)]
	public class NonMemoryPackableVariable<T> : Variable<T>, IMemoryPackable<NonMemoryPackableVariable<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class NonMemoryPackableVariableFormatter : MemoryPackFormatter<NonMemoryPackableVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NonMemoryPackableVariable<T> value)
			{
				NonMemoryPackableVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref NonMemoryPackableVariable<T> value)
			{
				NonMemoryPackableVariable<T>.Deserialize(ref reader, ref value);
			}
		}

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
					TraceRt.E0((446990000));
				}
				if (((Variable)(this)).HasValueChangeEvent())
				{
					object obj = value;
					if (!ObjectUtils.AnyEquals((_value), (obj)))
					{
						if (TraceRt.On)
						{
							TraceRt.WS((189385574));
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
						TraceRt.WS((186729082));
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
				TraceRt.E0((27794650 ^ 0x10D4092B));
			}
			if (TraceRt.On)
			{
				TraceRt.WO((_get), (158937727));
			}
			getter = _get;
			if (TraceRt.On)
			{
				TraceRt.WO((_set), (404031375));
			}
			setter = _set;
		}

		public override void UnBind()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((208441590));
			}
			if (TraceRt.On)
			{
				TraceRt.WO((null), (328216312));
			}
			_propertyPath = null;
			if (TraceRt.On)
			{
				TraceRt.WO((null), (131554642));
			}
			getter = null;
			if (TraceRt.On)
			{
				TraceRt.WO((null), (389161077));
			}
			setter = null;
		}

		[MemoryPackConstructor]
		public NonMemoryPackableVariable()
		{
		}

		public NonMemoryPackableVariable(string name, string ID)
			: base(name, ID)
		{
		}

		static NonMemoryPackableVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<NonMemoryPackableVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new NonMemoryPackableVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<NonMemoryPackableVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<NonMemoryPackableVariable<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NonMemoryPackableVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 5 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._name);
			writer.WriteUnmanaged(in value._isPublic);
			if (!MemoryPackSerializer.release)
			{
				writer.WriteUnmanaged(in value._debugBoundValue);
			}
			writer.WriteUnmanaged(in value.isReadonly, in value.isSkillID);
			writer.WriteString(value._propertyPath);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NonMemoryPackableVariable<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 5 : 6);
			bool isPublic = default;
			bool flag = default;
			bool flag2 = default;
			bool flag3 = default;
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
					text2 = value._propertyPath;
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
					if (!MemoryPackSerializer.release)
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_032a;
				}
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isPublic)));
				if (MemoryPackSerializer.release)
				{
					flag = (byte)(0) != 0;
				}
				else
				{
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
				}
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&flag2)), out *(bool*)((UIntPtr)(&flag3)));
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NonMemoryPackableVariable<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					text = null;
					isPublic = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					flag3 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					text2 = null;
				}
				else
				{
					text = value._name;
					isPublic = value._isPublic;
					flag = ((!MemoryPackSerializer.release) ? ((byte)(0) != 0) : value._debugBoundValue);
					flag2 = value.isReadonly;
					flag3 = value.isSkillID;
					text2 = value._propertyPath;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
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
									if (b != ExprUtility.Add((2018297415), (-2018297411)))
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag3)));
										if (b != 5)
										{
											text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
											if (b != 6)
											{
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
									if (b != ExprUtility.Add((2018297415), (-2018297411)))
									{
										text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
										_ = 5;
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_032a;
				}
			}
			value = new NonMemoryPackableVariable<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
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
				if (4 <= b)
				{
					value.isReadonly = flag2;
				}
				if (5 <= b)
				{
					value.isSkillID = flag3;
				}
				if (6 <= b)
				{
					value._propertyPath = text2;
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
					value._isPublic = isPublic;
				}
				if (3 <= b)
				{
					value.isReadonly = flag2;
				}
				if (4 <= b)
				{
					value.isSkillID = flag3;
				}
				if (5 <= b)
				{
					value._propertyPath = text2;
				}
			}
			return;
			IL_032a:
			value._name = text;
			value._isPublic = isPublic;
			if (MemoryPackSerializer.release)
			{
				value._debugBoundValue = flag;
			}
			value.isReadonly = flag2;
			value.isSkillID = flag3;
			value._propertyPath = text2;
		}
	}
}
