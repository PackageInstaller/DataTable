namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class GetIndexOfElement<T> : ActionTask, IMemoryPackable<GetIndexOfElement<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetIndexOfElementFormatter : MemoryPackFormatter<GetIndexOfElement<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetIndexOfElement<T> value)
			{
				GetIndexOfElement<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetIndexOfElement<T> value)
			{
				GetIndexOfElement<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		[BlackboardOnly]
		public BBParameter<List<T>> targetList;

		public BBParameter<T> targetElement;

		[BlackboardOnly]
		public BBParameter<int> saveIndexAs;

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((184165102));
			}
			((BBParameter<int>)(saveIndexAs)).value = (targetList.value.IndexOf(targetElement.value));
			((ActionTask)(this)).EndAction((((byte)(1))) != 0);
		}

		static GetIndexOfElement()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetIndexOfElement<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetIndexOfElementFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetIndexOfElement<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetIndexOfElement<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetIndexOfElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetIndexOfElement<T>? value)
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
						goto IL_00f1;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetIndexOfElement<T>)), ((b2)), ((b)));
						goto IL_0137;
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
							_ = 1;
						}
					}
					if (value != null)
					{
						goto IL_00f1;
					}
				}
				value = new GetIndexOfElement<T>();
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
			goto IL_0137;
			IL_0137:
			GetIndexOfElement<T>? obj = value;
			if (obj != null)
			{
				((Task)(obj)).OnAfterDeserialize();
			}
			return;
			IL_00f1:
			value._isUserDisabled = isUserDisabled;
			goto IL_0137;
		}
	}
}
