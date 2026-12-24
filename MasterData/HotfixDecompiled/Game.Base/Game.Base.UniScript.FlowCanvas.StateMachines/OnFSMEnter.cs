namespace Game.Base.UniScript.FlowCanvas.StateMachines
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Execute a number of Actions when the FSM starts/enters, if Conditions are met. This is not a state.", "")]
	[Color("ff64cb", "eed9a7")]
	[Name("On FSM Enter", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class OnFSMEnter : FSMNode, IUpdatable, IGraphElement, IMemoryPackable<OnFSMEnter>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OnFSMEnterFormatter : MemoryPackFormatter<OnFSMEnter>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnFSMEnter value)
			{
				OnFSMEnter.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OnFSMEnter value)
			{
				OnFSMEnter.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(OnFSMEnter?*)((UIntPtr)Unsafe.AsPointer(ref value)));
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

		public override int maxOutConnections => ExprUtility.Multiply((-1691519837), (0));

		public override bool allowAsPrime => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0046;
			IL_0046:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Node)(this)).status = (Status)(0);
					return;
				case 4:
					((Node)(this)).status = (Status)((int)((ActionTask)(_actionList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)));
					return;
				case 2:
					if (_conditionList != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					((ConditionTask)(_conditionList)).Enable((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					num = ((!((ConditionTask)(_conditionList)).Check((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard))) ? 1 : 4);
					continue;
				}
				break;
			}
			TraceRt.E0((233092547));
			goto IL_0046;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_conditionList != null)
					{
						num = 2;
						continue;
					}
					goto IL_005b;
				case 4:
					((ActionTask)(_actionList)).EndAction((null));
					return;
				case 0:
					if (_actionList != null)
					{
						num = 4;
						continue;
					}
					return;
				case 2:
					{
						((ConditionTask)(_conditionList)).Disable();
						goto IL_005b;
					}
					IL_005b:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((77709973));
			goto IL_002f;
		}

		void IUpdatable.Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((Node)(this)).status == (Status)2)
					{
						num = 1;
						continue;
					}
					return;
				case 3:
					((Node)(this)).status = (Status)((int)((ActionTask)(_actionList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)));
					return;
				case 1:
					if (_actionList != null)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			}
			TraceRt.E0((176057814));
			goto IL_0020;
		}

		static OnFSMEnter()
		{
			OnFSMEnter.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_79_default;
			__obf_state_79_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnFSMEnter>)(new OnFSMEnterFormatter()));
				goto IL_0026;
			__obf_state_79_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnFSMEnter[]>)(new ArrayFormatter<OnFSMEnter>()));
				return;
			__obf_state_79_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OnFSMEnter>())
				{
					goto __obf_state_79_0;
				}
				goto IL_0026;
			__obf_state_79_3:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<OnFSMEnter[]>())
					{
						goto __obf_state_79_1;
					}
					return;
				}
			IL_0026:
				goto __obf_state_79_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnFSMEnter? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OnFSMEnter? value)
		{
			int num = 3;
			int num2 = default;
			byte b = default;
			int iD = default;
			ConditionList conditionList = default;
			ActionList actionList = default;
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
				case 21:
					value.tag = num2;
					goto IL_04c7;
				case 58:
					value._tag = text2;
					goto IL_0590;
				case 33:
					if (6 <= b)
					{
						num = 21;
						break;
					}
					goto IL_04c7;
				case 17:
					num = ((value == null) ? 55 : 30);
					break;
				case 54:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_0163;
				case 2:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num2;
					value._conditionList = conditionList;
					value._actionList = actionList;
					return;
				case 29:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0330;
				case 32:
					if (value == null)
					{
						goto IL_039b;
					}
					goto IL_0584;
				case 41:
					value._ID = iD;
					goto IL_036b;
				case 42:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 13;
						break;
					}
					goto IL_0a2d;
				case 30:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					conditionList = value._conditionList;
					actionList = value._actionList;
					goto IL_064d;
				case 39:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 60;
						break;
					}
					goto IL_0a2d;
				case 35:
					value.tag = num2;
					goto IL_0920;
				case 9:
					if (8 <= b)
					{
						num = 36;
						break;
					}
					return;
				case 1:
					value._tag = text2;
					goto IL_0157;
				case 43:
					value._conditionList = conditionList;
					goto IL_0347;
				case 52:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 56;
						break;
					}
					goto IL_0a2d;
				case 14:
					value = new OnFSMEnter();
					num = ((!MemoryPackSerializer.release) ? 44 : 6);
					break;
				case 40:
					num = ((value == null) ? 26 : 45);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 57;
						break;
					}
					num3 = (MemoryPackSerializer.release ? 8 : 8);
					num = 59;
					break;
				case 50:
					value._actionList = actionList;
					return;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 7)
					{
						num = 25;
						break;
					}
					goto IL_0a2d;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 42;
						break;
					}
					goto IL_0a2d;
				case 49:
					if (5 <= b)
					{
						num = 12;
						break;
					}
					goto IL_05a8;
				case 48:
					value._grouptag = grouptag;
					goto IL_07b5;
				case 44:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_010b;
				case 26:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num2)));
					conditionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					actionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					goto IL_039b;
				case 8:
					value._grouptag = grouptag;
					goto IL_0163;
				case 57:
					value = null;
					return;
				case 5:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_059c;
				case 23:
					if (7 <= b)
					{
						num = 43;
						break;
					}
					goto IL_0347;
				case 38:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 11;
						break;
					}
					goto IL_0a2d;
				case 37:
					if (4 <= b)
					{
						num = 1;
						break;
					}
					goto IL_0157;
				case 55:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					num2 = 0;
					conditionList = null;
					actionList = null;
					goto IL_064d;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 7)
					{
						num = 34;
						break;
					}
					goto IL_0a2d;
				case 19:
					value._name = text;
					goto IL_09fc;
				case 51:
					value._name = text;
					goto IL_0330;
				case 10:
					value._UID = uID;
					goto IL_010b;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 0;
						break;
					}
					goto IL_0a2d;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 38;
						break;
					}
					goto IL_0a2d;
				case 6:
					if ((1) <= b)
					{
						num = 47;
						break;
					}
					goto IL_04d3;
				case 27:
					num = ((b > b2) ? 53 : 17);
					break;
				case 45:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					conditionList = value._conditionList;
					actionList = value._actionList;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					goto IL_0584;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					if (b != 8)
					{
					}
					goto IL_0a2d;
				case 15:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_07b5;
				case 36:
					value._actionList = actionList;
					return;
				case 31:
					if (6 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0920;
				case 59:
					b2 = (byte)num3;
					num = ((b != b2) ? 27 : 40);
					break;
				case 4:
					if (5 <= b)
					{
						num = 41;
						break;
					}
					goto IL_036b;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_0a2d;
				case 46:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_0a2d;
				case 24:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 46;
						break;
					}
					goto IL_0a2d;
				case 20:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					return;
				case 56:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 61;
						break;
					}
					goto IL_0a2d;
				case 28:
					value._conditionList = conditionList;
					goto IL_059c;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					_ = 8;
					goto IL_0a2d;
				case 47:
					value._UID = uID;
					goto IL_04d3;
				case 18:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_09fc;
				case 53:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OnFSMEnter)), ((b2)), ((b)));
					return;
				case 12:
					value._ID = iD;
					goto IL_05a8;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 58;
						break;
					}
					goto IL_0590;
				case 60:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != 2)
						{
							num = 52;
							break;
						}
						goto IL_0a2d;
					}
					IL_04c7:
					num = 23;
					break;
					IL_0330:
					num = 15;
					break;
					IL_0347:
					num = 9;
					break;
					IL_0157:
					num = 4;
					break;
					IL_04d3:
					num = 29;
					break;
					IL_0920:
					num = 5;
					break;
					IL_09fc:
					num = 54;
					break;
					IL_0163:
					num = 37;
					break;
					IL_064d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 39 : 24);
						break;
					}
					goto IL_0a2d;
					IL_0590:
					num = 49;
					break;
					IL_059c:
					num = 20;
					break;
					IL_010b:
					num = 18;
					break;
					IL_07b5:
					num = 7;
					break;
					IL_05a8:
					num = 33;
					break;
					IL_0a2d:
					num = 32;
					break;
					IL_036b:
					num = 31;
					break;
					IL_0584:
					num = 2;
					break;
					IL_039b:
					num = 14;
					break;
				}
			}
		}
	}
}
