namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("隐藏主场景", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_HideWorld : SimpleTask, IMemoryPackable<AT_HideWorld>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_HideWorldFormatter : MemoryPackFormatter<AT_HideWorld>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_HideWorld value)
			{
				AT_HideWorld.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_HideWorld value)
			{
				AT_HideWorld.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("baf")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public bool bActiveReflection;

		static AT_HideWorld()
		{
			AT_HideWorld.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_729_default;
			__obf_state_729_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_HideWorld>)(new AT_HideWorldFormatter()));
				goto IL_0074;
			__obf_state_729_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_HideWorld>())
				{
					goto __obf_state_729_3;
				}
				goto IL_0074;
			__obf_state_729_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_HideWorld[]>)(new ArrayFormatter<AT_HideWorld>()));
				return;
			__obf_state_729_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_HideWorld[]>())
					{
						goto __obf_state_729_1;
					}
					return;
				}
			IL_0074:
				goto __obf_state_729_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_HideWorld? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bActiveReflection);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_HideWorld? value)
		{
			int num = 26;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			byte b2 = default;
			AT_HideWorld aT_HideWorld = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 15;
					}
					else
					{
						num = 10;
					}
					break;
				case 27:
					isUserDisabled = value._isUserDisabled;
					flag = value.bActiveReflection;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_017d;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_00a7;
				case 6:
					isUserDisabled = value._isUserDisabled;
					flag = value.bActiveReflection;
					goto IL_0372;
				case 16:
					value.bActiveReflection = flag;
					goto IL_0217;
				case 22:
					num = ((value == null) ? 7 : 6);
					break;
				case 12:
					num = ((b > b2) ? 3 : 22);
					break;
				case 4:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0217;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 2;
					goto IL_0084;
				case 15:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 0);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_0084;
				case 21:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_00a7;
				case 10:
					value = null;
					goto IL_0217;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0084;
				case 17:
					value = new AT_HideWorld();
					num = ((!MemoryPackSerializer.release) ? 21 : 19);
					break;
				case 23:
					if (value != null)
					{
						goto IL_017d;
					}
					goto IL_02a9;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_HideWorld)), ((b2)), ((b)));
					goto IL_0217;
				case 7:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_0372;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b5;
				case 19:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 25;
						break;
					}
					goto IL_02b5;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.bActiveReflection = flag;
					goto IL_0217;
				case 0:
					num = ((value != null) ? 27 : 11);
					break;
				case 8:
					value.bActiveReflection = flag;
					goto IL_0217;
				case 1:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0217;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_02a9;
				case 14:
					return;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
					}
					goto IL_0084;
				case 9:
				{
					AT_HideWorld? obj = value;
					if (obj == null)
					{
						aT_HideWorld = obj;
						num = 14;
					}
					else
					{
						aT_HideWorld = obj;
						num = 5;
					}
					break;
				}
				case 5:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_HideWorld)).OnAfterDeserialize();
						return;
					}
					IL_017d:
					num = 18;
					break;
					IL_0084:
					num = 23;
					break;
					IL_02b5:
					num = 1;
					break;
					IL_02a9:
					num = 17;
					break;
					IL_00a7:
					num = 4;
					break;
					IL_0217:
					num = 9;
					break;
					IL_0372:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 28 : 2);
						break;
					}
					goto IL_0084;
				}
			}
		}
	}
}
