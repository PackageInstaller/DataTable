namespace VGame.UniScript.Impl
{
	[Name("策略卡UI", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_UpdateTacticUI : SimpleTask, IMemoryPackable<AT_UpdateTacticUI>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_UpdateTacticUIFormatter : MemoryPackFormatter<AT_UpdateTacticUI>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_UpdateTacticUI value)
			{
				AT_UpdateTacticUI.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_UpdateTacticUI value)
			{
				AT_UpdateTacticUI.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("maxNum")]
		[MemoryPackOrder(0)]
		public int maxNum;

		[fsSerializeAs("curNum")]
		[MemoryPackOrder(1)]
		public int curNum;

		[fsSerializeAs("anim")]
		[MemoryPackOrder(2)]
		[PopupField(new object[] { "Idle", "SuccessFlash", "FailFlash", "Success" })]
		public string anim;

		static AT_UpdateTacticUI()
		{
			AT_UpdateTacticUI.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2314_default;
			__obf_state_2314_1:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_UpdateTacticUI[]>())
				{
					goto __obf_state_2314_2;
				}
				return;
			__obf_state_2314_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_UpdateTacticUI>())
				{
					goto __obf_state_2314_0;
				}
				goto IL_002c;
			__obf_state_2314_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_UpdateTacticUI>)(new AT_UpdateTacticUIFormatter()));
				goto IL_002c;
			__obf_state_2314_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_UpdateTacticUI[]>)(new ArrayFormatter<AT_UpdateTacticUI>()));
					return;
				}
			IL_002c:
				goto __obf_state_2314_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_UpdateTacticUI? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.maxNum, in value.curNum);
			writer.WriteString(value.anim);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_UpdateTacticUI? value)
		{
			int num = 23;
			byte b = default;
			byte b2 = default;
			int num4 = default;
			bool isUserDisabled = default;
			int num5 = default;
			int num3 = default;
			string text = default;
			AT_UpdateTacticUI aT_UpdateTacticUI = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 29:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_0416;
				case 41:
					num = ((b <= b2) ? 25 : 32);
					break;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_0532;
				case 0:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0326;
				case 30:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_02a2;
				case 36:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					_ = 4;
					goto IL_0532;
				case 7:
					isUserDisabled = value._isUserDisabled;
					num4 = value.maxNum;
					num5 = value.curNum;
					text = value.anim;
					goto IL_0255;
				case 37:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0205;
				case 17:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_01b6;
				case 27:
					value = new AT_UpdateTacticUI();
					num = (MemoryPackSerializer.release ? 13 : 0);
					break;
				case 10:
					value.maxNum = num4;
					goto IL_0205;
				case 42:
					return;
				case 18:
					num2 = 4;
					goto IL_067d;
				case 13:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 3;
						break;
					}
					goto IL_030e;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0532;
				case 21:
					b2 = (byte)num3;
					num = ((b != b2) ? 41 : 1);
					break;
				case 4:
					value.curNum = num5;
					goto IL_01b6;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 18 : 22);
					}
					else
					{
						num = 11;
					}
					break;
				case 25:
					num = ((value == null) ? 24 : 7);
					break;
				case 1:
					num = ((value == null) ? 38 : 31);
					break;
				case 22:
					num2 = 4;
					goto IL_067d;
				case 14:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_0532;
				case 32:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_UpdateTacticUI)), ((b2)), ((b)));
					goto IL_02a2;
				case 40:
					if (value != null)
					{
						goto IL_04ed;
					}
					goto IL_05e4;
				case 3:
					value._isUserDisabled = isUserDisabled;
					goto IL_030e;
				case 11:
					value = null;
					goto IL_02a2;
				case 31:
					isUserDisabled = value._isUserDisabled;
					num4 = value.maxNum;
					num5 = value.curNum;
					text = value.anim;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_04ed;
				case 33:
					value.anim = text;
					goto IL_02a2;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_02a2;
				case 9:
					value.anim = text;
					goto IL_02a2;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_0532;
				case 2:
					value.curNum = num5;
					goto IL_0416;
				case 15:
					value.maxNum = num4;
					goto IL_031a;
				case 35:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
					}
					goto IL_0532;
				case 20:
					value._isUserDisabled = isUserDisabled;
					value.maxNum = num4;
					value.curNum = num5;
					value.anim = text;
					goto IL_02a2;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num4);
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_0532;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num5);
					if (b != 3)
					{
						num = 36;
						break;
					}
					goto IL_0532;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0326;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, int>(out isUserDisabled, out num4, out num5);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					goto IL_05e4;
				case 24:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num4 = ExprUtility.Multiply((-1691519837), (0));
					num5 = 0;
					text = null;
					goto IL_0255;
				case 19:
				{
					AT_UpdateTacticUI? obj = value;
					if (obj == null)
					{
						aT_UpdateTacticUI = obj;
						num = 42;
					}
					else
					{
						aT_UpdateTacticUI = obj;
						num = 6;
					}
					break;
				}
				case 16:
					if (2 <= b)
					{
						num = 15;
						break;
					}
					goto IL_031a;
				case 6:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_UpdateTacticUI)).OnAfterDeserialize();
						return;
					}
					IL_067d:
					num3 = num2;
					num = 21;
					break;
					IL_02a2:
					num = 19;
					break;
					IL_031a:
					num = 17;
					break;
					IL_04ed:
					num = 20;
					break;
					IL_05e4:
					num = 27;
					break;
					IL_01b6:
					num = 28;
					break;
					IL_0326:
					num = 16;
					break;
					IL_0205:
					num = 29;
					break;
					IL_0255:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 26 : 14);
						break;
					}
					goto IL_0532;
					IL_0416:
					num = 30;
					break;
					IL_0532:
					num = 40;
					break;
					IL_030e:
					num = 37;
					break;
				}
			}
		}
	}
}
