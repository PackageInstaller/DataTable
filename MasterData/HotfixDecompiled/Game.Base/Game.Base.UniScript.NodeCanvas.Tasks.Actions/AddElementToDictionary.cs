namespace Game.Base.UniScript.NodeCanvas.Tasks.Actions
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Blackboard/Dictionaries")]
	[MemoryPackable(GenerateType.Object)]
	public class AddElementToDictionary<T> : ActionTask, IMemoryPackable<AddElementToDictionary<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AddElementToDictionaryFormatter : MemoryPackFormatter<AddElementToDictionary<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddElementToDictionary<T> value)
			{
				AddElementToDictionary<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref AddElementToDictionary<T> value)
			{
				AddElementToDictionary<T>.Deserialize(ref reader, ref value);
			}
		}

		[BlackboardOnly]
		[RequiredField]
		public BBParameter<Dictionary<string, T>> dictionary;

		public BBParameter<string> key;

		public BBParameter<T> value;

		protected override string info => ZString.Format("{0}[{1}] = {2}", dictionary, key, value);

		protected override void OnExecute()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x43AA9ED2 ^ 1239619067));
			}
			if (this.dictionary.value == null)
			{
				((ActionTask)(this)).EndAction((((byte)(0))) != 0);
				return;
			}
			Dictionary<string, T> dictionary = this.dictionary.value;
			string text = ((BBParameter<string>)(key)).value;
			T val = value.value;
			if (TraceRt.On)
			{
				TraceRt.WS((287481778));
			}
			dictionary[text] = val;
			((ActionTask)(this)).EndAction();
		}

		static AddElementToDictionary()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<AddElementToDictionary<T>>())
			{
				MemoryPackFormatterProvider.Register(new AddElementToDictionaryFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<AddElementToDictionary<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<AddElementToDictionary<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AddElementToDictionary<T>? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AddElementToDictionary<T>? value)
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
						goto IL_0106;
					}
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
				}
				else
				{
					if (b > b2)
					{
						MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AddElementToDictionary<T>)), ((b2)), ((b)));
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
							ExprUtility.Xor((-2097817526), (-2097817525));
						}
					}
					if (value != null)
					{
						goto IL_0106;
					}
				}
				value = new AddElementToDictionary<T>();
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
			goto IL_0155;
			IL_0155:
			AddElementToDictionary<T>? obj = value;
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
