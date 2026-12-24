namespace VGame.UniScript.Impl
{
	[Name("强制拍脸图并暂停", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_ForceFacePopupGuide : SimpleTask, IMemoryPackable<AT_ForceFacePopupGuide>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ForceFacePopupGuideFormatter : MemoryPackFormatter<AT_ForceFacePopupGuide>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ForceFacePopupGuide value)
			{
				AT_ForceFacePopupGuide.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ForceFacePopupGuide value)
			{
				AT_ForceFacePopupGuide.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("gid")]
		[MemoryPackOrder(0)]
		public int guideID;

		static AT_ForceFacePopupGuide()
		{
			AT_ForceFacePopupGuide.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2274_default;
			__obf_state_2274_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ForceFacePopupGuide>)(new AT_ForceFacePopupGuideFormatter()));
				goto IL_001e;
			__obf_state_2274_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ForceFacePopupGuide>())
				{
					goto __obf_state_2274_3;
				}
				goto IL_001e;
			__obf_state_2274_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ForceFacePopupGuide[]>)(new ArrayFormatter<AT_ForceFacePopupGuide>()));
				return;
			__obf_state_2274_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ForceFacePopupGuide[]>())
					{
						goto __obf_state_2274_2;
					}
					return;
				}
			IL_001e:
				goto __obf_state_2274_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ForceFacePopupGuide? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.guideID);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ForceFacePopupGuide? value)
		{
			int num = 2;
			byte b2 = default;
			byte b = default;
			bool isUserDisabled = default;
			int num3 = default;
			int num2 = default;
			AT_ForceFacePopupGuide aT_ForceFacePopupGuide = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ForceFacePopupGuide)), ((b2)), ((b)));
					goto IL_0186;
				case 24:
					num = ((value != null) ? 23 : 21);
					break;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0087;
				case 15:
					if (value == null)
					{
						goto IL_02c4;
					}
					goto IL_03c5;
				case 25:
					b2 = (byte)num3;
					num = ((b == b2) ? 16 : 26);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num3 = (MemoryPackSerializer.release ? 2 : 2);
						num = 25;
					}
					else
					{
						num = 6;
					}
					break;
				case 10:
					if ((1) <= b)
					{
						num = 4;
						break;
					}
					goto IL_035e;
				case 8:
					value.guideID = num2;
					goto IL_0186;
				case 13:
					isUserDisabled = value._isUserDisabled;
					num2 = value.guideID;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_03c5;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_035e;
				case 21:
					isUserDisabled = (byte)(0) != 0;
					num2 = 0;
					goto IL_01e8;
				case 27:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0186;
				case 26:
					num = ((b > b2) ? 1 : 24);
					break;
				case 6:
					value = null;
					goto IL_0186;
				case 18:
					value = new AT_ForceFacePopupGuide();
					num = ((!MemoryPackSerializer.release) ? 9 : 10);
					break;
				case 9:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_03e9;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.guideID = num2;
					goto IL_0186;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int>(out isUserDisabled, out num2);
					goto IL_02c4;
				case 5:
					value.guideID = num2;
					goto IL_0186;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_03e9;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 7;
						break;
					}
					goto IL_0087;
				case 23:
					isUserDisabled = value._isUserDisabled;
					num2 = value.guideID;
					goto IL_01e8;
				case 20:
				{
					AT_ForceFacePopupGuide? obj = value;
					if (obj == null)
					{
						aT_ForceFacePopupGuide = obj;
						num = 12;
					}
					else
					{
						aT_ForceFacePopupGuide = obj;
						num = 17;
					}
					break;
				}
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
					}
					goto IL_0087;
				case 16:
					num = ((value != null) ? 13 : 22);
					break;
				case 12:
					return;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 2;
					goto IL_0087;
				case 3:
					if (2 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0186;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ForceFacePopupGuide)).OnAfterDeserialize();
						return;
					}
					IL_035e:
					num = 27;
					break;
					IL_03e9:
					num = 3;
					break;
					IL_03c5:
					num = 0;
					break;
					IL_02c4:
					num = 18;
					break;
					IL_0186:
					num = 20;
					break;
					IL_0087:
					num = 15;
					break;
					IL_01e8:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 19 : 14);
						break;
					}
					goto IL_0087;
				}
			}
		}
	}
}
