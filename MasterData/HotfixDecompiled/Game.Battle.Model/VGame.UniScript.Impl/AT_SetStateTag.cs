namespace VGame.UniScript.Impl
{
	[Name("设置状态Tag", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_SetStateTag : SimpleTask, IMemoryPackable<AT_SetStateTag>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_SetStateTagFormatter : MemoryPackFormatter<AT_SetStateTag>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetStateTag value)
			{
				AT_SetStateTag.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_SetStateTag value)
			{
				AT_SetStateTag.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("s")]
		[MemoryPackOrder(0)]
		public cfg.battle_point_event.EStateTag StateTag;

		[fsSerializeAs("b")]
		[MemoryPackOrder(1)]
		public bool bSet = (byte)(1) != 0;

		static AT_SetStateTag()
		{
			AT_SetStateTag.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2305_default;
			__obf_state_2305_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.battle_point_event.EStateTag>)(new UnmanagedFormatter<cfg.battle_point_event.EStateTag>()));
				return;
			__obf_state_2305_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetStateTag>)(new AT_SetStateTagFormatter()));
				goto IL_0079;
			__obf_state_2305_0:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_SetStateTag[]>())
				{
					goto __obf_state_2305_5;
				}
				goto IL_003a;
			__obf_state_2305_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_SetStateTag[]>)(new ArrayFormatter<AT_SetStateTag>()));
				goto IL_003a;
			__obf_state_2305_4:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.battle_point_event.EStateTag>())
				{
					goto __obf_state_2305_1;
				}
				return;
			__obf_state_2305_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AT_SetStateTag>())
					{
						goto __obf_state_2305_2;
					}
					goto IL_0079;
				}
			IL_0079:
				goto __obf_state_2305_0;
			IL_003a:
				goto __obf_state_2305_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_SetStateTag? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.StateTag, in value.bSet);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_SetStateTag? value)
		{
			int num = 33;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			bool isUserDisabled = default;
			AT_SetStateTag aT_SetStateTag = default;
			cfg.battle_point_event.EStateTag stateTag = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_SetStateTag)), ((b2)), ((b)));
					goto IL_03a4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 12;
					}
					else
					{
						num = 17;
					}
					break;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0449;
				case 2:
				{
					AT_SetStateTag? obj = value;
					if (obj == null)
					{
						aT_SetStateTag = obj;
						num = 10;
					}
					else
					{
						aT_SetStateTag = obj;
						num = 28;
					}
					break;
				}
				case 18:
					if (2 <= b)
					{
						num = 34;
						break;
					}
					goto IL_03bc;
				case 8:
					isUserDisabled = (byte)(0) != 0;
					stateTag = (cfg.battle_point_event.EStateTag)(0);
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_04d4;
				case 24:
					value = new AT_SetStateTag();
					num = (MemoryPackSerializer.release ? 1 : 16);
					break;
				case 10:
					return;
				case 25:
					value.bSet = flag;
					goto IL_03a4;
				case 7:
					value.StateTag = stateTag;
					goto IL_04c8;
				case 22:
					value.bSet = flag;
					goto IL_03a4;
				case 6:
					value._isUserDisabled = isUserDisabled;
					value.StateTag = stateTag;
					value.bSet = flag;
					goto IL_03a4;
				case 34:
					value.StateTag = stateTag;
					goto IL_03bc;
				case 4:
					value._isUserDisabled = isUserDisabled;
					goto IL_0260;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 3)
					{
					}
					goto IL_0102;
				case 9:
					num = ((b <= b2) ? 31 : 13);
					break;
				case 1:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 4;
						break;
					}
					goto IL_0260;
				case 27:
					if (3 <= b)
					{
						num = 22;
						break;
					}
					goto IL_03a4;
				case 5:
					isUserDisabled = value._isUserDisabled;
					stateTag = value.StateTag;
					flag = value.bSet;
					goto IL_04d4;
				case 21:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_0102;
				case 3:
					if (value == null)
					{
						goto IL_018b;
					}
					goto IL_02ac;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out stateTag);
					if (b != 2)
					{
						num = 32;
						break;
					}
					goto IL_0102;
				case 17:
					value = null;
					goto IL_03a4;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.battle_point_event.EStateTag, bool>(out isUserDisabled, out stateTag, out flag);
					goto IL_018b;
				case 31:
					num = ((value != null) ? 5 : 8);
					break;
				case 29:
					if (2 <= b)
					{
						num = 7;
						break;
					}
					goto IL_04c8;
				case 19:
					isUserDisabled = value._isUserDisabled;
					stateTag = value.StateTag;
					flag = value.bSet;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out stateTag);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					goto IL_02ac;
				case 30:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_03a4;
				case 16:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0449;
				case 14:
					num = ((value == null) ? 0 : 19);
					break;
				case 12:
					b2 = (byte)num2;
					num = ((b == b2) ? 14 : 9);
					break;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out stateTag);
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_0102;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					_ = 3;
					goto IL_0102;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 26;
						break;
					}
					goto IL_0102;
				case 28:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_SetStateTag)).OnAfterDeserialize();
						return;
					}
					IL_04c8:
					num = 27;
					break;
					IL_04d4:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 21 : 23);
						break;
					}
					goto IL_0102;
					IL_03a4:
					num = 2;
					break;
					IL_02ac:
					num = 6;
					break;
					IL_018b:
					num = 24;
					break;
					IL_0449:
					num = 29;
					break;
					IL_0102:
					num = 3;
					break;
					IL_03bc:
					num = 30;
					break;
					IL_0260:
					num = 18;
					break;
				}
			}
		}
	}
}
