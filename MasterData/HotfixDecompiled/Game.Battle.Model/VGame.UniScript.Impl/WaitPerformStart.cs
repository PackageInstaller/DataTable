namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitPerformStart : ActionTask, IMemoryPackable<WaitPerformStart>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitPerformStartFormatter : MemoryPackFormatter<WaitPerformStart>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitPerformStart value)
			{
				WaitPerformStart.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitPerformStart value)
			{
				WaitPerformStart.Deserialize(ref reader, ref value);
			}
		}

		public BattleScriptComponent battleSpt;

		public TeamEntity team;

		protected override string info => "Input : Wait Perform Start.";

		static WaitPerformStart()
		{
			WaitPerformStart.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2320_default;
			__obf_state_2320_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitPerformStart>)(new WaitPerformStartFormatter()));
				goto IL_0074;
			__obf_state_2320_1:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitPerformStart[]>())
				{
					goto __obf_state_2320_2;
				}
				return;
			__obf_state_2320_default:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitPerformStart>())
				{
					goto __obf_state_2320_3;
				}
				goto IL_0074;
			__obf_state_2320_2:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitPerformStart[]>)(new ArrayFormatter<WaitPerformStart>()));
					return;
				}
			IL_0074:
				goto __obf_state_2320_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitPerformStart? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitPerformStart? value)
		{
			int num = 6;
			byte b = default;
			bool isUserDisabled = default;
			byte b2 = default;
			int num2 = default;
			WaitPerformStart waitPerformStart = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 0:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_01f0;
				case 17:
					value = null;
					goto IL_01f0;
				case 19:
					if (value != null)
					{
						goto IL_00e6;
					}
					goto IL_011a;
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 16;
						break;
					}
					goto IL_01f0;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					_ = 1;
					goto IL_0148;
				case 10:
					num = ((b > b2) ? 2 : 3);
					break;
				case 13:
					num3 = 1;
					goto IL_0327;
				case 3:
					num = ((value != null) ? 15 : 9);
					break;
				case 23:
					value = new WaitPerformStart();
					num = (MemoryPackSerializer.release ? 11 : 0);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 7 : 13);
					}
					else
					{
						num = 17;
					}
					break;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_01f0;
				case 9:
					isUserDisabled = (byte)(0) != 0;
					goto IL_029b;
				case 7:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0327;
				case 2:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(WaitPerformStart)), ((b2)), ((b)));
					goto IL_01f0;
				case 18:
					num = ((value == null) ? 20 : 14);
					break;
				case 8:
					b2 = (byte)num2;
					num = ((b != b2) ? 10 : 18);
					break;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_01f0;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_011a;
				case 12:
				{
					WaitPerformStart? obj = value;
					if (obj == null)
					{
						waitPerformStart = obj;
						num = 22;
					}
					else
					{
						waitPerformStart = obj;
						num = 24;
					}
					break;
				}
				case 14:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_00e6;
				case 15:
					isUserDisabled = value._isUserDisabled;
					goto IL_029b;
				case 22:
					return;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					}
					goto IL_0148;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_01f0;
				case 24:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(waitPerformStart)).OnAfterDeserialize();
						return;
					}
					IL_01f0:
					num = 12;
					break;
					IL_00e6:
					num = 1;
					break;
					IL_011a:
					num = 23;
					break;
					IL_029b:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 4 : 5);
						break;
					}
					goto IL_0148;
					IL_0327:
					num2 = num3;
					num = 8;
					break;
					IL_0148:
					num = 19;
					break;
				}
			}
		}
	}
}
