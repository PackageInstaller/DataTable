namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("弹出拍脸图", 0)]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ShowFacePopup : SimpleTask, IMemoryPackable<AT_ShowFacePopup>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class AT_ShowFacePopupFormatter : MemoryPackFormatter<AT_ShowFacePopup>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowFacePopup value)
			{
				AT_ShowFacePopup.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ShowFacePopup value)
			{
				AT_ShowFacePopup.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("id")]
		[MemoryPackOrder(0)]
		[ArgIndex(0)]
		public int TipsID;

		static AT_ShowFacePopup()
		{
			AT_ShowFacePopup.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_752_default;
			__obf_state_752_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowFacePopup[]>)(new ArrayFormatter<AT_ShowFacePopup>()));
				return;
			__obf_state_752_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowFacePopup>())
				{
					goto __obf_state_752_1;
				}
				goto IL_005e;
			__obf_state_752_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ShowFacePopup>)(new AT_ShowFacePopupFormatter()));
				goto IL_005e;
			__obf_state_752_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ShowFacePopup[]>())
					{
						goto __obf_state_752_3;
					}
					return;
				}
			IL_005e:
				goto __obf_state_752_2;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ShowFacePopup? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.TipsID);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ShowFacePopup? value)
		{
			int num = 1;
			bool isUserDisabled = default;
			int tipsID = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			AT_ShowFacePopup aT_ShowFacePopup = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (value == null)
					{
						goto IL_0119;
					}
					goto IL_0134;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(int*)((UIntPtr)(&tipsID)));
					goto IL_0119;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_010d;
				case 19:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ShowFacePopup)), ((b2)), ((b)));
					goto IL_00bc;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 4;
						break;
					}
					goto IL_025c;
				case 18:
					value = new AT_ShowFacePopup();
					num = ((!MemoryPackSerializer.release) ? 24 : 17);
					break;
				case 24:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_010d;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tipsID)));
					_ = 2;
					goto IL_025c;
				case 2:
					isUserDisabled = value._isUserDisabled;
					tipsID = value.TipsID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tipsID)));
					goto IL_0134;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 2 : 2);
						num = 5;
					}
					else
					{
						num = 9;
					}
					break;
				case 23:
				{
					AT_ShowFacePopup? obj = value;
					if (obj == null)
					{
						aT_ShowFacePopup = obj;
						num = 22;
					}
					else
					{
						aT_ShowFacePopup = obj;
						num = 28;
					}
					break;
				}
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_0190;
				case 16:
					isUserDisabled = (byte)(0) != 0;
					tipsID = 0;
					goto IL_0153;
				case 14:
					num = ((value == null) ? 3 : 2);
					break;
				case 8:
					if (2 <= b)
					{
						num = 20;
						break;
					}
					goto IL_00bc;
				case 22:
					return;
				case 5:
					b2 = (byte)num2;
					num = ((b != b2) ? 27 : 14);
					break;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0190;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 25;
						break;
					}
					goto IL_025c;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.TipsID = tipsID;
					goto IL_00bc;
				case 11:
					value.TipsID = tipsID;
					goto IL_00bc;
				case 9:
					value = null;
					goto IL_00bc;
				case 27:
					num = ((b <= b2) ? 26 : 19);
					break;
				case 6:
					isUserDisabled = value._isUserDisabled;
					tipsID = value.TipsID;
					goto IL_0153;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&tipsID)));
					if (b != 2)
					{
					}
					goto IL_025c;
				case 26:
					num = ((value == null) ? 16 : 6);
					break;
				case 7:
					if (2 <= b)
					{
						num = 11;
						break;
					}
					goto IL_00bc;
				case 20:
					value.TipsID = tipsID;
					goto IL_00bc;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ShowFacePopup)).OnAfterDeserialize();
						return;
					}
					IL_0119:
					num = 18;
					break;
					IL_025c:
					num = 13;
					break;
					IL_010d:
					num = 7;
					break;
					IL_00bc:
					num = 23;
					break;
					IL_0153:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 12 : 15);
						break;
					}
					goto IL_025c;
					IL_0134:
					num = 0;
					break;
					IL_0190:
					num = 8;
					break;
				}
			}
		}
	}
}
