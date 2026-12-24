namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Category("✫ Utility")]
	[MemoryPackable(GenerateType.Object)]
	public class WaitMoveStart : ActionTask, IMemoryPackable<WaitMoveStart>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class WaitMoveStartFormatter : MemoryPackFormatter<WaitMoveStart>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitMoveStart value)
			{
				WaitMoveStart.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref WaitMoveStart value)
			{
				WaitMoveStart.Deserialize(ref reader, ref value);
			}
		}

		public bool bAttacker;

		public BattleScriptComponent battleSpt;

		public TeamEntity target;

		protected override string info => "Input : Wait Move Start.";

		static WaitMoveStart()
		{
			WaitMoveStart.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2319_default;
			__obf_state_2319_default:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitMoveStart>())
				{
					goto __obf_state_2319_1;
				}
				goto IL_001e;
			__obf_state_2319_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitMoveStart>)(new WaitMoveStartFormatter()));
				goto IL_001e;
			__obf_state_2319_2:
				if (!MemoryPackFormatterProvider.IsRegistered<WaitMoveStart[]>())
				{
					goto __obf_state_2319_3;
				}
				return;
			__obf_state_2319_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<WaitMoveStart[]>)(new ArrayFormatter<WaitMoveStart>()));
					return;
				}
			IL_001e:
				goto __obf_state_2319_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref WaitMoveStart? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Xor((-2097817526), (-2097817525)) : ExprUtility.Xor((-2097817526), (-2097817525)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref WaitMoveStart? value)
		{
			int num = 22;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			WaitMoveStart waitMoveStart = default;
			int num3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 24:
					value = null;
					goto IL_00d6;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
					}
					goto IL_02d6;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_0138;
				case 1:
					value = new WaitMoveStart();
					num = ((!MemoryPackSerializer.release) ? 4 : 11);
					break;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02d6;
				case 14:
					if (value == null)
					{
						goto IL_0138;
					}
					goto IL_01fc;
				case 8:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0336;
				case 7:
					isUserDisabled = value._isUserDisabled;
					goto IL_0167;
				case 19:
					num2 = 1;
					goto IL_0336;
				case 12:
					value._isUserDisabled = isUserDisabled;
					goto IL_00d6;
				case 16:
					return;
				case 23:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(WaitMoveStart)), ((b2)), ((b)));
					goto IL_00d6;
				case 0:
					isUserDisabled = (byte)(0) != 0;
					goto IL_0167;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 19 : 8);
					}
					else
					{
						num = 24;
					}
					break;
				case 10:
				{
					WaitMoveStart? obj = value;
					if (obj == null)
					{
						waitMoveStart = obj;
						num = 16;
					}
					else
					{
						waitMoveStart = obj;
						num = 17;
					}
					break;
				}
				case 11:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 21;
						break;
					}
					goto IL_00d6;
				case 21:
					value._isUserDisabled = isUserDisabled;
					goto IL_00d6;
				case 13:
					num = ((value != null) ? 7 : 0);
					break;
				case 15:
					b2 = (byte)num3;
					num = ((b == b2) ? 5 : 9);
					break;
				case 4:
					if ((1) <= b)
					{
						num = 12;
						break;
					}
					goto IL_00d6;
				case 9:
					num = ((b <= b2) ? 13 : 23);
					break;
				case 18:
					isUserDisabled = value._isUserDisabled;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					goto IL_01fc;
				case 5:
					num = ((value == null) ? 3 : 18);
					break;
				case 6:
					value._isUserDisabled = isUserDisabled;
					goto IL_00d6;
				case 17:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(waitMoveStart)).OnAfterDeserialize();
						return;
					}
					IL_0167:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 20 : 2);
						break;
					}
					goto IL_02d6;
					IL_0138:
					num = 1;
					break;
					IL_02d6:
					num = 14;
					break;
					IL_0336:
					num3 = num2;
					num = 15;
					break;
					IL_01fc:
					num = 6;
					break;
					IL_00d6:
					num = 10;
					break;
				}
			}
		}
	}
}
