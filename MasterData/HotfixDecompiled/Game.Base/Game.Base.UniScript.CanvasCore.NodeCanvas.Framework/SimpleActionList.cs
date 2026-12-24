namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[DoNotList]
	[MemoryPackable(GenerateType.Object)]
	public class SimpleActionList : SimpleTask, IMemoryPackable<SimpleActionList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class SimpleActionListFormatter : MemoryPackFormatter<SimpleActionList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SimpleActionList value)
			{
				SimpleActionList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref SimpleActionList value)
			{
				SimpleActionList.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(SimpleActionList?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("executionMode")]
		[MemoryPackOrder(0)]
		public ActionList.ActionsExecutionMode executionMode;

		[fsSerializeAs("actions")]
		[MemoryPackOrder(1)]
		public List<SimpleTask> actions = new List<SimpleTask>();

		protected override string info
		{
			get
			{
				int num = 2;
				int num2 = default;
				object obj15 = default;
				object obj14 = default;
				string text = default;
				object obj11 = default;
				object obj10 = default;
				object obj9 = default;
				object obj8 = default;
				object obj3 = default;
				object obj5 = default;
				object obj7 = default;
				object obj = default;
				SimpleTask simpleTask = default;
				object obj13 = default;
				while (true)
				{
					string text4;
					object obj2;
					object obj4;
					object obj6;
					string text2;
					object obj12;
					string text3;
					switch (num)
					{
					case 11:
						num2 += 1;
						goto IL_00e3;
					case 14:
						text4 = ZString.Format((string)(obj15), (string)(obj14));
						goto IL_0222;
					case 15:
						text = (string)obj11 + ZString.Concat((string)(obj10), (string)(obj9), (string)(obj8));
						goto IL_01b5;
					case 4:
						if (actions.Count <= (1))
						{
							text4 = string.Empty;
							goto IL_0222;
						}
						num = 9;
						break;
					case 8:
						obj2 = obj3;
						obj4 = obj5;
						obj6 = obj7;
						text2 = "\n";
						goto IL_0251;
					case 5:
						text = (string)obj;
						num2 = 0;
						goto IL_00e3;
					case 0:
					{
						string text5 = text;
						string text6 = ((Task)(simpleTask)).summaryInfo;
						if (num2 != actions.Count - (1))
						{
							obj7 = text6;
							obj5 = "▪";
							obj3 = text5;
							num = 8;
						}
						else
						{
							obj7 = text6;
							obj5 = "▪";
							obj3 = text5;
							num = 6;
						}
						break;
					}
					case 12:
						if (((Task)(simpleTask)).isUserEnabled)
						{
							num = 0;
							break;
						}
						goto IL_01b5;
					case 9:
						if (executionMode != ActionList.ActionsExecutionMode.ActionsRunInSequence)
						{
							obj13 = "<b>({0})</b>\n";
							num = 13;
						}
						else
						{
							obj13 = "<b>({0})</b>\n";
							num = 10;
						}
						break;
					default:
						if (actions != null)
						{
							num = 7;
							break;
						}
						goto IL_01af;
					case 13:
						obj12 = obj13;
						text3 = "In Parallel";
						goto IL_0213;
					case 6:
						obj2 = obj3;
						obj4 = obj5;
						obj6 = obj7;
						text2 = "";
						goto IL_0251;
					case 7:
						if (actions.Count != 0)
						{
							num = 4;
							break;
						}
						goto IL_01af;
					case 10:
						obj12 = obj13;
						text3 = "In Sequence";
						goto IL_0213;
					case 1:
						if (num2 < actions.Count)
						{
							num = 3;
							break;
						}
						return text;
					case 3:
						{
							simpleTask = actions[num2];
							if (simpleTask != null)
							{
								num = 12;
								break;
							}
							goto IL_01b5;
						}
						IL_0251:
						obj8 = text2;
						obj9 = obj6;
						obj10 = obj4;
						obj11 = obj2;
						num = 15;
						break;
						IL_0213:
						obj14 = text3;
						obj15 = obj12;
						num = 14;
						break;
						IL_01af:
						return "No Actions";
						IL_00e3:
						num = 1;
						break;
						IL_01b5:
						num = 11;
						break;
						IL_0222:
						obj = text4;
						num = 5;
						break;
					}
				}
			}
		}

		protected override void OnExecute()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				SimpleTask.ExecuteList((List<SimpleTask>)(actions), (IUniAgent)(((Task)(this)).agent), (Node)(((Task)(this)).parent as Node));
				return;
			}
			TraceRt.E0((ExprUtility.Add((1237703955), (-1082555971))));
			goto IL_0041;
		}

		protected override void OnExecuteInEditor()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_009f;
			IL_009f:
			num = 1;
			goto IL_000b;
			IL_000b:
			SimpleTask simpleTask = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					simpleTask = actions[num2];
					if (simpleTask != null)
					{
						num = 5;
						continue;
					}
					goto IL_0094;
				case 3:
					((SimpleTask)(simpleTask)).ExecuteInEditor();
					goto IL_0094;
				case 7:
					if (num2 < actions.Count)
					{
						num = 2;
						continue;
					}
					return;
				case 1:
					if (actions == null)
					{
						return;
					}
					num = 0;
					continue;
				case 5:
					if (((Task)(simpleTask)).isUserEnabled)
					{
						num = 3;
						continue;
					}
					goto IL_0094;
				case 6:
					num2 += 1;
					goto IL_0062;
				case 0:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0062;
					}
					IL_0062:
					num = 7;
					continue;
					IL_0094:
					num = 6;
					continue;
				}
				break;
			}
			TraceRt.E0((1079643913 ^ 0x46B388FF));
			goto IL_009f;
		}

		public override void OnDrawGizmosSelected()
		{
			int num2 = default;
						goto __obf_state_243_default;
			__obf_state_243_5:
				num2 += 1;
				goto IL_00ab;
			__obf_state_243_4:
				if (actions[num2] != null)
				{
					goto __obf_state_243_1;
				}
				goto IL_0075;
			__obf_state_243_default:
				if (actions == null)
				{
					return;
				}
				goto __obf_state_243_2;
			__obf_state_243_2:
				num2 = 0;
				goto IL_00ab;
			__obf_state_243_3:
				((Task)(actions[num2])).OnDrawGizmosSelected();
				goto IL_0075;
			__obf_state_243_1:
				if (((Task)(actions[num2])).isUserEnabled)
				{
					goto __obf_state_243_3;
				}
				goto IL_0075;
			__obf_state_243_0:
				{
					if (num2 < actions.Count)
					{
						goto __obf_state_243_4;
					}
					return;
				}
			IL_00ab:
				goto __obf_state_243_0;
			IL_0075:
				goto __obf_state_243_5;


		}

		public void AddAction(SimpleTask action)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_004b;
			IL_004b:
			num = 0;
			goto IL_0008;
			IL_0008:
			SimpleActionList simpleActionList = default;
			List<SimpleTask> list = default;
			SimpleTask simpleTask = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					simpleActionList = action as SimpleActionList;
					if (simpleActionList != null)
					{
						goto IL_005c;
					}
					num = 1;
					while (true)
					{
						List<SimpleTask> list2;
						SimpleTask simpleTask2;
						switch (num)
						{
						case 0:
							list2 = list;
							simpleTask2 = simpleTask;
							TraceRt.WS((ExprUtility.Xor((239064205), (334851159))));
							goto IL_014d;
						default:
							list2 = actions;
							simpleTask2 = action;
							if (TraceRt.On)
							{
								simpleTask = simpleTask2;
								list = list2;
								num = 0;
								break;
							}
							goto IL_014d;
						case 2:
							{
								list.Add(simpleTask);
								((Task)(action)).SetOwnerSystem((ITaskSystem)(((Task)(this)).ownerSystem));
								return;
							}
							IL_014d:
							simpleTask = simpleTask2;
							list = list2;
							num = 2;
							break;
						}
					}
				case 2:
				{
					List<SimpleTask>.Enumerator enumerator = simpleActionList.actions.GetEnumerator();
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
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							SimpleTask current = enumerator.Current;
							((SimpleActionList)(this)).AddAction((SimpleTask)(current));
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
				IL_005c:
				num = 2;
			}
			TraceRt.E0((337767491));
			goto IL_004b;
		}

		public override string GetWarningOrError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00de;
			IL_00de:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = 0;
					goto IL_0061;
				case 1:
					if (actions != null)
					{
						num = 3;
						continue;
					}
					return null;
				case 4:
					if (num2 < actions.Count)
					{
						num = 2;
						continue;
					}
					return null;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				case 2:
					{
						string text = ((Task)(actions[num2])).GetWarningOrError();
						if (text != null)
						{
							return text;
						}
						num = 5;
						continue;
					}
					IL_0061:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((97260522));
			goto IL_00de;
		}

		static SimpleActionList()
		{
			SimpleActionList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_244_default;
			__obf_state_244_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SimpleActionList[]>)(new ArrayFormatter<SimpleActionList>()));
				goto IL_00fa;
			__obf_state_244_5:
				if (!MemoryPackFormatterProvider.IsRegistered<SimpleActionList[]>())
				{
					goto __obf_state_244_7;
				}
				goto IL_00fa;
			__obf_state_244_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<SimpleActionList>)(new SimpleActionListFormatter()));
				goto IL_00d3;
			__obf_state_244_2:
				if (!MemoryPackFormatterProvider.IsRegistered<ActionList.ActionsExecutionMode>())
				{
					goto __obf_state_244_1;
				}
				goto IL_00ba;
			__obf_state_244_6:
				if (!MemoryPackFormatterProvider.IsRegistered<List<SimpleTask>>())
				{
					goto __obf_state_244_3;
				}
				return;
			__obf_state_244_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ActionList.ActionsExecutionMode>)(new UnmanagedFormatter<ActionList.ActionsExecutionMode>()));
				goto IL_00ba;
			__obf_state_244_default:
				if (!MemoryPackFormatterProvider.IsRegistered<SimpleActionList>())
				{
					goto __obf_state_244_4;
				}
				goto IL_00d3;
			__obf_state_244_3:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<SimpleTask>>)(new ListFormatter<SimpleTask>()));
					return;
				}
			IL_00fa:
				goto __obf_state_244_2;
			IL_00ba:
				goto __obf_state_244_6;
			IL_00d3:
				goto __obf_state_244_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref SimpleActionList? value) where TBufferWriter : class, IBufferWriter<byte>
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
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref SimpleActionList? value)
		{
			int num = 33;
			bool isUserDisabled = default;
			ActionList.ActionsExecutionMode actionsExecutionMode = default;
			List<SimpleTask> list = default;
			byte b = default;
			byte b2 = default;
			int num2 = default;
			SimpleActionList simpleActionList = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num = ((value != null) ? 17 : 29);
					break;
				case 17:
					isUserDisabled = value._isUserDisabled;
					actionsExecutionMode = value.executionMode;
					list = value.actions;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionList.ActionsExecutionMode>(out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<SimpleTask>?*)((UIntPtr)(&list)));
					goto IL_0236;
				case 34:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionList.ActionsExecutionMode>(out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_03c2;
				case 19:
					if (2 <= b)
					{
						num = 14;
						break;
					}
					goto IL_0192;
				case 28:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<SimpleTask>?*)((UIntPtr)(&list)));
					if (b != 3)
					{
					}
					goto IL_03c2;
				case 9:
					num = ((b <= b2) ? 25 : 1);
					break;
				case 24:
					value._isUserDisabled = isUserDisabled;
					goto IL_04a1;
				case 32:
					if (2 <= b)
					{
						num = 27;
						break;
					}
					goto IL_022a;
				case 31:
					if (3 <= b)
					{
						num = 4;
						break;
					}
					goto IL_00e2;
				case 18:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<SimpleTask>?*)((UIntPtr)(&list)));
					_ = 3;
					goto IL_03c2;
				case 12:
					value.actions = list;
					goto IL_00e2;
				case 5:
					value._isUserDisabled = isUserDisabled;
					goto IL_0489;
				case 23:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_00e2;
				case 14:
					value.executionMode = actionsExecutionMode;
					goto IL_0192;
				case 16:
					value = new SimpleActionList();
					num = (MemoryPackSerializer.release ? 22 : 21);
					break;
				case 3:
					value = null;
					goto IL_00e2;
				case 1:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(SimpleActionList)), ((b2)), ((b)));
					goto IL_00e2;
				case 22:
					if ((1) <= b)
					{
						num = 24;
						break;
					}
					goto IL_04a1;
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 34;
						break;
					}
					goto IL_03c2;
				case 6:
					isUserDisabled = value._isUserDisabled;
					actionsExecutionMode = value.executionMode;
					list = value.actions;
					goto IL_0207;
				case 8:
					return;
				case 0:
					b2 = (byte)num2;
					num = ((b != b2) ? 9 : 7);
					break;
				case 27:
					value.executionMode = actionsExecutionMode;
					goto IL_022a;
				case 21:
					if ((1) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0489;
				case 2:
				{
					SimpleActionList? obj = value;
					if (obj == null)
					{
						simpleActionList = obj;
						num = 8;
					}
					else
					{
						simpleActionList = obj;
						num = 10;
					}
					break;
				}
				case 13:
					if (value == null)
					{
						goto IL_01c8;
					}
					goto IL_0236;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num2 = ((!MemoryPackSerializer.release) ? 3 : 3);
						num = 0;
					}
					else
					{
						num = 3;
					}
					break;
				case 25:
					num = ((value != null) ? 6 : 26);
					break;
				case 4:
					value.actions = list;
					goto IL_00e2;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ActionList.ActionsExecutionMode>(out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					if (b != 2)
					{
						num = 18;
						break;
					}
					goto IL_03c2;
				case 11:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 15;
						break;
					}
					goto IL_03c2;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, ActionList.ActionsExecutionMode>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(ActionList.ActionsExecutionMode*)((UIntPtr)(&actionsExecutionMode)));
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<SimpleTask>>();
					goto IL_01c8;
				case 26:
					isUserDisabled = (byte)(0) != 0;
					actionsExecutionMode = (ActionList.ActionsExecutionMode)ExprUtility.Multiply((-1691519837), (0));
					list = null;
					goto IL_0207;
				case 20:
					value._isUserDisabled = isUserDisabled;
					value.executionMode = actionsExecutionMode;
					value.actions = list;
					goto IL_00e2;
				case 10:
					{
						((Task)(simpleActionList)).OnAfterDeserialize();
						return;
					}
					IL_0192:
					num = 31;
					break;
					IL_0489:
					num = 19;
					break;
					IL_01c8:
					num = 16;
					break;
					IL_00e2:
					num = 2;
					break;
					IL_022a:
					num = 23;
					break;
					IL_0207:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 11 : 30);
						break;
					}
					goto IL_03c2;
					IL_04a1:
					num = 32;
					break;
					IL_03c2:
					num = 13;
					break;
					IL_0236:
					num = 20;
					break;
				}
			}
		}
	}
}
