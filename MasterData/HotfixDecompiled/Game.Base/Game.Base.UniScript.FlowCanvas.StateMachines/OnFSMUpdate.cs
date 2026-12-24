namespace Game.Base.UniScript.FlowCanvas.StateMachines
{
	[Game.Base.UniScript.CanvasCore.Design.Description("Execute a number of Actions repeatedly and in parallel to any other FSM state while the FSM is running. Conditions are optional. This is not a state.", "")]
	[Color("ff64cb", "eed9a7")]
	[Name("On FSM Update", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class OnFSMUpdate : FSMNode, IUpdatable, IGraphElement, IMemoryPackable<OnFSMUpdate>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class OnFSMUpdateFormatter : MemoryPackFormatter<OnFSMUpdate>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnFSMUpdate value)
			{
				OnFSMUpdate.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref OnFSMUpdate value)
			{
				OnFSMUpdate.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(OnFSMUpdate?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_conditionList")]
		[MemoryPackOrder(0)]
		private ConditionList _conditionList;

		[fsSerializeAs("_actionList")]
		[MemoryPackOrder(1)]
		private ActionList _actionList;

		public override string name => ((Node)(this)).name.ToUpper();

		public override int maxInConnections => 0;

		public override int maxOutConnections => 0;

		public override bool allowAsPrime => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		public override void OnGraphStarted()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0079;
			IL_0079:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					((ConditionTask)(_conditionList)).Enable((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard));
					return;
				case 0:
					if (_conditionList != null)
					{
						goto IL_0071;
					}
					return;
				}
				break;
				IL_0071:
				num = 2;
			}
			TraceRt.E0((383687236));
			goto IL_0079;
		}

		public override void OnGraphStoped()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0034;
			IL_0034:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_actionList != null)
					{
						num = 2;
						continue;
					}
					return;
				case 4:
					((ConditionTask)(_conditionList)).Disable();
					goto IL_00a6;
				case 0:
					if (_conditionList != null)
					{
						num = 4;
						continue;
					}
					goto IL_00a6;
				case 2:
					{
						((ActionTask)(_actionList)).EndAction((null));
						return;
					}
					IL_00a6:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((85198764));
			goto IL_0034;
		}

		void IUpdatable.Update()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00ca;
			IL_00ca:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_conditionList != null)
					{
						num = 5;
						continue;
					}
					goto IL_0030;
				case 5:
					if (!((ConditionTask)(_conditionList)).Check((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)))
					{
						num = 7;
						continue;
					}
					goto IL_0030;
				case 6:
					if (_actionList != null)
					{
						num = 3;
						continue;
					}
					return;
				case 7:
					if (_actionList != null)
					{
						num = 4;
						continue;
					}
					goto IL_0108;
				case 2:
					((Node)(this)).status = (Status)(0);
					return;
				case 4:
					((ActionTask)(_actionList)).EndAction((null));
					goto IL_0108;
				case 3:
					{
						((Node)(this)).status = (Status)((int)((ActionTask)(_actionList)).Execute((IUniAgent)(((Node)(this)).graphAgent), (IBlackboard)(((Node)(this)).graphBlackboard)));
						return;
					}
					IL_0030:
					num = 6;
					continue;
					IL_0108:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((404889431));
			goto IL_00ca;
		}

		static OnFSMUpdate()
		{
			OnFSMUpdate.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_81_default;
			__obf_state_81_default:
				if (!MemoryPackFormatterProvider.IsRegistered<OnFSMUpdate>())
				{
					goto __obf_state_81_2;
				}
				goto IL_0026;
			__obf_state_81_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnFSMUpdate>)(new OnFSMUpdateFormatter()));
				goto IL_0026;
			__obf_state_81_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<OnFSMUpdate[]>)(new ArrayFormatter<OnFSMUpdate>()));
				return;
			__obf_state_81_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<OnFSMUpdate[]>())
					{
						goto __obf_state_81_3;
					}
					return;
				}
			IL_0026:
				goto __obf_state_81_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref OnFSMUpdate? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref OnFSMUpdate? value)
		{
			int num = 6;
			byte b = default;
			int num3 = default;
			int iD = default;
			ConditionList conditionList = default;
			ActionList actionList = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 33:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 58;
						break;
					}
					goto IL_054c;
				case 57:
					value._name = text;
					goto IL_05be;
				case 3:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_054c;
				case 20:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 33;
						break;
					}
					goto IL_054c;
				case 17:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 23;
						break;
					}
					goto IL_054c;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 4;
						break;
					}
					goto IL_054c;
				case 51:
					value._ID = iD;
					goto IL_0146;
				case 37:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value.tag = num3;
					value._conditionList = conditionList;
					value._actionList = actionList;
					return;
				case 16:
					num = ((value == null) ? 34 : 27);
					break;
				case 54:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 9;
						break;
					}
					goto IL_0a08;
				case 27:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					num3 = value.tag;
					conditionList = value._conditionList;
					actionList = value._actionList;
					goto IL_022d;
				case 48:
					value.tag = num3;
					goto IL_0495;
				case 50:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 18;
						break;
					}
					goto IL_054c;
				case 9:
					value._UID = uID;
					goto IL_0a08;
				case 10:
					if (6 <= b)
					{
						num = 55;
						break;
					}
					goto IL_0457;
				case 47:
					value._ID = iD;
					goto IL_0662;
				case 5:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_054c;
				case 14:
					if (3 <= b)
					{
						num = 61;
						break;
					}
					goto IL_052a;
				case 26:
					if (8 <= b)
					{
						num = 53;
						break;
					}
					return;
				case 19:
					if (5 <= b)
					{
						num = 47;
						break;
					}
					goto IL_0662;
				case 31:
					if (value == null)
					{
						goto IL_01fb;
					}
					goto IL_044b;
				case 21:
					if (7 <= b)
					{
						num = 29;
						break;
					}
					goto IL_0997;
				case 39:
					num = ((value != null) ? 8 : 22);
					break;
				case 43:
					num = ((b > b2) ? 60 : 16);
					break;
				case 12:
					value._conditionList = conditionList;
					goto IL_09a3;
				case 32:
					if (3 <= b)
					{
						num = 35;
						break;
					}
					goto IL_0909;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 17;
						break;
					}
					goto IL_054c;
				case 1:
					if (8 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 49:
					if ((1) <= b)
					{
						num = 42;
						break;
					}
					goto IL_0221;
				case 35:
					value._grouptag = grouptag;
					goto IL_0909;
				case 53:
					value._actionList = actionList;
					return;
				case 59:
					if (5 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0146;
				case 45:
					if (2 <= b)
					{
						num = 44;
						break;
					}
					goto IL_04bd;
				case 61:
					value._grouptag = grouptag;
					goto IL_052a;
				case 55:
					value.tag = num3;
					goto IL_0457;
				case 11:
					if (2 <= b)
					{
						num = 57;
						break;
					}
					goto IL_05be;
				case 42:
					value._UID = uID;
					goto IL_0221;
				case 29:
					value._conditionList = conditionList;
					goto IL_0997;
				case 58:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 30;
						break;
					}
					goto IL_054c;
				case 34:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					num3 = 0;
					conditionList = null;
					actionList = null;
					goto IL_022d;
				case 0:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					if (b != 8)
					{
					}
					goto IL_054c;
				case 22:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, int>(out *(int*)((UIntPtr)(&iD)), out *(int*)((UIntPtr)(&num3)));
					conditionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ConditionList>();
					actionList = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<ActionList>();
					goto IL_01fb;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 6)
					{
						num = 38;
						break;
					}
					goto IL_054c;
				case 8:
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
					goto IL_044b;
				case 40:
					value = new OnFSMUpdate();
					num = ((!MemoryPackSerializer.release) ? 49 : 54);
					break;
				case 52:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ActionList?*)((UIntPtr)(&actionList)));
					_ = 8;
					goto IL_054c;
				case 23:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 2;
						break;
					}
					goto IL_054c;
				case 56:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_0495;
				case 28:
					if (7 <= b)
					{
						num = 12;
						break;
					}
					goto IL_09a3;
				case 41:
					value._tag = text2;
					goto IL_05e7;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 7)
					{
						num = 52;
						break;
					}
					goto IL_054c;
				case 46:
					value._tag = text2;
					goto IL_0394;
				case 13:
					b2 = (byte)num2;
					num = ((b != b2) ? 43 : 39);
					break;
				case 7:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 46;
						break;
					}
					goto IL_0394;
				case 24:
					value._actionList = actionList;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 8 : 8);
						num = 13;
					}
					else
					{
						num = 36;
					}
					break;
				case 18:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 20;
						break;
					}
					goto IL_054c;
				case 38:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(ConditionList?*)((UIntPtr)(&conditionList)));
					if (b != 7)
					{
						num = 0;
						break;
					}
					goto IL_054c;
				case 60:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(OnFSMUpdate)), ((b2)), ((b)));
					return;
				case 44:
					value._name = text;
					goto IL_04bd;
				case 36:
					value = null;
					return;
				case 25:
					{
						if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
						{
							num = 41;
							break;
						}
						goto IL_05e7;
					}
					IL_044b:
					num = 37;
					break;
					IL_01fb:
					num = 40;
					break;
					IL_054c:
					num = 31;
					break;
					IL_052a:
					num = 25;
					break;
					IL_0146:
					num = 10;
					break;
					IL_0394:
					num = 19;
					break;
					IL_05e7:
					num = 59;
					break;
					IL_0662:
					num = 56;
					break;
					IL_0457:
					num = 21;
					break;
					IL_0495:
					num = 28;
					break;
					IL_04bd:
					num = 14;
					break;
					IL_022d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 50 : 5);
						break;
					}
					goto IL_054c;
					IL_0221:
					num = 11;
					break;
					IL_05be:
					num = 32;
					break;
					IL_0909:
					num = 7;
					break;
					IL_09a3:
					num = 26;
					break;
					IL_0a08:
					num = 45;
					break;
					IL_0997:
					num = 1;
					break;
				}
			}
		}
	}
}
