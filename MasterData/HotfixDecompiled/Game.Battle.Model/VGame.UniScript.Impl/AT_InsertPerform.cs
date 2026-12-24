namespace VGame.UniScript.Impl
{
	[Name("插入表演回合", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_InsertPerform : SimpleTask, IMemoryPackable<AT_InsertPerform>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_InsertPerformFormatter : MemoryPackFormatter<AT_InsertPerform>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InsertPerform value)
			{
				AT_InsertPerform.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_InsertPerform value)
			{
				AT_InsertPerform.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("performID")]
		[MemoryPackOrder(0)]
		public int performID;

		[fsSerializeAs("bAttacker")]
		[MemoryPackOrder(1)]
		public bool bAttacker = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[fsSerializeAs("performType")]
		[MemoryPackOrder(2)]
		public cfg.Perform.EPerformType type;

		static AT_InsertPerform()
		{
			AT_InsertPerform.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2281_default;
			__obf_state_2281_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Perform.EPerformType>)(new UnmanagedFormatter<cfg.Perform.EPerformType>()));
				return;
			__obf_state_2281_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InsertPerform[]>())
				{
					goto __obf_state_2281_2;
				}
				goto IL_004f;
			__obf_state_2281_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InsertPerform>)(new AT_InsertPerformFormatter()));
				goto IL_0095;
			__obf_state_2281_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_InsertPerform[]>)(new ArrayFormatter<AT_InsertPerform>()));
				goto IL_004f;
			__obf_state_2281_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_InsertPerform>())
				{
					goto __obf_state_2281_3;
				}
				goto IL_0095;
			__obf_state_2281_4:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.Perform.EPerformType>())
					{
						goto __obf_state_2281_0;
					}
					return;
				}
			IL_004f:
				goto __obf_state_2281_4;
			IL_0095:
				goto __obf_state_2281_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_InsertPerform? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.performID, in value.bAttacker, in value.type);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_InsertPerform? value)
		{
			int num = 12;
			bool isUserDisabled = default;
			int num2 = default;
			bool flag = default;
			cfg.Perform.EPerformType ePerformType = default;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			AT_InsertPerform aT_InsertPerform = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 21:
					isUserDisabled = value._isUserDisabled;
					num2 = value.performID;
					flag = value.bAttacker;
					ePerformType = value.type;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					goto IL_00bf;
				case 31:
					if (3 <= b)
					{
						num = 15;
						break;
					}
					goto IL_022b;
				case 13:
					value.performID = num2;
					goto IL_016c;
				case 14:
					value._isUserDisabled = isUserDisabled;
					goto IL_05e6;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_02fa;
				case 32:
					value = new AT_InsertPerform();
					num = (MemoryPackSerializer.release ? 17 : 18);
					break;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 1;
						break;
					}
					goto IL_02fa;
				case 7:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_029c;
				case 24:
					if (2 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02b4;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Perform.EPerformType>(out ePerformType);
					_ = 4;
					goto IL_02fa;
				case 35:
					value.type = ePerformType;
					goto IL_050c;
				case 30:
					if (4 <= b)
					{
						num = 40;
						break;
					}
					goto IL_050c;
				case 11:
					num3 = 4;
					goto IL_06a0;
				case 16:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_InsertPerform)), ((b2)), ((b)));
					goto IL_050c;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_050c;
				case 25:
					value.bAttacker = flag;
					goto IL_029c;
				case 42:
					b2 = (byte)num4;
					num = ((b != b2) ? 9 : 39);
					break;
				case 15:
					value.bAttacker = flag;
					goto IL_022b;
				case 9:
					num = ((b > b2) ? 16 : 38);
					break;
				case 36:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 10;
						break;
					}
					goto IL_02fa;
				case 8:
					value._isUserDisabled = isUserDisabled;
					value.performID = num2;
					value.bAttacker = flag;
					value.type = ePerformType;
					goto IL_050c;
				case 37:
					value = null;
					goto IL_050c;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 23 : 11);
					}
					else
					{
						num = 37;
					}
					break;
				case 27:
					isUserDisabled = value._isUserDisabled;
					num2 = value.performID;
					flag = value.bAttacker;
					ePerformType = value.type;
					goto IL_0286;
				case 39:
					num = ((value == null) ? 5 : 21);
					break;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 6;
						break;
					}
					goto IL_02fa;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, cfg.Perform.EPerformType>(out isUserDisabled, out num2, out flag, out ePerformType);
					goto IL_062b;
				case 19:
					if (value != null)
					{
						goto IL_00bf;
					}
					goto IL_062b;
				case 2:
					value.performID = num2;
					goto IL_02b4;
				case 40:
					value.type = ePerformType;
					goto IL_050c;
				case 29:
					return;
				case 26:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_016c;
				case 23:
					num3 = 4;
					goto IL_06a0;
				case 22:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_02fa;
				case 38:
					num = ((value != null) ? 27 : 33);
					break;
				case 18:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_05e6;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 22;
						break;
					}
					goto IL_02fa;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 34;
						break;
					}
					goto IL_02fa;
				case 41:
					value._isUserDisabled = isUserDisabled;
					goto IL_0500;
				case 17:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 41;
						break;
					}
					goto IL_0500;
				case 28:
				{
					AT_InsertPerform? obj = value;
					if (obj == null)
					{
						aT_InsertPerform = obj;
						num = 29;
					}
					else
					{
						aT_InsertPerform = obj;
						num = 4;
					}
					break;
				}
				case 33:
					isUserDisabled = (byte)(0) != 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					ePerformType = (cfg.Perform.EPerformType)ExprUtility.Multiply((-1691519837), (0));
					goto IL_0286;
				case 4:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_InsertPerform)).OnAfterDeserialize();
						return;
					}
					IL_05e6:
					num = 26;
					break;
					IL_0500:
					num = 24;
					break;
					IL_06a0:
					num4 = num3;
					num = 42;
					break;
					IL_050c:
					num = 28;
					break;
					IL_062b:
					num = 32;
					break;
					IL_016c:
					num = 31;
					break;
					IL_0286:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 3);
						break;
					}
					goto IL_02fa;
					IL_02b4:
					num = 7;
					break;
					IL_029c:
					num = 30;
					break;
					IL_00bf:
					num = 8;
					break;
					IL_022b:
					num = 0;
					break;
					IL_02fa:
					num = 19;
					break;
				}
			}
		}
	}
}
