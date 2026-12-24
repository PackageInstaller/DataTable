namespace VGame.UniScript.Impl
{
	[Name("退出特殊大回合", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_ExitSpChapter : SimpleTask, IMemoryPackable<AT_ExitSpChapter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_ExitSpChapterFormatter : MemoryPackFormatter<AT_ExitSpChapter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ExitSpChapter value)
			{
				AT_ExitSpChapter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_ExitSpChapter value)
			{
				AT_ExitSpChapter.Deserialize(ref reader, ref value);
			}
		}

		static AT_ExitSpChapter()
		{
			AT_ExitSpChapter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2272_default;
			__obf_state_2272_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ExitSpChapter>)(new AT_ExitSpChapterFormatter()));
				goto IL_0037;
			__obf_state_2272_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_ExitSpChapter>())
				{
					goto __obf_state_2272_3;
				}
				goto IL_0037;
			__obf_state_2272_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_ExitSpChapter[]>)(new ArrayFormatter<AT_ExitSpChapter>()));
				return;
			__obf_state_2272_2:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_ExitSpChapter[]>())
					{
						goto __obf_state_2272_1;
					}
					return;
				}
			IL_0037:
				goto __obf_state_2272_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_ExitSpChapter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_ExitSpChapter? value)
		{
			int num = 24;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			AT_ExitSpChapter aT_ExitSpChapter = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					value = new AT_ExitSpChapter();
					num = ((!MemoryPackSerializer.release) ? 20 : 15);
					break;
				case 6:
					if (value == null)
					{
						goto IL_022b;
					}
					goto IL_02e9;
				case 16:
					return;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_009b;
				case 17:
					num = ((b > b2) ? 0 : 3);
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_022b;
				case 23:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0330;
				case 13:
				{
					AT_ExitSpChapter? obj = value;
					if (obj == null)
					{
						aT_ExitSpChapter = obj;
						num = 16;
					}
					else
					{
						aT_ExitSpChapter = obj;
						num = 21;
					}
					break;
				}
				case 4:
					isUserDisabled = value._isUserDisabled;
					goto IL_0236;
				case 22:
					num = ((value != null) ? 18 : 8);
					break;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_ExitSpChapter)), ((b2)), ((b)));
					goto IL_02b7;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 9 : 23);
					}
					else
					{
						num = 12;
					}
					break;
				case 12:
					value = null;
					goto IL_02b7;
				case 7:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b7;
				case 15:
					if ((1) <= b)
					{
						num = 7;
						break;
					}
					goto IL_02b7;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_009b;
				case 18:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_02e9;
				case 9:
					num3 = 1;
					goto IL_0330;
				case 20:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 10;
						break;
					}
					goto IL_02b7;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b7;
				case 10:
					value._isUserDisabled = isUserDisabled;
					goto IL_02b7;
				case 19:
					b2 = (byte)num2;
					num = ((b == b2) ? 22 : 17);
					break;
				case 1:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0236;
				case 3:
					num = ((value == null) ? 1 : 4);
					break;
				case 21:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_ExitSpChapter)).OnAfterDeserialize();
						return;
					}
					IL_0236:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 11);
						break;
					}
					goto IL_009b;
					IL_009b:
					num = 6;
					break;
					IL_02e9:
					num = 14;
					break;
					IL_0330:
					num2 = num3;
					num = 19;
					break;
					IL_02b7:
					num = 13;
					break;
					IL_022b:
					num = 2;
					break;
				}
			}
		}
	}
}
