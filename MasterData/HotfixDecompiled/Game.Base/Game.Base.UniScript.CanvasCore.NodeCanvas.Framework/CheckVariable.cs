namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[Game.Base.UniScript.CanvasCore.Design.Description("It's best to use the respective Condition for a type if existant since they support operations as well", "")]
	[MemoryPackable(GenerateType.Object)]
	public class CheckVariable<T> : ConditionTask, IMemoryPackable<CheckVariable<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CheckVariableFormatter : MemoryPackFormatter<CheckVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckVariable<T> value)
			{
				CheckVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref CheckVariable<T> value)
			{
				CheckVariable<T>.Deserialize(ref reader, ref value);
			}
		}

		[BlackboardOnly]
		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		public BBParameter<T> valueA;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(1)]
		public BBParameter<T> valueB;

		protected override string info => ZString.Concat(valueA, " == ", valueB);

		protected override bool OnCheck()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((82158474));
			}
			return ObjectUtils.AnyEquals((valueA.value), (valueB.value));
		}

		static CheckVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<CheckVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new CheckVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<CheckVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<CheckVariable<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CheckVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.valueA);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckVariable<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<T> value2;
			BBParameter<T> value3;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : ExprUtility.Add((2018297415), (-2018297411)));
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						value2 = value.valueA;
						value3 = value.valueB;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
						reader.ReadPackable(ref value2);
						reader.ReadPackable(ref value3);
						goto IL_0203;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					value2 = reader.ReadPackable<BBParameter<T>>();
					value3 = reader.ReadPackable<BBParameter<T>>();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckVariable<T>)), ((b2)), ((b)));
						goto IL_02dc;
					}
					if (value == null)
					{
						isUserDisabled = (byte)(0) != 0;
						invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						value2 = null;
						value3 = null;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						value2 = value.valueA;
						value3 = value.valueB;
					}
					if (b != 0)
					{
						if (!MemoryPackSerializer.release)
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != (1))
							{
								((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
								if (b != 2)
								{
									reader.ReadPackable(ref value2);
									if (b != 3)
									{
										reader.ReadPackable(ref value3);
										if (b != ExprUtility.Add((2018297415), (-2018297411)))
										{
										}
									}
								}
							}
						}
						else
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != (1))
							{
								((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
								if (b != 2)
								{
									reader.ReadPackable(ref value2);
									if (b != 3)
									{
										reader.ReadPackable(ref value3);
										_ = 4;
									}
								}
							}
						}
					}
					if (value != null)
					{
						goto IL_0203;
					}
				}
				value = new CheckVariable<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
					if (3 <= b)
					{
						value.valueA = value2;
					}
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						value.valueB = value3;
					}
				}
				else
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
					if (3 <= b)
					{
						value.valueA = value2;
					}
					if (4 <= b)
					{
						value.valueB = value3;
					}
				}
			}
			goto IL_02dc;
			IL_02dc:
			CheckVariable<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_0203:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			value.valueA = value2;
			value.valueB = value3;
			goto IL_02dc;
		}
	}
}
