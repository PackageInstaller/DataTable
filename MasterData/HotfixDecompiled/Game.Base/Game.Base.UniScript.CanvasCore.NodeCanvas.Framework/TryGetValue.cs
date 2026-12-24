namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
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
		[fsSerializeAs("targetDictionary")]
		[MemoryPackOrder(0)]
		public BBParameter<Dictionary<string, T>> targetDictionary;

		[RequiredField]
		[fsSerializeAs("key")]
		[MemoryPackOrder(1)]
		public BBParameter<string> key;

		[BlackboardOnly]
		[fsSerializeAs("saveValueAs")]
		[MemoryPackOrder(2)]
		public BBParameter<T> saveValueAs;

		protected override string info => ZString.Format("{0}.TryGetValue({1} as {2})", targetDictionary, key, saveValueAs);

		protected override bool OnCheck()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((72163414));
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
			return (byte)(0) != 0;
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
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, T>>())
			{
				MemoryPackFormatterProvider.Register(new DictionaryFormatter<string, T>());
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
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 5 : 5);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.targetDictionary);
			writer.WritePackable(in value.key);
			writer.WritePackable(in value.saveValueAs);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TryGetValue<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<Dictionary<string, T>> value2;
			BBParameter<string> bBParameter;
			BBParameter<T> value3;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? 5 : 5);
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						value2 = value.targetDictionary;
						bBParameter = value.key;
						value3 = value.saveValueAs;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
						reader.ReadPackable(ref value2);
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
						reader.ReadPackable(ref value3);
						goto IL_023b;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					value2 = reader.ReadPackable<BBParameter<Dictionary<string, T>>>();
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<string>>();
					value3 = reader.ReadPackable<BBParameter<T>>();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TryGetValue<T>)), ((b2)), ((b)));
						goto IL_0348;
					}
					if (value == null)
					{
						isUserDisabled = (byte)(0) != 0;
						invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						value2 = null;
						bBParameter = null;
						value3 = null;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						value2 = value.targetDictionary;
						bBParameter = value.key;
						value3 = value.saveValueAs;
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
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
										if (b != 4)
										{
											reader.ReadPackable(ref value3);
											if (b != 5)
											{
											}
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
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<string>?*)((UIntPtr)(&bBParameter)));
										if (b != 4)
										{
											reader.ReadPackable(ref value3);
											_ = 5;
										}
									}
								}
							}
						}
					}
					if (value != null)
					{
						goto IL_023b;
					}
				}
				value = new TryGetValue<T>();
				if (!MemoryPackSerializer.release)
				{
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
					if (2 <= b)
					{
						value.Invert = invert;
					}
					if (3 <= b)
					{
						value.targetDictionary = value2;
					}
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						value.key = bBParameter;
					}
					if (5 <= b)
					{
						value.saveValueAs = value3;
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
						value.targetDictionary = value2;
					}
					if (4 <= b)
					{
						value.key = bBParameter;
					}
					if (5 <= b)
					{
						value.saveValueAs = value3;
					}
				}
			}
			goto IL_0348;
			IL_0348:
			TryGetValue<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_023b:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			value.targetDictionary = value2;
			value.key = bBParameter;
			value.saveValueAs = value3;
			goto IL_0348;
		}
	}
}
