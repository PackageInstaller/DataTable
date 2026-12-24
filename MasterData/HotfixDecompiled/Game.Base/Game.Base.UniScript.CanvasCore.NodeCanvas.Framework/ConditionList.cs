namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[Serializable]
	[DoNotList]
	[MemoryPackable(GenerateType.Object)]
	public class ConditionList : ConditionTask, IMemoryPackable<ConditionList>, IMemoryPackFormatterRegister
	{
		public enum ConditionsCheckMode
		{
			AllTrueRequired,
			AnyTrueSuffice
		}

		[Preserve]
		private sealed class ConditionListFormatter : MemoryPackFormatter<ConditionList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionList value)
			{
				ConditionList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ConditionList value)
			{
				ConditionList.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(ConditionList?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("checkMode")]
		[MemoryPackOrder(0)]
		public ConditionsCheckMode checkMode;

		[fsSerializeAs("conditions")]
		[MemoryPackOrder(1)]
		public List<ConditionTask> conditions = new List<ConditionTask>();

		private bool allTrueRequired => checkMode == (ConditionsCheckMode)ExprUtility.Multiply((-1691519837), (0));

		protected override string info
		{
			get
			{
				int num = 4;
				object obj2 = default;
				object obj4 = default;
				object obj6 = default;
				string text6 = default;
				object obj15 = default;
				object obj14 = default;
				object obj13 = default;
				object obj12 = default;
				int num2 = default;
				object obj11 = default;
				object obj8 = default;
				object obj9 = default;
				object obj10 = default;
				while (true)
				{
					object obj;
					object obj3;
					object obj5;
					string text;
					string text3;
					object obj7;
					string text2;
					switch (num)
					{
					case 9:
						obj = obj2;
						obj3 = obj4;
						obj5 = obj6;
						text = "\n";
						goto IL_0252;
					default:
						if (conditions.Count == 0)
						{
							return "No Conditions";
						}
						num = 6;
						break;
					case 13:
						text6 = (string)obj15 + ZString.Concat((string)(obj14), (string)(obj13), (string)(obj12));
						goto IL_0192;
					case 2:
						if (conditions[num2] != null)
						{
							num = 0;
							break;
						}
						goto IL_0192;
					case 6:
						if (conditions.Count <= (1))
						{
							text3 = string.Empty;
							goto IL_0223;
						}
						num = 7;
						break;
					case 5:
						if (num2 < conditions.Count)
						{
							num = 2;
							break;
						}
						return text6;
					case 14:
						text6 = (string)obj11;
						num2 = 0;
						goto IL_008c;
					case 1:
						obj7 = obj8;
						text2 = "ALL True";
						goto IL_0214;
					case 0:
						if (((Task)(conditions[num2])).isUserEnabled)
						{
							num = 8;
							break;
						}
						goto IL_0192;
					case 8:
					{
						string text4 = "▪";
						string text5 = text6;
						string text7 = ((Task)(conditions[num2])).summaryInfo;
						if (num2 != conditions.Count - (1))
						{
							obj6 = text7;
							obj4 = text4;
							obj2 = text5;
							num = 9;
						}
						else
						{
							obj6 = text7;
							obj4 = text4;
							obj2 = text5;
							num = 12;
						}
						break;
					}
					case 7:
						if (!((ConditionList)(this)).allTrueRequired)
						{
							obj8 = "<b>(";
							num = 3;
						}
						else
						{
							obj8 = "<b>(";
							num = 1;
						}
						break;
					case 10:
						num2 += 1;
						goto IL_008c;
					case 11:
						text3 = ZString.Concat((string)(obj9), (string)(obj10), (string)(")</b>\n"));
						goto IL_0223;
					case 3:
						obj7 = obj8;
						text2 = "ANY True";
						goto IL_0214;
					case 12:
						{
							obj = obj2;
							obj3 = obj4;
							obj5 = obj6;
							text = "";
							goto IL_0252;
						}
						IL_0223:
						obj11 = text3;
						num = 14;
						break;
						IL_0252:
						obj12 = text;
						obj13 = obj5;
						obj14 = obj3;
						obj15 = obj;
						num = 13;
						break;
						IL_0214:
						obj10 = text2;
						obj9 = obj7;
						num = 11;
						break;
						IL_008c:
						num = 5;
						break;
						IL_0192:
						num = 10;
						break;
					}
				}
			}
		}

		protected override void OnEnable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_00b6;
			IL_00b6:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 < conditions.Count)
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					num2 = 0;
					goto IL_003c;
				case 0:
					{
						((ConditionTask)(conditions[num2])).Enable((IUniAgent)(((Task)(this)).agent), (IBlackboard)(((Task)(this)).blackboard));
						num2 += 1;
						goto IL_003c;
					}
					IL_003c:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((261095619));
			goto IL_00b6;
		}

		protected override void OnDisable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0036;
			IL_0036:
			num = 3;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= conditions.Count)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((ConditionTask)(conditions[num2])).Disable();
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0085;
				case 3:
					{
						num2 = 0;
						goto IL_0085;
					}
					IL_0085:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Xor((-3840847), (-321625201))));
			goto IL_0036;
		}

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_008d;
			IL_008d:
			num = 5;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 += 1;
					goto IL_01ed;
				case 3:
					num = ((num3 >= conditions.Count) ? 10 : 8);
					continue;
				case 6:
					num = ((!((ConditionList)(this)).allTrueRequired) ? 7 : 12);
					continue;
				case 12:
					num2 += 1;
					goto IL_01ed;
				case 7:
					return (byte)(1) != 0;
				case 4:
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0098;
				case 5:
					num2 = 0;
					num3 = 0;
					goto IL_0098;
				case 1:
					if (((ConditionList)(this)).allTrueRequired)
					{
						num = 11;
						continue;
					}
					goto IL_01ed;
				case 9:
					num = ((!((ConditionTask)(conditions[num3])).Check((IUniAgent)(((Task)(this)).agent), (IBlackboard)(((Task)(this)).blackboard))) ? 1 : 6);
					continue;
				case 8:
					num = (((Task)(conditions[num3])).isUserEnabled ? 9 : 2);
					continue;
				case 11:
					return (byte)(0) != 0;
				case 10:
					{
						return num2 == conditions.Count;
					}
					IL_01ed:
					num = 4;
					continue;
					IL_0098:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((352906004));
			goto IL_008d;
		}

		public override void OnDrawGizmosSelected()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= conditions.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 2:
					if (((Task)(conditions[num2])).isUserEnabled)
					{
						num = 3;
						continue;
					}
					break;
				case 4:
					num2 += 1;
					goto IL_004c;
				default:
					num2 = 0;
					goto IL_004c;
				case 3:
					{
						((Task)(conditions[num2])).OnDrawGizmosSelected();
						break;
					}
					IL_004c:
					num = 0;
					continue;
				}
				num = 4;
			}
		}

		public unsafe override void OnCheckTrue()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0136;
			IL_0136:
			num = 0;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			AConditionTaskHandler aConditionTaskHandler = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ConditionTask)(conditions[num2])).OnCheckTrue();
					if (((Task)(conditions[num2])).TryGetHandler(out *(AConditionTaskHandler*)((UIntPtr)(&aConditionTaskHandler))))
					{
						num = 5;
						continue;
					}
					goto IL_0120;
				case 5:
					((AConditionTaskHandler)(aConditionTaskHandler)).OnCheckTrue((ConditionTask)(conditions[num2]));
					goto IL_0120;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_006c;
				case 6:
					if (((Task)(conditions[num2])).isUserEnabled)
					{
						num = 3;
						continue;
					}
					goto IL_0120;
				case 2:
					if (num2 >= conditions.Count)
					{
						return;
					}
					num = 6;
					continue;
				case 0:
					{
						((ConditionTask)(this)).OnCheckTrue();
						num2 = 0;
						goto IL_006c;
					}
					IL_0120:
					num = 4;
					continue;
					IL_006c:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((320664870));
			goto IL_0136;
		}

		public void AddCondition(ConditionTask condition)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			ConditionTask conditionTask = default;
			List<ConditionTask> list = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (condition is ConditionList)
					{
						goto IL_0051;
					}
					num = 0;
					while (true)
					{
						List<ConditionTask> list2;
						ConditionTask conditionTask2;
						switch (num)
						{
						default:
							list2 = conditions;
							conditionTask2 = condition;
							if (TraceRt.On)
							{
								conditionTask = conditionTask2;
								list = list2;
								num = 2;
								break;
							}
							goto IL_013c;
						case 2:
							list2 = list;
							conditionTask2 = conditionTask;
							TraceRt.WS((282779302));
							goto IL_013c;
						case 1:
							{
								list.Add(conditionTask);
								((Task)(condition)).SetOwnerSystem((ITaskSystem)(((Task)(this)).ownerSystem));
								return;
							}
							IL_013c:
							conditionTask = conditionTask2;
							list = list2;
							num = 1;
							break;
						}
					}
				case 0:
				{
					List<ConditionTask>.Enumerator enumerator = (condition as ConditionList).conditions.GetEnumerator();
					try
					{
						while (true)
						{
							num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							ConditionTask current = enumerator.Current;
							((ConditionList)(this)).AddCondition((ConditionTask)(current));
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
				IL_0051:
				num = 0;
			}
			TraceRt.E0((491870436));
			goto IL_0032;
		}

		public override string GetWarningOrError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0060;
			IL_0060:
			num = 1;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += 1;
					goto IL_0080;
				case 2:
					if (num2 < conditions.Count)
					{
						num = 4;
						continue;
					}
					return null;
				case 4:
				{
					string text = ((Task)(conditions[num2])).GetWarningOrError();
					if (text == null)
					{
						num = 3;
						continue;
					}
					return text;
				}
				case 1:
					{
						num2 = 0;
						goto IL_0080;
					}
					IL_0080:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((420236397));
			goto IL_0060;
		}

		static ConditionList()
		{
			ConditionList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_241_default;
			__obf_state_241_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ConditionTask>>)(new ListFormatter<ConditionTask>()));
				return;
			__obf_state_241_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList[]>)(new ArrayFormatter<ConditionList>()));
				goto IL_00b1;
			__obf_state_241_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionList>())
				{
					goto __obf_state_241_0;
				}
				goto IL_002e;
			__obf_state_241_7:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ConditionTask>>())
				{
					goto __obf_state_241_5;
				}
				return;
			__obf_state_241_3:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionList[]>())
				{
					goto __obf_state_241_4;
				}
				goto IL_00b1;
			__obf_state_241_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList>)(new ConditionListFormatter()));
				goto IL_002e;
			__obf_state_241_1:
				if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
				{
					goto __obf_state_241_6;
				}
				goto IL_0036;
			__obf_state_241_6:
				{
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionsCheckMode>()));
					goto IL_0036;
				}
			IL_002e:
				goto __obf_state_241_3;
			IL_0036:
				goto __obf_state_241_7;
			IL_00b1:
				goto __obf_state_241_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ConditionList? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? (4) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.checkMode);
			writer.WriteValue(in value.conditions);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ConditionList? value)
		{
			int num = 11;
			bool invert = default;
			byte b = default;
			ConditionsCheckMode conditionsCheckMode = default;
			bool isUserDisabled = default;
			ConditionList conditionList = default;
			List<ConditionTask> list = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 30:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 36;
						break;
					}
					goto IL_048f;
				case 7:
					value = null;
					goto IL_017c;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out *(ConditionList.ConditionsCheckMode*)((UIntPtr)(&conditionsCheckMode)));
					if (b != 3)
					{
						num = 13;
						break;
					}
					goto IL_048f;
				case 3:
					num = ((value == null) ? 34 : 28);
					break;
				case 38:
					value.checkMode = conditionsCheckMode;
					goto IL_029b;
				case 24:
					return;
				case 1:
					num3 = 4;
					goto IL_0695;
				case 33:
					if (value == null)
					{
						goto IL_00d7;
					}
					goto IL_0327;
				case 21:
					if (3 <= b)
					{
						num = 0;
						break;
					}
					goto IL_0277;
				case 12:
					if (2 <= b)
					{
						num = 39;
						break;
					}
					goto IL_0421;
				case 22:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 27;
						break;
					}
					goto IL_048f;
				case 8:
					if ((1) <= b)
					{
						num = 35;
						break;
					}
					goto IL_0338;
				case 39:
					value.Invert = invert;
					goto IL_0421;
				case 27:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_048f;
				case 4:
				{
					ConditionList? obj = value;
					if (obj == null)
					{
						conditionList = obj;
						num = 24;
					}
					else
					{
						conditionList = obj;
						num = 29;
					}
					break;
				}
				case 14:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, ConditionList.ConditionsCheckMode>(out *(bool*)((UIntPtr)(&isUserDisabled)), out *(bool*)((UIntPtr)(&invert)), out *(ConditionList.ConditionsCheckMode*)((UIntPtr)(&conditionsCheckMode)));
					list = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<List<ConditionTask>>();
					goto IL_00d7;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_0338;
				case 36:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out *(ConditionList.ConditionsCheckMode*)((UIntPtr)(&conditionsCheckMode)));
					if (b != 3)
					{
						num = 6;
						break;
					}
					goto IL_048f;
				case 37:
					value.conditions = list;
					goto IL_017c;
				case 31:
					num3 = 4;
					goto IL_0695;
				case 28:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					conditionsCheckMode = value.checkMode;
					list = value.conditions;
					goto IL_0350;
				case 9:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0689;
				case 19:
					value.Invert = invert;
					goto IL_0689;
				case 0:
					value.checkMode = conditionsCheckMode;
					goto IL_0277;
				case 13:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ConditionTask>?*)((UIntPtr)(&list)));
					_ = 4;
					goto IL_048f;
				case 23:
					value._isUserDisabled = isUserDisabled;
					goto IL_00fd;
				case 15:
					num = ((value == null) ? 14 : 17);
					break;
				case 34:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					conditionsCheckMode = (ConditionsCheckMode)(0);
					list = null;
					goto IL_0350;
				case 5:
					if (3 <= b)
					{
						num = 38;
						break;
					}
					goto IL_029b;
				case 25:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(ConditionList)), ((b2)), ((b)));
					goto IL_017c;
				case 16:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_00fd;
				case 6:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ConditionTask>?*)((UIntPtr)(&list)));
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_048f;
				case 40:
					value.conditions = list;
					goto IL_017c;
				case 18:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.checkMode = conditionsCheckMode;
					value.conditions = list;
					goto IL_017c;
				case 26:
					if (4 <= b)
					{
						num = 37;
						break;
					}
					goto IL_017c;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 1 : 31);
					}
					else
					{
						num = 7;
					}
					break;
				case 32:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					if (b != (1))
					{
						num = 30;
						break;
					}
					goto IL_048f;
				case 10:
					b2 = (byte)num2;
					num = ((b != b2) ? 20 : 15);
					break;
				case 17:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					conditionsCheckMode = value.checkMode;
					list = value.conditions;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&isUserDisabled)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&invert)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out *(ConditionList.ConditionsCheckMode*)((UIntPtr)(&conditionsCheckMode)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<ConditionTask>?*)((UIntPtr)(&list)));
					goto IL_0327;
				case 42:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_017c;
				case 41:
					value = new ConditionList();
					num = (MemoryPackSerializer.release ? 16 : 8);
					break;
				case 20:
					num = ((b > b2) ? 25 : 3);
					break;
				case 29:
					{
						((Task)(conditionList)).OnAfterDeserialize();
						return;
					}
					IL_029b:
					num = 26;
					break;
					IL_017c:
					num = 4;
					break;
					IL_0338:
					num = 12;
					break;
					IL_048f:
					num = 33;
					break;
					IL_0421:
					num = 5;
					break;
					IL_0277:
					num = 42;
					break;
					IL_00fd:
					num = 9;
					break;
					IL_0327:
					num = 18;
					break;
					IL_0689:
					num = 21;
					break;
					IL_0350:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 22 : 32);
						break;
					}
					goto IL_048f;
					IL_00d7:
					num = 41;
					break;
					IL_0695:
					num2 = num3;
					num = 10;
					break;
				}
			}
		}
	}
}
