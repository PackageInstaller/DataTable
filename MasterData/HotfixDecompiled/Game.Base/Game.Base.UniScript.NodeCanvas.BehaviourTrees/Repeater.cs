namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Repeat", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Repeats the child either x times or until it returns the specified status, or forever.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Repeat", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class Repeater : BTDecorator, IMemoryPackable<Repeater>, IMemoryPackFormatterRegister
	{
		public enum RepeaterMode
		{
			RepeatTimes,
			RepeatUntil,
			RepeatForever
		}

		public enum RepeatUntilStatus
		{
			Failure,
			Success
		}

		[Preserve]
		private sealed class RepeaterFormatter : MemoryPackFormatter<Repeater>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Repeater value)
			{
				Repeater.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Repeater value)
			{
				Repeater.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Repeater?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("repeaterMode")]
		[MemoryPackOrder(0)]
		public RepeaterMode repeaterMode;

		[Game.Base.UniScript.CanvasCore.Design.ShowIf("repeaterMode", 0)]
		[fsSerializeAs("repeatTimes")]
		[MemoryPackOrder(1)]
		public BBParameter<int> repeatTimes = (BBParameter<int>)(1);

		[Game.Base.UniScript.CanvasCore.Design.ShowIf("repeaterMode", 1)]
		[fsSerializeAs("repeatUntilStatus")]
		[MemoryPackOrder(2)]
		public RepeatUntilStatus repeatUntilStatus = (RepeatUntilStatus)ExprUtility.Xor((-2097817526), (-2097817525));

		private int currentIteration = 1;

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_0008;
			}
			goto IL_0275;
			IL_0275:
			num = 8;
			goto IL_0008;
			IL_0008:
			Status status = default;
			Repeater repeater2 = default;
			int num3 = default;
			RepeaterMode repeaterMode = default;
			while (true)
			{
				Repeater repeater;
				int num2;
				switch (num)
				{
				case 3:
					return ((Node)(this)).status;
				case 7:
					if (status == (Status)3)
					{
						return (Status)2;
					}
					num = 14;
					continue;
				case 5:
					repeater = repeater2;
					num2 = TraceRt.WI((num3), (0x10621733 ^ 223812803));
					goto IL_028e;
				case 10:
					return ((Node)(this)).status;
				case 14:
					repeaterMode = this.repeaterMode;
					num = ((repeaterMode == RepeaterMode.RepeatTimes) ? 4 : 12);
					continue;
				case 0:
					((Connection)(((BTDecorator)(this)).decoratedConnection)).Reset((((byte)(1))) != 0);
					goto IL_01a2;
				case 4:
					num = ((currentIteration < ((BBParameter<int>)(repeatTimes)).value) ? 9 : 10);
					continue;
				case 2:
					repeater2.currentIteration = num3;
					goto IL_029c;
				case 1:
					((Node)(this)).status = (Status)((int)((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard)));
					status = ((Node)(this)).status;
					if (status == (Status)2)
					{
						return (Status)2;
					}
					num = 7;
					continue;
				case 12:
					if (repeaterMode != (RepeaterMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						goto IL_029c;
					}
					num = 11;
					continue;
				case 8:
					if (((BTDecorator)(this)).decoratedConnection == null)
					{
						return (Status)5;
					}
					num = 6;
					continue;
				case 9:
					repeater = this;
					num2 = currentIteration + (1);
					if (TraceRt.On)
					{
						num3 = num2;
						repeater2 = repeater;
						num = 5;
						continue;
					}
					goto IL_028e;
				case 11:
					if (((Node)(this)).status == (Status)repeatUntilStatus)
					{
						num = 3;
						continue;
					}
					goto IL_029c;
				case 6:
					{
						if (((Connection)(((BTDecorator)(this)).decoratedConnection)).status != (Status)2)
						{
							num = 0;
							continue;
						}
						goto IL_01a2;
					}
					IL_028e:
					num3 = num2;
					repeater2 = repeater;
					num = 2;
					continue;
					IL_01a2:
					num = 1;
					continue;
					IL_029c:
					return (Status)2;
				}
				break;
			}
			TraceRt.E0((25768566));
			goto IL_0275;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_006b;
			IL_006b:
			num = 1;
			goto IL_0008;
			IL_0008:
			Repeater repeater = default;
			int num2 = default;
			while (true)
			{
				Repeater repeater2;
				int num3;
				switch (num)
				{
				case 0:
					repeater2 = repeater;
					num3 = TraceRt.WI((num2), (494288706));
					goto IL_0086;
				case 1:
					repeater2 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						repeater = repeater2;
						num = 0;
						continue;
					}
					goto IL_0086;
				case 3:
					{
						repeater.currentIteration = num2;
						return;
					}
					IL_0086:
					num2 = num3;
					repeater = repeater2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((392251319));
			goto IL_006b;
		}

		static Repeater()
		{
			Repeater.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_62_default;
			__obf_state_62_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Repeater>)(new RepeaterFormatter()));
				goto IL_005b;
			__obf_state_62_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Repeater[]>())
				{
					goto __obf_state_62_6;
				}
				goto IL_00e3;
			__obf_state_62_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Repeater.RepeaterMode>)(new UnmanagedFormatter<RepeaterMode>()));
				goto IL_0095;
			__obf_state_62_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Repeater[]>)(new ArrayFormatter<Repeater>()));
				goto IL_00e3;
			__obf_state_62_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Repeater.RepeatUntilStatus>)(new UnmanagedFormatter<RepeatUntilStatus>()));
				return;
			__obf_state_62_1:
				if (!MemoryPackFormatterProvider.IsRegistered<Repeater.RepeaterMode>())
				{
					goto __obf_state_62_0;
				}
				goto IL_0095;
			__obf_state_62_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Repeater.RepeatUntilStatus>())
				{
					goto __obf_state_62_3;
				}
				return;
			__obf_state_62_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<Repeater>())
					{
						goto __obf_state_62_5;
					}
					goto IL_005b;
				}
			IL_005b:
				goto __obf_state_62_2;
			IL_00e3:
				goto __obf_state_62_1;
			IL_0095:
				goto __obf_state_62_4;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Repeater? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 8 : 8);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.repeaterMode);
			writer.WritePackable(in value.repeatTimes);
			writer.WriteUnmanaged(in value.repeatUntilStatus);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Repeater? value)
		{
			int num = 41;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			int iD = default;
			RepeaterMode repeaterMode = default;
			BBParameter<int> bBParameter = default;
			RepeatUntilStatus repeatUntilStatus = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					b2 = (byte)num2;
					num = ((b == b2) ? 44 : 48);
					break;
				case 16:
					if (2 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0517;
				case 58:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 55;
						break;
					}
					goto IL_023e;
				case 57:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 4;
						break;
					}
					goto IL_023e;
				case 17:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_0296;
				case 22:
					value.repeaterMode = repeaterMode;
					goto IL_0575;
				case 30:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0730;
				case 23:
					value.repeaterMode = repeaterMode;
					goto IL_0256;
				case 44:
					num = ((value == null) ? 5 : 26);
					break;
				case 24:
					if (8 <= b)
					{
						num = 28;
						break;
					}
					return;
				case 27:
					value._tag = text2;
					goto IL_0730;
				case 32:
					if (6 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0575;
				case 56:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Repeater)), ((b2)), ((b)));
					return;
				case 31:
					value.repeatTimes = bBParameter;
					goto IL_03d1;
				case 45:
					if (2 <= b)
					{
						num = 40;
						break;
					}
					goto IL_05ce;
				case 43:
					value.repeatTimes = bBParameter;
					goto IL_0877;
				case 3:
					value._grouptag = grouptag;
					goto IL_0296;
				case 40:
					value._name = text;
					goto IL_05ce;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 7)
					{
						num = 14;
						break;
					}
					goto IL_023e;
				case 2:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 33;
						break;
					}
					goto IL_023e;
				case 35:
					if (4 <= b)
					{
						num = 21;
						break;
					}
					goto IL_030c;
				case 9:
					if ((1) <= b)
					{
						num = 11;
						break;
					}
					goto IL_0300;
				case 53:
					value._ID = iD;
					goto IL_0376;
				case 47:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 58;
						break;
					}
					goto IL_023e;
				case 52:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					repeaterMode = value.repeaterMode;
					bBParameter = value.repeatTimes;
					repeatUntilStatus = value.repeatUntilStatus;
					goto IL_02b2;
				case 42:
					if (7 <= b)
					{
						num = 31;
						break;
					}
					goto IL_03d1;
				case 21:
					value._tag = text2;
					goto IL_030c;
				case 39:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeatUntilStatus>(out *(Repeater.RepeatUntilStatus*)((UIntPtr)(&repeatUntilStatus)));
					_ = 8;
					goto IL_023e;
				case 12:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 57;
						break;
					}
					goto IL_023e;
				case 60:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0877;
				case 11:
					value._UID = uID;
					goto IL_0300;
				case 54:
					value._UID = uID;
					goto IL_028a;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeaterMode>(out *(Repeater.RepeaterMode*)((UIntPtr)(&repeaterMode)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_023e;
				case 6:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					repeaterMode = (RepeaterMode)(0);
					bBParameter = null;
					repeatUntilStatus = (RepeatUntilStatus)ExprUtility.Multiply((-1691519837), (0));
					goto IL_02b2;
				case 10:
					num = ((value != null) ? 52 : 6);
					break;
				case 1:
					if (value == null)
					{
						goto IL_04ad;
					}
					goto IL_061f;
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeatUntilStatus>(out *(Repeater.RepeatUntilStatus*)((UIntPtr)(&repeatUntilStatus)));
					if (b != 8)
					{
					}
					goto IL_023e;
				case 29:
					if (8 <= b)
					{
						num = 25;
						break;
					}
					return;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 51;
						break;
					}
					goto IL_023e;
				case 26:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					repeaterMode = value.repeaterMode;
					bBParameter = value.repeatTimes;
					repeatUntilStatus = value.repeatUntilStatus;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeaterMode>(out *(Repeater.RepeaterMode*)((UIntPtr)(&repeaterMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeatUntilStatus>(out *(Repeater.RepeatUntilStatus*)((UIntPtr)(&repeatUntilStatus)));
					goto IL_061f;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(BBParameter<int>?*)((UIntPtr)(&bBParameter)));
					if (b != 7)
					{
						num = 39;
						break;
					}
					goto IL_023e;
				case 48:
					num = ((b > b2) ? 56 : 10);
					break;
				case 61:
					if ((1) <= b)
					{
						num = 54;
						break;
					}
					goto IL_028a;
				case 46:
					value._grouptag = grouptag;
					goto IL_0854;
				case 20:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_0854;
				case 51:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeaterMode>(out *(Repeater.RepeaterMode*)((UIntPtr)(&repeaterMode)));
					if (b != 6)
					{
						num = 7;
						break;
					}
					goto IL_023e;
				case 34:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 19;
						break;
					}
					goto IL_023e;
				case 36:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.repeaterMode = repeaterMode;
					value.repeatTimes = bBParameter;
					value.repeatUntilStatus = repeatUntilStatus;
					return;
				case 59:
					value._ID = iD;
					goto IL_08bf;
				case 33:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 47;
						break;
					}
					goto IL_023e;
				case 8:
					value = null;
					return;
				case 50:
					if (5 <= b)
					{
						num = 53;
						break;
					}
					goto IL_0376;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 8;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 0;
					break;
				case 37:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_08bf;
				case 49:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_0256;
				case 13:
					value = new Repeater();
					num = (MemoryPackSerializer.release ? 9 : 61);
					break;
				case 15:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_023e;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Repeater.RepeaterMode>(out *(int*)((UIntPtr)(&iD)), out *(Repeater.RepeaterMode*)((UIntPtr)(&repeaterMode)));
					bBParameter = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<BBParameter<int>>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Repeater.RepeatUntilStatus>(out *(Repeater.RepeatUntilStatus*)((UIntPtr)(&repeatUntilStatus)));
					goto IL_04ad;
				case 28:
					value.repeatUntilStatus = repeatUntilStatus;
					return;
				case 38:
					value._name = text;
					goto IL_0517;
				case 19:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 12;
						break;
					}
					goto IL_023e;
				case 25:
					{
						value.repeatUntilStatus = repeatUntilStatus;
						return;
					}
					IL_0300:
					num = 16;
					break;
					IL_0575:
					num = 42;
					break;
					IL_030c:
					num = 50;
					break;
					IL_0877:
					num = 24;
					break;
					IL_08bf:
					num = 32;
					break;
					IL_0296:
					num = 30;
					break;
					IL_05ce:
					num = 17;
					break;
					IL_0854:
					num = 35;
					break;
					IL_03d1:
					num = 29;
					break;
					IL_061f:
					num = 36;
					break;
					IL_04ad:
					num = 13;
					break;
					IL_028a:
					num = 45;
					break;
					IL_0517:
					num = 20;
					break;
					IL_02b2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 15 : 34);
						break;
					}
					goto IL_023e;
					IL_0256:
					num = 60;
					break;
					IL_023e:
					num = 1;
					break;
					IL_0730:
					num = 37;
					break;
					IL_0376:
					num = 49;
					break;
				}
			}
		}
	}
}
