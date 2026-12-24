namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[DoNotList]
	[MemoryPackable(GenerateType.Object)]
	public class ActionList : ActionTask, IMemoryPackable<ActionList>, IMemoryPackFormatterRegister
	{
		public enum ActionsExecutionMode
		{
			ActionsRunInSequence,
			ActionsRunInParallel
		}

		[Preserve]
		private sealed class ActionListFormatter : MemoryPackFormatter<ActionList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActionList value)
			{
				ActionList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ActionList value)
			{
				ActionList.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ActionList?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("executionMode")]
		[MemoryPackOrder(0)]
		public ActionsExecutionMode executionMode;

		[fsSerializeAs("actions")]
		[MemoryPackOrder(1)]
		public List<ActionTask> actions = new List<ActionTask>();

		private int currentActionIndex;

		private bool[] finishedIndeces;

		protected override string info
		{
			get
			{
				int num = 10;
				object obj = default;
				object obj2 = default;
				ActionTask actionTask = default;
				int num2 = default;
				string text5 = default;
				object obj4 = default;
				object obj8 = default;
				object obj7 = default;
				object obj6 = default;
				object obj9 = default;
				object obj10 = default;
				object obj11 = default;
				object obj12 = default;
				object obj16 = default;
				object obj5 = default;
				while (true)
				{
					string text;
					string text8;
					object obj3;
					string text2;
					object obj13;
					object obj14;
					object obj15;
					string text7;
					switch (num)
					{
					case 8:
						text = ZString.Format((string)(obj), (string)(obj2));
						goto IL_0286;
					case 7:
						if (!((ActionTask)(actionTask)).isPaused)
						{
							num = 3;
							break;
						}
						text8 = "<b>||</b> ";
						goto IL_0294;
					case 0:
						if (num2 < actions.Count)
						{
							num = 9;
							break;
						}
						return text5;
					case 16:
						obj3 = obj4;
						text2 = "In Parallel";
						goto IL_0276;
					case 6:
						obj13 = obj8;
						obj14 = obj7;
						obj15 = obj6;
						text7 = "";
						goto IL_02c6;
					case 4:
						text5 = (string)obj9 + ZString.Concat((string)(obj10), (string)(obj11), (string)(obj12));
						goto IL_0127;
					default:
						if (actions.Count != 0)
						{
							num = 2;
							break;
						}
						return "No Actions";
					case 13:
						if (((Task)(actionTask)).isUserEnabled)
						{
							num = 7;
							break;
						}
						goto IL_0127;
					case 12:
						if (executionMode != ActionsExecutionMode.ActionsRunInSequence)
						{
							obj4 = "<b>({0})</b>\n";
							num = 16;
						}
						else
						{
							obj4 = "<b>({0})</b>\n";
							num = 1;
						}
						break;
					case 14:
						text5 = (string)obj16;
						num2 = 0;
						goto IL_0221;
					case 3:
						text8 = ((!((ActionTask)(actionTask)).isRunning) ? "▪" : "► ");
						goto IL_0294;
					case 5:
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0221;
					case 11:
						obj13 = obj8;
						obj14 = obj7;
						obj15 = obj6;
						text7 = "\n";
						goto IL_02c6;
					case 2:
						if (actions.Count <= (1))
						{
							text = string.Empty;
							goto IL_0286;
						}
						num = 12;
						break;
					case 15:
					{
						string text3 = (string)obj5;
						string text4 = text5;
						string text6 = ((Task)(actionTask)).summaryInfo;
						if (num2 != actions.Count - (1))
						{
							obj6 = text6;
							obj7 = text3;
							obj8 = text4;
							num = 11;
						}
						else
						{
							obj6 = text6;
							obj7 = text3;
							obj8 = text4;
							num = 6;
						}
						break;
					}
					case 1:
						obj3 = obj4;
						text2 = "In Sequence";
						goto IL_0276;
					case 9:
						{
							actionTask = actions[num2];
							if (actionTask != null)
							{
								num = 13;
								break;
							}
							goto IL_0127;
						}
						IL_0127:
						num = 5;
						break;
						IL_02c6:
						obj12 = text7;
						obj11 = obj15;
						obj10 = obj14;
						obj9 = obj13;
						num = 4;
						break;
						IL_0276:
						obj2 = text2;
						obj = obj3;
						num = 8;
						break;
						IL_0221:
						num = 0;
						break;
						IL_0286:
						obj16 = text;
						num = 14;
						break;
						IL_0294:
						obj5 = text8;
						num = 15;
						break;
					}
				}
			}
		}

		protected override string OnInit()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_007d;
			IL_007d:
			num = 2;
			goto IL_0008;
			IL_0008:
			ActionList actionList = default;
			bool[] array = default;
			while (true)
			{
				ActionList actionList2;
				bool[] array2;
				switch (num)
				{
				case 3:
					actionList2 = actionList;
					array2 = array;
					TraceRt.WO((array2), (0x3304F5A3 ^ 675353251));
					goto IL_0092;
				case 2:
					actionList2 = this;
					array2 = new bool[actions.Count];
					if (TraceRt.On)
					{
						array = array2;
						actionList = actionList2;
						num = 3;
						continue;
					}
					goto IL_0092;
				case 0:
					{
						actionList.finishedIndeces = array;
						return null;
					}
					IL_0092:
					array = array2;
					actionList = actionList2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((221341210));
			goto IL_007d;
		}

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 4;
			goto IL_0008;
			IL_0008:
			ActionList actionList2 = default;
			int num4 = default;
			int num2 = default;
			while (true)
			{
				ActionList actionList;
				int num3;
				switch (num)
				{
				case 2:
					actionList = actionList2;
					num3 = TraceRt.WI((num4), (490993034));
					goto IL_0116;
				case 4:
					actionList = this;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						actionList2 = actionList;
						num = 2;
						continue;
					}
					goto IL_0116;
				case 1:
					actionList2.currentActionIndex = num4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0049;
				case 3:
					if (num2 >= actions.Count)
					{
						return;
					}
					num = 0;
					continue;
				case 0:
					{
						finishedIndeces[num2] = (byte)(0) != 0;
						num2 = ExprUtility.Add((num2), (1));
						goto IL_0049;
					}
					IL_0049:
					num = 3;
					continue;
					IL_0116:
					num4 = num3;
					actionList2 = actionList;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((216186342));
			goto IL_0041;
		}

		protected override void OnUpdate()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000c;
			}
			goto IL_0322;
			IL_0322:
			num = 13;
			goto IL_000c;
			IL_000c:
			Status status2 = default;
			int num2 = default;
			ActionList actionList = default;
			int num3 = default;
			bool flag = default;
			int num6 = default;
			ActionsExecutionMode actionsExecutionMode = default;
			int num4 = default;
			Status status = default;
			while (true)
			{
				ActionList actionList2;
				int num5;
				switch (num)
				{
				case 26:
					status2 = ((ActionTask)(actions[num2])).Execute((IUniAgent)(((Task)(this)).agent), (IBlackboard)(((Task)(this)).blackboard));
					num = ((status2 == Status.Failure) ? 20 : 9);
					continue;
				case 10:
					finishedIndeces[num2] = (byte)(1) != 0;
					goto IL_03fe;
				case 4:
					((ActionTask)(this)).EndAction((((byte)(1))) != 0);
					return;
				case 9:
					if (status2 == (Status)(1))
					{
						num = 6;
						continue;
					}
					goto IL_03fe;
				case 8:
					actionList2 = actionList;
					num5 = TraceRt.WI((num3), (138334718));
					goto IL_04e2;
				case 17:
					num = ((num2 < actions.Count) ? 28 : 5);
					continue;
				case 14:
					flag &= finishedIndeces[num6];
					num6 += 1;
					goto IL_01ba;
				case 19:
					actionsExecutionMode = executionMode;
					num = ((actionsExecutionMode == ActionsExecutionMode.ActionsRunInSequence) ? 12 : 21);
					continue;
				case 29:
					num = ((num4 >= actions.Count) ? 4 : 16);
					continue;
				case 2:
					actionList.currentActionIndex = num3;
					return;
				case 1:
					((ActionTask)(this)).EndAction();
					return;
				case 3:
					status = ((ActionTask)(actions[num4])).Execute((IUniAgent)(((Task)(this)).agent), (IBlackboard)(((Task)(this)).blackboard));
					num = ((status != Status.Failure) ? 11 : 25);
					continue;
				case 7:
					num2 += 1;
					goto IL_01e7;
				case 15:
					if (num6 >= actions.Count)
					{
						if (!flag)
						{
							return;
						}
						num = 22;
					}
					else
					{
						num = 14;
					}
					continue;
				case 23:
					actionList2 = this;
					num5 = num4;
					if (TraceRt.On)
					{
						num3 = num5;
						actionList = actionList2;
						num = 8;
						continue;
					}
					goto IL_04e2;
				case 16:
					if (((Task)(actions[num4])).isUserEnabled)
					{
						num = 3;
						continue;
					}
					goto IL_02d5;
				case 12:
					num4 = currentActionIndex;
					goto IL_045b;
				case 18:
					num4 += 1;
					goto IL_045b;
				case 13:
					num = ((actions.Count == 0) ? 1 : 19);
					continue;
				case 24:
					num2 = 0;
					goto IL_01e7;
				case 28:
					if (!finishedIndeces[num2])
					{
						num = 27;
						continue;
					}
					goto IL_03fe;
				case 5:
					flag = (byte)(1) != 0;
					num6 = 0;
					goto IL_01ba;
				case 6:
					finishedIndeces[num2] = (byte)(1) != 0;
					goto IL_03fe;
				case 11:
					if (status == (Status)2)
					{
						num = 23;
						continue;
					}
					goto IL_02d5;
				case 25:
					((ActionTask)(this)).EndAction((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 27:
					num = ((!((Task)(actions[num2])).isUserEnabled) ? 10 : 26);
					continue;
				case 20:
					((ActionTask)(this)).EndAction((((byte)(0))) != 0);
					return;
				case 21:
					if (actionsExecutionMode == (ActionsExecutionMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 24;
						continue;
					}
					return;
				case 22:
					{
						((ActionTask)(this)).EndAction((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
						return;
					}
					IL_04e2:
					num3 = num5;
					actionList = actionList2;
					num = 2;
					continue;
					IL_045b:
					num = 29;
					continue;
					IL_02d5:
					num = 18;
					continue;
					IL_01ba:
					num = 15;
					continue;
					IL_01e7:
					num = 17;
					continue;
					IL_03fe:
					num = 7;
					continue;
				}
				break;
			}
			TraceRt.E0((483687072));
			goto IL_0322;
		}

		protected override void OnStop()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0080;
			IL_0080:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < actions.Count)
					{
						num = 4;
						continue;
					}
					return;
				case 1:
					num2 += 1;
					goto IL_0078;
				case 3:
					num2 = 0;
					goto IL_0078;
				case 5:
					((ActionTask)(actions[num2])).EndAction((null));
					goto IL_0088;
				case 4:
					{
						if (((Task)(actions[num2])).isUserEnabled)
						{
							num = 5;
							continue;
						}
						goto IL_0088;
					}
					IL_0088:
					num = 1;
					continue;
					IL_0078:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((155821622 ^ 0x15E35CDB));
			goto IL_0080;
		}

		protected override void OnPause()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0077;
			IL_0077:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f2;
				case 2:
					if (((Task)(actions[num2])).isUserEnabled)
					{
						num = 5;
						continue;
					}
					goto IL_007f;
				case 4:
					if (num2 >= actions.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 3:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00f2;
				case 5:
					{
						((ActionTask)(actions[num2])).Pause();
						goto IL_007f;
					}
					IL_00f2:
					num = 4;
					continue;
					IL_007f:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((0x2F8C3570 ^ 949546471));
			goto IL_0077;
		}

		public override void OnDrawGizmosSelected()
		{
			int num2 = default;
						goto __obf_state_231_default;
			__obf_state_231_3:
				num2 += 1;
				goto IL_0022;
			__obf_state_231_4:
				if (((Task)(actions[num2])).isUserEnabled)
				{
					goto __obf_state_231_0;
				}
				goto IL_002a;
			__obf_state_231_0:
				((Task)(actions[num2])).OnDrawGizmosSelected();
				goto IL_002a;
			__obf_state_231_1:
				if (num2 >= actions.Count)
				{
					return;
				}
				goto __obf_state_231_4;
			__obf_state_231_default:
				{
					num2 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_231_1;
			IL_002a:
				goto __obf_state_231_3;


		}

		public void AddAction(ActionTask action)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004c;
			IL_004c:
			num = 0;
			goto IL_0008;
			IL_0008:
			List<ActionTask> list = default;
			ActionTask actionTask = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (action is ActionList)
					{
						goto IL_0054;
					}
					num = 1;
					while (true)
					{
						List<ActionTask> list2;
						ActionTask actionTask2;
						switch (num)
						{
						case 2:
							list2 = list;
							actionTask2 = actionTask;
							TraceRt.WS((18659811));
							goto IL_0136;
						default:
							list2 = actions;
							actionTask2 = action;
							if (TraceRt.On)
							{
								actionTask = actionTask2;
								list = list2;
								num = 2;
								break;
							}
							goto IL_0136;
						case 0:
							{
								list.Add(actionTask);
								((Task)(action)).SetOwnerSystem((ITaskSystem)(((Task)(this)).ownerSystem));
								return;
							}
							IL_0136:
							actionTask = actionTask2;
							list = list2;
							num = 0;
							break;
						}
					}
				case 2:
				{
					List<ActionTask>.Enumerator enumerator = (action as ActionList).actions.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							ActionTask current = enumerator.Current;
							((ActionList)(this)).AddAction((ActionTask)(current));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
				break;
				IL_0054:
				num = 2;
			}
			TraceRt.E0((461755117));
			goto IL_004c;
		}

		public override string GetWarningOrError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0024;
			IL_0024:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					string text = ((Task)(actions[num2])).GetWarningOrError();
					if (text == null)
					{
						num = 1;
						continue;
					}
					return text;
				}
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b3;
				case 0:
					num2 = 0;
					goto IL_00b3;
				case 4:
					{
						if (num2 < actions.Count)
						{
							num = 2;
							continue;
						}
						return null;
					}
					IL_00b3:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((293093572));
			goto IL_0024;
		}

		static ActionList()
		{
			ActionList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_232_default;
			__obf_state_232_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionList[]>)(new ArrayFormatter<ActionList>()));
				goto IL_007a;
			__obf_state_232_6:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionList[]>())
				{
					goto __obf_state_232_2;
				}
				goto IL_007a;
			__obf_state_232_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionList>())
				{
					goto __obf_state_232_3;
				}
				goto IL_00bd;
			__obf_state_232_1:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ActionTask>>())
				{
					goto __obf_state_232_4;
				}
				return;
			__obf_state_232_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ActionTask>>)(new ListFormatter<ActionTask>()));
				return;
			__obf_state_232_0:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionList.ActionsExecutionMode>())
				{
					goto __obf_state_232_7;
				}
				goto IL_0093;
			__obf_state_232_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionList>)(new ActionListFormatter()));
				goto IL_00bd;
			__obf_state_232_7:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionList.ActionsExecutionMode>)(new UnmanagedFormatter<ActionsExecutionMode>()));
					goto IL_0093;
				}
			IL_0093:
				goto __obf_state_232_1;
			IL_007a:
				goto __obf_state_232_0;
			IL_00bd:
				goto __obf_state_232_6;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ActionList? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 3 : 3);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.executionMode);
			writer.WriteValue(in value.actions);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ActionList? value)
		{
			int num = 34;
			bool isUserDisabled = default;
			ActionsExecutionMode actionsExecutionMode = default;
			List<ActionTask> list = default;
			byte b2 = default;
			byte b = default;
			ActionList actionList = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 21:
					value._isUserDisabled = isUserDisabled;
					value.executionMode = actionsExecutionMode;
					value.actions = list;
					goto IL_03cc;
				case 33:
					if ((1) <= b2)
					{
						num = 11;
						break;
					}
					goto IL_0271;
				case 16:
					num = ((value == null) ? 26 : 4);
					break;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 7;
						break;
					}
					goto IL_02c8;
				case 14:
					value.actions = list;
					goto IL_03cc;
				case 5:
					if (2 <= b2)
					{
						num = 15;
						break;
					}
					goto IL_03a9;
				case 23:
					if (value == null)
					{
						goto IL_019b;
					}
					goto IL_01de;
				case 7:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionList.ActionsExecutionMode>(out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					if (b2 != 2)
					{
						num = 25;
						break;
					}
					goto IL_02c8;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ActionList)), ((b)), ((b2)));
					goto IL_03cc;
				case 6:
					num = ((b2 <= b) ? 16 : 8);
					break;
				case 31:
					return;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionTask>?*)((UIntPtr)(&list)));
					if (b2 != 3)
					{
					}
					goto IL_02c8;
				case 30:
				{
					ActionList? obj = value;
					if (obj == null)
					{
						actionList = obj;
						num = 31;
					}
					else
					{
						actionList = obj;
						num = 12;
					}
					break;
				}
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, ActionList.ActionsExecutionMode>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<ActionTask>>();
					goto IL_019b;
				case 22:
					if ((1) <= b2)
					{
						num = 28;
						break;
					}
					goto IL_031b;
				case 13:
					value = null;
					goto IL_03cc;
				case 24:
					value.executionMode = actionsExecutionMode;
					goto IL_02a5;
				case 17:
					if (3 <= b2)
					{
						num = 10;
						break;
					}
					goto IL_03cc;
				case 25:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionTask>?*)((UIntPtr)(&list)));
					_ = 3;
					goto IL_02c8;
				case 15:
					value.executionMode = actionsExecutionMode;
					goto IL_03a9;
				case 28:
					value._isUserDisabled = isUserDisabled;
					goto IL_031b;
				case 20:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionList.ActionsExecutionMode>(out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					if (b2 != 2)
					{
						num = 18;
						break;
					}
					goto IL_02c8;
				case 10:
					value.actions = list;
					goto IL_03cc;
				case 26:
					isUserDisabled = (byte)(0) != 0;
					actionsExecutionMode = (ActionsExecutionMode)(0);
					list = null;
					goto IL_0223;
				case 11:
					value._isUserDisabled = isUserDisabled;
					goto IL_0271;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num2 = (MemoryPackSerializer.release ? 3 : 3);
						num = 9;
					}
					else
					{
						num = 13;
					}
					break;
				case 4:
					isUserDisabled = value._isUserDisabled;
					actionsExecutionMode = value.executionMode;
					list = value.actions;
					goto IL_0223;
				case 1:
					value = new ActionList();
					num = (MemoryPackSerializer.release ? 33 : 22);
					break;
				case 3:
					if (3 <= b2)
					{
						num = 14;
						break;
					}
					goto IL_03cc;
				case 32:
					num = ((value == null) ? 2 : 0);
					break;
				case 29:
					if (2 <= b2)
					{
						num = 24;
						break;
					}
					goto IL_02a5;
				case 19:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b2 != (1))
					{
						num = 20;
						break;
					}
					goto IL_02c8;
				case 0:
					isUserDisabled = value._isUserDisabled;
					actionsExecutionMode = value.executionMode;
					list = value.actions;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionList.ActionsExecutionMode>(out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ActionTask>?*)((UIntPtr)(&list)));
					goto IL_01de;
				case 9:
					b = (byte)num2;
					num = ((b2 == b) ? 32 : 6);
					break;
				case 12:
					{
						((Task)(actionList)).OnAfterDeserialize();
						return;
					}
					IL_031b:
					num = 5;
					break;
					IL_03cc:
					num = 30;
					break;
					IL_02c8:
					num = 23;
					break;
					IL_0271:
					num = 29;
					break;
					IL_01de:
					num = 21;
					break;
					IL_0223:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 19 : 27);
						break;
					}
					goto IL_02c8;
					IL_019b:
					num = 1;
					break;
					IL_03a9:
					num = 17;
					break;
					IL_02a5:
					num = 3;
					break;
				}
			}
		}
	}
}
