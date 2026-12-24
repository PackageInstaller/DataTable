namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Collections/Lists")]
	[ContextDefinedInputs(new Type[] { typeof(ICollection) })]
	[ContextDefinedOutputs(new Type[] { typeof(int) })]
	[MemoryPackable(GenerateType.Object)]
	public class GetListCount<T> : FlowNode, IMemoryPackable<GetListCount<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class GetListCountFormatter : MemoryPackFormatter<GetListCount<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListCount<T> value)
			{
				GetListCount<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref GetListCount<T> value)
			{
				GetListCount<T>.Deserialize(ref reader, ref value);
			}
		}

		protected override void RegisterPorts()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((215945837));
			}
			ValueInput<List<T>> list = AddValueInput<List<T>>("list");
			((FlowNode)(this)).AddValueOutput((string)("count"), (ValueHandler<int>)((ValueHandler<int>)(() =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((0x1936066F ^ 282257795));
				}
				return list.value.Count;
			})), (string)(""));
		}

		static GetListCount()
		{
			RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<GetListCount<T>>())
			{
				MemoryPackFormatterProvider.Register(new GetListCountFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<GetListCount<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<GetListCount<T>>());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
			{
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GetListCount<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GetListCount<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? 6 : 6);
			int iD = default;
			Dictionary<string, object> inputPortValues;
			string uID;
			string text;
			string grouptag;
			string text2;
			if (b == b2)
			{
				if (value != null)
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					goto IL_02b0;
				}
				uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
				inputPortValues = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(GetListCount<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
				}
				else
				{
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											if (b != 6)
											{
											}
										}
									}
								}
							}
						}
					}
					else
					{
						uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
									if (b != 4)
									{
										((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
										if (b != 5)
										{
											((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
											_ = 6;
										}
									}
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_02b0;
				}
			}
			value = new GetListCount<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (4 <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
			}
			else
			{
				if ((1) <= b)
				{
					value._UID = uID;
				}
				if (2 <= b)
				{
					value._name = text;
				}
				if (3 <= b)
				{
					value._grouptag = grouptag;
				}
				if (4 <= b)
				{
					value._tag = text2;
				}
				if (5 <= b)
				{
					value._ID = iD;
				}
				if (6 <= b)
				{
					value._inputPortValues = inputPortValues;
				}
			}
			return;
			IL_02b0:
			value._UID = uID;
			value._name = text;
			value._grouptag = grouptag;
			value._tag = text2;
			value._ID = iD;
			value._inputPortValues = inputPortValues;
		}
	}
}
