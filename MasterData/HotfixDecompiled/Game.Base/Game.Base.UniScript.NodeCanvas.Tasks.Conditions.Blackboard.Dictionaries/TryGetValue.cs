namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions.Blackboard.Dictionaries
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Dictionaries")]
	[MemoryPackable(GenerateType.Object)]
	public class TryGetValue<T> : ConditionTask, IMemoryPackable<TryGetValue<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TryGetValueFormatter : MemoryPackFormatter<TryGetValue<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TryGetValue<T> value)
			{
				TryGetValue<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref TryGetValue<T> value)
			{
				TryGetValue<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<Dictionary<string, T>> targetDictionary;

		[RequiredField]
		public BBParameter<string> key;

		[BlackboardOnly]
		public BBParameter<T> saveValueAs;

		protected override string info => ZString.Format("{0}.TryGetValue({1} as {2})", targetDictionary, key, saveValueAs);

		protected override bool OnCheck()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x4866CFE3 ^ 1460955299));
			}
			if (targetDictionary.value == null)
			{
				return (byte)(0) != 0;
			}
			if (targetDictionary.value.TryGetValue(((BBParameter<string>)(key)).value, out var value))
			{
				saveValueAs.value = value;
				return (byte)(1) != 0;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		static TryGetValue()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<TryGetValue<T>>())
			{
				MemoryPackFormatterProvider.Register(new TryGetValueFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<TryGetValue<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<TryGetValue<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TryGetValue<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TryGetValue<T>? value)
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
						goto IL_013d;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TryGetValue<T>)), ((b2)), ((b)));
						goto IL_01ab;
					}
					if (value == null)
					{
						isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						invert = (byte)(0) != 0;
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
						goto IL_013d;
					}
				}
				value = new TryGetValue<T>();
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
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
				}
			}
			goto IL_01ab;
			IL_013d:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			goto IL_01ab;
			IL_01ab:
			TryGetValue<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
		}
	}
}
