namespace VGame.UniScript.Impl
{
	[Name("战斗事件", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	[MemoryPackable(GenerateType.Object)]
	public class CLIP_BattleEvent : DurationActionClip, IMemoryPackable<CLIP_BattleEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_BattleEventFormatter : MemoryPackFormatter<CLIP_BattleEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BattleEvent value)
			{
				CLIP_BattleEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_BattleEvent value)
			{
				CLIP_BattleEvent.Deserialize(ref reader, ref value);
			}
		}

		public bool bInit;

		[fsSerializeAs("eventStr")]
		[MemoryPackOrder(1)]
		public string eventStr = "";

		[fsSerializeAs("state")]
		[MemoryPackOrder(2)]
		public cfg.battle_point_event.EStateTag state;

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0018;
				IL_0018:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					return $"{((ActionClip)(this)).info}[{state}]";
				}
				TraceRt.E0((401917279));
				goto IL_0018;
			}
		}

		static CLIP_BattleEvent()
		{
			CLIP_BattleEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2325_default;
			__obf_state_2325_3:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BattleEvent[]>())
				{
					goto __obf_state_2325_5;
				}
				goto IL_003c;
			__obf_state_2325_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BattleEvent[]>)(new ArrayFormatter<CLIP_BattleEvent>()));
				goto IL_003c;
			__obf_state_2325_2:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.battle_point_event.EStateTag>())
				{
					goto __obf_state_2325_0;
				}
				return;
			__obf_state_2325_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_BattleEvent>)(new CLIP_BattleEventFormatter()));
				goto IL_009a;
			__obf_state_2325_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_BattleEvent>())
				{
					goto __obf_state_2325_4;
				}
				goto IL_009a;
			__obf_state_2325_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.battle_point_event.EStateTag>)(new UnmanagedFormatter<cfg.battle_point_event.EStateTag>()));
					return;
				}
			IL_009a:
				goto __obf_state_2325_3;
			IL_003c:
				goto __obf_state_2325_2;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_BattleEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 7 : 7);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._length, in value._uid);
			writer.WriteString(value.eventStr);
			writer.WriteUnmanaged(in value.state);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_BattleEvent? value)
		{
			int num = 10;
			int uid = default;
			byte b = default;
			int id = default;
			FP fP = default;
			bool enable = default;
			FP fP2 = default;
			string text = default;
			cfg.battle_point_event.EStateTag eStateTag = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_06dc;
				case 43:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_06dc;
				case 50:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_06dc;
				case 47:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					text = value.eventStr;
					eStateTag = value.state;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					goto IL_0180;
				case 51:
					if (value != null)
					{
						goto IL_0180;
					}
					goto IL_054e;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 55;
						break;
					}
					goto IL_06dc;
				case 3:
					if (5 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0664;
				case 34:
					value._uid = uid;
					goto IL_0168;
				case 44:
					value = null;
					return;
				case 48:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_02a3;
				case 41:
					value.eventStr = text;
					goto IL_02a3;
				case 25:
					if (7 <= b)
					{
						num = 1;
						break;
					}
					return;
				case 53:
					if (2 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0835;
				case 12:
					value._startTime = fP;
					goto IL_0658;
				case 17:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CLIP_BattleEvent)), ((b2)), ((b)));
					return;
				case 6:
					num = ((value != null) ? 19 : 42);
					break;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_06dc;
				case 0:
					if ((1) <= b)
					{
						num = 8;
						break;
					}
					goto IL_0421;
				case 42:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					fP2 = default;
					uid = ExprUtility.Multiply((-1691519837), (0));
					text = null;
					eStateTag = (cfg.battle_point_event.EStateTag)(0);
					goto IL_081a;
				case 35:
					if (6 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0373;
				case 14:
					b2 = (byte)num2;
					num = ((b == b2) ? 36 : 26);
					break;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 31;
						break;
					}
					goto IL_06dc;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out id);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_06dc;
				case 8:
					value._id = id;
					goto IL_0421;
				case 2:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_06dc;
				case 22:
					if (3 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0174;
				case 31:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out uid);
					if (b != 5)
					{
						num = 43;
						break;
					}
					goto IL_06dc;
				case 23:
					value._uid = uid;
					goto IL_0664;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_04d3;
				case 1:
					value.state = eStateTag;
					return;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					_ = 7;
					goto IL_06dc;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 44;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 7 : 7);
					num = 14;
					break;
				case 11:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 20:
					value = new CLIP_BattleEvent();
					num = ((!MemoryPackSerializer.release) ? 30 : 0);
					break;
				case 33:
					value._enable = enable;
					goto IL_077b;
				case 28:
					value._length = fP2;
					goto IL_061c;
				case 29:
					value.eventStr = text;
					goto IL_0373;
				case 13:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					if (b != 7)
					{
					}
					goto IL_06dc;
				case 5:
					value.state = eStateTag;
					return;
				case 36:
					num = ((value != null) ? 47 : 54);
					break;
				case 40:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._length = fP2;
					value._uid = uid;
					value.eventStr = text;
					value.state = eStateTag;
					return;
				case 4:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_077b;
				case 26:
					num = ((b > b2) ? 17 : 6);
					break;
				case 24:
					if (4 <= b)
					{
						num = 28;
						break;
					}
					goto IL_061c;
				case 52:
					value._enable = enable;
					goto IL_0174;
				case 32:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP2);
					if (b != 4)
					{
						num = 49;
						break;
					}
					goto IL_06dc;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out fP);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_06dc;
				case 27:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0658;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out enable);
					if (b != 3)
					{
						num = 37;
						break;
					}
					goto IL_06dc;
				case 18:
					value._id = id;
					goto IL_04fb;
				case 19:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					fP2 = value._length;
					uid = value._uid;
					text = value.eventStr;
					eStateTag = value.state;
					goto IL_081a;
				case 7:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0168;
				case 45:
					value._length = fP2;
					goto IL_04d3;
				case 9:
					value._startTime = fP;
					goto IL_0835;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, FP, int>(out id, out fP, out enable, out fP2, out uid);
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<cfg.battle_point_event.EStateTag>(out eStateTag);
					goto IL_054e;
				case 30:
					{
						if ((1) <= b)
						{
							num = 18;
							break;
						}
						goto IL_04fb;
					}
					IL_081a:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 39 : 50);
						break;
					}
					goto IL_06dc;
					IL_04fb:
					num = 53;
					break;
					IL_0664:
					num = 35;
					break;
					IL_06dc:
					num = 51;
					break;
					IL_0421:
					num = 27;
					break;
					IL_054e:
					num = 20;
					break;
					IL_061c:
					num = 3;
					break;
					IL_077b:
					num = 24;
					break;
					IL_0658:
					num = 22;
					break;
					IL_0835:
					num = 4;
					break;
					IL_0180:
					num = 40;
					break;
					IL_04d3:
					num = 7;
					break;
					IL_0174:
					num = 21;
					break;
					IL_02a3:
					num = 25;
					break;
					IL_0168:
					num = 48;
					break;
					IL_0373:
					num = 11;
					break;
				}
			}
		}
	}
}
