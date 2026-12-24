namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("关闭UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_CloseUI : SimpleTask, IMemoryPackable<AT_CloseUI>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_CloseUIFormatter : MemoryPackFormatter<AT_CloseUI>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CloseUI value)
			{
				AT_CloseUI.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_CloseUI value)
			{
				AT_CloseUI.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pt")]
		[MemoryPackOrder(0)]
		public string panelType;

		static AT_CloseUI()
		{
			AT_CloseUI.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_724_default;
			__obf_state_724_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_CloseUI>())
				{
					goto __obf_state_724_1;
				}
				goto IL_005e;
			__obf_state_724_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CloseUI>)(new AT_CloseUIFormatter()));
				goto IL_005e;
			__obf_state_724_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_CloseUI[]>)(new ArrayFormatter<AT_CloseUI>()));
				return;
			__obf_state_724_0:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_CloseUI[]>())
					{
						goto __obf_state_724_3;
					}
					return;
				}
			IL_005e:
				goto __obf_state_724_0;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_CloseUI? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
			writer.WriteString(value.panelType);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_CloseUI? value)
		{
			int num = 0;
			byte b = default;
			int num2 = default;
			byte b2 = default;
			bool isUserDisabled = default;
			AT_CloseUI aT_CloseUI = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (value != null)
					{
						goto IL_033d;
					}
					goto IL_03e3;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 5;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 2 : 2);
					num = 11;
					break;
				case 11:
					b2 = (byte)num2;
					num = ((b != b2) ? 26 : 27);
					break;
				case 20:
					value._isUserDisabled = isUserDisabled;
					goto IL_01ca;
				case 26:
					num = ((b > b2) ? 12 : 3);
					break;
				case 7:
					if (2 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0308;
				case 12:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_CloseUI)), ((b2)), ((b)));
					goto IL_0308;
				case 9:
				{
					AT_CloseUI? obj = value;
					if (obj == null)
					{
						aT_CloseUI = obj;
						num = 14;
					}
					else
					{
						aT_CloseUI = obj;
						num = 25;
					}
					break;
				}
				case 19:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_0202;
				case 18:
					isUserDisabled = value._isUserDisabled;
					text = value.panelType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_033d;
				case 5:
					value = null;
					goto IL_0308;
				case 3:
					num = ((value == null) ? 23 : 21);
					break;
				case 4:
					value = new AT_CloseUI();
					num = ((!MemoryPackSerializer.release) ? 10 : 22);
					break;
				case 16:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
					}
					goto IL_0202;
				case 14:
					return;
				case 24:
					value.panelType = text;
					goto IL_0308;
				case 21:
					isUserDisabled = value._isUserDisabled;
					text = value.panelType;
					goto IL_02d4;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 16;
						break;
					}
					goto IL_0202;
				case 28:
					value.panelType = text;
					goto IL_0308;
				case 10:
					if ((1) <= b)
					{
						num = 2;
						break;
					}
					goto IL_0101;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.panelType = text;
					goto IL_0308;
				case 2:
					value._isUserDisabled = isUserDisabled;
					goto IL_0101;
				case 13:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0308;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 19;
						break;
					}
					goto IL_0202;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_03e3;
				case 22:
					if ((1) <= b)
					{
						num = 20;
						break;
					}
					goto IL_01ca;
				case 27:
					num = ((value == null) ? 15 : 18);
					break;
				case 23:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					goto IL_02d4;
				case 25:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_CloseUI)).OnAfterDeserialize();
						return;
					}
					IL_0202:
					num = 17;
					break;
					IL_0101:
					num = 7;
					break;
					IL_02d4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 1);
						break;
					}
					goto IL_0202;
					IL_033d:
					num = 6;
					break;
					IL_0308:
					num = 9;
					break;
					IL_03e3:
					num = 4;
					break;
					IL_01ca:
					num = 13;
					break;
				}
			}
		}
	}
}
