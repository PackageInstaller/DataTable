namespace Game.Base.UniScript.FlowCanvas
{
	[Name("Action State", 100)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Execute a number of Action Tasks OnEnter. All actions will be stoped OnExit. This state is Finished when all Actions are finished as well", "")]
	[MemoryPackable(GenerateType.Object)]
	public class ActionState : FSMState, ITaskAssignable, IGraphElement, IMemoryPackable<ActionState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ActionStateFormatter : MemoryPackFormatter<ActionState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActionState value)
			{
				ActionState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ActionState value)
			{
				ActionState.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ActionState?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[MemoryPackOrder(0)]
		[fsSerializeAs("_actionList")]
		private ActionList _actionList;

		[MemoryPackOrder(1)]
		[fsSerializeAs("_repeatStateActions")]
		private bool _repeatStateActions;

		public Task task
		{
			get
			{
				return ((ActionState)(this)).actionList;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0040;
				IL_0040:
				num = 1;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 1:
					((ActionState)(this)).actionList = (ActionList)((ActionList)value);
					return;
				}
				TraceRt.E0((19620658));
				goto IL_0040;
			}
		}

		public ActionList actionList
		{
			get
			{
				return _actionList;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0054;
				IL_0054:
				num = 0;
				goto IL_0008;
				IL_0008:
				ActionList actionList = default;
				ActionState actionState = default;
				while (true)
				{
					ActionState actionState2;
					ActionList actionList2;
					switch (num)
					{
					case 0:
						actionState2 = this;
						actionList2 = value;
						if (TraceRt.On)
						{
							actionList = actionList2;
							actionState = actionState2;
							num = 1;
							continue;
						}
						goto IL_0083;
					case 1:
						actionState2 = actionState;
						actionList2 = actionList;
						TraceRt.WO((actionList2), (317222416));
						goto IL_0083;
					case 2:
						{
							actionState._actionList = actionList;
							return;
						}
						IL_0083:
						actionList = actionList2;
						actionState = actionState2;
						num = 2;
						continue;
					}
					break;
				}
				TraceRt.E0((ExprUtility.Add((631086363), (-172999043))));
				goto IL_0054;
			}
		}

		public bool repeatStateActions
		{
			get
			{
				return _repeatStateActions;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_0066;
				IL_0066:
				num = 0;
				goto IL_0008;
				IL_0008:
				int num2 = default;
				ActionState actionState = default;
				while (true)
				{
					ActionState actionState2;
					int num3;
					switch (num)
					{
					case 0:
						actionState2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							actionState = actionState2;
							num = 3;
							continue;
						}
						goto IL_0080;
					case 3:
						actionState2 = actionState;
						num3 = TraceRt.WI((num2), (71838835));
						goto IL_0080;
					case 1:
						{
							actionState._repeatStateActions = (byte)num2 != 0;
							return;
						}
						IL_0080:
						num2 = num3;
						actionState = actionState2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E1((397516881), (value ? 1 : 0));
				goto IL_0066;
			}
		}

		protected override void OnEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FSMState)(this)).OnUpdate();
				return;
			}
			TraceRt.E0((54202877));
			goto IL_0020;
		}

		protected override void OnUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_00a3;
			IL_00a3:
			num = 3;
			goto IL_0008;
			IL_0008:
			Status status = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					if (status != (Status)2)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					status = ((ActionTask)(((ActionState)(this)).actionList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					if (!((ActionState)(this)).repeatStateActions)
					{
						num = 4;
						continue;
					}
					return;
				case 3:
					if (((ActionState)(this)).actionList != null)
					{
						num = 1;
						continue;
					}
					return;
				case 0:
					((FSMState)(this)).Finish((Status)((int)status));
					return;
				}
				break;
			}
			TraceRt.E0((312053538));
			goto IL_00a3;
		}

		protected override void OnExit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((ActionTask)(((ActionState)(this)).actionList)).EndAction((null));
					return;
				case 2:
					if (((ActionState)(this)).actionList != null)
					{
						goto IL_0076;
					}
					return;
				}
				break;
				IL_0076:
				num = 1;
			}
			TraceRt.E0((234800495));
			goto IL_001c;
		}

		protected override void OnPause()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((ActionState)(this)).actionList != null)
					{
						goto IL_002c;
					}
					return;
				case 2:
					((ActionTask)(((ActionState)(this)).actionList)).Pause();
					return;
				}
				break;
				IL_002c:
				num = 2;
			}
			TraceRt.E0((61881497));
			goto IL_001c;
		}

		static ActionState()
		{
			ActionState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_76_default;
			__obf_state_76_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionState[]>())
				{
					goto __obf_state_76_3;
				}
				return;
			__obf_state_76_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionState>())
				{
					goto __obf_state_76_2;
				}
				goto IL_003a;
			__obf_state_76_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionState>)(new ActionStateFormatter()));
				goto IL_003a;
			__obf_state_76_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionState[]>)(new ArrayFormatter<ActionState>()));
					return;
				}
			IL_003a:
				goto __obf_state_76_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActionState? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value._actionList);
			writer.WriteUnmanaged(in value._repeatStateActions);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ActionState? value)
		{
			int num = 18;
			byte b = default;
			int iD = default;
			int num2 = default;
			ActionList actionList = default;
			bool flag = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num3 = default;
			byte b2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 19;
						break;
					}
					goto IL_08db;
				case 14:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.tag = num2;
					value._actionList = actionList;
					value._repeatStateActions = flag;
					return;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 46;
						break;
					}
					goto IL_08db;
				case 59:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num2 = value.tag;
					actionList = value._actionList;
					flag = value._repeatStateActions;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_0361;
				case 58:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					actionList = null;
					flag = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_0247;
				case 0:
					if (2 <= b)
					{
						num = 32;
						break;
					}
					goto IL_06c6;
				case 37:
					num = ((value != null) ? 59 : 9);
					break;
				case 60:
					if (value != null)
					{
						goto IL_0361;
					}
					goto IL_084c;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					_ = 8;
					goto IL_08db;
				case 48:
					if (3 <= b)
					{
						num = 2;
						break;
					}
					goto IL_02fd;
				case 23:
					value.tag = num2;
					goto IL_08bf;
				case 61:
					if (4 <= b)
					{
						num = 20;
						break;
					}
					goto IL_0686;
				case 21:
					value._UID = uID;
					goto IL_032f;
				case 24:
					value.tag = num2;
					goto IL_0572;
				case 53:
					if (6 <= b)
					{
						num = 23;
						break;
					}
					goto IL_08bf;
				case 12:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					goto IL_0572;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 27;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 8 : 8);
					num = 15;
					break;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 40;
						break;
					}
					goto IL_08db;
				case 13:
					value._name = text2;
					goto IL_043b;
				case 25:
					value._actionList = actionList;
					goto IL_0a61;
				case 55:
					if (5 <= b)
					{
						num = 31;
						break;
					}
					goto IL_0928;
				case 29:
					value._grouptag = grouptag;
					goto IL_02e5;
				case 35:
					if ((1) <= b)
					{
						num = 21;
						break;
					}
					goto IL_032f;
				case 20:
					value._tag = text;
					goto IL_0686;
				case 3:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 11;
						break;
					}
					goto IL_08db;
				case 54:
					value._ID = iD;
					goto IL_0388;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					if (b != 8)
					{
					}
					goto IL_08db;
				case 40:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 50;
						break;
					}
					goto IL_08db;
				case 43:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 3;
						break;
					}
					goto IL_08db;
				case 19:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_08db;
				case 51:
					if (7 <= b)
					{
						num = 25;
						break;
					}
					goto IL_0a61;
				case 26:
					value._actionList = actionList;
					goto IL_02bd;
				case 10:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ActionState)), ((b2)), ((b)));
					return;
				case 15:
					b2 = (byte)num3;
					num = ((b != b2) ? 41 : 37);
					break;
				case 5:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num2 = value.tag;
					actionList = value._actionList;
					flag = value._repeatStateActions;
					goto IL_0247;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					if (b != 7)
					{
						num = 1;
						break;
					}
					goto IL_08db;
				case 45:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 8;
						break;
					}
					goto IL_08b3;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 47;
						break;
					}
					goto IL_08db;
				case 31:
					value._ID = iD;
					goto IL_0928;
				case 46:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 43;
						break;
					}
					goto IL_08db;
				case 7:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 39;
						break;
					}
					goto IL_08db;
				case 41:
					num = ((b <= b2) ? 52 : 10);
					break;
				case 56:
					if (8 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 52:
					num = ((value == null) ? 58 : 5);
					break;
				case 44:
					value._UID = uID;
					goto IL_061d;
				case 6:
					value = new ActionState();
					num = ((!MemoryPackSerializer.release) ? 30 : 35);
					break;
				case 42:
					if (5 <= b)
					{
						num = 54;
						break;
					}
					goto IL_0388;
				case 57:
					if (2 <= b)
					{
						num = 13;
						break;
					}
					goto IL_043b;
				case 30:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_061d;
				case 32:
					value._name = text2;
					goto IL_06c6;
				case 27:
					value = null;
					return;
				case 36:
					if (7 <= b)
					{
						num = 26;
						break;
					}
					goto IL_02bd;
				case 47:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 34;
						break;
					}
					goto IL_08db;
				case 33:
					if (8 <= b)
					{
						num = 16;
						break;
					}
					return;
				case 16:
					value._repeatStateActions = flag;
					return;
				case 2:
					value._grouptag = grouptag;
					goto IL_02fd;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num2)));
					actionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&flag)));
					goto IL_084c;
				case 49:
					value._repeatStateActions = flag;
					return;
				case 38:
					if (3 <= b)
					{
						num = 29;
						break;
					}
					goto IL_02e5;
				case 8:
					value._tag = text;
					goto IL_08b3;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_08db;
				case 17:
					{
						text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
						if (b != ExprUtility.Add((2018297415), (-2018297411)))
						{
							num = 28;
							break;
						}
						goto IL_08db;
					}
					IL_043b:
					num = 48;
					break;
					IL_0361:
					num = 14;
					break;
					IL_06c6:
					num = 38;
					break;
					IL_061d:
					num = 57;
					break;
					IL_0247:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 22 : 7);
						break;
					}
					goto IL_08db;
					IL_08db:
					num = 60;
					break;
					IL_0572:
					num = 51;
					break;
					IL_032f:
					num = 0;
					break;
					IL_08b3:
					num = 42;
					break;
					IL_0686:
					num = 55;
					break;
					IL_08bf:
					num = 36;
					break;
					IL_02bd:
					num = 33;
					break;
					IL_02fd:
					num = 61;
					break;
					IL_0388:
					num = 53;
					break;
					IL_084c:
					num = 6;
					break;
					IL_02e5:
					num = 45;
					break;
					IL_0928:
					num = 12;
					break;
					IL_0a61:
					num = 56;
					break;
				}
			}
		}
	}
}
