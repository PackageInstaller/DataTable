namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("改变Scale", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ChangeScale : SimpleTask, IMemoryPackable<AT_ChangeScale>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ChangeScaleFormatter : MemoryPackFormatter<AT_ChangeScale>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeScale value)
			{
				AT_ChangeScale.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ChangeScale value)
			{
				AT_ChangeScale.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[MemoryPackOrder(0)]
		public TSVector scale;

		static AT_ChangeScale()
		{
			AT_ChangeScale.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeScale[]>())
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeScale[]>)(new ArrayFormatter<AT_ChangeScale>()));
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ChangeScale>)(new AT_ChangeScaleFormatter()));
					break;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ChangeScale>())
					{
						num = 1;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ChangeScale? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.scale);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ChangeScale? value)
		{
			int num = 5;
			bool isUserDisabled = default;
			byte b = default;
			TSVector tSVector = default;
			AT_ChangeScale aT_ChangeScale = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_02f0;
				case 16:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tSVector = default;
					goto IL_016c;
				case 4:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_01c3;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 10;
						break;
					}
					goto IL_02f0;
				case 19:
				{
					AT_ChangeScale? obj = value;
					if (obj == null)
					{
						aT_ChangeScale = obj;
						num = 28;
					}
					else
					{
						aT_ChangeScale = obj;
						num = 0;
					}
					break;
				}
				case 15:
					num = ((value != null) ? 24 : 2);
					break;
				case 9:
					value.scale = tSVector;
					goto IL_01c3;
				case 23:
					num = ((b <= b2) ? 6 : 12);
					break;
				case 26:
					value = null;
					goto IL_01c3;
				case 17:
					b2 = (byte)num2;
					num = ((b == b2) ? 15 : 23);
					break;
				case 18:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_00d5;
				case 28:
					return;
				case 22:
					if (value != null)
					{
						goto IL_01e7;
					}
					goto IL_03c5;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_03fb;
				case 3:
					value._isUserDisabled = isUserDisabled;
					value.scale = tSVector;
					goto IL_01c3;
				case 25:
					isUserDisabled = value._isUserDisabled;
					tSVector = value.scale;
					goto IL_016c;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, TSVector>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(TSVector*)((UIntPtr)(&tSVector)));
					goto IL_03c5;
				case 8:
					value = new AT_ChangeScale();
					num = ((!MemoryPackSerializer.release) ? 20 : 18);
					break;
				case 13:
					value.scale = tSVector;
					goto IL_01c3;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 17;
					}
					else
					{
						num = 26;
					}
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					_ = 2;
					goto IL_02f0;
				case 6:
					num = ((value != null) ? 25 : 16);
					break;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_03fb;
				case 27:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_01c3;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ChangeScale)), ((b2)), ((b)));
					goto IL_01c3;
				case 24:
					isUserDisabled = value._isUserDisabled;
					tSVector = value.scale;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					goto IL_01e7;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<TSVector>(out *(TSVector*)((UIntPtr)(&tSVector)));
					if (b != 2)
					{
					}
					goto IL_02f0;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_00d5;
				case 0:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ChangeScale)).OnAfterDeserialize();
						return;
					}
					IL_016c:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 14 : 7);
						break;
					}
					goto IL_02f0;
					IL_02f0:
					num = 22;
					break;
					IL_01c3:
					num = 19;
					break;
					IL_03fb:
					num = 27;
					break;
					IL_01e7:
					num = 3;
					break;
					IL_03c5:
					num = 8;
					break;
					IL_00d5:
					num = 4;
					break;
				}
			}
		}
	}
}
