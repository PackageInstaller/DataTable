namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("开关UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SwitchUI : SimpleTask, IMemoryPackable<AT_SwitchUI>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_SwitchUIFormatter : MemoryPackFormatter<AT_SwitchUI>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchUI value)
			{
				AT_SwitchUI.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SwitchUI value)
			{
				AT_SwitchUI.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("bOpen")]
		[MemoryPackOrder(0)]
		public bool bOpen;

		[fsSerializeAs("noPlayAnimation")]
		[MemoryPackOrder(1)]
		public bool noPlayAnimation;

		static AT_SwitchUI()
		{
			AT_SwitchUI.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_764_default;
			__obf_state_764_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchUI[]>)(new ArrayFormatter<AT_SwitchUI>()));
				return;
			__obf_state_764_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchUI>())
				{
					goto __obf_state_764_2;
				}
				goto IL_001e;
			__obf_state_764_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SwitchUI[]>())
				{
					goto __obf_state_764_3;
				}
				return;
			__obf_state_764_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SwitchUI>)(new AT_SwitchUIFormatter()));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_764_1;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SwitchUI? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.bOpen, in value.noPlayAnimation);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SwitchUI? value)
		{
			int num = 24;
			bool flag2 = default;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			bool flag = default;
			AT_SwitchUI aT_SwitchUI = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					value.noPlayAnimation = flag2;
					goto IL_04a5;
				case 25:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0368;
				case 1:
					if (value != null)
					{
						goto IL_0194;
					}
					goto IL_0513;
				case 11:
					if ((1) <= b)
					{
						num = 29;
						break;
					}
					goto IL_04e1;
				case 13:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_04a5;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SwitchUI)), ((b2)), ((b)));
					goto IL_04a5;
				case 17:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_02de;
				case 8:
					value._isUserDisabled = isUserDisabled;
					goto IL_02de;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_00ee;
				case 12:
					num = ((value != null) ? 27 : 2);
					break;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					if (b != 3)
					{
					}
					goto IL_00ee;
				case 5:
					value.bOpen = flag;
					goto IL_0368;
				case 6:
					value = new AT_SwitchUI();
					num = ((!MemoryPackSerializer.release) ? 17 : 11);
					break;
				case 7:
					num = ((b > b2) ? 22 : 20);
					break;
				case 0:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_04a5;
				case 19:
				{
					AT_SwitchUI? obj = value;
					if (obj == null)
					{
						aT_SwitchUI = obj;
						num = 31;
					}
					else
					{
						aT_SwitchUI = obj;
						num = 9;
					}
					break;
				}
				case 23:
					if (2 <= b)
					{
						num = 21;
						break;
					}
					goto IL_04d5;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_00ee;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 26;
					}
					else
					{
						num = 34;
					}
					break;
				case 29:
					value._isUserDisabled = isUserDisabled;
					goto IL_04e1;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_00ee;
				case 10:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					flag = (byte)(0) != 0;
					flag2 = (byte)(0) != 0;
					goto IL_0226;
				case 34:
					value = null;
					goto IL_04a5;
				case 21:
					value.bOpen = flag;
					goto IL_04d5;
				case 31:
					return;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					_ = 3;
					goto IL_00ee;
				case 27:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOpen;
					flag2 = value.noPlayAnimation;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0194;
				case 4:
					value.noPlayAnimation = flag2;
					goto IL_04a5;
				case 26:
					b2 = (byte)num2;
					num = ((b != b2) ? 7 : 12);
					break;
				case 20:
					num = ((value == null) ? 10 : 15);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&flag)), out *(bool*)((UIntPtr)(&flag2)));
					goto IL_0513;
				case 15:
					isUserDisabled = value._isUserDisabled;
					flag = value.bOpen;
					flag2 = value.noPlayAnimation;
					goto IL_0226;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_00ee;
				case 14:
					value._isUserDisabled = isUserDisabled;
					value.bOpen = flag;
					value.noPlayAnimation = flag2;
					goto IL_04a5;
				case 9:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SwitchUI)).OnAfterDeserialize();
						return;
					}
					IL_04e1:
					num = 25;
					break;
					IL_0226:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 18 : 28);
						break;
					}
					goto IL_00ee;
					IL_0194:
					num = 14;
					break;
					IL_0513:
					num = 6;
					break;
					IL_00ee:
					num = 1;
					break;
					IL_04a5:
					num = 19;
					break;
					IL_02de:
					num = 23;
					break;
					IL_04d5:
					num = 13;
					break;
					IL_0368:
					num = 0;
					break;
				}
			}
		}
	}
}
