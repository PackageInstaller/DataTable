namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Utility")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Log text in the console", "")]
	[MemoryPackable(GenerateType.Object)]
	public class DebugLog : CallableActionNode<string, string>, IMemoryPackable<DebugLog>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class DebugLogFormatter : MemoryPackFormatter<DebugLog>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugLog value)
			{
				DebugLog.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref DebugLog value)
			{
				DebugLog.Deserialize(ref reader, ref value);
			}
		}

		public override void Invoke(string title, string text)
		{
			Graph graph = ((Node)(((SimplexNode)(this)).parentNode)).graph;
			ZString.Concat((string)("Log="), (string)(title), (string)("-"), (string)(text), (string)("\nAgent="), (string)(((Entity)(((Node)(((SimplexNode)(this)).parentNode)).Domain())).GetDebugString()), (string)(" | Graph="), (string)(((Graph)(graph)).GetDebugString()));
		}

		static DebugLog()
		{
			DebugLog.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2186_default;
			__obf_state_2186_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugLog[]>)(new ArrayFormatter<DebugLog>()));
				return;
			__obf_state_2186_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<DebugLog>)(new DebugLogFormatter()));
				goto IL_002f;
			__obf_state_2186_3:
				if (!MemoryPackFormatterProvider.IsRegistered<DebugLog[]>())
				{
					goto __obf_state_2186_1;
				}
				return;
			__obf_state_2186_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<DebugLog>())
					{
						goto __obf_state_2186_0;
					}
					goto IL_002f;
				}
			IL_002f:
				goto __obf_state_2186_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref DebugLog? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
			}
			else
			{
				writer.WriteObjectHeader((byte)ExprUtility.Multiply((-1691519837), (0)));
			}
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref DebugLog? value)
		{
			int num = 0;
			byte b = default;
			byte b2 = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 8 : 1);
					}
					else
					{
						num = 9;
					}
					break;
				case 2:
					if (value == null)
					{
						goto IL_00cf;
					}
					return;
				case 4:
					value = new DebugLog();
					_ = MemoryPackSerializer.release;
					return;
				case 3:
					_ = value;
					if (b != 0)
					{
						_ = MemoryPackSerializer.release;
					}
					num = 2;
					break;
				case 5:
					b2 = (byte)num3;
					num = ((b != b2) ? 10 : 7);
					break;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				case 9:
					value = null;
					return;
				case 6:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(DebugLog)), ((b2)), ((b)));
					return;
				case 8:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0154;
				case 10:
					num = ((b > b2) ? 6 : 3);
					break;
				case 7:
					{
						if (value == null)
						{
							goto IL_00cf;
						}
						return;
					}
					IL_00cf:
					num = 4;
					break;
					IL_0154:
					num3 = num2;
					num = 5;
					break;
				}
			}
		}
	}
}
