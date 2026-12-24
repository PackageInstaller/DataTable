namespace VGame.Battle.Function
{
	[FriendOf(typeof(VirtualInputComponent))]
	public static class VirtualInputComponentSystem
	{
		[EntitySystem]
		public class VGame_Battle_Model_VirtualInputComponent_AwakeSystem : AwakeSystem<VirtualInputComponent>
		{
			protected override void Awake(VirtualInputComponent self)
			{
				VirtualInputComponentSystem.Awake((VirtualInputComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_VirtualInputComponent_DestroySystem : DestroySystem<VirtualInputComponent>
		{
			protected override void Destroy(VirtualInputComponent self)
			{
				VirtualInputComponentSystem.Destroy((VirtualInputComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_Battle_Model_VirtualInputComponent_ResetSystem : ResetSystem<VirtualInputComponent>
		{
			protected override void Reset(VirtualInputComponent self)
			{
				VirtualInputComponentSystem.Reset((VirtualInputComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<EventDispatcherComponent>())).RegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(self.OnCheckInput)), (((byte)(0))) != 0);
				return;
			}
			TraceRt.E0((ExprUtility.Add((764646127), (-567679875))));
			goto IL_0040;
		}

		[EntitySystem]
		private static void Destroy(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0049;
			IL_0049:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((EventDispatcherComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<EventDispatcherComponent>())).UnRegisterLogicEvent((Action<Evt_OnCheckInput>)(new Action<Evt_OnCheckInput>(self.OnCheckInput)));
				return;
			}
			TraceRt.E0((ExprUtility.Xor((1986221978), (2048526123))));
			goto IL_0049;
		}

		[EntitySystem]
		private static void Reset(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0031;
			IL_0031:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((VirtualInputComponent)(self)).Clear();
				return;
			}
			TraceRt.E0((449947360));
			goto IL_0031;
		}

		public static void Clear(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_0079;
			IL_0079:
			num = 2;
			goto IL_000b;
			IL_000b:
			VirtualInputComponent virtualInputComponent3 = default;
			int num4 = default;
			int num2 = default;
			VirtualInputComponent virtualInputComponent = default;
			Dictionary<int, SInputValue> dictionary = default;
			List<TemporaryInputInfo> list = default;
			while (true)
			{
				VirtualInputComponent virtualInputComponent4;
				int num5;
				Dictionary<int, SInputValue> dictionary2;
				VirtualInputComponent virtualInputComponent2;
				int num3;
				List<TemporaryInputInfo> list2;
				switch (num)
				{
				case 1:
					virtualInputComponent3.DebugKey = (EInputKey)num4;
					virtualInputComponent4 = self;
					num5 = 0;
					if (TraceRt.On)
					{
						num2 = num5;
						virtualInputComponent = virtualInputComponent4;
						num = 5;
						continue;
					}
					goto IL_01a8;
				case 2:
					dictionary2 = ((VirtualInputComponent)(self)).InputValues;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 9;
						continue;
					}
					goto IL_0159;
				case 4:
					virtualInputComponent2 = virtualInputComponent3;
					num3 = TraceRt.WI((num4), (90995881));
					goto IL_018b;
				case 0:
					list2 = list;
					TraceRt.WS((ExprUtility.Xor((-414268603), (-126453609))));
					goto IL_0171;
				case 9:
					dictionary2 = dictionary;
					TraceRt.WS((209641134));
					goto IL_0159;
				case 5:
					virtualInputComponent4 = virtualInputComponent;
					num5 = TraceRt.WI((num2), (377469835));
					goto IL_01a8;
				case 7:
					dictionary.Clear();
					list2 = self.TemporaryInputList;
					if (TraceRt.On)
					{
						list = list2;
						num = 0;
						continue;
					}
					goto IL_0171;
				case 8:
					list.Clear();
					virtualInputComponent2 = self;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					if (TraceRt.On)
					{
						num4 = num3;
						virtualInputComponent3 = virtualInputComponent2;
						num = 4;
						continue;
					}
					goto IL_018b;
				case 3:
					{
						virtualInputComponent.Debug = (byte)num2 != 0;
						return;
					}
					IL_0159:
					dictionary = dictionary2;
					num = 7;
					continue;
					IL_0171:
					list = list2;
					num = 8;
					continue;
					IL_018b:
					num4 = num3;
					virtualInputComponent3 = virtualInputComponent2;
					num = 1;
					continue;
					IL_01a8:
					num2 = num5;
					virtualInputComponent = virtualInputComponent4;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((433779214));
			goto IL_0079;
		}

		public unsafe static void ClearTapInputValues(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<int> list = default;
				PooledObject<List<int>> pooledObject = ListPool<int>.Get(out *(List<int>*)((UIntPtr)(&list)));
				try
				{
					switch (0)
					{
					default:
					{
						Dictionary<int, SInputValue>.Enumerator enumerator = ((VirtualInputComponent)(self)).InputValues.GetEnumerator();
						try
						{
							List<int> list3 = default;
							int num4 = default;
							SInputValue sInputValue2 = default;
							int num3 = default;
							while (true)
							{
								IL_013c:
								num = 3;
								while (true)
								{
									List<int> list2;
									int num2;
									switch (num)
									{
									case 2:
										list2 = list3;
										num2 = num4;
										TraceRt.WS((64439896));
										goto IL_0158;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_008b;
									case 1:
										if (sInputValue2.Tap)
										{
											num = 4;
											continue;
										}
										break;
									case 5:
										list3.Add(num4);
										break;
									default:
										(num3, sInputValue2) = enumerator.Current;
										if (sInputValue2.BoolValue)
										{
											num = 1;
											continue;
										}
										break;
									case 4:
										{
											list2 = list;
											num2 = num3;
											if (TraceRt.On)
											{
												num4 = num2;
												list3 = list2;
												num = 2;
												continue;
											}
											goto IL_0158;
										}
										IL_0158:
										num4 = num2;
										list3 = list2;
										num = 5;
										continue;
									}
									goto IL_013c;
									continue;
									end_IL_008b:
									break;
								}
								break;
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
						num = 0;
						int num6 = default;
						while (true)
						{
							switch (num)
							{
							default:
								num6 = ExprUtility.Multiply((-1691519837), (0));
								break;
							case 1:
								((VirtualInputComponent)(self)).SetInputValue((EInputKey)(list[num6]), (((byte)(0))) != 0, (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
								num6 = ExprUtility.Add((num6), (1));
								break;
							case 2:
								if (num6 >= list.Count)
								{
									return;
								}
								num = 1;
								continue;
							}
							num = 2;
						}
					}
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)pooledObject/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
			TraceRt.E0((524207247));
			goto IL_0023;
		}

		internal static void ClearOpeningInputValues(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 1;
			goto IL_0008;
			IL_0008:
			Dictionary<int, SInputValue> dictionary = default;
			while (true)
			{
				Dictionary<int, SInputValue> dictionary2;
				switch (num)
				{
				case 1:
					dictionary2 = ((VirtualInputComponent)(self)).InputValues;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_0080;
				case 2:
					dictionary2 = dictionary;
					TraceRt.WS((448551386));
					goto IL_0080;
				case 3:
					{
						dictionary.Clear();
						return;
					}
					IL_0080:
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((238663136));
			goto IL_0020;
		}

		public static void DrainInputValues(this VirtualInputComponent self, List<KeyValuePair<int, SInputValue>> dest)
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
			{
				Dictionary<int, SInputValue>.Enumerator enumerator = ((VirtualInputComponent)(self)).InputValues.GetEnumerator();
				try
				{
					KeyValuePair<int, SInputValue> keyValuePair2 = default;
					List<KeyValuePair<int, SInputValue>> list2 = default;
					while (true)
					{
						IL_00a2:
						num = 2;
						while (true)
						{
							List<KeyValuePair<int, SInputValue>> list;
							KeyValuePair<int, SInputValue> keyValuePair;
							switch (num)
							{
							case 1:
								goto IL_007a;
							default:
							{
								KeyValuePair<int, SInputValue> current = enumerator.Current;
								list = dest;
								keyValuePair = current;
								if (TraceRt.On)
								{
									keyValuePair2 = keyValuePair;
									list2 = list;
									num = 3;
									continue;
								}
								break;
							}
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0062;
								}
								num = 0;
								continue;
							case 3:
								list = list2;
								keyValuePair = keyValuePair2;
								TraceRt.WS((ExprUtility.Xor((-1885113495), (-1986351553))));
								break;
							}
							keyValuePair2 = keyValuePair;
							list2 = list;
							num = 1;
							continue;
							IL_007a:
							list2.Add(keyValuePair2);
							goto IL_00a2;
							continue;
							end_IL_0062:
							break;
						}
						break;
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
				num = 2;
				Dictionary<int, SInputValue> dictionary = default;
				while (true)
				{
					Dictionary<int, SInputValue> dictionary2;
					switch (num)
					{
					case 1:
						dictionary2 = dictionary;
						TraceRt.WS((156645963));
						goto IL_0173;
					default:
						dictionary2 = ((VirtualInputComponent)(self)).InputValues;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							num = 1;
							break;
						}
						goto IL_0173;
					case 0:
						{
							dictionary.Clear();
							return;
						}
						IL_0173:
						dictionary = dictionary2;
						num = 0;
						break;
					}
				}
			}
			}
			TraceRt.E0((138602418));
			goto IL_0020;
		}

		public static void ReplaceInputValues(this VirtualInputComponent self, List<KeyValuePair<int, SInputValue>> source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_0033;
			IL_0033:
			num = 7;
			goto IL_000b;
			IL_000b:
			Dictionary<int, SInputValue> dictionary2 = default;
			int num3 = default;
			SInputValue sInputValue2 = default;
			int num4 = default;
			Dictionary<int, SInputValue> dictionary3 = default;
			while (true)
			{
				Dictionary<int, SInputValue> dictionary4;
				Dictionary<int, SInputValue> dictionary;
				int num2;
				SInputValue sInputValue;
				switch (num)
				{
				case 4:
					dictionary2[num3] = sInputValue2;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d6;
				case 6:
					if (num4 >= source.Count)
					{
						return;
					}
					num = 3;
					continue;
				case 7:
					dictionary4 = ((VirtualInputComponent)(self)).InputValues;
					if (TraceRt.On)
					{
						dictionary3 = dictionary4;
						num = 1;
						continue;
					}
					goto IL_014b;
				case 1:
					dictionary4 = dictionary3;
					TraceRt.WS((301102976));
					goto IL_014b;
				case 3:
				{
					KeyValuePair<int, SInputValue> keyValuePair = source[num4];
					dictionary = ((VirtualInputComponent)(self)).InputValues;
					num2 = keyValuePair.Key;
					sInputValue = keyValuePair.Value;
					if (TraceRt.On)
					{
						sInputValue2 = sInputValue;
						num3 = num2;
						dictionary2 = dictionary;
						num = 5;
						continue;
					}
					goto IL_0168;
				}
				case 0:
					dictionary3.Clear();
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d6;
				case 5:
					{
						dictionary = dictionary2;
						num2 = num3;
						sInputValue = sInputValue2;
						TraceRt.WS((444508575));
						goto IL_0168;
					}
					IL_00d6:
					num = 6;
					continue;
					IL_0168:
					sInputValue2 = sInputValue;
					num3 = num2;
					dictionary2 = dictionary;
					num = 4;
					continue;
					IL_014b:
					dictionary3 = dictionary4;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((1685837407 ^ 0x74E8E563));
			goto IL_0033;
		}

		public static void ClearInputValues(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000c;
			}
			goto IL_0157;
			IL_0157:
			num = 0;
			goto IL_000c;
			IL_000c:
			int num2 = default;
			int num4 = default;
			List<TemporaryInputInfo> list2 = default;
			CVKeyTemplate cVKeyTemplate = default;
			int num5 = default;
			SkillComponent skillComponent = default;
			TemporaryInputInfo temporaryInputInfo = default;
			while (true)
			{
				List<TemporaryInputInfo> list;
				int num3;
				switch (num)
				{
				case 3:
					list = self.TemporaryInputList;
					num3 = num2;
					if (TraceRt.On)
					{
						num4 = num3;
						list2 = list;
						num = 9;
						continue;
					}
					goto IL_0256;
				case 8:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num5];
					((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)eInputKey));
					num5 += 1;
					goto IL_011e;
				}
				case 9:
					list = list2;
					num3 = num4;
					TraceRt.WS((176099780));
					goto IL_0256;
				case 6:
					if (num2 < 0)
					{
						return;
					}
					num = 1;
					continue;
				case 10:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_014b;
				case 11:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((temporaryInputInfo.vkeyTemplateID));
					num5 = 0;
					goto IL_011e;
				case 4:
					list2.RemoveAt(num4);
					goto IL_004c;
				case 12:
					if (num5 >= ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length)
					{
						goto IL_0190;
					}
					num = 8;
					continue;
				case 0:
					skillComponent = ((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<SkillComponent>();
					num2 = self.TemporaryInputList.Count - (1);
					goto IL_014b;
				case 1:
					if (self.TemporaryInputList[num2].bThroughAI)
					{
						num = 7;
						continue;
					}
					goto IL_004c;
				case 2:
					((SkillComponent)(skillComponent)).RemoveAbortInput((EInputKey)((int)temporaryInputInfo.key));
					goto IL_0190;
				case 7:
					{
						temporaryInputInfo = self.TemporaryInputList[num2];
						num = (temporaryInputInfo.bTemplate ? 11 : 2);
						continue;
					}
					IL_011e:
					num = 12;
					continue;
					IL_0190:
					num = 3;
					continue;
					IL_004c:
					num = 10;
					continue;
					IL_014b:
					num = 6;
					continue;
					IL_0256:
					num4 = num3;
					list2 = list;
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((62551308));
			goto IL_0157;
		}

		public static void AddTemporaryInput(this VirtualInputComponent self, int vkeyTemplateID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_0023;
			IL_0023:
			num = 3;
			goto IL_000b;
			IL_000b:
			TemporaryInputInfo temporaryInputInfo = default;
			List<TemporaryInputInfo> list = default;
			while (true)
			{
				List<TemporaryInputInfo> list2;
				TemporaryInputInfo temporaryInputInfo2;
				switch (num)
				{
				case 3:
				{
					TemporaryInputInfo temporaryInputInfo3 = new TemporaryInputInfo
					{
						bTemplate = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0),
						vkeyTemplateID = vkeyTemplateID,
						bThroughAI = ((byte)ExprUtility.Multiply((-1691519837), (0)) != 0)
					};
					list2 = self.TemporaryInputList;
					temporaryInputInfo2 = temporaryInputInfo3;
					if (TraceRt.On)
					{
						temporaryInputInfo = temporaryInputInfo2;
						list = list2;
						num = 1;
						continue;
					}
					goto IL_00e0;
				}
				case 1:
					list2 = list;
					temporaryInputInfo2 = temporaryInputInfo;
					TraceRt.WS((363110930));
					goto IL_00e0;
				case 2:
					{
						list.Add(temporaryInputInfo);
						return;
					}
					IL_00e0:
					temporaryInputInfo = temporaryInputInfo2;
					list = list2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E1((ExprUtility.Add((1399283135), (-1023737123))), (vkeyTemplateID));
			goto IL_0023;
		}

		public static void AddTemporaryInput(this VirtualInputComponent self, EInputKey key, bool bMark)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_00dc;
			IL_00dc:
			num = 4;
			goto IL_000b;
			IL_000b:
			List<TemporaryInputInfo> list2 = default;
			TemporaryInputInfo temporaryInputInfo3 = default;
			TemporaryInputInfo temporaryInputInfo = default;
			while (true)
			{
				List<TemporaryInputInfo> list;
				TemporaryInputInfo temporaryInputInfo2;
				switch (num)
				{
				case 2:
					list = list2;
					temporaryInputInfo2 = temporaryInputInfo3;
					TraceRt.WS((291499149));
					goto IL_00f4;
				case 0:
					((SkillComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<SkillComponent>())).AddAbortInput((EInputKey)((int)temporaryInputInfo.key));
					return;
				case 3:
					list2.Add(temporaryInputInfo3);
					if (bMark)
					{
						num = 0;
						continue;
					}
					return;
				case 4:
					{
						temporaryInputInfo = new TemporaryInputInfo
						{
							bTemplate = ((byte)(0) != 0),
							key = key,
							bThroughAI = bMark
						};
						list = self.TemporaryInputList;
						temporaryInputInfo2 = temporaryInputInfo;
						if (TraceRt.On)
						{
							temporaryInputInfo3 = temporaryInputInfo2;
							list2 = list;
							num = 2;
							continue;
						}
						goto IL_00f4;
					}
					IL_00f4:
					temporaryInputInfo3 = temporaryInputInfo2;
					list2 = list;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E1((217490659), (bMark ? 1 : 0));
			goto IL_00dc;
		}

		public static void MarkTemporaryInput(this VirtualInputComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 7;
				goto IL_000c;
			}
			goto IL_0243;
			IL_0243:
			num = 11;
			goto IL_000c;
			IL_000c:
			CVKeyTemplate cVKeyTemplate = default;
			TemporaryInputInfo temporaryInputInfo3 = default;
			int num5 = default;
			SkillComponent skillComponent = default;
			int num4 = default;
			List<TemporaryInputInfo> list2 = default;
			int num3 = default;
			TemporaryInputInfo temporaryInputInfo2 = default;
			while (true)
			{
				List<TemporaryInputInfo> list;
				int num2;
				TemporaryInputInfo temporaryInputInfo;
				switch (num)
				{
				case 3:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((temporaryInputInfo3.vkeyTemplateID));
					num5 = 0;
					goto IL_012f;
				case 5:
				{
					EInputKey eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num5];
					((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)eInputKey));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_012f;
				}
				case 6:
					((SkillComponent)(skillComponent)).AddAbortInput((EInputKey)((int)temporaryInputInfo3.key));
					goto IL_0123;
				case 0:
					if (num4 >= self.TemporaryInputList.Count)
					{
						return;
					}
					num = 8;
					continue;
				case 11:
					skillComponent = ((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<SkillComponent>();
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d3;
				case 8:
					temporaryInputInfo3 = self.TemporaryInputList[num4];
					if (!temporaryInputInfo3.bThroughAI)
					{
						num = 10;
						continue;
					}
					goto IL_0123;
				case 1:
					list2[num3] = temporaryInputInfo2;
					num = (temporaryInputInfo3.bTemplate ? 3 : 6);
					continue;
				case 10:
					temporaryInputInfo3.bThroughAI = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					list = self.TemporaryInputList;
					num2 = num4;
					temporaryInputInfo = temporaryInputInfo3;
					if (TraceRt.On)
					{
						temporaryInputInfo2 = temporaryInputInfo;
						num3 = num2;
						list2 = list;
						num = 2;
						continue;
					}
					goto IL_026d;
				case 4:
					if (num5 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length)
					{
						num = 5;
						continue;
					}
					goto IL_0123;
				case 9:
					num4 = ExprUtility.Add((num4), (1));
					goto IL_00d3;
				case 2:
					{
						list = list2;
						num2 = num3;
						temporaryInputInfo = temporaryInputInfo2;
						TraceRt.WS((ExprUtility.Multiply((968811009), (-861088722))));
						goto IL_026d;
					}
					IL_012f:
					num = 4;
					continue;
					IL_026d:
					temporaryInputInfo2 = temporaryInputInfo;
					num3 = num2;
					list2 = list;
					num = 1;
					continue;
					IL_0123:
					num = 9;
					continue;
					IL_00d3:
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((330307345));
			goto IL_0243;
		}

		public static void OnCheckInput(this VirtualInputComponent self, Evt_OnCheckInput argv)
		{
			int num;
			if (TraceRt.On)
			{
				num = 12;
				goto IL_000c;
			}
			goto IL_0165;
			IL_0165:
			num = 7;
			goto IL_000c;
			IL_000c:
			int num3 = default;
			int num2 = default;
			TemporaryInputInfo temporaryInputInfo = default;
			CVKeyTemplate cVKeyTemplate = default;
			EInputKey key = default;
			EInputKey eInputKey = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num3 += 1;
					goto IL_00d7;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_005d;
				case 7:
					num3 = 0;
					goto IL_00d7;
				case 8:
					num = ((!temporaryInputInfo.bTemplate) ? 9 : 5);
					continue;
				case 4:
					if (num3 >= self.TemporaryInputList.Count)
					{
						return;
					}
					num = 2;
					continue;
				case 5:
					cVKeyTemplate = ((TbVKeyTemplate)(((Tables)(CfgManager.tables)).TbVKeyTemplate)).GetOrDefault((temporaryInputInfo.vkeyTemplateID));
					if (cVKeyTemplate != null)
					{
						num = 1;
						continue;
					}
					goto IL_022f;
				case 2:
					temporaryInputInfo = self.TemporaryInputList[num3];
					if (temporaryInputInfo.bThroughAI)
					{
						num = 8;
						continue;
					}
					goto IL_022f;
				case 3:
					((FSMComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)key));
					return;
				case 10:
					((FSMComponent)(((Entity)(((Entity)(self)).GetParent<Unit>())).GetComponent<FSMComponent>())).TryManualCondition((EInputKey)((int)eInputKey));
					return;
				case 0:
					eInputKey = ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements[num2];
					num = (((VirtualInputComponent)(self)).CheckInput((EInputKey)((int)eInputKey)) ? 10 : 6);
					continue;
				case 9:
					key = temporaryInputInfo.key;
					if (((VirtualInputComponent)(self)).CheckInput((EInputKey)((int)key)))
					{
						num = 3;
						continue;
					}
					goto IL_022f;
				case 13:
					if (num2 < ((CVKeyTemplate)(cVKeyTemplate)).VkeyElements.Length)
					{
						num = 0;
						continue;
					}
					goto IL_022f;
				case 1:
					{
						num2 = 0;
						goto IL_005d;
					}
					IL_005d:
					num = 13;
					continue;
					IL_00d7:
					num = 4;
					continue;
					IL_022f:
					num = 11;
					continue;
				}
				break;
			}
			TraceRt.E0((297574981));
			goto IL_0165;
		}

		public unsafe static bool CheckInput(this VirtualInputComponent self, EInputKey key)
		{
			int num = 4;
			SInputValue sInputValue2 = default;
			SInputValue sInputValue = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return (((TSVector*)((nint)(&sInputValue2.Vector3Value)))->sqrMagnitude) >= (FP.EN4);
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					num = ((key != (EInputKey)18) ? 2 : 1);
					break;
				case 1:
					num = (((VirtualInputComponent)(self)).TryGetInputValue((EInputKey)(18), out *(SInputValue*)((UIntPtr)(&sInputValue2))) ? 6 : 0);
					break;
				case 2:
					num = (((VirtualInputComponent)(self)).TryGetInputValue((EInputKey)((int)key), out *(SInputValue*)((UIntPtr)(&sInputValue))) ? 3 : 5);
					break;
				case 3:
					return sInputValue.BoolValue;
				case 5:
					return (byte)(0) != 0;
				}
			}
		}

		public static void OnTap(this VirtualInputComponent self, int key)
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
				((EventSystem)(Singleton<EventSystem>.Instance)).Publish((Scene)(((Entity)(self)).ClientScene()), (new Evt_KeyTap
				{
					KeyCode = (EInputKey)key
				}));
				((VirtualInputComponent)(self)).SetInputValue((EInputKey)(key), (((byte)(1))) != 0, (((byte)(1))) != 0);
				return;
			}
			TraceRt.E1((484839360), (key));
			goto IL_0020;
		}

		public static void OnHold(this VirtualInputComponent self, int key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0018;
			IL_0018:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((VirtualInputComponent)(self)).SetInputValue((EInputKey)(key), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(0))) != 0);
				return;
			}
			TraceRt.E1((298662360), (key));
			goto IL_0018;
		}

		public static void OnEndHold(this VirtualInputComponent self, int key)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_002a;
			IL_002a:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((VirtualInputComponent)(self)).SetInputValue((EInputKey)(key), (((byte)(0))) != 0, (((byte)(0))) != 0);
				return;
			}
			TraceRt.E1((338806343), (key));
			goto IL_002a;
		}

		public unsafe static void SetInputValue(this VirtualInputComponent self, EInputKey key, TSVector v)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_006e;
			IL_006e:
			num = 2;
			goto IL_000b;
			IL_000b:
			Dictionary<int, SInputValue> dictionary2 = default;
			int num3 = default;
			SInputValue sInputValue2 = default;
			SInputValue value = default;
			while (true)
			{
				Dictionary<int, SInputValue> dictionary;
				int num2;
				SInputValue sInputValue;
				switch (num)
				{
				case 3:
					dictionary2[num3] = sInputValue2;
					if ((((TSVector*)((nint)(&value.Vector3Value)))->magnitude) != ((0)))
					{
						num = 0;
						continue;
					}
					return;
				case 1:
					value.InputKey = key;
					value.Vector3Value = v;
					dictionary = ((VirtualInputComponent)(self)).InputValues;
					num2 = (int)key;
					sInputValue = value;
					if (TraceRt.On)
					{
						sInputValue2 = sInputValue;
						num3 = num2;
						dictionary2 = dictionary;
						num = 4;
						continue;
					}
					goto IL_0142;
				case 2:
					if (!((VirtualInputComponent)(self)).InputValues.TryGetValue((int)key, out value))
					{
						value = default;
					}
					num = 1;
					continue;
				case 4:
					dictionary = dictionary2;
					num2 = num3;
					sInputValue = sInputValue2;
					TraceRt.WS((167986559));
					goto IL_0142;
				case 0:
					{
						Log.Info((string)(ZString.Format((string)("VKey: SetInputValue: {0}"), (EInputKey)((int)key))));
						return;
					}
					IL_0142:
					sInputValue2 = sInputValue;
					num3 = num2;
					dictionary2 = dictionary;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((117746226));
			goto IL_006e;
		}

		public static void SetInputValue(this VirtualInputComponent self, EInputKey key, bool b, bool tap = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_007e;
			IL_007e:
			num = 3;
			goto IL_000b;
			IL_000b:
			SInputValue value = default;
			SInputValue sInputValue = default;
			int num2 = default;
			Dictionary<int, SInputValue> dictionary = default;
			while (true)
			{
				Dictionary<int, SInputValue> dictionary2;
				int num3;
				SInputValue sInputValue2;
				switch (num)
				{
				case 0:
					value.InputKey = key;
					value.BoolValue = b;
					value.Tap = tap;
					dictionary2 = ((VirtualInputComponent)(self)).InputValues;
					num3 = (int)key;
					sInputValue2 = value;
					if (TraceRt.On)
					{
						sInputValue = sInputValue2;
						num2 = num3;
						dictionary = dictionary2;
						num = 4;
						continue;
					}
					goto IL_0109;
				case 4:
					dictionary2 = dictionary;
					num3 = num2;
					sInputValue2 = sInputValue;
					TraceRt.WS((257015122));
					goto IL_0109;
				case 3:
					Log.Info((string)(ZString.Format((string)("VKey: SetInputValue: {0} {1} {2}"), (EInputKey)((int)key), (string)(b.ToString()), (string)(tap.ToString()))));
					if (!((VirtualInputComponent)(self)).InputValues.TryGetValue((int)key, out value))
					{
						value = default;
					}
					num = 0;
					continue;
				case 2:
					{
						dictionary[num2] = sInputValue;
						return;
					}
					IL_0109:
					sInputValue = sInputValue2;
					num2 = num3;
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E2((388124695), (b ? 1 : 0), (tap ? 1 : 0));
			goto IL_007e;
		}

		public static bool TryGetInputValue(this VirtualInputComponent self, EInputKey key, out SInputValue value)
		{
						goto __obf_state_35_default;
			__obf_state_35_3:
				if (self.Debug)
				{
					goto __obf_state_35_0;
				}
				goto IL_0081;
			__obf_state_35_default:
				if (key == self.DebugKey)
				{
					goto __obf_state_35_3;
				}
				goto IL_0081;
			__obf_state_35_0:
				value = new SInputValue
				{
					BoolValue = ((byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0)
				};
				return (byte)(1) != 0;
			__obf_state_35_2:
				{
					return ((VirtualInputComponent)(self)).InputValues.TryGetValue((int)key, out value);
				}
			IL_0081:
				goto __obf_state_35_2;


		}
	}
}
