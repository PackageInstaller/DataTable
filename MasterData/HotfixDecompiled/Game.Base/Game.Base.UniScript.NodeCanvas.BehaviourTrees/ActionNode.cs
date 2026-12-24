namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Name("Action", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("Executes an action and returns Success or Failure when the action is finished.\nReturns Running until the action is finished.", "")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Action", false, "")]
	[MemoryPackable(GenerateType.Object)]
	public class ActionNode : BTNode, ITaskAssignable<ActionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<ActionNode>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class ActionNodeFormatter : MemoryPackFormatter<ActionNode>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActionNode value)
			{
				ActionNode.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ActionNode value)
			{
				ActionNode.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ActionNode?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_action")]
		[MemoryPackOrder(0)]
		private ActionTask _action;

		public Task task
		{
			get
			{
				return ((ActionNode)(this)).action;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_002f;
				IL_002f:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((ActionNode)(this)).action = (ActionTask)((ActionTask)value);
					return;
				}
				TraceRt.E0((491502405));
				goto IL_002f;
			}
		}

		public ActionTask action
		{
			get
			{
				return _action;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_003f;
				IL_003f:
				num = 3;
				goto IL_0008;
				IL_0008:
				ActionNode actionNode = default;
				ActionTask actionTask = default;
				while (true)
				{
					ActionNode actionNode2;
					ActionTask actionTask2;
					switch (num)
					{
					case 2:
						actionNode2 = actionNode;
						actionTask2 = actionTask;
						TraceRt.WO((actionTask2), (500645574));
						goto IL_007a;
					case 3:
						actionNode2 = this;
						actionTask2 = value;
						if (TraceRt.On)
						{
							actionTask = actionTask2;
							actionNode = actionNode2;
							num = 2;
							continue;
						}
						goto IL_007a;
					case 1:
						{
							actionNode._action = actionTask;
							return;
						}
						IL_007a:
						actionTask = actionTask2;
						actionNode = actionNode2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((146812444));
				goto IL_003f;
			}
		}

		public override string name => ((Node)(this)).name.ToUpper();

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_00b8;
			IL_00b8:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 4:
					return ((ActionTask)(((ActionNode)(this)).action)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
				case 2:
					if (((ActionNode)(this)).action == null)
					{
						return (Status)5;
					}
					num = 5;
					continue;
				case 0:
					if (((Node)(this)).status != (Status)2)
					{
						num = 3;
						continue;
					}
					goto IL_0048;
				case 5:
					if (((Node)(this)).status != (Status)3)
					{
						num = 0;
						continue;
					}
					goto IL_0048;
				case 3:
					{
						return ((Node)(this)).status;
					}
					IL_0048:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((0x27EC024F ^ 892625539));
			goto IL_00b8;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((ActionNode)(this)).action != null)
					{
						goto IL_001c;
					}
					return;
				case 1:
					((ActionTask)(((ActionNode)(this)).action)).EndAction((null));
					return;
				}
				break;
				IL_001c:
				num = 1;
			}
			TraceRt.E0((461463013));
			goto IL_0024;
		}

		public override void OnGraphPaused()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((ActionTask)(((ActionNode)(this)).action)).Pause();
					return;
				case 0:
					if (((ActionNode)(this)).action != null)
					{
						goto IL_006a;
					}
					return;
				}
				break;
				IL_006a:
				num = 1;
			}
			TraceRt.E0((423879204));
			goto IL_001c;
		}

		static ActionNode()
		{
			ActionNode.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_66_default;
			__obf_state_66_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionNode>())
				{
					goto __obf_state_66_2;
				}
				goto IL_0063;
			__obf_state_66_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionNode>)(new ActionNodeFormatter()));
				goto IL_0063;
			__obf_state_66_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionNode[]>())
				{
					goto __obf_state_66_1;
				}
				return;
			__obf_state_66_1:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionNode[]>)(new ArrayFormatter<ActionNode>()));
					return;
				}
			IL_0063:
				goto __obf_state_66_0;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActionNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._action);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ActionNode? value)
		{
			int num = 23;
			ActionTask actionTask = default;
			byte b = default;
			int iD = default;
			int num2 = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 19:
					value._name = text;
					goto IL_0202;
				case 24:
					value._action = actionTask;
					return;
				case 8:
					num = ((value != null) ? 35 : 33);
					break;
				case 42:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0202;
				case 18:
					value._ID = iD;
					goto IL_0360;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 9;
						break;
					}
					goto IL_0240;
				case 14:
					if (3 <= b)
					{
						num = 21;
						break;
					}
					goto IL_047e;
				case 10:
					if (2 <= b)
					{
						num = 46;
						break;
					}
					goto IL_04f1;
				case 15:
					value._tag = text2;
					goto IL_028b;
				case 2:
					if (5 <= b)
					{
						num = 28;
						break;
					}
					goto IL_036c;
				case 43:
					value = new ActionNode();
					num = (MemoryPackSerializer.release ? 32 : 44);
					break;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 3;
						break;
					}
					num2 = (MemoryPackSerializer.release ? 6 : 6);
					num = 38;
					break;
				case 17:
					if (6 <= b)
					{
						num = 49;
						break;
					}
					return;
				case 12:
					num = ((b > b2) ? 22 : 8);
					break;
				case 25:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0240;
				case 33:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					actionTask = null;
					goto IL_017d;
				case 37:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 25;
						break;
					}
					goto IL_0240;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0240;
				case 49:
					value._action = actionTask;
					return;
				case 9:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ActionTask?*)((UIntPtr)(&actionTask)));
					if (b != 6)
					{
					}
					goto IL_0240;
				case 6:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 15;
						break;
					}
					goto IL_028b;
				case 5:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 47;
						break;
					}
					goto IL_0240;
				case 30:
					value._UID = uID;
					goto IL_05ed;
				case 3:
					value = null;
					return;
				case 27:
					value._tag = text2;
					goto IL_0378;
				case 36:
					value._UID = uID;
					goto IL_082d;
				case 31:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					actionTask = value._action;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ActionTask?*)((UIntPtr)(&actionTask)));
					goto IL_067a;
				case 28:
					value._ID = iD;
					goto IL_036c;
				case 38:
					b2 = (byte)num2;
					num = ((b != b2) ? 12 : 20);
					break;
				case 13:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._action = actionTask;
					return;
				case 47:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 16;
						break;
					}
					goto IL_0240;
				case 40:
					if (3 <= b)
					{
						num = 48;
						break;
					}
					goto IL_02e5;
				case 45:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 37;
						break;
					}
					goto IL_0240;
				case 32:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_082d;
				case 22:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ActionNode)), ((b2)), ((b)));
					return;
				case 46:
					value._name = text;
					goto IL_04f1;
				case 0:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 5;
						break;
					}
					goto IL_0240;
				case 16:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 26;
						break;
					}
					goto IL_0240;
				case 35:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					actionTask = value._action;
					goto IL_017d;
				case 7:
					if (value == null)
					{
						goto IL_0472;
					}
					goto IL_067a;
				case 48:
					value._grouptag = grouptag;
					goto IL_02e5;
				case 21:
					value._grouptag = grouptag;
					goto IL_047e;
				case 11:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0240;
				case 34:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					actionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ActionTask>();
					goto IL_0472;
				case 39:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0378;
				case 4:
					if (6 <= b)
					{
						num = 24;
						break;
					}
					return;
				case 41:
					if (5 <= b)
					{
						num = 18;
						break;
					}
					goto IL_0360;
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ActionTask?*)((UIntPtr)(&actionTask)));
					_ = 6;
					goto IL_0240;
				case 20:
					num = ((value != null) ? 31 : 34);
					break;
				case 44:
					{
						if ((1) <= b)
						{
							num = 30;
							break;
						}
						goto IL_05ed;
					}
					IL_04f1:
					num = 14;
					break;
					IL_0472:
					num = 43;
					break;
					IL_047e:
					num = 39;
					break;
					IL_0240:
					num = 7;
					break;
					IL_02e5:
					num = 6;
					break;
					IL_0202:
					num = 40;
					break;
					IL_0360:
					num = 17;
					break;
					IL_067a:
					num = 13;
					break;
					IL_082d:
					num = 42;
					break;
					IL_0378:
					num = 2;
					break;
					IL_05ed:
					num = 10;
					break;
					IL_036c:
					num = 4;
					break;
					IL_017d:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 45 : 0);
						break;
					}
					goto IL_0240;
					IL_028b:
					num = 41;
					break;
				}
			}
		}
	}
}
