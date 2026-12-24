namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Check if an element is contained in the target list", "")]
	[MemoryPackable(GenerateType.Object)]
	public class ListContainsElement<T> : ConditionTask, IMemoryPackable<ListContainsElement<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ListContainsElementFormatter : MemoryPackFormatter<ListContainsElement<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ListContainsElement<T> value)
			{
				ListContainsElement<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref ListContainsElement<T> value)
			{
				ListContainsElement<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		[fsSerializeAs("targetList")]
		[MemoryPackOrder(0)]
		public BBParameter<List<T>> targetList;

		[fsSerializeAs("checkElement")]
		[MemoryPackOrder(1)]
		public BBParameter<T> checkElement;

		protected override string info => ZString.Concat(targetList, " contains ", checkElement);

		protected override bool OnCheck()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((236894119));
			}
			return targetList.value.Contains(checkElement.value);
		}

		static ListContainsElement()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<ListContainsElement<T>>())
			{
				MemoryPackFormatterProvider.Register(new ListContainsElementFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<ListContainsElement<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<ListContainsElement<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<List<T>>())
			{
				MemoryPackFormatterProvider.Register(new ListFormatter<T>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ListContainsElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WritePackable(in value.targetList);
			writer.WritePackable(in value.checkElement);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ListContainsElement<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			bool invert = default;
			BBParameter<List<T>> value2;
			BBParameter<T> value3;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? (4) : (4));
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						value2 = value.targetList;
						value3 = value.checkElement;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
						reader.ReadPackable(ref value2);
						reader.ReadPackable(ref value3);
						goto IL_01f1;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)));
					value2 = reader.ReadPackable<BBParameter<List<T>>>();
					value3 = reader.ReadPackable<BBParameter<T>>();
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ListContainsElement<T>)), ((b2)), ((b)));
						goto IL_02c1;
					}
					if (value == null)
					{
						isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						invert = (byte)(0) != 0;
						value2 = null;
						value3 = null;
					}
					else
					{
						isUserDisabled = value._isUserDisabled;
						invert = value.Invert;
						value2 = value.targetList;
						value3 = value.checkElement;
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
										if (b != 4)
										{
										}
									}
								}
							}
						}
						else
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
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
						goto IL_01f1;
					}
				}
				value = new ListContainsElement<T>();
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
						value.targetList = value2;
					}
					if (4 <= b)
					{
						value.checkElement = value3;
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
						value.targetList = value2;
					}
					if (4 <= b)
					{
						value.checkElement = value3;
					}
				}
			}
			goto IL_02c1;
			IL_02c1:
			ListContainsElement<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_01f1:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			value.targetList = value2;
			value.checkElement = value3;
			goto IL_02c1;
		}
	}
}
