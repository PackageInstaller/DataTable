namespace Game.Base.UniScript.FlowCanvas
{
	[MemoryPackable(GenerateType.Object)]
	public class BinderConnection<T> : BinderConnection, IGenericScript, IMemoryPackable<BinderConnection<T>>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BinderConnectionFormatter : MemoryPackFormatter<BinderConnection<T>>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BinderConnection<T> value)
			{
				BinderConnection<T>.Serialize(ref writer, ref value);
			}

			[Preserve]
			public override void Deserialize(ref MemoryPackReader reader, ref BinderConnection<T> value)
			{
				BinderConnection<T>.Deserialize(ref reader, ref value);
			}
		}

		public override void Bind()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((158572865));
			}
			if (((Connection)(this)).isActive)
			{
				((ValueInput)(((BinderConnection)(this)).targetPort as ValueInput<T>)).BindTo((ValueOutput)((ValueOutput)((BinderConnection)(this)).sourcePort));
			}
		}

		public override void UnBind()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((-175471471), (-285462385))));
			}
			if (((BinderConnection)(this)).targetPort is ValueInput)
			{
				((ValueInput)(((BinderConnection)(this)).targetPort as ValueInput)).UnBind();
			}
		}

		static BinderConnection()
		{
			RegisterFormatter();
		}

		[Preserve]
		public new static void RegisterFormatter()
		{
			if (!MemoryPackFormatterProvider.IsRegistered<BinderConnection<T>>())
			{
				MemoryPackFormatterProvider.Register(new BinderConnectionFormatter());
			}
			if (!MemoryPackFormatterProvider.IsRegistered<BinderConnection<T>[]>())
			{
				MemoryPackFormatterProvider.Register(new ArrayFormatter<BinderConnection<T>>());
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BinderConnection<T>? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			BinderConnection<T>? obj = value;
			if (obj != null)
			{
				((Connection)(obj)).OnBeforeSerialize();
			}
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value.sourceNodeID);
			writer.WriteString(value._sourcePortID);
			writer.WriteString(value._targetPortID);
			writer.WriteUnmanaged(in value.targetNodeID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BinderConnection<T>? value)
		{
			byte b = default;
			if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
			{
				value = null;
				return;
			}
			byte b2 = (byte)(MemoryPackSerializer.release ? (4) : (4));
			int num = default;
			int num2 = default;
			string text;
			string text2;
			if (b == b2)
			{
				if (value != null)
				{
					num = value.sourceNodeID;
					text = value._sourcePortID;
					text2 = value._targetPortID;
					num2 = value.targetNodeID;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					goto IL_0224;
				}
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
				text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
				((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
			}
			else
			{
				if (b > b2)
				{
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BinderConnection<T>)), ((b2)), ((b)));
					return;
				}
				if (value == null)
				{
					num = 0;
					text = null;
					text2 = null;
					num2 = ExprUtility.Multiply((-1691519837), (0));
				}
				else
				{
					num = value.sourceNodeID;
					text = value._sourcePortID;
					text2 = value._targetPortID;
					num2 = value.targetNodeID;
				}
				if (b != 0)
				{
					if (!MemoryPackSerializer.release)
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
						if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
									if (b != 4)
									{
									}
								}
							}
						}
					}
					else
					{
						((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num)));
						if (b != (1))
						{
							text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
							if (b != 2)
							{
								text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
								if (b != 3)
								{
									((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
									ExprUtility.Add((2018297415), (-2018297411));
								}
							}
						}
					}
				}
				if (value != null)
				{
					goto IL_0224;
				}
			}
			value = new BinderConnection<T>();
			if (!MemoryPackSerializer.release)
			{
				if ((1) <= b)
				{
					value.sourceNodeID = num;
				}
				if (2 <= b)
				{
					value._sourcePortID = text;
				}
				if (3 <= b)
				{
					value._targetPortID = text2;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value.targetNodeID = num2;
				}
			}
			else
			{
				if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
				{
					value.sourceNodeID = num;
				}
				if (2 <= b)
				{
					value._sourcePortID = text;
				}
				if (3 <= b)
				{
					value._targetPortID = text2;
				}
				if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
				{
					value.targetNodeID = num2;
				}
			}
			return;
			IL_0224:
			value.sourceNodeID = num;
			value._sourcePortID = text;
			value._targetPortID = text2;
			value.targetNodeID = num2;
		}
	}
}
