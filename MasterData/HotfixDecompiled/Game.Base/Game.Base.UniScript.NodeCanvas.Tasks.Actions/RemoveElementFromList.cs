namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Remove an element from the target list", "")]
	[MemoryPackable(GenerateType.Object)]
	public class RemoveElementFromList<T> : ActionTask, IMemoryPackable<RemoveElementFromList<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class RemoveElementFromListFormatter : MemoryPackFormatter<RemoveElementFromList<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveElementFromList<T> value)
			{
				RemoveElementFromList<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref RemoveElementFromList<T> value)
			{
				RemoveElementFromList<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<List<T>> targetList;

		public BBParameter<T> targetElement;

		protected override string info => ZString.Format("Remove {0} From {1}", targetElement, targetList);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((511522191));
			}
			List<T> value = targetList.value;
			T value2 = targetElement.value;
			if (TraceRt.On)
			{
				TraceRt.WS((141823090));
			}
			value.Remove(value2);
			((ActionTask)(this)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		static RemoveElementFromList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveElementFromList<T>>())
			{
				MemoryPackFormatterProvider.Register(new RemoveElementFromListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<RemoveElementFromList<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<RemoveElementFromList<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref RemoveElementFromList<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref RemoveElementFromList<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : ExprUtility.Xor((-2097817526), (-2097817525)));
				if (b == b2)
				{
					if (value != null)
					{
						isUserDisabled = value._isUserDisabled;
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
						goto IL_010f;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(RemoveElementFromList<T>)), ((b2)), ((b)));
						goto IL_0155;
					}
					isUserDisabled = ((value != null) ? value._isUserDisabled : ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0));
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
						goto IL_010f;
					}
				}
				value = new RemoveElementFromList<T>();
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
			goto IL_0155;
			IL_0155:
			RemoveElementFromList<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_010f:
			value._isUserDisabled = isUserDisabled;
			goto IL_0155;
		}
	}
}
