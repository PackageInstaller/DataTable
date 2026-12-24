namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("检测对齐事件", 0)]
	public class CT_CheckEventState : CConditionTask, IMemoryPackable<CT_CheckEventState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_CheckEventStateFormatter : MemoryPackFormatter<CT_CheckEventState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckEventState value)
			{
				CT_CheckEventState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_CheckEventState value)
			{
				cfg.script.CT_CheckEventState.Deserialize(ref reader, ref value);
			}
		}

		[ExcelInLine(";")]
		[fsSerializeAs("s")]
		[LubanName("state")]
		[MemoryPackOrder(0)]
		public List<cfg.battle_point_event.EStateTag> State;

		[fsSerializeAs("be")]
		[LubanName("bEnemy")]
		[MemoryPackOrder(1)]
		public bool BEnemy;

		public const int __ID__ = 1602083668;

		[MemoryPackConstructor]
		public CT_CheckEventState()
		{
		}

		public CT_CheckEventState(ByteBuf _buf)
		{
			int num = 1;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((num2 < num3) ? 3 : 2);
					break;
				default:
					base..ctor(_buf);
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					State = new List<cfg.battle_point_event.EStateTag>(num3);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0082;
				case 3:
				{
					cfg.battle_point_event.EStateTag item = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					State.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0082;
				}
				case 2:
					{
						BEnemy = ((ByteBuf)(_buf)).ReadBool();
						return;
					}
					IL_0082:
					num = 0;
					break;
				}
			}
		}

		public static CT_CheckEventState DeserializeCT_CheckEventState(ByteBuf _buf)
		{
			return new CT_CheckEventState(_buf);
		}

		public override int GetTypeId()
		{
			return 1602083668;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CConditionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CConditionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ Invert:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = Invert.ToString();
			array[2] = ",State:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EStateTag>)(State));
			array[4] = ",BEnemy:";
			array[5] = BEnemy.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static CT_CheckEventState()
		{
			cfg.script.CT_CheckEventState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2011_default;
			__obf_state_2011_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.battle_point_event.EStateTag>)(new UnmanagedFormatter<cfg.battle_point_event.EStateTag>()));
				return;
			__obf_state_2011_1:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.battle_point_event.EStateTag>())
				{
					goto __obf_state_2011_3;
				}
				return;
			__obf_state_2011_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckEventState>)(new CT_CheckEventStateFormatter()));
				goto IL_008b;
			__obf_state_2011_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<cfg.battle_point_event.EStateTag>>)(new ListFormatter<cfg.battle_point_event.EStateTag>()));
				goto IL_0067;
			__obf_state_2011_7:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckEventState[]>())
				{
					goto __obf_state_2011_0;
				}
				goto IL_00af;
			__obf_state_2011_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<cfg.battle_point_event.EStateTag>>())
				{
					goto __obf_state_2011_5;
				}
				goto IL_0067;
			__obf_state_2011_default:
				if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.CT_CheckEventState>())
				{
					goto __obf_state_2011_4;
				}
				goto IL_008b;
			__obf_state_2011_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.CT_CheckEventState[]>)(new ArrayFormatter<CT_CheckEventState>()));
					goto IL_00af;
				}
			IL_008b:
				goto __obf_state_2011_7;
			IL_00af:
				goto __obf_state_2011_2;
			IL_0067:
				goto __obf_state_2011_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_CheckEventState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert);
			writer.WriteValue(in value.State);
			writer.WriteUnmanaged(in value.BEnemy);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_CheckEventState? value)
		{
			int num = 24;
			bool invert = default;
			byte b = default;
			bool isUserDisabled = default;
			List<cfg.battle_point_event.EStateTag> state = default;
			bool bEnemy = default;
			byte b2 = default;
			int num3 = default;
			CT_CheckEventState cT_CheckEventState = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_01b4;
				case 40:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0654;
				case 22:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					state = value.State;
					bEnemy = value.BEnemy;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref state);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					goto IL_037b;
				case 23:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0393;
				case 1:
					value._isUserDisabled = isUserDisabled;
					goto IL_0393;
				case 12:
					value.Invert = invert;
					goto IL_0244;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					_ = 4;
					goto IL_01b4;
				case 28:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_CheckEventState)), ((b2)), ((b)));
					goto IL_04af;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref state);
					if (b != 3)
					{
						num = 42;
						break;
					}
					goto IL_01b4;
				case 26:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_01b4;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref state);
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_01b4;
				case 2:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_04af;
				case 30:
					num = ((value == null) ? 14 : 8);
					break;
				case 17:
					if (value == null)
					{
						goto IL_0309;
					}
					goto IL_037b;
				case 34:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_01b4;
				case 18:
					value.State = state;
					goto IL_02f3;
				case 9:
					b2 = (byte)num3;
					num = ((b == b2) ? 10 : 13);
					break;
				case 13:
					num = ((b <= b2) ? 30 : 28);
					break;
				case 10:
					num = ((value == null) ? 0 : 22);
					break;
				case 29:
					value.State = state;
					goto IL_03c0;
				case 41:
					value.Invert = invert;
					goto IL_0459;
				case 6:
					num2 = 4;
					goto IL_0687;
				case 38:
				{
					CT_CheckEventState? obj = value;
					if (obj == null)
					{
						cT_CheckEventState = obj;
						num = 16;
					}
					else
					{
						cT_CheckEventState = obj;
						num = 20;
					}
					break;
				}
				case 5:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_03c0;
				case 19:
					value = new CT_CheckEventState();
					num = ((!MemoryPackSerializer.release) ? 40 : 23);
					break;
				case 14:
					isUserDisabled = (byte)(0) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					state = null;
					bEnemy = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_033f;
				case 37:
					value.BEnemy = bEnemy;
					goto IL_04af;
				case 25:
					if (3 <= b)
					{
						num = 18;
						break;
					}
					goto IL_02f3;
				case 7:
					if (4 <= b)
					{
						num = 36;
						break;
					}
					goto IL_04af;
				case 8:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					state = value.State;
					bEnemy = value.BEnemy;
					goto IL_033f;
				case 21:
					if (2 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0244;
				case 42:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					if (b != 4)
					{
					}
					goto IL_01b4;
				case 3:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_01b4;
				case 15:
					value = null;
					goto IL_04af;
				case 0:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool>(out isUserDisabled, out invert);
					state = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<cfg.battle_point_event.EStateTag>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out bEnemy);
					goto IL_0309;
				case 36:
					value.BEnemy = bEnemy;
					goto IL_04af;
				case 32:
					if (2 <= b)
					{
						num = 41;
						break;
					}
					goto IL_0459;
				case 31:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.State = state;
					value.BEnemy = bEnemy;
					goto IL_04af;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_0654;
				case 33:
					num2 = 4;
					goto IL_0687;
				case 16:
					return;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = (MemoryPackSerializer.release ? 33 : 6);
					}
					else
					{
						num = 15;
					}
					break;
				case 20:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_CheckEventState)).OnAfterDeserialize();
						return;
					}
					IL_02f3:
					num = 7;
					break;
					IL_0309:
					num = 19;
					break;
					IL_0393:
					num = 32;
					break;
					IL_033f:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 34 : 26);
						break;
					}
					goto IL_01b4;
					IL_037b:
					num = 31;
					break;
					IL_01b4:
					num = 17;
					break;
					IL_0654:
					num = 21;
					break;
					IL_0687:
					num3 = num2;
					num = 9;
					break;
					IL_0459:
					num = 5;
					break;
					IL_03c0:
					num = 2;
					break;
					IL_04af:
					num = 38;
					break;
					IL_0244:
					num = 25;
					break;
				}
			}
		}
	}
}
