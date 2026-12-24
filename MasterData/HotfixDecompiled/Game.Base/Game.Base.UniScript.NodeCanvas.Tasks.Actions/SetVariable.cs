namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard")]
	[MemoryPackable(GenerateType.Object)]
	public class SetVariable<T> : ActionTask, IMemoryPackable<SetVariable<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetVariableFormatter : MemoryPackFormatter<SetVariable<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetVariable<T> value)
			{
				SetVariable<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SetVariable<T> value)
			{
				SetVariable<T>.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("valueA")]
		[MemoryPackOrder(0)]
		[BlackboardOnly]
		public BBParameter<T> valueA;

		[fsSerializeAs("valueB")]
		[MemoryPackOrder(1)]
		public BBParameter<T> valueB;

		protected override string info => ZString.Concat(valueA, " = ", valueB);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((431429859));
			}
			valueA.value = valueB.value;
			((ActionTask)(this)).EndAction();
		}

		static SetVariable()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SetVariable<T>>())
			{
				MemoryPackFormatterProvider.Register(new SetVariableFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SetVariable<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SetVariable<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetVariable<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WritePackable(in value.valueA);
			writer.WritePackable(in value.valueB);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetVariable<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			BBParameter<T> value2;
			BBParameter<T> value3;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? 3 : 3);
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						value2 = value.valueA;
						value3 = value.valueB;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						reader.ReadPackable(ref value2);
						reader.ReadPackable(ref value3);
						goto IL_017a;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					value2 = reader.ReadPackable<BBParameter<T>>();
					value3 = reader.ReadPackable<BBParameter<T>>();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetVariable<T>)), ((b2)), ((b)));
						goto IL_0210;
					}
					if (value == null)
					{
						isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						value2 = null;
						value3 = null;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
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
								reader.ReadPackable(ref value2);
								if (b != 2)
								{
									reader.ReadPackable(ref value3);
									if (b != 3)
									{
									}
								}
							}
						}
						else
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
							{
								reader.ReadPackable(ref value2);
								if (b != 2)
								{
									reader.ReadPackable(ref value3);
									_ = 3;
								}
							}
						}
					}
					if (value != null)
					{
						goto IL_017a;
					}
				}
				value = new SetVariable<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.valueA = value2;
					}
					if (3 <= b)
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
						value.valueA = value2;
					}
					if (3 <= b)
					{
						value.valueB = value3;
					}
				}
			}
			goto IL_0210;
			IL_017a:
			value._isUserDisabled = isUserDisabled;
			value.valueA = value2;
			value.valueB = value3;
			goto IL_0210;
			IL_0210:
			SetVariable<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
		}
	}
}
