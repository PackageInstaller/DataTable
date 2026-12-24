namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("显示UI", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowUI : SimpleTask, IMemoryPackable<AT_ShowUI>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowUIFormatter : MemoryPackFormatter<AT_ShowUI>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowUI value)
			{
				AT_ShowUI.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowUI value)
			{
				VGame.UniScript.Impl.AT_ShowUI.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("pt")]
		[MemoryPackOrder(0)]
		public string panelType;

		static AT_ShowUI()
		{
			VGame.UniScript.Impl.AT_ShowUI.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_757_default;
			__obf_state_757_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.UniScript.Impl.AT_ShowUI[]>)(new ArrayFormatter<AT_ShowUI>()));
				return;
			__obf_state_757_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<VGame.UniScript.Impl.AT_ShowUI>)(new AT_ShowUIFormatter()));
				goto IL_0048;
			__obf_state_757_default:
				if (!MemoryPackFormatterProvider.IsRegistered<VGame.UniScript.Impl.AT_ShowUI>())
				{
					goto __obf_state_757_2;
				}
				goto IL_0048;
			__obf_state_757_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<VGame.UniScript.Impl.AT_ShowUI[]>())
					{
						goto __obf_state_757_0;
					}
					return;
				}
			IL_0048:
				goto __obf_state_757_3;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowUI? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowUI? value)
		{
			int num = 20;
			byte b = default;
			int num2 = default;
			AT_ShowUI aT_ShowUI = default;
			byte b2 = default;
			bool isUserDisabled = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 22;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
					num = 2;
					break;
				case 28:
				{
					AT_ShowUI? obj = value;
					if (obj == null)
					{
						aT_ShowUI = obj;
						num = 25;
					}
					else
					{
						aT_ShowUI = obj;
						num = 15;
					}
					break;
				}
				case 3:
					num = ((b <= b2) ? 17 : 24);
					break;
				case 13:
					value.panelType = text;
					goto IL_0280;
				case 2:
					b2 = (byte)num2;
					num = ((b == b2) ? 21 : 3);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_009c;
				case 19:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0280;
				case 23:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_0280;
				case 18:
					value = new AT_ShowUI();
					num = ((!MemoryPackSerializer.release) ? 0 : 9);
					break;
				case 24:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowUI)), ((b2)), ((b)));
					goto IL_0280;
				case 25:
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 14;
						break;
					}
					goto IL_035e;
				case 9:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_00a8;
				case 1:
					isUserDisabled = value._isUserDisabled;
					text = value.panelType;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_02ef;
				case 27:
					isUserDisabled = value._isUserDisabled;
					text = value.panelType;
					goto IL_014c;
				case 26:
					isUserDisabled = (byte)(0) != 0;
					text = null;
					goto IL_014c;
				case 21:
					num = ((value == null) ? 6 : 1);
					break;
				case 0:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0376;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0376;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_035e;
				case 7:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 2;
					goto IL_035e;
				case 22:
					value = null;
					goto IL_0280;
				case 8:
					if (value == null)
					{
						goto IL_009c;
					}
					goto IL_02ef;
				case 14:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
					}
					goto IL_035e;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_00a8;
				case 12:
					value._isUserDisabled = isUserDisabled;
					value.panelType = text;
					goto IL_0280;
				case 17:
					num = ((value != null) ? 27 : 26);
					break;
				case 10:
					value.panelType = text;
					goto IL_0280;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowUI)).OnAfterDeserialize();
						return;
					}
					IL_0376:
					num = 23;
					break;
					IL_0280:
					num = 28;
					break;
					IL_014c:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 16);
						break;
					}
					goto IL_035e;
					IL_009c:
					num = 18;
					break;
					IL_02ef:
					num = 12;
					break;
					IL_00a8:
					num = 19;
					break;
					IL_035e:
					num = 8;
					break;
				}
			}
		}
	}
}
