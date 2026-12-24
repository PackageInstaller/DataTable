namespace Game.Base.UniScript.FlowCanvas.StateMachines
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Execute a number of Actions when the FSM stops/exits, if Conditions are met. Note that the actions will only execute for 1 frame. This is not a state.", "")]
	[Color("ff64cb", "eed9a7")]
	[Name("On FSM Exit", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class OnFSMExit : FSMNode, IMemoryPackable<OnFSMExit>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OnFSMExitFormatter : MemoryPackFormatter<OnFSMExit>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnFSMExit value)
			{
				OnFSMExit.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OnFSMExit value)
			{
				OnFSMExit.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(OnFSMExit?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_conditionList")]
		[MemoryPackOrder(0)]
		private ConditionList _conditionList;

		[fsSerializeAs("_actionList")]
		[MemoryPackOrder(1)]
		private ActionList _actionList;

		public override string name => ((Node)(this)).name.ToUpper();

		public override int maxInConnections => ExprUtility.Multiply((-1691519837), (0));

		public override int maxOutConnections => 0;

		public override bool allowAsPrime => (byte)(0) != 0;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((ConditionTask)(_conditionList)).Enable((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					return;
				case 1:
					if (_conditionList != null)
					{
						goto IL_005d;
					}
					return;
				}
				break;
				IL_005d:
				num = 0;
			}
			TraceRt.E0((361765425));
			goto IL_004c;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00ed;
			IL_00ed:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 6:
					((ActionTask)(_actionList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					goto IL_007d;
				case 2:
					if (_actionList != null)
					{
						num = 6;
						continue;
					}
					goto IL_007d;
				case 3:
					((ActionTask)(_actionList)).EndAction((null));
					goto IL_003a;
				case 0:
					if (_conditionList != null)
					{
						num = 4;
						continue;
					}
					goto IL_0042;
				case 5:
					if (_actionList != null)
					{
						num = 3;
						continue;
					}
					goto IL_003a;
				case 7:
					if (_conditionList != null)
					{
						num = 1;
						continue;
					}
					return;
				case 4:
					if (((ConditionTask)(_conditionList)).Check((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)))
					{
						goto IL_0042;
					}
					goto IL_007d;
				case 1:
					{
						((ConditionTask)(_conditionList)).Disable();
						return;
					}
					IL_007d:
					num = 5;
					continue;
					IL_0042:
					num = 2;
					continue;
					IL_003a:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((236708543));
			goto IL_00ed;
		}

		static OnFSMExit()
		{
			OnFSMExit.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_80_default;
			__obf_state_80_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnFSMExit[]>)(new ArrayFormatter<OnFSMExit>()));
				return;
			__obf_state_80_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnFSMExit>)(new OnFSMExitFormatter()));
				goto IL_0066;
			__obf_state_80_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OnFSMExit>())
				{
					goto __obf_state_80_0;
				}
				goto IL_0066;
			__obf_state_80_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<OnFSMExit[]>())
					{
						goto __obf_state_80_1;
					}
					return;
				}
			IL_0066:
				goto __obf_state_80_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnFSMExit? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID, in value.tag);
			writer.WritePackable(in value._conditionList);
			writer.WritePackable(in value._actionList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OnFSMExit? value)
		{
			int num = 48;
			byte b = default;
			int num3 = default;
			byte b2 = default;
			int iD = default;
			ActionList actionList = default;
			string text = default;
			string grouptag = default;
			ConditionList conditionList = default;
			string uID = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_08a4;
				case 14:
					value.tag = num3;
					goto IL_01a6;
				case 45:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 17;
						break;
					}
					goto IL_0209;
				case 44:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OnFSMExit)), ((b2)), ((b)));
					return;
				case 50:
					if (2 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0444;
				case 32:
					value.tag = num3;
					goto IL_08c8;
				case 11:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_0209;
				case 25:
					if (value != null)
					{
						goto IL_03d9;
					}
					goto IL_08eb;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 19;
						break;
					}
					goto IL_0209;
				case 36:
					value._actionList = actionList;
					return;
				case 56:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_08d4;
				case 23:
					num = ((b > b2) ? 44 : 28);
					break;
				case 29:
					value = null;
					return;
				case 27:
					if (4 <= b)
					{
						num = 4;
						break;
					}
					goto IL_05da;
				case 43:
					if (7 <= b)
					{
						num = 52;
						break;
					}
					goto IL_0636;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					_ = 8;
					goto IL_0209;
				case 61:
					if (3 <= b)
					{
						num = 46;
						break;
					}
					goto IL_07e4;
				case 30:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_03fc;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 3;
						break;
					}
					goto IL_0209;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 22;
						break;
					}
					goto IL_0209;
				case 5:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 26;
						break;
					}
					goto IL_026b;
				case 13:
					value._name = text;
					goto IL_03fc;
				case 60:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num3 = value.tag;
					conditionList = value._conditionList;
					actionList = value._actionList;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					goto IL_03d9;
				case 39:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num3 = value.tag;
					conditionList = value._conditionList;
					actionList = value._actionList;
					goto IL_03f1;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 9;
						break;
					}
					goto IL_0209;
				case 42:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 47:
					if ((1) <= b)
					{
						num = 1;
						break;
					}
					goto IL_0414;
				case 8:
					if (4 <= b)
					{
						num = 33;
						break;
					}
					goto IL_02cf;
				case 4:
					value._tag = text2;
					goto IL_05da;
				case 31:
					b2 = (byte)num2;
					num = ((b == b2) ? 18 : 23);
					break;
				case 28:
					num = ((value != null) ? 39 : 37);
					break;
				case 7:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 11;
						break;
					}
					goto IL_0209;
				case 34:
					value._actionList = actionList;
					return;
				case 0:
					value._name = text;
					goto IL_0444;
				case 15:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 12;
						break;
					}
					goto IL_0209;
				case 59:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 45;
						break;
					}
					goto IL_0209;
				case 54:
					value._conditionList = conditionList;
					goto IL_08a4;
				case 18:
					num = ((value != null) ? 60 : 16);
					break;
				case 16:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num3)));
					conditionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					actionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					goto IL_08eb;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 7)
					{
						num = 10;
						break;
					}
					goto IL_0209;
				case 1:
					value._UID = uID;
					goto IL_0414;
				case 26:
					value._UID = uID;
					goto IL_026b;
				case 38:
					value._ID = iD;
					goto IL_0438;
				case 20:
					if (5 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0438;
				case 46:
					value._grouptag = grouptag;
					goto IL_07e4;
				case 53:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					if (b != 8)
					{
					}
					goto IL_0209;
				case 17:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_0209;
				case 37:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					conditionList = null;
					actionList = null;
					goto IL_03f1;
				case 49:
					value = new OnFSMExit();
					num = (MemoryPackSerializer.release ? 5 : 47);
					break;
				case 41:
					value._grouptag = grouptag;
					goto IL_01e4;
				case 51:
					value._ID = iD;
					goto IL_08d4;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 7)
					{
						num = 53;
						break;
					}
					goto IL_0209;
				case 40:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_01e4;
				case 55:
					if (6 <= b)
					{
						num = 14;
						break;
					}
					goto IL_01a6;
				case 33:
					value._tag = text2;
					goto IL_02cf;
				case 35:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 6;
						break;
					}
					goto IL_0209;
				case 52:
					value._conditionList = conditionList;
					goto IL_0636;
				case 58:
					if (6 <= b)
					{
						num = 32;
						break;
					}
					goto IL_08c8;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num3;
					value._conditionList = conditionList;
					value._actionList = actionList;
					return;
				case 57:
					if (8 <= b)
					{
						num = 34;
						break;
					}
					return;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0209;
				default:
					{
						if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
						{
							num2 = (MemoryPackSerializer.release ? 8 : 8);
							num = 31;
						}
						else
						{
							num = 29;
						}
						break;
					}
					IL_01a6:
					num = 2;
					break;
					IL_026b:
					num = 30;
					break;
					IL_08c8:
					num = 43;
					break;
					IL_03fc:
					num = 40;
					break;
					IL_07e4:
					num = 8;
					break;
					IL_01e4:
					num = 27;
					break;
					IL_0444:
					num = 61;
					break;
					IL_0636:
					num = 42;
					break;
					IL_0438:
					num = 55;
					break;
					IL_05da:
					num = 56;
					break;
					IL_08a4:
					num = 57;
					break;
					IL_0209:
					num = 25;
					break;
					IL_08d4:
					num = 58;
					break;
					IL_02cf:
					num = 20;
					break;
					IL_0414:
					num = 50;
					break;
					IL_03f1:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 24 : 59);
						break;
					}
					goto IL_0209;
					IL_03d9:
					num = 21;
					break;
					IL_08eb:
					num = 49;
					break;
				}
			}
		}
	}
}
