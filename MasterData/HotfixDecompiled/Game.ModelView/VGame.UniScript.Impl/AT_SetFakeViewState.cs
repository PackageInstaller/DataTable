namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("设置假显示状态", 0)]
	[ViewScript]
	[ReplayAfterCatchUp]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetFakeViewState : SimpleTask, IMemoryPackable<AT_SetFakeViewState>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SetFakeViewStateFormatter : MemoryPackFormatter<AT_SetFakeViewState>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetFakeViewState value)
			{
				AT_SetFakeViewState.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetFakeViewState value)
			{
				AT_SetFakeViewState.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("v")]
		[MemoryPackOrder(0)]
		public bool value;

		static AT_SetFakeViewState()
		{
			AT_SetFakeViewState.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_747_default;
			__obf_state_747_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetFakeViewState>())
				{
					goto __obf_state_747_0;
				}
				goto IL_001e;
			__obf_state_747_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetFakeViewState>)(new AT_SetFakeViewStateFormatter()));
				goto IL_001e;
			__obf_state_747_2:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetFakeViewState[]>())
				{
					goto __obf_state_747_1;
				}
				return;
			__obf_state_747_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetFakeViewState[]>)(new ArrayFormatter<AT_SetFakeViewState>()));
					return;
				}
			IL_001e:
				goto __obf_state_747_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetFakeViewState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.value);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetFakeViewState? value)
		{
			int num = 26;
			bool isUserDisabled = default;
			bool flag = default;
			byte b2 = default;
			AT_SetFakeViewState aT_SetFakeViewState = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					value._isUserDisabled = isUserDisabled;
					value.value = flag;
					goto IL_00da;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 2;
					goto IL_02fc;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_02fc;
				case 15:
					if (2 <= b2)
					{
						num = 25;
						break;
					}
					goto IL_00da;
				case 9:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_02fc;
				case 3:
					if ((1) <= b2)
					{
						num = 23;
						break;
					}
					goto IL_0343;
				case 18:
					if (value == null)
					{
						goto IL_00e6;
					}
					goto IL_02d8;
				case 13:
				{
					AT_SetFakeViewState? obj = value;
					if (obj == null)
					{
						aT_SetFakeViewState = obj;
						num = 17;
					}
					else
					{
						aT_SetFakeViewState = obj;
						num = 7;
					}
					break;
				}
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0343;
				case 8:
					value.value = flag;
					goto IL_00da;
				case 20:
					num = ((b2 <= b) ? 5 : 2);
					break;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_0266;
				case 27:
					isUserDisabled = value._isUserDisabled;
					flag = value.value;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_02d8;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)));
					goto IL_00e6;
				case 4:
					if (2 <= b2)
					{
						num = 8;
						break;
					}
					goto IL_00da;
				case 10:
					value = null;
					goto IL_00da;
				case 25:
					value.value = flag;
					goto IL_00da;
				case 6:
					isUserDisabled = (byte)(0) != 0;
					flag = (byte)(0) != 0;
					goto IL_00f2;
				case 17:
					return;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b2 != 2)
					{
					}
					goto IL_02fc;
				case 0:
					num = ((value == null) ? 19 : 27);
					break;
				case 22:
					value = new AT_SetFakeViewState();
					num = ((!MemoryPackSerializer.release) ? 3 : 1);
					break;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetFakeViewState)), ((b)), ((b2)));
					goto IL_00da;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 16;
					}
					else
					{
						num = 10;
					}
					break;
				case 1:
					if ((1) <= b2)
					{
						num = 28;
						break;
					}
					goto IL_0266;
				case 16:
					b = (byte)num2;
					num = ((b2 == b) ? 0 : 20);
					break;
				case 21:
					isUserDisabled = value._isUserDisabled;
					flag = value.value;
					goto IL_00f2;
				case 5:
					num = ((value == null) ? 6 : 21);
					break;
				case 7:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetFakeViewState)).OnAfterDeserialize();
						return;
					}
					IL_0266:
					num = 4;
					break;
					IL_00da:
					num = 13;
					break;
					IL_02d8:
					num = 24;
					break;
					IL_00e6:
					num = 22;
					break;
					IL_00f2:
					if (b2 != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 9);
						break;
					}
					goto IL_02fc;
					IL_0343:
					num = 15;
					break;
					IL_02fc:
					num = 18;
					break;
				}
			}
		}
	}
}
