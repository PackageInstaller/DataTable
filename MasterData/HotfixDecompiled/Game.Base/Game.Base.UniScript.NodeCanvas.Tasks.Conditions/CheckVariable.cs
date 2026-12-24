namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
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
		public BBParameter<T> valueA;

		public BBParameter<T> valueB;

		protected override string info => ZString.Concat(valueA, " == ", valueB);

		protected override bool OnCheck()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((-940133729), (-1526966069))));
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
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CheckVariable<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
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
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
						goto IL_0146;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CheckVariable<T>)), ((b2)), ((b)));
						goto IL_01bd;
					}
					if (value == null)
					{
						isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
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
								}
							}
						}
						else
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != (1))
							{
								((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
								_ = 2;
							}
						}
					}
					if (value != null)
					{
						goto IL_0146;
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
				}
				else
				{
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
				}
			}
			goto IL_01bd;
			IL_0146:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			goto IL_01bd;
			IL_01bd:
			CheckVariable<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
		}
	}
}
