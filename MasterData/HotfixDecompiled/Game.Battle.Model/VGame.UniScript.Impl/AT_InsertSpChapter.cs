namespace VGame.UniScript.Impl
{
	[Name("插入特殊大回合", 0)]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class AT_InsertSpChapter : SimpleTask, IMemoryPackable<AT_InsertSpChapter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InsertSpChapterFormatter : MemoryPackFormatter<AT_InsertSpChapter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InsertSpChapter value)
			{
				AT_InsertSpChapter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InsertSpChapter value)
			{
				AT_InsertSpChapter.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("spChapterID")]
		[MemoryPackOrder(0)]
		public int spChapterID;

		[fsSerializeAs("bAttacker")]
		[MemoryPackOrder(1)]
		public bool bAttacker = (byte)(1) != 0;

		static AT_InsertSpChapter()
		{
			AT_InsertSpChapter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2282_default;
			__obf_state_2282_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InsertSpChapter[]>)(new ArrayFormatter<AT_InsertSpChapter>()));
				return;
			__obf_state_2282_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InsertSpChapter[]>())
				{
					goto __obf_state_2282_1;
				}
				return;
			__obf_state_2282_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InsertSpChapter>())
				{
					goto __obf_state_2282_2;
				}
				goto IL_002f;
			__obf_state_2282_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InsertSpChapter>)(new AT_InsertSpChapterFormatter()));
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_2282_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InsertSpChapter? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.spChapterID, in value.bAttacker);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InsertSpChapter? value)
		{
			int num = 27;
			byte b = default;
			byte b2 = default;
			bool isUserDisabled = default;
			int num2 = default;
			bool flag = default;
			int num3 = default;
			AT_InsertSpChapter aT_InsertSpChapter = default;
			while (true)
			{
				switch (num)
				{
				case 20:
					value = null;
					goto IL_0261;
				case 15:
					return;
				case 14:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_030a;
				case 8:
					num = ((b > b2) ? 23 : 29);
					break;
				case 34:
					isUserDisabled = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)(0) != 0;
					goto IL_0279;
				case 16:
					num = ((value == null) ? 31 : 4);
					break;
				case 9:
					value.bAttacker = flag;
					goto IL_0261;
				case 1:
					isUserDisabled = value._isUserDisabled;
					num2 = value.spChapterID;
					flag = value.bAttacker;
					goto IL_0279;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0255;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InsertSpChapter)), ((b2)), ((b)));
					goto IL_0261;
				case 19:
					if (value != null)
					{
						goto IL_01eb;
					}
					goto IL_026d;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 0;
						break;
					}
					goto IL_01df;
				case 10:
					value.bAttacker = flag;
					goto IL_0261;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 20;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 3 : 3);
					num = 21;
					break;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 3;
					goto IL_0255;
				case 0:
					value._isUserDisabled = isUserDisabled;
					goto IL_01df;
				case 12:
					value = new AT_InsertSpChapter();
					num = (MemoryPackSerializer.release ? 32 : 14);
					break;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
					}
					goto IL_0255;
				case 30:
					value.spChapterID = num2;
					goto IL_03d9;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0255;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.spChapterID = num2;
					value.bAttacker = flag;
					goto IL_0261;
				case 7:
				{
					AT_InsertSpChapter? obj = value;
					if (obj == null)
					{
						aT_InsertSpChapter = obj;
						num = 15;
					}
					else
					{
						aT_InsertSpChapter = obj;
						num = 2;
					}
					break;
				}
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_0255;
				case 28:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_014c;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 8 : 16);
					break;
				case 25:
					if (3 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0261;
				case 26:
					if (3 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0261;
				case 4:
					isUserDisabled = value._isUserDisabled;
					num2 = value.spChapterID;
					flag = value.bAttacker;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_01eb;
				case 13:
					value.spChapterID = num2;
					goto IL_014c;
				case 33:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03d9;
				case 29:
					num = ((value != null) ? 1 : 34);
					break;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_030a;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 11;
						break;
					}
					goto IL_0255;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool>(out isUserDisabled, out num2, out flag);
					goto IL_026d;
				case 2:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InsertSpChapter)).OnAfterDeserialize();
						return;
					}
					IL_0279:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 24 : 3);
						break;
					}
					goto IL_0255;
					IL_0261:
					num = 7;
					break;
					IL_01df:
					num = 33;
					break;
					IL_01eb:
					num = 6;
					break;
					IL_026d:
					num = 12;
					break;
					IL_014c:
					num = 26;
					break;
					IL_0255:
					num = 19;
					break;
					IL_03d9:
					num = 25;
					break;
					IL_030a:
					num = 28;
					break;
				}
			}
		}
	}
}
