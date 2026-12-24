namespace cfg.script
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	[Name("打点事件", 0)]
	public class AT_FirePointEvent : CActionTask, IMemoryPackable<AT_FirePointEvent>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AT_FirePointEventFormatter : MemoryPackFormatter<AT_FirePointEvent>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FirePointEvent value)
			{
				AT_FirePointEvent.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AT_FirePointEvent value)
			{
				cfg.script.AT_FirePointEvent.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("eid")]
		[LubanName("evtID")]
		[MemoryPackOrder(0)]
		public int EvtID;

		[fsSerializeAs("iste")]
		[LubanName("isTeamEvent")]
		[MemoryPackOrder(1)]
		public bool IsTeamEvent;

		[fsSerializeAs("isee")]
		[LubanName("isEnemyEvent")]
		[MemoryPackOrder(2)]
		public bool IsEnemyEvent;

		public const int __ID__ = 744851721;

		[MemoryPackConstructor]
		public AT_FirePointEvent()
		{
		}

		public AT_FirePointEvent(ByteBuf _buf)
			: base(_buf)
		{
			EvtID = ((ByteBuf)(_buf)).ReadInt();
			IsTeamEvent = ((ByteBuf)(_buf)).ReadBool();
			IsEnemyEvent = ((ByteBuf)(_buf)).ReadBool();
		}

		public static AT_FirePointEvent DeserializeAT_FirePointEvent(ByteBuf _buf)
		{
			return new AT_FirePointEvent(_buf);
		}

		public override int GetTypeId()
		{
			return 744851721;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.script.CActionTask)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.script.CActionTask)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ EvtID:";
			array[1] = EvtID.ToString();
			array[2] = ",IsTeamEvent:";
			array[3] = IsTeamEvent.ToString();
			array[4] = ",IsEnemyEvent:";
			array[5] = IsEnemyEvent.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}

		static AT_FirePointEvent()
		{
			cfg.script.AT_FirePointEvent.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_FirePointEvent[]>())
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_FirePointEvent>)(new AT_FirePointEventFormatter()));
					break;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<cfg.script.AT_FirePointEvent[]>)(new ArrayFormatter<AT_FirePointEvent>()));
					return;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<cfg.script.AT_FirePointEvent>())
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 2;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AT_FirePointEvent? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : (4));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.EvtID, in value.IsTeamEvent, in value.IsEnemyEvent);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AT_FirePointEvent? value)
		{
			int num = 8;
			byte b = default;
			bool isUserDisabled = default;
			bool isEnemyEvent = default;
			int evtID = default;
			bool isTeamEvent = default;
			AT_FirePointEvent aT_FirePointEvent = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 38:
					num = ((value == null) ? 11 : 7);
					break;
				case 29:
					if (4 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0566;
				case 21:
					if (3 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0389;
				case 37:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_0148;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemyEvent);
					_ = 4;
					goto IL_0148;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemyEvent);
					if (b != 4)
					{
					}
					goto IL_0148;
				case 17:
					return;
				case 2:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0697;
				case 3:
					num3 = ExprUtility.Add((2018297415), (-2018297411));
					goto IL_0697;
				case 20:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out evtID);
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_0148;
				case 36:
					value = new AT_FirePointEvent();
					num = (MemoryPackSerializer.release ? 32 : 4);
					break;
				case 11:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, int, bool, bool>(out isUserDisabled, out evtID, out isTeamEvent, out isEnemyEvent);
					goto IL_0283;
				case 32:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 33;
						break;
					}
					goto IL_0455;
				case 23:
				{
					AT_FirePointEvent? obj = value;
					if (obj == null)
					{
						aT_FirePointEvent = obj;
						num = 17;
					}
					else
					{
						aT_FirePointEvent = obj;
						num = 18;
					}
					break;
				}
				case 26:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					evtID = ExprUtility.Multiply((-1691519837), (0));
					isTeamEvent = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					isEnemyEvent = (byte)(0) != 0;
					goto IL_055b;
				case 25:
					value.IsTeamEvent = isTeamEvent;
					goto IL_0389;
				case 5:
					value = null;
					goto IL_0566;
				case 15:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeamEvent);
					if (b != 3)
					{
						num = 1;
						break;
					}
					goto IL_0148;
				case 4:
					if ((1) <= b)
					{
						num = 16;
						break;
					}
					goto IL_0154;
				case 9:
					b2 = (byte)num2;
					num = ((b != b2) ? 13 : 38);
					break;
				case 14:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_02c0;
				case 31:
					if (3 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0674;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeamEvent);
					if (b != 3)
					{
						num = 27;
						break;
					}
					goto IL_0148;
				case 0:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0566;
				case 34:
					value.IsEnemyEvent = isEnemyEvent;
					goto IL_0566;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 28;
						break;
					}
					goto IL_0148;
				case 22:
					if (value == null)
					{
						goto IL_0283;
					}
					goto IL_057e;
				case 40:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_05dc;
				case 16:
					value._isUserDisabled = isUserDisabled;
					goto IL_0154;
				case 35:
					value.IsEnemyEvent = isEnemyEvent;
					goto IL_0566;
				case 13:
					num = ((b <= b2) ? 6 : 41);
					break;
				case 30:
					isUserDisabled = value._isUserDisabled;
					evtID = value.EvtID;
					isTeamEvent = value.IsTeamEvent;
					isEnemyEvent = value.IsEnemyEvent;
					goto IL_055b;
				case 41:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(AT_FirePointEvent)), ((b2)), ((b)));
					goto IL_0566;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out evtID);
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_0148;
				case 39:
					value.IsTeamEvent = isTeamEvent;
					goto IL_0674;
				case 19:
					value._isUserDisabled = isUserDisabled;
					value.EvtID = evtID;
					value.IsTeamEvent = isTeamEvent;
					value.IsEnemyEvent = isEnemyEvent;
					goto IL_0566;
				case 42:
					value.EvtID = evtID;
					goto IL_05dc;
				case 33:
					value._isUserDisabled = isUserDisabled;
					goto IL_0455;
				case 6:
					num = ((value == null) ? 26 : 30);
					break;
				case 10:
					value.EvtID = evtID;
					goto IL_02c0;
				case 7:
					isUserDisabled = value._isUserDisabled;
					evtID = value.EvtID;
					isTeamEvent = value.IsTeamEvent;
					isEnemyEvent = value.IsEnemyEvent;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out evtID);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isTeamEvent);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isEnemyEvent);
					goto IL_057e;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 2 : 3);
					}
					else
					{
						num = 5;
					}
					break;
				case 18:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(aT_FirePointEvent)).OnAfterDeserialize();
						return;
					}
					IL_0148:
					num = 22;
					break;
					IL_0455:
					num = 14;
					break;
					IL_05dc:
					num = 31;
					break;
					IL_057e:
					num = 19;
					break;
					IL_0283:
					num = 36;
					break;
					IL_0566:
					num = 23;
					break;
					IL_0389:
					num = 29;
					break;
					IL_0674:
					num = 0;
					break;
					IL_02c0:
					num = 21;
					break;
					IL_0154:
					num = 40;
					break;
					IL_0697:
					num2 = num3;
					num = 9;
					break;
					IL_055b:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 37 : 12);
						break;
					}
					goto IL_0148;
				}
			}
		}
	}
}
