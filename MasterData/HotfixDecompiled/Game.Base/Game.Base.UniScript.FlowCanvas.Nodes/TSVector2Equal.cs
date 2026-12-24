namespace Game.Base.UniScript.FlowCanvas.Nodes
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Logic Operators/TSVector2")]
	[Name("=", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("TSVector2 Equal To", "")]
	[MemoryPackable(GenerateType.Object)]
	public class TSVector2Equal : PureFunctionNode<bool, TSVector2, TSVector2>, IMemoryPackable<TSVector2Equal>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class TSVector2EqualFormatter : MemoryPackFormatter<TSVector2Equal>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVector2Equal value)
			{
				TSVector2Equal.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref TSVector2Equal value)
			{
				TSVector2Equal.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(TSVector2Equal?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		public override bool Invoke(TSVector2 a, TSVector2 b)
		{
			return (a) == (b);
		}

		static TSVector2Equal()
		{
			TSVector2Equal.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<TSVector2Equal[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVector2Equal>)(new TSVector2EqualFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<TSVector2Equal[]>)(new ArrayFormatter<TSVector2Equal>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<TSVector2Equal>())
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref TSVector2Equal? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref TSVector2Equal? value)
		{
			int num = 4;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 10:
					_ = value;
					if (b2 != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				case 0:
					num3 = 0;
					goto IL_0148;
				case 7:
					value = new TSVector2Equal();
					_ = MemoryPackSerializer.release;
					return;
				case 9:
					if (value == null)
					{
						goto IL_0131;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 0 : 5);
					}
					else
					{
						num = 6;
					}
					break;
				case 8:
					if (value == null)
					{
						goto IL_0131;
					}
					return;
				case 2:
					b = (byte)num2;
					num = ((b2 != b) ? 1 : 8);
					break;
				case 5:
					num3 = 0;
					goto IL_0148;
				case 1:
					num = ((b2 <= b) ? 10 : 3);
					break;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(TSVector2Equal)), ((b)), ((b2)));
					return;
				case 6:
					{
						value = null;
						return;
					}
					IL_0148:
					num2 = num3;
					num = 2;
					break;
					IL_0131:
					num = 7;
					break;
				}
			}
		}
	}
}
