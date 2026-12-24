namespace VGame.UniScript.Impl
{
	[Name("条件列表", 0)]
	[MemoryPackable(GenerateType.Object)]
	public class CT_ConditionList : ConditionTask, IMemoryPackable<CT_ConditionList>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CT_ConditionListFormatter : MemoryPackFormatter<CT_ConditionList>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_ConditionList value)
			{
				CT_ConditionList.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CT_ConditionList value)
			{
				CT_ConditionList.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("checkMode")]
		[MemoryPackOrder(0)]
		public ConditionList.ConditionsCheckMode checkMode;

		[fsSerializeAs("conditions")]
		[MemoryPackOrder(1)]
		public List<ConditionTask> conditions = new List<ConditionTask>();

		private bool allTrueRequired => checkMode == (ConditionList.ConditionsCheckMode)(0);

		protected override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 11;
					goto IL_000b;
				}
				goto IL_0160;
				IL_0160:
				num = 8;
				goto IL_000b;
				IL_000b:
				object obj5 = default;
				object obj4 = default;
				object obj3 = default;
				object obj2 = default;
				int num2 = default;
				string text4 = default;
				object obj15 = default;
				object obj11 = default;
				object obj12 = default;
				object obj13 = default;
				object obj14 = default;
				object obj7 = default;
				object obj6 = default;
				while (true)
				{
					object obj8;
					object obj9;
					object obj10;
					string text6;
					object obj;
					string text;
					string text7;
					switch (num)
					{
					case 6:
						obj8 = obj5;
						obj9 = obj4;
						obj10 = obj3;
						text6 = "";
						goto IL_029f;
					case 7:
						obj = obj2;
						text = "ALL True";
						goto IL_0261;
					case 0:
						if (conditions.Count > (1))
						{
							num = 2;
							continue;
						}
						text7 = string.Empty;
						goto IL_0270;
					case 10:
						num2 += 1;
						goto IL_0183;
					case 8:
						if (conditions.Count != 0)
						{
							num = 0;
							continue;
						}
						return "No Conditions";
					case 3:
						if (num2 < conditions.Count)
						{
							num = 4;
							continue;
						}
						return text4;
					case 2:
						if (!((CT_ConditionList)(this)).allTrueRequired)
						{
							obj2 = "<b>(";
							num = 1;
						}
						else
						{
							obj2 = "<b>(";
							num = 7;
						}
						continue;
					case 1:
						obj = obj2;
						text = "ANY True";
						goto IL_0261;
					case 15:
						text4 = (string)obj15;
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0183;
					case 14:
						text4 = (string)obj11 + ZString.Concat((string)(obj12), (string)(obj13), (string)(obj14));
						goto IL_01e7;
					case 12:
						text7 = ZString.Concat((string)(obj7), (string)(obj6), (string)(")</b>\n"));
						goto IL_0270;
					case 9:
						if (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).isUserEnabled)
						{
							num = 5;
							continue;
						}
						goto IL_01e7;
					case 13:
						obj8 = obj5;
						obj9 = obj4;
						obj10 = obj3;
						text6 = "\n";
						goto IL_029f;
					case 5:
					{
						string text2 = "▪";
						string text3 = text4;
						string text5 = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).summaryInfo;
						if (num2 != conditions.Count - (1))
						{
							obj3 = text5;
							obj4 = text2;
							obj5 = text3;
							num = 13;
						}
						else
						{
							obj3 = text5;
							obj4 = text2;
							obj5 = text3;
							num = 6;
						}
						continue;
					}
					case 4:
						{
							if (conditions[num2] != null)
							{
								num = 9;
								continue;
							}
							goto IL_01e7;
						}
						IL_0261:
						obj6 = text;
						obj7 = obj;
						num = 12;
						continue;
						IL_0183:
						num = 3;
						continue;
						IL_01e7:
						num = 10;
						continue;
						IL_0270:
						obj15 = text7;
						num = 15;
						continue;
						IL_029f:
						obj14 = text6;
						obj13 = obj10;
						obj12 = obj9;
						obj11 = obj8;
						num = 14;
						continue;
					}
					break;
				}
				TraceRt.E0((304481317));
				goto IL_0160;
			}
		}

		protected override void OnEnable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0074;
			IL_0074:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((ConditionTask)(conditions[num2])).Enable((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(this)).agent), (IBlackboard)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(this)).blackboard));
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00c1;
				case 1:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00c1;
				case 0:
					{
						if (num2 < conditions.Count)
						{
							num = 3;
							continue;
						}
						return;
					}
					IL_00c1:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((253242609));
			goto IL_0074;
		}

		protected override void OnDisable()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0095;
			IL_0095:
			num = 0;
			goto IL_0008;
			IL_0008:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					goto IL_00a0;
				case 2:
					((ConditionTask)(conditions[num2])).Disable();
					num2 += 1;
					goto IL_00a0;
				case 3:
					{
						if (num2 < conditions.Count)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_00a0:
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((197699960));
			goto IL_0095;
		}

		protected override bool OnCheck()
		{
			int num;
			if (TraceRt.On)
			{
				num = 13;
				goto IL_000b;
			}
			goto IL_021a;
			IL_021a:
			num = 2;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			BattleScriptComponent battleScriptComponent = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					if (((CT_ConditionList)(this)).allTrueRequired)
					{
						num = 11;
						continue;
					}
					goto IL_0077;
				case 10:
					num = (((CT_ConditionList)(this)).allTrueRequired ? 5 : 0);
					continue;
				case 2:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					num3 = 0;
					goto IL_0285;
				case 7:
					battleScriptComponent = ((Entity)(((Entity)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(this)).Agent<Entity>())).Domain)).GetComponent<BattleScriptComponent>();
					if (battleScriptComponent != null)
					{
						num = 8;
						continue;
					}
					goto IL_0077;
				case 6:
					num = ((num3 < conditions.Count) ? 12 : 4);
					continue;
				case 3:
					num3 += 1;
					goto IL_0285;
				case 1:
					num2 += 1;
					goto IL_0077;
				case 12:
					if (conditions[num3].GetType().IsDefined(typeof(IgnoreOutBattle), (byte)(0) != 0))
					{
						num = 7;
						continue;
					}
					goto IL_01dd;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0077;
				case 9:
					num = (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num3])).isUserEnabled ? 15 : 1);
					continue;
				case 8:
					if (!((BattleScriptComponent)(battleScriptComponent)).BInBattle)
					{
						goto IL_0077;
					}
					goto IL_01dd;
				case 15:
					num = (((ConditionTask)(conditions[num3])).Check((IUniAgent)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(this)).agent), (IBlackboard)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(this)).blackboard)) ? 10 : 14);
					continue;
				case 4:
					{
						return num2 == conditions.Count;
					}
					IL_0077:
					num = 3;
					continue;
					IL_0285:
					num = 6;
					continue;
					IL_01dd:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((16743334));
			goto IL_021a;
		}

		public override void OnDrawGizmosSelected()
		{
			int num2 = default;
						goto __obf_state_2054_default;
			__obf_state_2054_2:
				num2 += 1;
				goto IL_002a;
			__obf_state_2054_1:
				((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).OnDrawGizmosSelected();
				goto IL_0022;
			__obf_state_2054_0:
				if (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).isUserEnabled)
				{
					goto __obf_state_2054_1;
				}
				goto IL_0022;
			__obf_state_2054_4:
				if (num2 < conditions.Count)
				{
					goto __obf_state_2054_0;
				}
				return;
			__obf_state_2054_default:
				{
					num2 = 0;
					goto IL_002a;
				}
			IL_002a:
				goto __obf_state_2054_4;
			IL_0022:
				goto __obf_state_2054_2;


		}

		public unsafe override void OnCheckTrue()
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0063;
			IL_0063:
			num = 4;
			goto IL_000b;
			IL_000b:
			AConditionTaskHandler aConditionTaskHandler = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					((AConditionTaskHandler)(aConditionTaskHandler)).OnCheckTrue((ConditionTask)(conditions[num2]));
					goto IL_00ab;
				case 1:
					num2 += 1;
					goto IL_00b6;
				case 0:
					((ConditionTask)(conditions[num2])).OnCheckTrue();
					if (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).TryGetHandler(out aConditionTaskHandler))
					{
						num = 3;
						continue;
					}
					goto IL_00ab;
				case 4:
					((ConditionTask)(this)).OnCheckTrue();
					num2 = 0;
					goto IL_00b6;
				case 5:
					if (((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).isUserEnabled)
					{
						num = 0;
						continue;
					}
					goto IL_00ab;
				case 6:
					{
						if (num2 < conditions.Count)
						{
							num = 5;
							continue;
						}
						return;
					}
					IL_00b6:
					num = 6;
					continue;
					IL_00ab:
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((453730832));
			goto IL_0063;
		}

		public void AddCondition(ConditionTask condition)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0055;
			IL_0055:
			num = 2;
			goto IL_0008;
			IL_0008:
			ConditionTask conditionTask = default;
			List<ConditionTask> list = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (condition is ConditionList)
					{
						goto IL_001c;
					}
					num = 2;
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
								num = 1;
								break;
							}
							goto IL_0145;
						case 1:
							list2 = list;
							conditionTask2 = conditionTask;
							TraceRt.WS((308911022));
							goto IL_0145;
						case 0:
							{
								list.Add(conditionTask);
								((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(condition)).SetOwnerSystem((ITaskSystem)(((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(this)).ownerSystem));
								return;
							}
							IL_0145:
							conditionTask = conditionTask2;
							list = list2;
							num = 0;
							break;
						}
					}
				case 1:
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
									if (enumerator.MoveNext())
									{
										num = 1;
										continue;
									}
									return;
								}
								break;
							}
							ConditionTask current = enumerator.Current;
							((CT_ConditionList)(this)).AddCondition((ConditionTask)(current));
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
				IL_001c:
				num = 1;
			}
			TraceRt.E0((ExprUtility.Multiply((2101587745), (-1305970034))));
			goto IL_0055;
		}

		public override string GetWarningOrError()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_008d;
			IL_008d:
			num = 3;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					string text = ((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(conditions[num2])).GetWarningOrError();
					if (text == null)
					{
						num = 1;
						continue;
					}
					return text;
				}
				case 3:
					num2 = 0;
					goto IL_002a;
				case 1:
					num2 += 1;
					goto IL_002a;
				case 2:
					{
						if (num2 < conditions.Count)
						{
							num = 4;
							continue;
						}
						return null;
					}
					IL_002a:
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((307343127));
			goto IL_008d;
		}

		static CT_ConditionList()
		{
			CT_ConditionList.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2055_default;
			__obf_state_2055_0:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ConditionList.ConditionsCheckMode>)(new UnmanagedFormatter<ConditionList.ConditionsCheckMode>()));
				goto IL_0042;
			__obf_state_2055_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_ConditionList[]>())
				{
					goto __obf_state_2055_2;
				}
				goto IL_00c7;
			__obf_state_2055_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<ConditionTask>>)(new ListFormatter<ConditionTask>()));
				return;
			__obf_state_2055_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_ConditionList[]>)(new ArrayFormatter<CT_ConditionList>()));
				goto IL_00c7;
			__obf_state_2055_5:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CT_ConditionList>)(new CT_ConditionListFormatter()));
				goto IL_00bc;
			__obf_state_2055_4:
				if (!MemoryPackFormatterProvider.IsRegistered<List<ConditionTask>>())
				{
					goto __obf_state_2055_3;
				}
				return;
			__obf_state_2055_default:
				if (!MemoryPackFormatterProvider.IsRegistered<CT_ConditionList>())
				{
					goto __obf_state_2055_5;
				}
				goto IL_00bc;
			__obf_state_2055_6:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<ConditionList.ConditionsCheckMode>())
					{
						goto __obf_state_2055_0;
					}
					goto IL_0042;
				}
			IL_0042:
				goto __obf_state_2055_4;
			IL_00c7:
				goto __obf_state_2055_6;
			IL_00bc:
				goto __obf_state_2055_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CT_ConditionList? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((2018297415), (-2018297411)) : ExprUtility.Add((2018297415), (-2018297411)));
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._isUserDisabled, in value.Invert, in value.checkMode);
			writer.WriteValue(in value.conditions);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CT_ConditionList? value)
		{
			int num = 2;
			bool isUserDisabled = default;
			bool invert = default;
			ConditionList.ConditionsCheckMode conditionsCheckMode = default;
			List<ConditionTask> list = default;
			byte b2 = default;
			int num2 = default;
			byte b = default;
			CT_ConditionList cT_ConditionList = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 33:
					num3 = 4;
					goto IL_0686;
				case 36:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					conditionsCheckMode = value.checkMode;
					list = value.conditions;
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					goto IL_02c3;
				case 26:
					b2 = (byte)num2;
					num = ((b != b2) ? 4 : 37);
					break;
				case 14:
					isUserDisabled = value._isUserDisabled;
					invert = value.Invert;
					conditionsCheckMode = value.checkMode;
					list = value.conditions;
					goto IL_014d;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_0639;
				case 18:
				{
					CT_ConditionList? obj = value;
					if (obj == null)
					{
						cT_ConditionList = obj;
						num = 29;
					}
					else
					{
						cT_ConditionList = obj;
						num = 24;
					}
					break;
				}
				case 27:
					value._isUserDisabled = isUserDisabled;
					value.Invert = invert;
					value.checkMode = conditionsCheckMode;
					value.conditions = list;
					goto IL_01e9;
				case 19:
					value.Invert = invert;
					goto IL_0608;
				case 35:
					value._isUserDisabled = isUserDisabled;
					goto IL_00db;
				case 17:
					if (3 <= b)
					{
						num = 41;
						break;
					}
					goto IL_03b0;
				case 23:
					value = null;
					goto IL_01e9;
				case 34:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(CT_ConditionList)), ((b2)), ((b)));
					goto IL_01e9;
				case 21:
					value = new CT_ConditionList();
					num = (MemoryPackSerializer.release ? 31 : 40);
					break;
				case 5:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 8;
						break;
					}
					goto IL_0639;
				case 29:
					return;
				case 22:
					value.conditions = list;
					goto IL_01e9;
				case 11:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_0608;
				case 13:
					if (3 <= b)
					{
						num = 30;
						break;
					}
					goto IL_028e;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out isUserDisabled);
					if (b != (1))
					{
						num = 7;
						break;
					}
					goto IL_0639;
				case 0:
					value.conditions = list;
					goto IL_01e9;
				case 9:
					num3 = 4;
					goto IL_0686;
				case 31:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 35;
						break;
					}
					goto IL_00db;
				case 10:
					value.Invert = invert;
					goto IL_03eb;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool, bool, ConditionList.ConditionsCheckMode>(out isUserDisabled, out invert, out conditionsCheckMode);
					list = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<ConditionTask>>();
					goto IL_04d7;
				case 37:
					num = ((value != null) ? 36 : 1);
					break;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = ((!MemoryPackSerializer.release) ? 9 : 33);
					}
					else
					{
						num = 23;
					}
					break;
				case 8:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 38;
						break;
					}
					goto IL_0639;
				case 16:
					if (4 <= b)
					{
						num = 0;
						break;
					}
					goto IL_01e9;
				case 15:
					if (2 <= b)
					{
						num = 10;
						break;
					}
					goto IL_03eb;
				case 7:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out invert);
					if (b != 2)
					{
						num = 39;
						break;
					}
					goto IL_0639;
				case 32:
					if (4 <= b)
					{
						num = 22;
						break;
					}
					goto IL_01e9;
				case 4:
					num = ((b <= b2) ? 20 : 34);
					break;
				case 40:
					if ((1) <= b)
					{
						num = 25;
						break;
					}
					goto IL_02eb;
				case 25:
					value._isUserDisabled = isUserDisabled;
					goto IL_02eb;
				case 3:
					isUserDisabled = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					invert = (byte)(0) != 0;
					conditionsCheckMode = (ConditionList.ConditionsCheckMode)ExprUtility.Multiply((-1691519837), (0));
					list = null;
					goto IL_014d;
				case 20:
					num = ((value == null) ? 3 : 14);
					break;
				case 30:
					value.checkMode = conditionsCheckMode;
					goto IL_028e;
				case 42:
					if (value != null)
					{
						goto IL_02c3;
					}
					goto IL_04d7;
				case 38:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<ConditionList.ConditionsCheckMode>(out conditionsCheckMode);
					if (b != 3)
					{
						num = 28;
						break;
					}
					goto IL_0639;
				case 28:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					_ = 4;
					goto IL_0639;
				case 41:
					value.checkMode = conditionsCheckMode;
					goto IL_03b0;
				case 12:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref list);
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
					}
					goto IL_0639;
				case 24:
					{
						((Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Task)(cT_ConditionList)).OnAfterDeserialize();
						return;
					}
					IL_014d:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 5 : 6);
						break;
					}
					goto IL_0639;
					IL_0686:
					num2 = num3;
					num = 26;
					break;
					IL_02eb:
					num = 11;
					break;
					IL_02c3:
					num = 27;
					break;
					IL_03b0:
					num = 16;
					break;
					IL_00db:
					num = 15;
					break;
					IL_0608:
					num = 13;
					break;
					IL_01e9:
					num = 18;
					break;
					IL_0639:
					num = 42;
					break;
					IL_04d7:
					num = 21;
					break;
					IL_03eb:
					num = 17;
					break;
					IL_028e:
					num = 32;
					break;
				}
			}
		}
	}
}
