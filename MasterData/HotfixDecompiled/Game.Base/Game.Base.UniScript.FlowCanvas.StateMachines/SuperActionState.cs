namespace Game.Base.UniScript.FlowCanvas.StateMachines
{
	[Name("Action State (Super)", 99)]
	[Game.Base.UniScript.CanvasCore.Design.Description("The Super Action State provides finer control on when to execute actions. This state is never Finished by it's own if there is any Actions in the OnUpdate list and thus OnFinish transitions will never be called in that case. OnExit Actions are only called for 1 frame when the state exits.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class SuperActionState : FSMState, IMemoryPackable<SuperActionState>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SuperActionStateFormatter : MemoryPackFormatter<SuperActionState>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SuperActionState value)
			{
				SuperActionState.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SuperActionState value)
			{
				SuperActionState.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SuperActionState?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_onEnterList")]
		[MemoryPackOrder(0)]
		private ActionList _onEnterList;

		[fsSerializeAs("_onUpdateList")]
		[MemoryPackOrder(1)]
		private ActionList _onUpdateList;

		[fsSerializeAs("_onExitList")]
		[MemoryPackOrder(2)]
		private ActionList _onExitList;

		private bool enterListFinished;

		protected override void OnEnter()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			SuperActionState superActionState = default;
			while (true)
			{
				SuperActionState superActionState2;
				int num3;
				switch (num)
				{
				case 3:
					superActionState2 = this;
					num3 = 0;
					if (TraceRt.On)
					{
						num2 = num3;
						superActionState = superActionState2;
						num = 2;
						continue;
					}
					goto IL_0095;
				case 2:
					superActionState2 = superActionState;
					num3 = TraceRt.WI((num2), (22075537));
					goto IL_0095;
				case 1:
					{
						superActionState.enterListFinished = (byte)num2 != 0;
						((FSMState)(this)).OnUpdate();
						return;
					}
					IL_0095:
					num2 = num3;
					superActionState = superActionState2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-339486732), (-109335665))));
			goto IL_0020;
		}

		protected override void OnUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00d7;
			IL_00d7:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			SuperActionState superActionState = default;
			Status status = default;
			while (true)
			{
				SuperActionState superActionState2;
				int num3;
				switch (num)
				{
				case 6:
					superActionState2 = this;
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (TraceRt.On)
					{
						num2 = num3;
						superActionState = superActionState2;
						num = 9;
						continue;
					}
					goto IL_01ae;
				case 0:
					if (_onEnterList != null)
					{
						num = 5;
						continue;
					}
					goto IL_006c;
				case 5:
					status = ((ActionTask)(_onEnterList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					if (status != (Status)2)
					{
						num = 6;
						continue;
					}
					goto IL_006c;
				case 9:
					superActionState2 = superActionState;
					num3 = TraceRt.WI((num2), (168473881));
					goto IL_01ae;
				case 7:
					if (_onUpdateList != null)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					((FSMState)(this)).Finish((Status)((int)status));
					goto IL_006c;
				case 1:
					if (!enterListFinished)
					{
						num = 0;
						continue;
					}
					goto IL_006c;
				case 4:
					superActionState.enterListFinished = (byte)num2 != 0;
					if (_onUpdateList.actions.Count == 0)
					{
						num = 2;
						continue;
					}
					goto IL_006c;
				case 3:
					{
						((ActionTask)(_onUpdateList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
						return;
					}
					IL_01ae:
					num2 = num3;
					superActionState = superActionState2;
					num = 4;
					continue;
					IL_006c:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((460002028));
			goto IL_00d7;
		}

		protected override void OnExit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_0053;
			IL_0053:
			num = 1;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 5:
					if (_onExitList != null)
					{
						num = 3;
						continue;
					}
					return;
				case 1:
					if (_onEnterList != null)
					{
						num = 6;
						continue;
					}
					goto IL_0108;
				case 3:
					((ActionTask)(_onExitList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					((ActionTask)(_onExitList)).EndAction((null));
					return;
				case 0:
					if (_onUpdateList != null)
					{
						num = 2;
						continue;
					}
					goto IL_00b6;
				case 6:
					((ActionTask)(_onEnterList)).EndAction((null));
					goto IL_0108;
				case 2:
					{
						((ActionTask)(_onUpdateList)).EndAction((null));
						goto IL_00b6;
					}
					IL_0108:
					num = 0;
					continue;
					IL_00b6:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((138267081));
			goto IL_0053;
		}

		protected override void OnPause()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0048;
			IL_0048:
			num = 4;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 3:
					((ActionTask)(_onEnterList)).Pause();
					goto IL_006a;
				case 0:
					if (_onUpdateList != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((ActionTask)(_onUpdateList)).Pause();
					return;
				case 4:
					{
						if (_onEnterList != null)
						{
							num = 3;
							continue;
						}
						goto IL_006a;
					}
					IL_006a:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((162993291));
			goto IL_0048;
		}

		static SuperActionState()
		{
			SuperActionState.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_82_default;
			__obf_state_82_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SuperActionState>)(new SuperActionStateFormatter()));
				goto IL_001e;
			__obf_state_82_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SuperActionState>())
				{
					goto __obf_state_82_3;
				}
				goto IL_001e;
			__obf_state_82_0:
				if (!MemoryPackFormatterProvider.IsRegistered<SuperActionState[]>())
				{
					goto __obf_state_82_1;
				}
				return;
			__obf_state_82_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<SuperActionState[]>)(new ArrayFormatter<SuperActionState>()));
					return;
				}
			IL_001e:
				goto __obf_state_82_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SuperActionState? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WritePackable(in value._onEnterList);
			writer.WritePackable(in value._onUpdateList);
			writer.WritePackable(in value._onExitList);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SuperActionState? value)
		{
			int num = 63;
			ActionList onExitList = default;
			byte b = default;
			int num3 = default;
			int iD = default;
			ActionList onEnterList = default;
			ActionList onUpdateList = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onExitList)));
					_ = 9;
					goto IL_05b3;
				case 13:
					if (4 <= b)
					{
						num = 56;
						break;
					}
					goto IL_0921;
				case 60:
					value.tag = num3;
					goto IL_0830;
				case 9:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 20;
						break;
					}
					goto IL_05b3;
				case 42:
					value._UID = uID;
					goto IL_0859;
				case 65:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 26;
						break;
					}
					goto IL_05b3;
				case 48:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num3 = value.tag;
					onEnterList = value._onEnterList;
					onUpdateList = value._onUpdateList;
					onExitList = value._onExitList;
					goto IL_01b3;
				case 14:
					value._UID = uID;
					goto IL_0824;
				case 26:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 0;
						break;
					}
					goto IL_05b3;
				case 10:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 65;
						break;
					}
					goto IL_05b3;
				case 19:
					if (3 <= b)
					{
						num = 43;
						break;
					}
					goto IL_059b;
				case 62:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SuperActionState)), ((b2)), ((b)));
					return;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 45;
						break;
					}
					goto IL_05b3;
				case 59:
					value._onEnterList = onEnterList;
					goto IL_032b;
				case 47:
					num = ((value != null) ? 18 : 52);
					break;
				case 57:
					if (3 <= b)
					{
						num = 5;
						break;
					}
					goto IL_070d;
				case 2:
					if (value == null)
					{
						goto IL_08da;
					}
					goto IL_09f2;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num3)));
					onEnterList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					onUpdateList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					onExitList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					goto IL_08da;
				case 30:
					if (7 <= b)
					{
						num = 59;
						break;
					}
					goto IL_032b;
				case 43:
					value._grouptag = grouptag;
					goto IL_059b;
				case 28:
					if (9 <= b)
					{
						num = 66;
						break;
					}
					return;
				case 20:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 40;
						break;
					}
					goto IL_05b3;
				case 3:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_0b02;
				case 53:
					if (7 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0939;
				case 0:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 55;
						break;
					}
					goto IL_05b3;
				case 16:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					onEnterList = null;
					onUpdateList = null;
					onExitList = null;
					goto IL_01b3;
				case 1:
					if (9 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onUpdateList)));
					if (b != 8)
					{
						num = 46;
						break;
					}
					goto IL_05b3;
				case 22:
					value = null;
					return;
				case 15:
					value = new SuperActionState();
					num = ((!MemoryPackSerializer.release) ? 50 : 24);
					break;
				case 56:
					value._tag = text;
					goto IL_0921;
				case 5:
					value._grouptag = grouptag;
					goto IL_070d;
				case 24:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0859;
				case 18:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					num3 = value.tag;
					onEnterList = value._onEnterList;
					onUpdateList = value._onUpdateList;
					onExitList = value._onExitList;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onEnterList)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onUpdateList)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onExitList)));
					goto IL_09f2;
				case 38:
					value._onUpdateList = onUpdateList;
					goto IL_0aa8;
				case 49:
					if (8 <= b)
					{
						num = 38;
						break;
					}
					goto IL_0aa8;
				case 8:
					if (2 <= b)
					{
						num = 58;
						break;
					}
					goto IL_0a57;
				case 66:
					value._onExitList = onExitList;
					return;
				case 25:
					num = ((b > b2) ? 62 : 32);
					break;
				case 45:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onEnterList)));
					if (b != 7)
					{
						num = 44;
						break;
					}
					goto IL_05b3;
				case 41:
					value.tag = num3;
					goto IL_03ae;
				case 39:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.tag = num3;
					value._onEnterList = onEnterList;
					value._onUpdateList = onUpdateList;
					value._onExitList = onExitList;
					return;
				case 51:
					value._onEnterList = onEnterList;
					goto IL_0939;
				case 64:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 23;
						break;
					}
					goto IL_05b3;
				case 21:
					if (6 <= b)
					{
						num = 41;
						break;
					}
					goto IL_03ae;
				case 11:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 64;
						break;
					}
					goto IL_05b3;
				case 4:
					b2 = (byte)num2;
					num = ((b != b2) ? 25 : 47);
					break;
				case 33:
					value._ID = iD;
					goto IL_08f3;
				case 17:
					value._name = text2;
					goto IL_0307;
				case 58:
					value._name = text2;
					goto IL_0a57;
				case 29:
					if (4 <= b)
					{
						num = 6;
						break;
					}
					goto IL_01be;
				case 40:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_05b3;
				case 32:
					num = ((value != null) ? 48 : 16);
					break;
				case 54:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0307;
				case 7:
					value._ID = iD;
					goto IL_0b02;
				case 50:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0824;
				case 61:
					value._onExitList = onExitList;
					return;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onEnterList)));
					if (b != 7)
					{
						num = 12;
						break;
					}
					goto IL_05b3;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 27;
						break;
					}
					goto IL_05b3;
				case 55:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 34;
						break;
					}
					goto IL_05b3;
				case 36:
					if (5 <= b)
					{
						num = 33;
						break;
					}
					goto IL_08f3;
				case 31:
					value._onUpdateList = onUpdateList;
					goto IL_02ef;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 9 : 9);
						num = 4;
					}
					else
					{
						num = 22;
					}
					break;
				case 67:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onExitList)));
					if (b != 9)
					{
					}
					goto IL_05b3;
				case 35:
					if (6 <= b)
					{
						num = 60;
						break;
					}
					goto IL_0830;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&onUpdateList)));
					if (b != 8)
					{
						num = 67;
						break;
					}
					goto IL_05b3;
				case 6:
					value._tag = text;
					goto IL_01be;
				case 37:
					{
						if (8 <= b)
						{
							num = 31;
							break;
						}
						goto IL_02ef;
					}
					IL_01b3:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 9 : 10);
						break;
					}
					goto IL_05b3;
					IL_0b02:
					num = 35;
					break;
					IL_0830:
					num = 53;
					break;
					IL_02ef:
					num = 1;
					break;
					IL_05b3:
					num = 2;
					break;
					IL_09f2:
					num = 39;
					break;
					IL_08da:
					num = 15;
					break;
					IL_070d:
					num = 29;
					break;
					IL_01be:
					num = 3;
					break;
					IL_0307:
					num = 19;
					break;
					IL_08f3:
					num = 21;
					break;
					IL_0921:
					num = 36;
					break;
					IL_032b:
					num = 49;
					break;
					IL_03ae:
					num = 30;
					break;
					IL_0859:
					num = 54;
					break;
					IL_0a57:
					num = 57;
					break;
					IL_059b:
					num = 13;
					break;
					IL_0aa8:
					num = 28;
					break;
					IL_0824:
					num = 8;
					break;
					IL_0939:
					num = 37;
					break;
				}
			}
		}
	}
}
