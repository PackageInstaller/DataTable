namespace VGame.Battle.Model
{
	[Name("触发被动技能事件", 0)]
	[GraphType(EGraphType.PassiveSkill)]
	[MemoryPackable(GenerateType.Object)]
	public class AT_DispatchPSkillEvent : SimpleTask, IMemoryPackable<AT_DispatchPSkillEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_DispatchPSkillEventFormatter : MemoryPackFormatter<AT_DispatchPSkillEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DispatchPSkillEvent value)
			{
				AT_DispatchPSkillEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_DispatchPSkillEvent value)
			{
				AT_DispatchPSkillEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("Event")]
		[MemoryPackOrder(0)]
		public cfg.passive.EPSkillEvent Event;

		static AT_DispatchPSkillEvent()
		{
			AT_DispatchPSkillEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2416_default;
			__obf_state_2416_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DispatchPSkillEvent>)(new AT_DispatchPSkillEventFormatter()));
				goto IL_006c;
			__obf_state_2416_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.passive.EPSkillEvent>())
				{
					goto __obf_state_2416_5;
				}
				return;
			__obf_state_2416_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.passive.EPSkillEvent>)(new UnmanagedFormatter<cfg.passive.EPSkillEvent>()));
				return;
			__obf_state_2416_default:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DispatchPSkillEvent>())
				{
					goto __obf_state_2416_4;
				}
				goto IL_006c;
			__obf_state_2416_3:
				if (!MemoryPackFormatterProvider.IsRegistered<AT_DispatchPSkillEvent[]>())
				{
					goto __obf_state_2416_0;
				}
				goto IL_0074;
			__obf_state_2416_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<AT_DispatchPSkillEvent[]>)(new ArrayFormatter<AT_DispatchPSkillEvent>()));
					goto IL_0074;
				}
			IL_006c:
				goto __obf_state_2416_3;
			IL_0074:
				goto __obf_state_2416_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_DispatchPSkillEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 2 : 2);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Event);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_DispatchPSkillEvent? value)
		{
			int num = 19;
			cfg.passive.EPSkillEvent ePSkillEvent = default;
			bool isUserDisabled = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			AT_DispatchPSkillEvent aT_DispatchPSkillEvent = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					value.Event = ePSkillEvent;
					goto IL_03a0;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_02d7;
				case 21:
					b2 = (byte)num2;
					num = ((b == b2) ? 18 : 9);
					break;
				case 18:
					num = ((value == null) ? 7 : 6);
					break;
				case 20:
					value = null;
					goto IL_03a0;
				case 5:
					num = ((value != null) ? 14 : 10);
					break;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 11;
						break;
					}
					goto IL_00b4;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.passive.EPSkillEvent>(out ePSkillEvent);
					_ = 2;
					goto IL_02d7;
				case 3:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_DispatchPSkillEvent)), ((b2)), ((b)));
					goto IL_03a0;
				case 8:
					if (2 <= b)
					{
						num = 24;
						break;
					}
					goto IL_03a0;
				case 10:
					isUserDisabled = (byte)(0) != 0;
					ePSkillEvent = (cfg.passive.EPSkillEvent)(0);
					goto IL_020e;
				case 9:
					num = ((b > b2) ? 3 : 5);
					break;
				case 26:
					if (value == null)
					{
						goto IL_00dc;
					}
					goto IL_01c7;
				case 24:
					value.Event = ePSkillEvent;
					goto IL_03a0;
				case 0:
					value._isUserDisabled = isUserDisabled;
					value.Event = ePSkillEvent;
					goto IL_03a0;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, cfg.passive.EPSkillEvent>(out isUserDisabled, out ePSkillEvent);
					goto IL_00dc;
				case 13:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_03a0;
				case 14:
					isUserDisabled = value._isUserDisabled;
					ePSkillEvent = value.Event;
					goto IL_020e;
				case 2:
				{
					AT_DispatchPSkillEvent? obj = value;
					if (obj == null)
					{
						aT_DispatchPSkillEvent = obj;
						num = 12;
					}
					else
					{
						aT_DispatchPSkillEvent = obj;
						num = 15;
					}
					break;
				}
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.passive.EPSkillEvent>(out ePSkillEvent);
					if (b != 2)
					{
					}
					goto IL_02d7;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_0250;
				case 12:
					return;
				case 22:
					value = new AT_DispatchPSkillEvent();
					num = ((!MemoryPackSerializer.release) ? 16 : 4);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num2 = ((!MemoryPackSerializer.release) ? 2 : 2);
						num = 21;
					}
					else
					{
						num = 20;
					}
					break;
				case 16:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0250;
				case 6:
					isUserDisabled = value._isUserDisabled;
					ePSkillEvent = value.Event;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.passive.EPSkillEvent>(out ePSkillEvent);
					goto IL_01c7;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_00b4;
				case 17:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_02d7;
				case 15:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_DispatchPSkillEvent)).OnAfterDeserialize();
						return;
					}
					IL_020e:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 17 : 25);
						break;
					}
					goto IL_02d7;
					IL_03a0:
					num = 2;
					break;
					IL_0250:
					num = 8;
					break;
					IL_00b4:
					num = 13;
					break;
					IL_01c7:
					num = 0;
					break;
					IL_00dc:
					num = 22;
					break;
					IL_02d7:
					num = 26;
					break;
				}
			}
		}
	}
}
