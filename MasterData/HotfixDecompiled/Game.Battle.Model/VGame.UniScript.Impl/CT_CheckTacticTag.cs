namespace VGame.UniScript.Impl
{
	[Name("检测策略卡信息", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/条件")]
	[MemoryPackable(GenerateType.Object)]
	[Obsolete]
	public class CT_CheckTacticTag : ConditionTask, IMemoryPackable<CT_CheckTacticTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckTacticTagFormatter : MemoryPackFormatter<CT_CheckTacticTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTacticTag value)
			{
				CT_CheckTacticTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckTacticTag value)
			{
				CT_CheckTacticTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("ie")]
		[MemoryPackOrder(0)]
		public bool isEnemy;

		[fsSerializeAs("ic")]
		[MemoryPackOrder(1)]
		public cfg.Board.EChessTagColor hasTag;

		static CT_CheckTacticTag()
		{
			CT_CheckTacticTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2048_default;
			__obf_state_2048_2:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckTacticTag[]>())
				{
					goto __obf_state_2048_4;
				}
				goto IL_007c;
			__obf_state_2048_5:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.Board.EChessTagColor>())
				{
					goto __obf_state_2048_1;
				}
				return;
			__obf_state_2048_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckTacticTag[]>)(new ArrayFormatter<CT_CheckTacticTag>()));
				goto IL_007c;
			__obf_state_2048_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.Board.EChessTagColor>)(new UnmanagedFormatter<cfg.Board.EChessTagColor>()));
				return;
			__obf_state_2048_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_CheckTacticTag>)(new CT_CheckTacticTagFormatter()));
				goto IL_0074;
			__obf_state_2048_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CT_CheckTacticTag>())
					{
						goto __obf_state_2048_3;
					}
					goto IL_0074;
				}
			IL_0074:
				goto __obf_state_2048_2;
			IL_007c:
				goto __obf_state_2048_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckTacticTag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.isEnemy, in value.hasTag);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckTacticTag? value)
		{
			int num = 40;
			byte b = default;
			bool isUserDisabled = default;
			bool flag = default;
			bool invert = default;
			cfg.Board.EChessTagColor eChessTagColor = default;
			CT_CheckTacticTag cT_CheckTacticTag = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 23:
					if (3 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0399;
				case 19:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_018a;
				case 42:
					if (value == null)
					{
						goto IL_04cf;
					}
					goto IL_05a3;
				case 0:
					value.isEnemy = flag;
					goto IL_0570;
				case 3:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					eChessTagColor = value.hasTag;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.EChessTagColor>(out eChessTagColor);
					goto IL_05a3;
				case 4:
				{
					CT_CheckTacticTag? obj = value;
					if (obj == null)
					{
						cT_CheckTacticTag = obj;
						num = 36;
					}
					else
					{
						cT_CheckTacticTag = obj;
						num = 15;
					}
					break;
				}
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, bool, cfg.Board.EChessTagColor>(out isUserDisabled, out invert, out flag, out eChessTagColor);
					goto IL_04cf;
				case 8:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_064a;
				case 18:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)(0) != 0;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					eChessTagColor = (cfg.Board.EChessTagColor)ExprUtility.Multiply((-1691519837), (0));
					goto IL_02ca;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_018a;
				case 6:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0570;
				case 30:
					if (2 <= b)
					{
						num = 37;
						break;
					}
					goto IL_0369;
				case 29:
					value = null;
					goto IL_032d;
				case 31:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_032d;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_01d2;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 12;
						break;
					}
					goto IL_018a;
				case 17:
					value._isUserDisabled = isUserDisabled;
					goto IL_030b;
				case 21:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckTacticTag)), ((b2)), ((b)));
					goto IL_032d;
				case 22:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.isEnemy = flag;
					value.hasTag = eChessTagColor;
					goto IL_032d;
				case 32:
					num = ((value == null) ? 18 : 9);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.EChessTagColor>(out eChessTagColor);
					_ = 4;
					goto IL_018a;
				case 13:
					b2 = (byte)num3;
					num = ((b == b2) ? 7 : 16);
					break;
				case 34:
					value = new CT_CheckTacticTag();
					num = ((!MemoryPackSerializer.release) ? 11 : 26);
					break;
				case 26:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_01d2;
				case 37:
					value.Invert = invert;
					goto IL_0369;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.Board.EChessTagColor>(out eChessTagColor);
					if (b != 4)
					{
					}
					goto IL_018a;
				case 14:
					value.Invert = invert;
					goto IL_064a;
				case 36:
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 25 : 10);
					}
					else
					{
						num = 29;
					}
					break;
				case 9:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					flag = value.isEnemy;
					eChessTagColor = value.hasTag;
					goto IL_02ca;
				case 16:
					num = ((b <= b2) ? 32 : 21);
					break;
				case 11:
					if ((1) <= b)
					{
						num = 17;
						break;
					}
					goto IL_030b;
				case 10:
					num2 = 4;
					goto IL_068b;
				case 1:
					value.hasTag = eChessTagColor;
					goto IL_032d;
				case 28:
					value.isEnemy = flag;
					goto IL_0399;
				case 41:
					value.hasTag = eChessTagColor;
					goto IL_032d;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 2;
						break;
					}
					goto IL_018a;
				case 35:
					if (4 <= b)
					{
						num = 41;
						break;
					}
					goto IL_032d;
				case 25:
					num2 = 4;
					goto IL_068b;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_018a;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
						num = 5;
						break;
					}
					goto IL_018a;
				case 7:
					num = ((value == null) ? 27 : 3);
					break;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckTacticTag)).OnAfterDeserialize();
						return;
					}
					IL_032d:
					num = 4;
					break;
					IL_0369:
					num = 23;
					break;
					IL_068b:
					num3 = num2;
					num = 13;
					break;
					IL_0570:
					num = 35;
					break;
					IL_02ca:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 38 : 19);
						break;
					}
					goto IL_018a;
					IL_05a3:
					num = 22;
					break;
					IL_04cf:
					num = 34;
					break;
					IL_0399:
					num = 31;
					break;
					IL_064a:
					num = 6;
					break;
					IL_018a:
					num = 42;
					break;
					IL_030b:
					num = 30;
					break;
					IL_01d2:
					num = 8;
					break;
				}
			}
		}
	}
}
