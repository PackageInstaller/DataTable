namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class PickListElement<T> : ActionTask, IMemoryPackable<PickListElement<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PickListElementFormatter : MemoryPackFormatter<PickListElement<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PickListElement<T> value)
			{
				PickListElement<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref PickListElement<T> value)
			{
				PickListElement<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<List<T>> targetList;

		public BBParameter<int> index;

		[BlackboardOnly]
		public BBParameter<T> saveAs;

		protected override string info => ZString.Format("{0} = {1} [{2}]", saveAs, targetList, index);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((118576830));
			}
			if (((BBParameter<int>)(index)).value < 0 || ((BBParameter<int>)(index)).value >= targetList.value.Count)
			{
				((ActionTask)(this)).EndAction((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			saveAs.value = targetList.value[((BBParameter<int>)(index)).value];
			((ActionTask)(this)).EndAction((((byte)(1))) != 0);
		}

		static PickListElement()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<PickListElement<T>>())
			{
				MemoryPackFormatterProvider.Register(new PickListElementFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<PickListElement<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<PickListElement<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PickListElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PickListElement<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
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
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(PickListElement<T>)), ((b2)), ((b)));
						goto IL_0155;
					}
					isUserDisabled = ((value != null) ? value._isUserDisabled : ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0));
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
							_ = 1;
						}
					}
					if (value != null)
					{
						goto IL_00fd;
					}
				}
				value = new PickListElement<T>();
				if (!MemoryPackSerializer.release)
				{
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
				}
				else if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value._isUserDisabled = isUserDisabled;
				}
			}
			goto IL_0155;
			IL_0155:
			PickListElement<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_00fd:
			value._isUserDisabled = isUserDisabled;
			goto IL_0155;
		}
	}
}
