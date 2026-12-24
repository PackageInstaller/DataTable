namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Dictionaries")]
	[MemoryPackable(GenerateType.Object)]
	public class GetDictionaryElement<T> : ActionTask, IMemoryPackable<GetDictionaryElement<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetDictionaryElementFormatter : MemoryPackFormatter<GetDictionaryElement<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetDictionaryElement<T> value)
			{
				GetDictionaryElement<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetDictionaryElement<T> value)
			{
				GetDictionaryElement<T>.Deserialize(ref reader, ref value);
			}
		}

		[BlackboardOnly]
		[RequiredField]
		public BBParameter<Dictionary<string, T>> dictionary;

		public BBParameter<string> key;

		[BlackboardOnly]
		public BBParameter<T> saveAs;

		protected override string info => ZString.Format("{0} = {1}[{2}]", saveAs, dictionary, key);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((494892589));
			}
			if (dictionary.value == null)
			{
				((ActionTask)(this)).EndAction((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			saveAs.value = dictionary.value[((BBParameter<string>)(key)).value];
			((ActionTask)(this)).EndAction();
		}

		static GetDictionaryElement()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetDictionaryElement<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetDictionaryElementFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetDictionaryElement<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetDictionaryElement<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetDictionaryElement<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetDictionaryElement<T>? value)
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
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetDictionaryElement<T>)), ((b2)), ((b)));
						goto IL_014c;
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
				value = new GetDictionaryElement<T>();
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
			GetDictionaryElement<T>? obj = value;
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
