namespace Game.Base.UniScript.NodeCanvas.BehaviourTrees
{
	[Game.Base.UniScript.CanvasCore.Design.Category("Decorators")]
	[Game.Base.UniScript.CanvasCore.Design.Icon("Eye", false, "")]
	[Game.Base.UniScript.CanvasCore.Design.Description("Monitors the decorated child for a returned Status and executes an Action when that is the case.\nThe final Status returned to the parent can either be the original decorated child Status, or the new decorator Action Status.", "")]
	[MemoryPackable(GenerateType.Object)]
	public class Monitor : BTDecorator, ITaskAssignable<ActionTask>, ITaskAssignable, IGraphElement, IMemoryPackable<Monitor>, IMemoryPackFormatterRegister
	{
		public enum MonitorMode
		{
			Failure = 0,
			Success = 1,
			AnyStatus = 10
		}

		public enum ReturnStatusMode
		{
			OriginalDecoratedChildStatus,
			NewDecoratorActionStatus
		}

		[Preserve]
		private sealed class MonitorFormatter : MemoryPackFormatter<Monitor>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Monitor value)
			{
				Monitor.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref Monitor value)
			{
				Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("monitorMode")]
		[MemoryPackOrder(0)]
		public MonitorMode monitorMode;

		[fsSerializeAs("returnMode")]
		[MemoryPackOrder(1)]
		public ReturnStatusMode returnMode;

		private Status decoratorActionStatus;

		[fsSerializeAs("_action")]
		[MemoryPackOrder(2)]
		[MemoryPackInclude]
		private ActionTask _action;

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
					num = 2;
					goto IL_0008;
				}
				goto IL_0056;
				IL_0056:
				num = 3;
				goto IL_0008;
				IL_0008:
				Monitor monitor = default;
				ActionTask actionTask = default;
				while (true)
				{
					Monitor monitor2;
					ActionTask actionTask2;
					switch (num)
					{
					case 0:
						monitor2 = monitor;
						actionTask2 = actionTask;
						TraceRt.WO((actionTask2), (394029231));
						goto IL_0074;
					case 3:
						monitor2 = this;
						actionTask2 = value;
						if (TraceRt.On)
						{
							actionTask = actionTask2;
							monitor = monitor2;
							num = 0;
							continue;
						}
						goto IL_0074;
					case 1:
						{
							monitor._action = actionTask;
							return;
						}
						IL_0074:
						actionTask = actionTask2;
						monitor = monitor2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((208669980));
				goto IL_0056;
			}
		}

		public Task task
		{
			get
			{
				return ((Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor)(this)).action;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0029;
				IL_0029:
				num = 0;
				goto IL_0008;
				IL_0008:
				switch (num)
				{
				case 0:
					((Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor)(this)).action = (ActionTask)((ActionTask)value);
					return;
				}
				TraceRt.E0((192592453));
				goto IL_0029;
			}
		}

		protected override Status OnExecute(IUniAgent agent, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 9;
				goto IL_000b;
			}
			goto IL_0116;
			IL_0116:
			num = 8;
			goto IL_000b;
			IL_000b:
			int num12 = default;
			int num10 = default;
			Monitor monitor2 = default;
			int num6 = default;
			int num20 = default;
			int num21 = default;
			int num3 = default;
			Status status = default;
			int num15 = default;
			int num14 = default;
			int num8 = default;
			int num9 = default;
			while (true)
			{
				int num11;
				int num13;
				int num17;
				int num18;
				Monitor monitor;
				int num5;
				int num2;
				int num4;
				switch (num)
				{
				case 1:
					num11 = num12;
					num13 = ((monitorMode == (MonitorMode)ExprUtility.Xor((-2097817526), (-2097817525))) ? 1 : 0);
					goto IL_02ef;
				case 8:
					if (((BTDecorator)(this)).decoratedConnection == null)
					{
						return (Status)5;
					}
					num = 10;
					continue;
				case 3:
					num17 = num10;
					num18 = ((monitorMode == (MonitorMode)(0)) ? 1 : 0);
					goto IL_0317;
				case 15:
					if (decoratorActionStatus == (Status)3)
					{
						goto IL_00a4;
					}
					num = 12;
					continue;
				case 18:
					monitor = monitor2;
					num5 = TraceRt.WI((num6), (ExprUtility.Add((1130465289), (-690468115))));
					goto IL_035e;
				case 14:
					num17 = num10;
					num18 = 0;
					goto IL_0317;
				case 0:
					monitor2.decoratorActionStatus = (Status)num6;
					if (decoratorActionStatus == (Status)2)
					{
						return (Status)2;
					}
					goto IL_02b3;
				case 16:
				{
					int num19 = num20 | num21;
					if (monitorMode == (MonitorMode)(10))
					{
						num3 = num19;
						num = 5;
					}
					else
					{
						num3 = num19;
						num = 6;
					}
					continue;
				}
				case 2:
					num11 = num12;
					num13 = 0;
					goto IL_02ef;
				case 17:
					if (((Node)(this)).status != status)
					{
						num = 11;
						continue;
					}
					goto IL_02b3;
				case 7:
					if (returnMode == (ReturnStatusMode)(1))
					{
						num = 15;
						continue;
					}
					goto IL_00a4;
				case 4:
					if ((num15 | num14) != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02b3;
				case 10:
					status = ((Connection)(((BTDecorator)(this)).decoratedConnection)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					if (((Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor)(this)).action != null)
					{
						num = 17;
						continue;
					}
					return status;
				case 11:
				{
					int num16 = 0;
					if (status == (Status)(1))
					{
						num12 = num16;
						num = 1;
					}
					else
					{
						num12 = num16;
						num = 2;
					}
					continue;
				}
				case 6:
					num2 = num3;
					num4 = 0;
					goto IL_0340;
				case 19:
				{
					int num7 = num8 | num9;
					if (status == Status.Failure)
					{
						num10 = num7;
						num = 3;
					}
					else
					{
						num10 = num7;
						num = 14;
					}
					continue;
				}
				case 13:
					monitor = this;
					num5 = (int)((ActionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor)(this)).action)).Execute((IUniAgent)(agent), (IBlackboard)(blackboard));
					if (TraceRt.On)
					{
						num6 = num5;
						monitor2 = monitor;
						num = 18;
						continue;
					}
					goto IL_035e;
				case 5:
					num2 = num3;
					num4 = ((((status == (Status)2) ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0340;
				case 12:
					{
						return decoratorActionStatus;
					}
					IL_02b3:
					num = 7;
					continue;
					IL_0340:
					num14 = num4;
					num15 = num2;
					num = 4;
					continue;
					IL_035e:
					num6 = num5;
					monitor2 = monitor;
					num = 0;
					continue;
					IL_00a4:
					return status;
					IL_02ef:
					num9 = num13;
					num8 = num11;
					num = 19;
					continue;
					IL_0317:
					num21 = num18;
					num20 = num17;
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((223616972));
			goto IL_0116;
		}

		protected override void OnReset()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_007d;
			IL_007d:
			num = 0;
			goto IL_000b;
			IL_000b:
			Monitor monitor = default;
			int num2 = default;
			while (true)
			{
				Monitor monitor2;
				int num3;
				switch (num)
				{
				case 1:
					monitor.decoratorActionStatus = (Status)num2;
					return;
				case 3:
					monitor2 = monitor;
					num3 = TraceRt.WI((num2), (ExprUtility.Xor((335752390), (256445915))));
					goto IL_00e3;
				case 2:
					((ActionTask)(((Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor)(this)).action)).EndAction((null));
					monitor2 = this;
					num3 = 3;
					if (TraceRt.On)
					{
						num2 = num3;
						monitor = monitor2;
						num = 3;
						continue;
					}
					goto IL_00e3;
				case 0:
					{
						if (((Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor)(this)).action != null)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00e3:
					num2 = num3;
					monitor = monitor2;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-364715058), (-345079509))));
			goto IL_007d;
		}

		static Monitor()
		{
			Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_59_default;
			__obf_state_59_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode>)(new UnmanagedFormatter<ReturnStatusMode>()));
				return;
			__obf_state_59_4:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode>())
				{
					goto __obf_state_59_5;
				}
				goto IL_0036;
			__obf_state_59_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode>)(new UnmanagedFormatter<MonitorMode>()));
				goto IL_0036;
			__obf_state_59_default:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor>())
				{
					goto __obf_state_59_6;
				}
				goto IL_00a5;
			__obf_state_59_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor>)(new MonitorFormatter()));
				goto IL_00a5;
			__obf_state_59_7:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor[]>())
				{
					goto __obf_state_59_0;
				}
				goto IL_0068;
			__obf_state_59_2:
				if (!MemoryPackFormatterProvider.IsRegistered<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode>())
				{
					goto __obf_state_59_3;
				}
				return;
			__obf_state_59_0:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor[]>)(new ArrayFormatter<Monitor>()));
					goto IL_0068;
				}
			IL_0068:
				goto __obf_state_59_4;
			IL_0036:
				goto __obf_state_59_2;
			IL_00a5:
				goto __obf_state_59_7;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref Monitor? value) where TBufferWriter : class, IBufferWriter<byte>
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
			writer.WriteUnmanaged(in value._ID, in value.monitorMode, in value.returnMode);
			writer.WriteValue(in value._action);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref Monitor? value)
		{
			int num = 42;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			int iD = default;
			ReturnStatusMode returnStatusMode = default;
			MonitorMode monitorMode = default;
			ActionTask actionTask = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 24:
					value._tag = text;
					goto IL_01d7;
				case 53:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 30;
						break;
					}
					goto IL_07f8;
				case 57:
					if (3 <= b)
					{
						num = 37;
						break;
					}
					goto IL_07ec;
				case 44:
					value._grouptag = grouptag;
					goto IL_06a9;
				case 37:
					value._grouptag = grouptag;
					goto IL_07ec;
				case 22:
					b2 = (byte)num2;
					num = ((b != b2) ? 31 : 0);
					break;
				case 0:
					num = ((value != null) ? 13 : 52);
					break;
				case 26:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 36;
						break;
					}
					goto IL_07f8;
				case 29:
					if (7 <= b)
					{
						num = 27;
						break;
					}
					goto IL_072b;
				case 43:
					value._ID = iD;
					goto IL_056e;
				case 12:
					if (5 <= b)
					{
						num = 7;
						break;
					}
					goto IL_05ed;
				case 11:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 24;
						break;
					}
					goto IL_01d7;
				case 27:
					value.returnMode = returnStatusMode;
					goto IL_072b;
				case 31:
					num = ((b <= b2) ? 45 : 59);
					break;
				case 35:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 20;
						break;
					}
					goto IL_07f8;
				case 2:
					if ((1) <= b)
					{
						num = 19;
						break;
					}
					goto IL_04cb;
				case 46:
					if (3 <= b)
					{
						num = 44;
						break;
					}
					goto IL_06a9;
				case 30:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 14;
						break;
					}
					goto IL_07f8;
				case 56:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 61;
						break;
					}
					goto IL_07f8;
				case 9:
					value.monitorMode = monitorMode;
					goto IL_0985;
				case 3:
					value._action = actionTask;
					return;
				case 7:
					value._ID = iD;
					goto IL_05ed;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ActionTask?*)((UIntPtr)(&actionTask)));
					if (b != 8)
					{
					}
					goto IL_07f8;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode*)((UIntPtr)(&monitorMode)));
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_07f8;
				case 39:
					if (5 <= b)
					{
						num = 43;
						break;
					}
					goto IL_056e;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode*)((UIntPtr)(&monitorMode)));
					if (b != 6)
					{
						num = 18;
						break;
					}
					goto IL_07f8;
				case 5:
					value._name = text2;
					goto IL_0123;
				case 52:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode, Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode>(out *(int*)((UIntPtr)(&iD)), out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode*)((UIntPtr)(&monitorMode)), out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode*)((UIntPtr)(&returnStatusMode)));
					actionTask = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<ActionTask>();
					goto IL_096f;
				case 23:
					if (2 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0123;
				case 51:
					value._action = actionTask;
					return;
				case 1:
					if (2 <= b)
					{
						num = 54;
						break;
					}
					goto IL_05ba;
				case 17:
					value = null;
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = (MemoryPackSerializer.release ? 8 : 8);
						num = 22;
					}
					else
					{
						num = 17;
					}
					break;
				case 54:
					value._name = text2;
					goto IL_05ba;
				case 61:
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 8;
						break;
					}
					goto IL_07f8;
				case 28:
					if (8 <= b)
					{
						num = 51;
						break;
					}
					return;
				case 50:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					monitorMode = (MonitorMode)(0);
					returnStatusMode = (ReturnStatusMode)(0);
					actionTask = null;
					goto IL_05e2;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode*)((UIntPtr)(&returnStatusMode)));
					if (b != 7)
					{
						num = 21;
						break;
					}
					goto IL_07f8;
				case 19:
					value._UID = uID;
					goto IL_04cb;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 4;
						break;
					}
					goto IL_07f8;
				case 8:
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 35;
						break;
					}
					goto IL_07f8;
				case 45:
					num = ((value == null) ? 50 : 32);
					break;
				case 41:
					if (6 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0985;
				case 38:
					if (4 <= b)
					{
						num = 49;
						break;
					}
					goto IL_03cf;
				case 58:
					value = new Monitor();
					num = ((!MemoryPackSerializer.release) ? 25 : 2);
					break;
				case 60:
					if (6 <= b)
					{
						num = 48;
						break;
					}
					goto IL_09d4;
				case 25:
					if ((1) <= b)
					{
						num = 10;
						break;
					}
					goto IL_0562;
				case 59:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(Monitor)), ((b2)), ((b)));
					return;
				case 10:
					value._UID = uID;
					goto IL_0562;
				case 34:
					if (8 <= b)
					{
						num = 3;
						break;
					}
					return;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ActionTask?*)((UIntPtr)(&actionTask)));
					_ = 8;
					goto IL_07f8;
				case 33:
					if (value != null)
					{
						goto IL_0786;
					}
					goto IL_096f;
				case 40:
					value.returnMode = returnStatusMode;
					goto IL_0278;
				case 14:
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 26;
						break;
					}
					goto IL_07f8;
				case 55:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value.monitorMode = monitorMode;
					value.returnMode = returnStatusMode;
					value._action = actionTask;
					return;
				case 13:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					monitorMode = value.monitorMode;
					returnStatusMode = value.returnMode;
					actionTask = value._action;
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.MonitorMode*)((UIntPtr)(&monitorMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode*)((UIntPtr)(&returnStatusMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(ActionTask?*)((UIntPtr)(&actionTask)));
					goto IL_0786;
				case 32:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					monitorMode = value.monitorMode;
					returnStatusMode = value.returnMode;
					actionTask = value._action;
					goto IL_05e2;
				case 16:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode>(out *(Game.Base.UniScript.NodeCanvas.BehaviourTrees.Monitor.ReturnStatusMode*)((UIntPtr)(&returnStatusMode)));
					if (b != 7)
					{
						num = 6;
						break;
					}
					goto IL_07f8;
				case 49:
					value._tag = text;
					goto IL_03cf;
				case 15:
					uID = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 53;
						break;
					}
					goto IL_07f8;
				case 47:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_0278;
				case 48:
					{
						value.monitorMode = monitorMode;
						goto IL_09d4;
					}
					IL_0985:
					num = 47;
					break;
					IL_0278:
					num = 34;
					break;
					IL_0786:
					num = 55;
					break;
					IL_0562:
					num = 23;
					break;
					IL_09d4:
					num = 29;
					break;
					IL_07ec:
					num = 38;
					break;
					IL_03cf:
					num = 39;
					break;
					IL_04cb:
					num = 1;
					break;
					IL_01d7:
					num = 12;
					break;
					IL_05e2:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 56 : 15);
						break;
					}
					goto IL_07f8;
					IL_07f8:
					num = 33;
					break;
					IL_06a9:
					num = 11;
					break;
					IL_056e:
					num = 41;
					break;
					IL_05ed:
					num = 60;
					break;
					IL_05ba:
					num = 46;
					break;
					IL_096f:
					num = 58;
					break;
					IL_0123:
					num = 57;
					break;
					IL_072b:
					num = 28;
					break;
				}
			}
		}
	}
}
