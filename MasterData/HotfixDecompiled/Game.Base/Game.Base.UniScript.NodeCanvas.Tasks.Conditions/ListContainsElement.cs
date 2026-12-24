namespace Game.Base.UniScript.NodeCanvas.Tasks.Conditions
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
		public BBParameter<List<T>> targetList;

		public BBParameter<T> checkElement;

		protected override string info => ZString.Concat(targetList, " contains ", checkElement);

		protected override bool OnCheck()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((140308088));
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
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ListContainsElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ListContainsElement<T>? value)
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
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ListContainsElement<T>)), ((b2)), ((b)));
						goto IL_01bd;
					}
					if (value == null)
					{
						isUserDisabled = (byte)(0) != 0;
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
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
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
				value = new ListContainsElement<T>();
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
			goto IL_01bd;
			IL_0146:
			value._isUserDisabled = isUserDisabled;
			value.Invert = invert;
			goto IL_01bd;
			IL_01bd:
			ListContainsElement<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
		}
	}
}
