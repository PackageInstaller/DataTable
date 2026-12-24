namespace Game.Base.UniScript.FlowCanvas.StateMachines
{
	[Name("Sub FSM", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Execute a sub FSM OnEnter, and Stop that FSM OnExit. This state is Finished only when and if the sub FSM is finished as well.", "")]
	[DropReferenceType(typeof(FSM))]
	[MemoryPackable(GenerateType.Object)]
	public class NestedFSMState : FSMStateNested<UniFSM>, IfsSerializationCallbackReceiver, IMemoryPackable<NestedFSMState>, IMemoryPackFormatterRegister
	{
		public enum FSMExitMode
		{
			StopAndRestart,
			PauseAndResume
		}

		[Preserve]
		private sealed class NestedFSMStateFormatter : MemoryPackFormatter<NestedFSMState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NestedFSMState value)
			{
				NestedFSMState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref NestedFSMState value)
			{
				NestedFSMState.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(NestedFSMState?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_nestedFSM")]
		[MemoryPackOrder(-29)]
		[MemoryPackInclude]
		private UniFSM _nestedFSM;

		[fsSerializeAs("exitMode")]
		[MemoryPackOrder(-28)]
		public FSMExitMode exitMode;

		[NonSerialized]
		public int previousFsmTag;

		public override UniFSM subGraph
		{
			get
			{
				return _nestedFSM;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0039;
				IL_0039:
				num = 3;
				goto IL_0008;
				IL_0008:
				NestedFSMState nestedFSMState = default;
				UniFSM uniFSM = default;
				while (true)
				{
					NestedFSMState nestedFSMState2;
					UniFSM uniFSM2;
					switch (num)
					{
					case 2:
						nestedFSMState2 = nestedFSMState;
						uniFSM2 = uniFSM;
						TraceRt.WO((uniFSM2), (293226606));
						goto IL_007a;
					case 3:
						nestedFSMState2 = this;
						uniFSM2 = value;
						if (TraceRt.On)
						{
							uniFSM = uniFSM2;
							nestedFSMState = nestedFSMState2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							nestedFSMState._nestedFSM = uniFSM;
							return;
						}
						IL_007a:
						uniFSM = uniFSM2;
						nestedFSMState = nestedFSMState2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((487834644));
				goto IL_0039;
			}
		}

		public override BBParameter subGraphParameter => null;

		protected override void OnEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0039;
			IL_0039:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((((FSMStateNested<UniFSM>)(this)).subGraph != null) ? 3 : 2);
					continue;
				case 2:
					((FSMState)(this)).Finish((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 3:
					((IGraphAssignable)(this)).TryStartSubGraph((IUniAgent)(((Node)(this)).graphAgent), (Action<bool>)(new Action<bool>(Finish)));
					((FSMState)(this)).OnUpdate();
					return;
				}
				break;
			}
			TraceRt.E0((155422537));
			goto IL_0039;
		}

		protected override void OnUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((Graph)(((FSMStateNested<UniFSM>)(this)).currentInstance)).UpdateGraph((((Graph)(((Node)(this)).graph)).deltaTime));
				return;
			}
			TraceRt.E0((316758838));
			goto IL_003a;
		}

		protected override void OnExit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000b;
			}
			goto IL_014b;
			IL_014b:
			num = 6;
			goto IL_000b;
			IL_000b:
			NestedFSMState nestedFSMState2 = default;
			int num3 = default;
			while (true)
			{
				NestedFSMState nestedFSMState;
				int num2;
				switch (num)
				{
				case 5:
					if (((FSM)(((FSMStateNested<UniFSM>)(this)).subGraph)).currentState != null)
					{
						num = 11;
						continue;
					}
					goto IL_009a;
				case 4:
					nestedFSMState = nestedFSMState2;
					num2 = TraceRt.WI((num3), (ExprUtility.Add((-134575920), (670545191))));
					goto IL_01e0;
				case 11:
					nestedFSMState = this;
					num2 = ((FSM)(((FSMStateNested<UniFSM>)(this)).subGraph)).currentState.tag;
					if (TraceRt.On)
					{
						num3 = num2;
						nestedFSMState2 = nestedFSMState;
						num = 4;
						continue;
					}
					goto IL_01e0;
				case 3:
					((IGraphAssignable)(this)).TryReadAndUnbindMappedVariables();
					goto IL_0084;
				case 9:
					if (((Node)(this)).status == (Status)2)
					{
						num = 3;
						continue;
					}
					goto IL_0084;
				case 1:
					nestedFSMState2.previousFsmTag = num3;
					goto IL_009a;
				case 10:
					if (((FSMStateNested<UniFSM>)(this)).subGraph != null)
					{
						num = 5;
						continue;
					}
					goto IL_009a;
				case 8:
					((Graph)(((FSMStateNested<UniFSM>)(this)).currentInstance)).Stop((((byte)(1))) != 0);
					return;
				case 6:
					if (((FSMStateNested<UniFSM>)(this)).currentInstance != null)
					{
						num = 9;
						continue;
					}
					return;
				case 2:
					((Graph)(((FSMStateNested<UniFSM>)(this)).currentInstance)).Pause();
					return;
				case 0:
					{
						num = ((exitMode == FSMExitMode.StopAndRestart) ? 8 : 2);
						continue;
					}
					IL_009a:
					num = 0;
					continue;
					IL_01e0:
					num3 = num2;
					nestedFSMState2 = nestedFSMState;
					num = 1;
					continue;
					IL_0084:
					num = 10;
					continue;
				}
				break;
			}
			TraceRt.E0((234926659));
			goto IL_014b;
		}

		public override void OnValidate(Graph assignedGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0044;
			IL_0044:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((Node)(this)).OnValidate((Graph)(assignedGraph));
					if (_nestedFSM != null)
					{
						goto IL_003c;
					}
					return;
				case 2:
					((NestedFSMState)(this)).BindNested((UniFSM)(_nestedFSM));
					((Graph)(_nestedFSM)).Validate();
					return;
				}
				break;
				IL_003c:
				num = 2;
			}
			TraceRt.E0((530780452));
			goto IL_0044;
		}

		private void BindNested(UniFSM info)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0027;
			IL_0027:
			num = 1;
			goto IL_000b;
			IL_000b:
			UniFSM uniFSM = default;
			NestedFSMState nestedFSMState = default;
			while (true)
			{
				UniFSM uniFSM2;
				NestedFSMState nestedFSMState2;
				switch (num)
				{
				case 0:
					uniFSM2 = uniFSM;
					nestedFSMState2 = nestedFSMState;
					TraceRt.WO((nestedFSMState2), (331897438));
					goto IL_00a2;
				case 1:
					if (info == null)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					((Graph)(info)).graphId = (((Node)(this)).ID);
					uniFSM2 = info;
					nestedFSMState2 = this;
					if (TraceRt.On)
					{
						nestedFSMState = nestedFSMState2;
						uniFSM = uniFSM2;
						num = 0;
						continue;
					}
					goto IL_00a2;
				case 4:
					{
						uniFSM.ParentAssignable = nestedFSMState;
						((Graph)(info)).parentGraph = (Graph)(((Node)(this)).graph);
						return;
					}
					IL_00a2:
					nestedFSMState = nestedFSMState2;
					uniFSM = uniFSM2;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((482106601));
			goto IL_0027;
		}

		public void OnBeforeSerialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 2;
			goto IL_0008;
			IL_0008:
			UniFSM uniFSM = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					UniFSM nestedFSM = _nestedFSM;
					if (nestedFSM == null)
					{
						uniFSM = nestedFSM;
						num = 0;
					}
					else
					{
						uniFSM = nestedFSM;
						num = 1;
					}
					continue;
				}
				case 0:
					return;
				case 1:
					((Graph)(uniFSM)).Serialize((((byte)(0))) != 0, (((byte)(1))) != 0);
					return;
				}
				break;
			}
			TraceRt.E0((239794044));
			goto IL_0057;
		}

		public void OnAfterDeserialize()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					((NestedFSMState)(this)).BindNested((UniFSM)(_nestedFSM));
					return;
				case 2:
					if (_nestedFSM != null)
					{
						goto IL_004f;
					}
					return;
				}
				break;
				IL_004f:
				num = 0;
			}
			TraceRt.E0((5356142));
			goto IL_005f;
		}

		static NestedFSMState()
		{
			NestedFSMState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_78_default;
			__obf_state_78_default:
				if (!MemoryPackFormatterProvider.IsRegistered<NestedFSMState>())
				{
					goto __obf_state_78_4;
				}
				goto IL_00dc;
			__obf_state_78_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<BBMappingParameter>>)(new ListFormatter<BBMappingParameter>()));
				goto IL_00f2;
			__obf_state_78_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NestedFSMState>)(new NestedFSMStateFormatter()));
				goto IL_00dc;
			__obf_state_78_0:
				if (!MemoryPackFormatterProvider.IsRegistered<NestedFSMState[]>())
				{
					goto __obf_state_78_1;
				}
				goto IL_0036;
			__obf_state_78_5:
				if (!MemoryPackFormatterProvider.IsRegistered<NestedFSMState.FSMExitMode>())
				{
					goto __obf_state_78_2;
				}
				return;
			__obf_state_78_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<BBMappingParameter>>())
				{
					goto __obf_state_78_7;
				}
				goto IL_00f2;
			__obf_state_78_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<NestedFSMState.FSMExitMode>)(new UnmanagedFormatter<FSMExitMode>()));
				return;
			__obf_state_78_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<NestedFSMState[]>)(new ArrayFormatter<NestedFSMState>()));
					goto IL_0036;
				}
			IL_00f2:
				goto __obf_state_78_5;
			IL_00dc:
				goto __obf_state_78_0;
			IL_0036:
				goto __obf_state_78_3;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref NestedFSMState? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 9 : 9);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID, in value.tag);
			ListFormatter.SerializePackable(ref writer, value._variablesMap);
			writer.WritePackable(in value._nestedFSM);
			writer.WriteUnmanaged(in value.exitMode);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref NestedFSMState? value)
		{
			int num = 64;
			byte b = default;
			int num2 = default;
			int num3 = default;
			int iD = default;
			byte b2 = default;
			UniFSM nestedFSM = default;
			List<BBMappingParameter> list = default;
			FSMExitMode fSMExitMode = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 39:
					if (9 <= b)
					{
						num = 48;
						break;
					}
					return;
				case 50:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 57;
						break;
					}
					goto IL_09f2;
				case 18:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_082f;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num3 = (MemoryPackSerializer.release ? 9 : 9);
						num = 20;
					}
					else
					{
						num = 36;
					}
					break;
				case 15:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 22;
						break;
					}
					goto IL_09f2;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_09f2;
				case 9:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_09f2;
				case 40:
					if ((1) <= b)
					{
						num = 30;
						break;
					}
					goto IL_0253;
				case 24:
					value._ID = iD;
					goto IL_093c;
				case 20:
					b2 = (byte)num3;
					num = ((b != b2) ? 45 : 65);
					break;
				case 55:
					if ((1) <= b)
					{
						num = 0;
						break;
					}
					goto IL_0133;
				case 21:
					value = new NestedFSMState();
					num = (MemoryPackSerializer.release ? 40 : 55);
					break;
				case 33:
					if (9 <= b)
					{
						num = 42;
						break;
					}
					return;
				case 44:
					value._nestedFSM = nestedFSM;
					goto IL_08ae;
				case 22:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_09f2;
				case 23:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 8;
						break;
					}
					goto IL_09f2;
				case 4:
					if (5 <= b)
					{
						num = 24;
						break;
					}
					goto IL_093c;
				case 47:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num2)));
					list = ListFormatter.DeserializePackable<BBMappingParameter>(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)));
					nestedFSM = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<UniFSM>();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NestedFSMState.FSMExitMode>(out *(NestedFSMState.FSMExitMode*)((UIntPtr)(&fSMExitMode)));
					goto IL_0174;
				case 1:
					if (8 <= b)
					{
						num = 52;
						break;
					}
					goto IL_06dc;
				case 54:
					value._variablesMap = list;
					goto IL_018c;
				case 34:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_0847;
				case 60:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(NestedFSMState)), ((b2)), ((b)));
					return;
				case 58:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 2;
						break;
					}
					goto IL_09f2;
				case 10:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(UniFSM?*)((UIntPtr)(&nestedFSM)));
					if (b != 8)
					{
						num = 41;
						break;
					}
					goto IL_09f2;
				case 2:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 9;
						break;
					}
					goto IL_09f2;
				case 32:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_03b6;
				case 63:
					value._tag = text2;
					goto IL_0716;
				case 51:
					if (6 <= b)
					{
						num = 27;
						break;
					}
					goto IL_02f5;
				case 52:
					value._nestedFSM = nestedFSM;
					goto IL_06dc;
				case 35:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num2;
					value._variablesMap = list;
					value._nestedFSM = nestedFSM;
					value.exitMode = fSMExitMode;
					return;
				case 46:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0180;
				case 17:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NestedFSMState.FSMExitMode>(out *(NestedFSMState.FSMExitMode*)((UIntPtr)(&fSMExitMode)));
					_ = 9;
					goto IL_09f2;
				case 48:
					value.exitMode = fSMExitMode;
					return;
				case 29:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					num2 = 0;
					list = null;
					nestedFSM = null;
					fSMExitMode = (FSMExitMode)ExprUtility.Multiply((-1691519837), (0));
					goto IL_08d4;
				case 30:
					value._UID = uID;
					goto IL_0253;
				case 26:
					if (value == null)
					{
						goto IL_0174;
					}
					goto IL_0629;
				case 42:
					value.exitMode = fSMExitMode;
					return;
				case 62:
					if (8 <= b)
					{
						num = 44;
						break;
					}
					goto IL_08ae;
				case 5:
					if (3 <= b)
					{
						num = 66;
						break;
					}
					goto IL_025f;
				case 8:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(UniFSM?*)((UIntPtr)(&nestedFSM)));
					if (b != 8)
					{
						num = 17;
						break;
					}
					goto IL_09f2;
				case 0:
					value._UID = uID;
					goto IL_0133;
				case 38:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 15;
						break;
					}
					goto IL_09f2;
				case 37:
					if (2 <= b)
					{
						num = 16;
						break;
					}
					goto IL_06c3;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NestedFSMState.FSMExitMode>(out *(NestedFSMState.FSMExitMode*)((UIntPtr)(&fSMExitMode)));
					if (b != 9)
					{
					}
					goto IL_09f2;
				case 7:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					nestedFSM = value._nestedFSM;
					fSMExitMode = value.exitMode;
					goto IL_08d4;
				case 3:
					if (7 <= b)
					{
						num = 54;
						break;
					}
					goto IL_018c;
				case 11:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 61;
						break;
					}
					goto IL_09f2;
				case 61:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 25;
						break;
					}
					goto IL_09f2;
				case 66:
					value._grouptag = grouptag;
					goto IL_025f;
				case 43:
					value._grouptag = grouptag;
					goto IL_03b6;
				case 49:
					value._tag = text2;
					goto IL_0847;
				case 31:
					if (7 <= b)
					{
						num = 28;
						break;
					}
					goto IL_0b45;
				case 59:
					value._ID = iD;
					goto IL_0180;
				case 27:
					value.tag = num2;
					goto IL_02f5;
				case 16:
					value._name = text;
					goto IL_06c3;
				case 12:
					num = ((value != null) ? 7 : 29);
					break;
				case 67:
					if (6 <= b)
					{
						num = 6;
						break;
					}
					goto IL_04bd;
				case 45:
					num = ((b > b2) ? 60 : 12);
					break;
				case 57:
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					if (b != 7)
					{
						num = 10;
						break;
					}
					goto IL_09f2;
				case 36:
					value = null;
					return;
				case 14:
					if (4 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0716;
				case 13:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 56;
						break;
					}
					goto IL_09f2;
				case 28:
					value._variablesMap = list;
					goto IL_0b45;
				case 65:
					num = ((value != null) ? 53 : 47);
					break;
				case 6:
					value.tag = num2;
					goto IL_04bd;
				case 56:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 50;
						break;
					}
					goto IL_09f2;
				case 53:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num2 = value.tag;
					list = value._variablesMap;
					nestedFSM = value._nestedFSM;
					fSMExitMode = value.exitMode;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num2)));
					ListFormatter.DeserializePackable(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(List<BBMappingParameter?>?*)((UIntPtr)(&list)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(UniFSM?*)((UIntPtr)(&nestedFSM)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<NestedFSMState.FSMExitMode>(out *(NestedFSMState.FSMExitMode*)((UIntPtr)(&fSMExitMode)));
					goto IL_0629;
				case 19:
					{
						value._name = text;
						goto IL_082f;
					}
					IL_0847:
					num = 46;
					break;
					IL_018c:
					num = 1;
					break;
					IL_09f2:
					num = 26;
					break;
					IL_06dc:
					num = 33;
					break;
					IL_0174:
					num = 21;
					break;
					IL_04bd:
					num = 3;
					break;
					IL_0253:
					num = 37;
					break;
					IL_0b45:
					num = 62;
					break;
					IL_08ae:
					num = 39;
					break;
					IL_06c3:
					num = 32;
					break;
					IL_025f:
					num = 14;
					break;
					IL_0629:
					num = 35;
					break;
					IL_08d4:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 58 : 38);
						break;
					}
					goto IL_09f2;
					IL_082f:
					num = 5;
					break;
					IL_0133:
					num = 18;
					break;
					IL_0180:
					num = 67;
					break;
					IL_02f5:
					num = 31;
					break;
					IL_0716:
					num = 4;
					break;
					IL_03b6:
					num = 34;
					break;
					IL_093c:
					num = 51;
					break;
				}
			}
		}
	}
}
