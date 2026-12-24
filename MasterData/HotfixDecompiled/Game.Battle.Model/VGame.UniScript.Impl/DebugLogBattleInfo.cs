namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Log BattleInfo", "")]
	[MemoryPackable(GenerateType.Object)]
	public class DebugLogBattleInfo : CallableActionNode<BattleLogTag, string, string>, IMemoryPackable<DebugLogBattleInfo>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DebugLogBattleInfoFormatter : MemoryPackFormatter<DebugLogBattleInfo>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugLogBattleInfo value)
			{
				DebugLogBattleInfo.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DebugLogBattleInfo value)
			{
				DebugLogBattleInfo.Deserialize(ref reader, ref value);
			}
		}

		public override void Invoke(BattleLogTag tag, string title, string text)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Node)(((SimplexNode)(this)).parentNode)).LogInfo((BattleLogTag)((int)tag), (string)(ZString.Concat((string)("Log="), (string)(title), (string)("-"), (string)(text))));
				return;
			}
			TraceRt.E0((439111452));
			goto IL_003a;
		}

		static DebugLogBattleInfo()
		{
			DebugLogBattleInfo.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2187_default;
			__obf_state_2187_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugLogBattleInfo[]>)(new ArrayFormatter<DebugLogBattleInfo>()));
				return;
			__obf_state_2187_3:
				if (!MemoryPackFormatterProvider.IsRegistered<DebugLogBattleInfo[]>())
				{
					goto __obf_state_2187_1;
				}
				return;
			__obf_state_2187_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugLogBattleInfo>)(new DebugLogBattleInfoFormatter()));
				goto IL_0045;
			__obf_state_2187_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DebugLogBattleInfo>())
					{
						goto __obf_state_2187_0;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_2187_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugLogBattleInfo? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)(0));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DebugLogBattleInfo? value)
		{
			int num = 8;
			byte b2 = default;
			byte b = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 4:
					value = null;
					return;
				case 5:
					value = new DebugLogBattleInfo();
					_ = MemoryPackSerializer.release;
					return;
				case 0:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DebugLogBattleInfo)), ((b2)), ((b)));
					return;
				case 2:
					b2 = (byte)num3;
					num = ((b == b2) ? 6 : 3);
					break;
				case 6:
					if (value == null)
					{
						goto IL_0041;
					}
					return;
				case 3:
					num = ((b <= b2) ? 10 : 0);
					break;
				case 7:
					num2 = 0;
					goto IL_0157;
				case 10:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 9;
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 7);
					}
					else
					{
						num = 4;
					}
					break;
				case 9:
					if (value == null)
					{
						goto IL_0041;
					}
					return;
				case 1:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0157;
					}
					IL_0041:
					num = 5;
					break;
					IL_0157:
					num3 = num2;
					num = 2;
					break;
				}
			}
		}
	}
}
