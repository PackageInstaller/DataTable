namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class SetListElement<T> : ActionTask, IMemoryPackable<SetListElement<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SetListElementFormatter : MemoryPackFormatter<SetListElement<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetListElement<T> value)
			{
				SetListElement<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref SetListElement<T> value)
			{
				SetListElement<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<List<T>> targetList;

		public BBParameter<int> index;

		public BBParameter<T> newValue;

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((98186849));
			}
			if (((BBParameter<int>)(index)).value < 0 || ((BBParameter<int>)(index)).value >= targetList.value.Count)
			{
				((ActionTask)(this)).EndAction((((byte)(0))) != 0);
				return;
			}
			List<T> value = targetList.value;
			int num = ((BBParameter<int>)(index)).value;
			T value2 = newValue.value;
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Multiply((-1749210959), (-231758178))));
			}
			value[num] = value2;
			((ActionTask)(this)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		static SetListElement()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<SetListElement<T>>())
			{
				MemoryPackFormatterProvider.Register(new SetListElementFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<SetListElement<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<SetListElement<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SetListElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SetListElement<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						goto IL_00fd;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SetListElement<T>)), ((b2)), ((b)));
						goto IL_014c;
					}
					isUserDisabled = ((value != null) ? value._isUserDisabled : ((byte)(0) != 0));
					if (b != 0)
					{
						if (!MemoryPackSerializer.release)
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != (1))
							{
							}
						}
						else
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							ExprUtility.Xor((-2097817526), (-2097817525));
						}
					}
					if (value != null)
					{
						goto IL_00fd;
					}
				}
				value = new SetListElement<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
				}
				else if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value._isUserDisabled = isUserDisabled;
				}
			}
			goto IL_014c;
			IL_014c:
			SetListElement<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_00fd:
			value._isUserDisabled = isUserDisabled;
			goto IL_014c;
		}
	}
}
