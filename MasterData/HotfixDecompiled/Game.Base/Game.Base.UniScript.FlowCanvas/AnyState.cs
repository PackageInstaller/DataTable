namespace Game.Base.UniScript.FlowCanvas
{
	[Name("Any State", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("The transitions of this node will be constantly checked. If any becomes true, that transition will take place. This is not a state.", "")]
	[Color("b3ff7f", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	public class AnyState : FSMNode, IUpdatable, IGraphElement, IMemoryPackable<AnyState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class AnyStateFormatter : MemoryPackFormatter<AnyState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyState value)
			{
				AnyState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref AnyState value)
			{
				AnyState.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(AnyState?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("dontRetriggerStates")]
		[MemoryPackOrder(0)]
		[fsHideInInspector]
		public bool dontRetriggerStates;

		[fsSerializeAs("ExclusionStatus")]
		[MemoryPackOrder(1)]
		public List<string> ExclusionStatus = new List<string>();

		public override string name => "FROM ANY STATE";

		public override int maxInConnections => 0;

		public override int maxOutConnections => -1;

		public override bool allowAsPrime => (byte)(0) != 0;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00a6;
			IL_00a6:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					((FSMConnection)(((Node)(this)).outConnections[num2] as FSMConnection)).EnableCondition((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					num2 += 1;
					goto IL_00b1;
				case 0:
					if (num2 >= ((Node)(this)).outConnections.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 3:
					{
						num2 = 0;
						goto IL_00b1;
					}
					IL_00b1:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((353875366));
			goto IL_00a6;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0094;
			IL_0094:
			num = 2;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 = 0;
					goto IL_0089;
				case 0:
					((FSMConnection)(((Node)(this)).outConnections[num2] as FSMConnection)).DisableCondition();
					num2 += 1;
					goto IL_0089;
				case 3:
					{
						if (num2 < ((Node)(this)).outConnections.Count)
						{
							num = 0;
							continue;
						}
						return;
					}
					IL_0089:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((36397994));
			goto IL_0094;
		}

		public unsafe void Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000c;
			}
			goto IL_0231;
			IL_0231:
			num = 6;
			goto IL_000c;
			IL_000c:
			FSMConnection fSMConnection = default;
			AConditionTaskHandler aConditionTaskHandler = default;
			ConditionTask conditionTask = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					if (((FSM)(((FSMNode)(this)).FSM)).currentState == (FSMState)((Connection)(fSMConnection)).targetNode)
					{
						num = 9;
						continue;
					}
					goto IL_0225;
				case 1:
					((AConditionTaskHandler)(aConditionTaskHandler)).OnCheckTrue((ConditionTask)(conditionTask));
					return;
				case 9:
					if (((Node)(((FSM)(((FSMNode)(this)).FSM)).currentState)).status == (Status)2)
					{
						goto IL_020c;
					}
					goto IL_0225;
				case 5:
					fSMConnection = (FSMConnection)((Node)(this)).outConnections[num2];
					conditionTask = ((FSMConnection)(fSMConnection)).condition;
					if (((Connection)(fSMConnection)).isActive && conditionTask != null)
					{
						num = 0;
						continue;
					}
					goto IL_020c;
				case 6:
					if (((Node)(this)).outConnections.Count != 0)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((FSM)(((FSMNode)(this)).FSM)).EnterState((FSMState)((FSMState)((Connection)(fSMConnection)).targetNode), (FSM.TransitionCallMode)((int)((FSMConnection)(fSMConnection)).transitionCallMode));
					((ConditionTask)(conditionTask)).OnCheckTrue();
					if (!((Task)(conditionTask)).TryGetHandler(out *(AConditionTaskHandler*)((UIntPtr)(&aConditionTaskHandler))))
					{
						return;
					}
					num = 1;
					continue;
				case 7:
					if (num2 < ((Node)(this)).outConnections.Count)
					{
						num = 5;
						continue;
					}
					return;
				case 8:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_02a9;
				case 0:
					if (dontRetriggerStates)
					{
						num = 11;
						continue;
					}
					goto IL_0225;
				case 3:
					if (ExclusionStatus.Contains(((Node)(((FSM)(((FSMNode)(this)).FSM)).currentState)).name))
					{
						return;
					}
					num = 12;
					continue;
				case 10:
					if (((ConditionTask)(conditionTask)).Check((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)))
					{
						num = 2;
						continue;
					}
					goto IL_020c;
				case 12:
					{
						((Node)(this)).status = (Status)(2);
						num2 = 0;
						goto IL_02a9;
					}
					IL_0225:
					num = 10;
					continue;
					IL_02a9:
					num = 7;
					continue;
					IL_020c:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((78010207));
			goto IL_0231;
		}

		static AnyState()
		{
			AnyState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_77_default;
			__obf_state_77_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
				return;
			__obf_state_77_2:
				if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
				{
					goto __obf_state_77_0;
				}
				return;
			__obf_state_77_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyState>)(new AnyStateFormatter()));
				goto IL_003a;
			__obf_state_77_5:
				if (!MemoryPackFormatterProvider.IsRegistered<AnyState[]>())
				{
					goto __obf_state_77_1;
				}
				goto IL_00a9;
			__obf_state_77_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<AnyState[]>)(new ArrayFormatter<AnyState>()));
				goto IL_00a9;
			__obf_state_77_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<AnyState>())
					{
						goto __obf_state_77_3;
					}
					goto IL_003a;
				}
			IL_00a9:
				goto __obf_state_77_2;
			IL_003a:
				goto __obf_state_77_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref AnyState? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID, in value.tag, in value.dontRetriggerStates);
			writer.WriteValue(in value.ExclusionStatus);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref AnyState? value)
		{
			int num = 57;
			byte b = default;
			bool flag = default;
			int iD = default;
			int num2 = default;
			List<string> exclusionStatus = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					if ((1) <= b)
					{
						num = 48;
						break;
					}
					goto IL_06e9;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 61;
						break;
					}
					goto IL_0803;
				case 35:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int, bool>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num2)), out *(bool*)((UIntPtr)(&flag)));
					exclusionStatus = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_08ed;
				case 16:
					value._grouptag = grouptag;
					goto IL_0318;
				case 18:
					value._name = text;
					goto IL_06cf;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 54;
						break;
					}
					goto IL_0803;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 19;
					}
					else
					{
						num = 38;
					}
					break;
				case 25:
					if (6 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02cd;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 53;
						break;
					}
					goto IL_0803;
				case 13:
					value._name = text;
					goto IL_06c3;
				case 2:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 37;
						break;
					}
					goto IL_0803;
				case 4:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_06c3;
				case 3:
					if (3 <= b)
					{
						num = 16;
						break;
					}
					goto IL_0318;
				case 28:
					value._tag = text2;
					goto IL_029d;
				case 19:
					b2 = (byte)num3;
					num = ((b != b2) ? 55 : 36);
					break;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 46;
						break;
					}
					goto IL_0803;
				case 49:
					value.tag = num2;
					goto IL_0162;
				case 24:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_05f2;
				case 37:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_0803;
				case 47:
					if (2 <= b)
					{
						num = 18;
						break;
					}
					goto IL_06cf;
				case 50:
					if (7 <= b)
					{
						num = 44;
						break;
					}
					goto IL_02a9;
				case 1:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					flag = value.dontRetriggerStates;
					exclusionStatus = value.ExclusionStatus;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&exclusionStatus)));
					goto IL_0267;
				case 58:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(AnyState)), ((b2)), ((b)));
					return;
				case 38:
					value = null;
					return;
				case 48:
					value._UID = uID;
					goto IL_06e9;
				case 23:
					value._UID = uID;
					goto IL_05f2;
				case 12:
					value._ID = iD;
					goto IL_0904;
				case 11:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 2;
						break;
					}
					goto IL_0803;
				case 55:
					num = ((b > b2) ? 58 : 30);
					break;
				case 31:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num2;
					value.dontRetriggerStates = flag;
					value.ExclusionStatus = exclusionStatus;
					return;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&exclusionStatus)));
					_ = 8;
					goto IL_0803;
				case 29:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0162;
				case 36:
					num = ((value != null) ? 1 : 35);
					break;
				case 0:
					value._grouptag = grouptag;
					goto IL_06b7;
				case 42:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_06b7;
				case 40:
					value.dontRetriggerStates = flag;
					goto IL_0997;
				case 45:
					value.tag = num2;
					goto IL_02cd;
				case 14:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					return;
				case 44:
					value.dontRetriggerStates = flag;
					goto IL_02a9;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 10;
						break;
					}
					goto IL_0803;
				case 15:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					flag = value.dontRetriggerStates;
					exclusionStatus = value.ExclusionStatus;
					goto IL_08f9;
				case 27:
					value._tag = text2;
					goto IL_0156;
				case 8:
					if (value != null)
					{
						goto IL_0267;
					}
					goto IL_08ed;
				case 7:
					if (8 <= b)
					{
						num = 60;
						break;
					}
					return;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 9;
						break;
					}
					goto IL_0803;
				case 34:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					num2 = 0;
					flag = (byte)(0) != 0;
					exclusionStatus = null;
					goto IL_08f9;
				case 60:
					value.ExclusionStatus = exclusionStatus;
					return;
				case 32:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_035a;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&exclusionStatus)));
					if (b != 8)
					{
					}
					goto IL_0803;
				case 41:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 56;
						break;
					}
					goto IL_0803;
				case 39:
					if (4 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0156;
				case 21:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 28;
						break;
					}
					goto IL_029d;
				case 52:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_0904;
				case 33:
					value._ID = iD;
					goto IL_035a;
				case 30:
					num = ((value == null) ? 34 : 15);
					break;
				case 5:
					value.ExclusionStatus = exclusionStatus;
					return;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 59;
						break;
					}
					goto IL_0803;
				case 20:
					value = new AnyState();
					num = (MemoryPackSerializer.release ? 43 : 24);
					break;
				case 9:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0803;
				case 54:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_0803;
				case 59:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_0803;
				case 51:
					{
						if (7 <= b)
						{
							num = 40;
							break;
						}
						goto IL_0997;
					}
					IL_08ed:
					num = 20;
					break;
					IL_06e9:
					num = 4;
					break;
					IL_05f2:
					num = 47;
					break;
					IL_0162:
					num = 51;
					break;
					IL_0803:
					num = 8;
					break;
					IL_035a:
					num = 29;
					break;
					IL_029d:
					num = 52;
					break;
					IL_0156:
					num = 32;
					break;
					IL_08f9:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 22);
						break;
					}
					goto IL_0803;
					IL_06cf:
					num = 42;
					break;
					IL_0997:
					num = 14;
					break;
					IL_06b7:
					num = 39;
					break;
					IL_06c3:
					num = 3;
					break;
					IL_0318:
					num = 21;
					break;
					IL_02cd:
					num = 50;
					break;
					IL_0904:
					num = 25;
					break;
					IL_0267:
					num = 31;
					break;
					IL_02a9:
					num = 7;
					break;
				}
			}
		}
	}
}
