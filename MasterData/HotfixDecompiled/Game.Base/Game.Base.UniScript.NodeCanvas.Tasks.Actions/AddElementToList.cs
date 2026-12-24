namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class AddElementToList<T> : ActionTask, IMemoryPackable<AddElementToList<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AddElementToListFormatter : MemoryPackFormatter<AddElementToList<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddElementToList<T> value)
			{
				AddElementToList<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref AddElementToList<T> value)
			{
				AddElementToList<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<List<T>> targetList;

		public BBParameter<T> targetElement;

		protected override string info => ZString.Format("Add {0} In {1}", targetElement, targetList);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Multiply((843618175), (-1021710965))));
			}
			List<T> value = targetList.value;
			T value2 = targetElement.value;
			if (TraceRt.On)
			{
				TraceRt.WS((489044116));
			}
			value.Add(value2);
			((ActionTask)(this)).EndAction();
		}

		static AddElementToList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<AddElementToList<T>>())
			{
				MemoryPackFormatterProvider.Register(new AddElementToListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<AddElementToList<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<AddElementToList<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddElementToList<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AddElementToList<T>? value)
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
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AddElementToList<T>)), ((b2)), ((b)));
						goto IL_0143;
					}
					isUserDisabled = ((value != null) ? value._isUserDisabled : ((byte)(0) != 0));
					if (b != 0)
					{
						if (!MemoryPackSerializer.release)
						{
							((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
							if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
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
				value = new AddElementToList<T>();
				if (!MemoryPackSerializer.release)
				{
					if ((1) <= b)
					{
						value._isUserDisabled = isUserDisabled;
					}
				}
				else if ((1) <= b)
				{
					value._isUserDisabled = isUserDisabled;
				}
			}
			goto IL_0143;
			IL_0143:
			AddElementToList<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_00fd:
			value._isUserDisabled = isUserDisabled;
			goto IL_0143;
		}
	}
}
