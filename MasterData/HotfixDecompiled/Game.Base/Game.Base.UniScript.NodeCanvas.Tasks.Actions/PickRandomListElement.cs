namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Lists")]
	[MemoryPackable(GenerateType.Object)]
	public class PickRandomListElement<T> : ActionTask, IMemoryPackable<PickRandomListElement<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class PickRandomListElementFormatter : MemoryPackFormatter<PickRandomListElement<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PickRandomListElement<T> value)
			{
				PickRandomListElement<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref PickRandomListElement<T> value)
			{
				PickRandomListElement<T>.Deserialize(ref reader, ref value);
			}
		}

		[RequiredField]
		public BBParameter<List<T>> targetList;

		public BBParameter<T> saveAs;

		protected override string info => ZString.Format("{0} = Random From {1}", saveAs, targetList);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((26934517));
			}
			if (targetList.value.Count <= 0)
			{
				((ActionTask)(this)).EndAction((((byte)(0))) != 0);
				return;
			}
			BBParameter<T> bBParameter = saveAs;
			List<T> value = targetList.value;
			TSRandom tSRandom = ((EngineRuntime)(((ITaskSystem)(((Task)(this)).ownerSystem)).engine)).random;
			int num = 0;
			int count = targetList.value.Count;
			TraceRt.Rand((ExprUtility.Xor((634886632), (550119303))));
			bBParameter.value = value[((TSRandom)(tSRandom)).Range((num), (count))];
			((ActionTask)(this)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
		}

		static PickRandomListElement()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<PickRandomListElement<T>>())
			{
				MemoryPackFormatterProvider.Register(new PickRandomListElementFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<PickRandomListElement<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<PickRandomListElement<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref PickRandomListElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref PickRandomListElement<T>? value)
		{
			byte b = default;
			bool isUserDisabled = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
			}
			else
			{
				byte b2 = (byte)(MemoryPackSerializer.release ? (1) : (1));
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
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(PickRandomListElement<T>)), ((b2)), ((b)));
						goto IL_0143;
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
							ExprUtility.Xor((-2097817526), (-2097817525));
						}
					}
					if (value != null)
					{
						goto IL_00fd;
					}
				}
				value = new PickRandomListElement<T>();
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
			PickRandomListElement<T>? obj = value;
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
