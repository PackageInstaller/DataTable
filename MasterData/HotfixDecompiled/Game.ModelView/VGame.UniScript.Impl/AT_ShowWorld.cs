namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示主场景", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowWorld : SimpleTask, IMemoryPackable<AT_ShowWorld>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowWorldFormatter : MemoryPackFormatter<AT_ShowWorld>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowWorld value)
			{
				AT_ShowWorld.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowWorld value)
			{
				AT_ShowWorld.Deserialize(ref reader, ref value);
			}
		}

		static AT_ShowWorld()
		{
			AT_ShowWorld.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_758_default;
			__obf_state_758_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowWorld[]>())
				{
					goto __obf_state_758_1;
				}
				return;
			__obf_state_758_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowWorld>())
				{
					goto __obf_state_758_2;
				}
				goto IL_0044;
			__obf_state_758_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowWorld>)(new AT_ShowWorldFormatter()));
				goto IL_0044;
			__obf_state_758_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowWorld[]>)(new ArrayFormatter<AT_ShowWorld>()));
					return;
				}
			IL_0044:
				goto __obf_state_758_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowWorld? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowWorld? value)
		{
			int num = 6;
			bool isUserDisabled = default;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			AT_ShowWorld aT_ShowWorld = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
					}
					goto IL_0103;
				case 11:
					num = ((b2 <= b) ? 7 : 14);
					break;
				case 13:
					if ((1) <= b2)
					{
						num = 19;
						break;
					}
					goto IL_00ed;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_0097;
				case 24:
					return;
				case 19:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ed;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					goto IL_02b1;
				case 18:
					value = null;
					goto IL_00ed;
				case 8:
					if (value == null)
					{
						goto IL_0097;
					}
					goto IL_02bc;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = ((!MemoryPackSerializer.release) ? 15 : 2);
					}
					else
					{
						num = 18;
					}
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					_ = 1;
					goto IL_0103;
				case 7:
					num = ((value == null) ? 0 : 20);
					break;
				case 5:
					if ((1) <= b2)
					{
						num = 17;
						break;
					}
					goto IL_00ed;
				case 20:
					isUserDisabled = value._isUserDisabled;
					goto IL_02b1;
				case 4:
					b = (byte)num3;
					num = ((b2 == b) ? 10 : 11);
					break;
				case 10:
					num = ((value != null) ? 23 : 9);
					break;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ed;
				case 16:
				{
					AT_ShowWorld? obj = value;
					if (obj == null)
					{
						aT_ShowWorld = obj;
						num = 24;
					}
					else
					{
						aT_ShowWorld = obj;
						num = 1;
					}
					break;
				}
				case 2:
					num2 = 1;
					goto IL_030c;
				case 21:
					value = new AT_ShowWorld();
					num = (MemoryPackSerializer.release ? 13 : 5);
					break;
				case 14:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowWorld)), ((b)), ((b2)));
					goto IL_00ed;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_00ed;
				case 23:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					goto IL_02bc;
				case 15:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_030c;
				case 1:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowWorld)).OnAfterDeserialize();
						return;
					}
					IL_0103:
					num = 8;
					break;
					IL_030c:
					num3 = num2;
					num = 4;
					break;
					IL_02bc:
					num = 3;
					break;
					IL_02b1:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 22);
						break;
					}
					goto IL_0103;
					IL_00ed:
					num = 16;
					break;
					IL_0097:
					num = 21;
					break;
				}
			}
		}
	}
}
