namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class InsertElementToList<T> : ActionTask, IMemoryPackable<InsertElementToList<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class InsertElementToListFormatter : MemoryPackFormatter<InsertElementToList<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InsertElementToList<T> value)
			{
				InsertElementToList<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref InsertElementToList<T> value)
			{
				InsertElementToList<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<List<T>> targetList;

		public BBParameter<T> targetElement;

		public BBParameter<int> targetIndex;

		protected override string info => ZString.Format("Insert {0} in {1} at {2}", targetElement, targetList, targetIndex);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((388522841));
			}
			int num = ((BBParameter<int>)(targetIndex)).value;
			List<T> value = targetList.value;
			if (num < 0 || num >= value.Count)
			{
				((ActionTask)(this)).EndAction((((byte)(0))) != 0);
				return;
			}
			T value2 = targetElement.value;
			if (TraceRt.On)
			{
				TraceRt.WS((8661709));
			}
			value.Insert(num, value2);
			((ActionTask)(this)).EndAction((((byte)(1))) != 0);
		}

		static InsertElementToList()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<InsertElementToList<T>>())
			{
				MemoryPackFormatterProvider.Register(new InsertElementToListFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<InsertElementToList<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<InsertElementToList<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref InsertElementToList<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref InsertElementToList<T>? value)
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
						goto IL_0106;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(InsertElementToList<T>)), ((b2)), ((b)));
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
						goto IL_0106;
					}
				}
				value = new InsertElementToList<T>();
				if (!MemoryPackSerializer.release)
				{
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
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
			InsertElementToList<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_0106:
			value._isUserDisabled = isUserDisabled;
			goto IL_0155;
		}
	}
}
