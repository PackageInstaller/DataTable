namespace VGame.Battle.Function
{
	public static class BParamUtility
	{
		public static void RemoveReadonlyParam(this IBlackboard self, List<string> ignore = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 1:
			{
				List<string> list = new List<string>();
				Dictionary<string, Variable>.Enumerator enumerator = ((IBlackboard)(self)).variables.GetEnumerator();
				try
				{
					KeyValuePair<string, Variable> current = default;
					object obj2 = default;
					List<string> list3 = default;
					while (true)
					{
						IL_00a1:
						num = 4;
						while (true)
						{
							List<string> list2;
							object obj;
							switch (num)
							{
							case 3:
								if (ignore.Contains(current.Key))
								{
									break;
								}
								goto IL_0103;
							default:
								current = enumerator.Current;
								if (!current.Value.isReadonly)
								{
									break;
								}
								if (ignore != null)
								{
									num = 3;
									continue;
								}
								goto IL_0103;
							case 5:
								list2 = list;
								obj = current.Key;
								if (TraceRt.On)
								{
									obj2 = obj;
									list3 = list2;
									num = 0;
									continue;
								}
								goto IL_013a;
							case 2:
								list3.Add((string)obj2);
								break;
							case 4:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_006d;
							case 0:
								{
									list2 = list3;
									obj = obj2;
									TraceRt.WS((75854338));
									goto IL_013a;
								}
								IL_0103:
								num = 5;
								continue;
								IL_013a:
								obj2 = obj;
								list3 = list2;
								num = 2;
								continue;
							}
							goto IL_00a1;
							continue;
							end_IL_006d:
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
				switch (0)
				{
				default:
				{
					List<string>.Enumerator enumerator2 = list.GetEnumerator();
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
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 0;
									continue;
								}
								break;
							}
							string current2 = enumerator2.Current;
							((IBlackboard)(self)).RemoveVariable((string)(current2));
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
				}
				}
			}
			}
			TraceRt.E0((242962790));
			goto IL_003a;
		}

		public static void SetToBlackboard(string name, BParam bParam, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 17;
				goto IL_0009;
			}
			goto IL_02c5;
			IL_02c5:
			num = 10;
			goto IL_0009;
			IL_0009:
			BListInt bListInt = default;
			BSingle bSingle = default;
			BInt bInt = default;
			BString bString = default;
			BBool bBool = default;
			BFP bFP = default;
			BListSkillID bListSkillID = default;
			BSkillID bSkillID = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					bListInt = bParam as BListInt;
					num = ((bListInt != null) ? 11 : 7);
					continue;
				case 5:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BSingle)(bSingle)).Value));
					return;
				case 14:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BInt)(bInt)).Value));
					return;
				case 6:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BString)(bString)).Value));
					return;
				case 4:
					bInt = bParam as BInt;
					num = ((bInt == null) ? 15 : 14);
					continue;
				case 16:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BBool)(bBool)).Value));
					return;
				case 7:
					bBool = bParam as BBool;
					num = ((bBool == null) ? 12 : 16);
					continue;
				case 1:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BFP)(bFP)).Value));
					return;
				case 8:
					bFP = bParam as BFP;
					num = ((bFP != null) ? 1 : 9);
					continue;
				case 11:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BListInt)(bListInt)).Value));
					return;
				case 0:
					bListSkillID = bParam as BListSkillID;
					if (bListSkillID == null)
					{
						return;
					}
					num = 13;
					continue;
				case 2:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BSkillID)(bSkillID)).Value));
					return;
				case 18:
					bString = bParam as BString;
					num = ((bString != null) ? 6 : 8);
					continue;
				case 10:
					if (bParam != null)
					{
						num = 3;
						continue;
					}
					return;
				case 12:
					bSkillID = bParam as BSkillID;
					num = ((bSkillID != null) ? 2 : 0);
					continue;
				case 3:
					if (!string.IsNullOrEmpty(name))
					{
						num = 4;
						continue;
					}
					return;
				case 15:
					bSingle = bParam as BSingle;
					num = ((bSingle != null) ? 5 : 18);
					continue;
				case 13:
					((IBlackboard)(blackboard)).SetVariableValue((string)(name), (((BListSkillID)(bListSkillID)).Value));
					return;
				}
				break;
			}
			TraceRt.E0((238222931));
			goto IL_02c5;
		}

		public static void SetToBlackboard(List<BParam> bParams, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0009;
			}
			goto IL_003a;
			IL_003a:
			num = 1;
			goto IL_0009;
			IL_0009:
			BParam current = default;
			BString bString = default;
			int num4 = default;
			Variable<string> variable3 = default;
			BParam current2 = default;
			BListInt bListInt = default;
			int num6 = default;
			Variable<List<int>> variable5 = default;
			BSingle bSingle = default;
			BSkillID bSkillID = default;
			int num15 = default;
			Variable<int> variable18 = default;
			Variable<int> variable16 = default;
			Variable<FP> variable22 = default;
			int num19 = default;
			Variable<int> variable7 = default;
			int num8 = default;
			BListSkillID bListSkillID = default;
			int num13 = default;
			Variable<List<int>> variable13 = default;
			Variable<List<int>> variable14 = default;
			int num7 = default;
			Variable<float> variable6 = default;
			Variable<bool> variable10 = default;
			int num11 = default;
			int num16 = default;
			Variable<List<int>> variable19 = default;
			Variable<int> variable2 = default;
			int num3 = default;
			BInt bInt = default;
			BBool bBool = default;
			BFP bFP = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (bParams != null)
					{
						goto IL_001e;
					}
					return;
				case 0:
				{
					List<BParam>.Enumerator enumerator = bParams.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00cb:
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									if (current is BFP)
									{
										num = 3;
										continue;
									}
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_006a;
									}
									num = 1;
									continue;
								case 0:
									MemoryPackInitializer.EnsureFpFormatterRegistered();
									goto end_IL_006a;
								case 3:
									if (!string.IsNullOrEmpty(((BParam)(current)).Name))
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_00cb;
								continue;
								end_IL_006a:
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
					switch (0)
					{
					default:
						enumerator = bParams.GetEnumerator();
						try
						{
							while (true)
							{
								num = 15;
								while (true)
								{
									Variable<string> variable4;
									int num5;
									Variable<List<int>> variable20;
									int num17;
									Variable<int> variable15;
									Variable<int> variable17;
									int num14;
									Variable<FP> variable21;
									int num18;
									Variable<int> variable24;
									int num21;
									Variable<List<int>> variable11;
									Variable<List<int>> variable12;
									int num12;
									Variable<float> variable8;
									int num9;
									Variable<List<int>> variable23;
									int num20;
									Variable<int> variable;
									int num2;
									Variable<bool> variable9;
									int num10;
									switch (num)
									{
									case 30:
										variable4 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bString)).Name), (string)(((BString)(bString)).Value));
										num5 = ExprUtility.Xor((-2097817526), (-2097817525));
										if (TraceRt.On)
										{
											num4 = num5;
											variable3 = variable4;
											num = 18;
											continue;
										}
										goto IL_079a;
									default:
										current2 = enumerator.Current;
										if (!string.IsNullOrEmpty(((BParam)(current2)).Name))
										{
											num = 17;
											continue;
										}
										break;
									case 26:
										variable20 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bListInt)).Name), (List<int>)(((BListInt)(bListInt)).Value));
										num17 = 1;
										if (TraceRt.On)
										{
											num6 = num17;
											variable5 = variable20;
											num = 36;
											continue;
										}
										goto IL_07da;
									case 13:
										variable3.isReadonly = (byte)num4 != 0;
										break;
									case 22:
										bSingle = current2 as BSingle;
										num = ((bSingle == null) ? 28 : 5);
										continue;
									case 11:
										variable15 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bSkillID)).Name), (((BSkillID)(bSkillID)).Value));
										variable17 = variable15;
										num14 = 1;
										if (TraceRt.On)
										{
											num15 = num14;
											variable18 = variable17;
											variable16 = variable15;
											num = 1;
											continue;
										}
										goto IL_081c;
									case 20:
										variable21 = variable22;
										num18 = TraceRt.WI((num19), (355152521));
										goto IL_07ba;
									case 28:
										bString = current2 as BString;
										num = ((bString == null) ? 23 : 30);
										continue;
									case 3:
										variable24 = variable7;
										num21 = TraceRt.WI((num8), (237427330));
										goto IL_083e;
									case 24:
										variable11 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bListSkillID)).Name), (List<int>)(((BListSkillID)(bListSkillID)).Value));
										variable12 = variable11;
										num12 = 1;
										if (TraceRt.On)
										{
											num13 = num12;
											variable13 = variable12;
											variable14 = variable11;
											num = 6;
											continue;
										}
										goto IL_0860;
									case 5:
										variable8 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bSingle)).Name), (((BSingle)(bSingle)).Value));
										num9 = 1;
										if (TraceRt.On)
										{
											num7 = num9;
											variable6 = variable8;
											num = 0;
											continue;
										}
										goto IL_077a;
									case 32:
										bListInt = current2 as BListInt;
										num = ((bListInt != null) ? 26 : 9);
										continue;
									case 16:
										variable10.isReadonly = (byte)num11 != 0;
										break;
									case 15:
										if (!enumerator.MoveNext())
										{
											return;
										}
										num = 31;
										continue;
									case 33:
										variable23 = variable14;
										variable13.isReadonly = (byte)num13 != 0;
										num20 = 1;
										if (TraceRt.On)
										{
											num16 = num20;
											variable19 = variable23;
											num = 34;
											continue;
										}
										goto IL_0882;
									case 0:
										variable8 = variable6;
										num9 = TraceRt.WI((num7), (489730855));
										goto IL_077a;
									case 27:
										variable = variable2;
										num2 = TraceRt.WI((num3), (426827915));
										goto IL_075a;
									case 17:
										((IBlackboard)(blackboard)).RemoveVariable((string)(((BParam)(current2)).Name));
										bInt = current2 as BInt;
										num = ((bInt != null) ? 12 : 22);
										continue;
									case 29:
										variable24 = variable16;
										variable18.isReadonly = (byte)num15 != 0;
										num21 = 1;
										if (TraceRt.On)
										{
											num8 = num21;
											variable7 = variable24;
											num = 3;
											continue;
										}
										goto IL_083e;
									case 25:
										variable22.isReadonly = (byte)num19 != 0;
										break;
									case 8:
										variable9 = variable10;
										num10 = TraceRt.WI((num11), (10697539));
										goto IL_07fa;
									case 9:
										bBool = current2 as BBool;
										num = ((bBool != null) ? 4 : 14);
										continue;
									case 23:
										bFP = current2 as BFP;
										num = ((bFP != null) ? 21 : 32);
										continue;
									case 18:
										variable4 = variable3;
										num5 = TraceRt.WI((num4), (421850796));
										goto IL_079a;
									case 14:
										bSkillID = current2 as BSkillID;
										num = ((bSkillID != null) ? 11 : 19);
										continue;
									case 34:
										variable23 = variable19;
										num20 = TraceRt.WI((num16), (524446688));
										goto IL_0882;
									case 21:
										variable21 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bFP)).Name), (((BFP)(bFP)).Value));
										num18 = 1;
										if (TraceRt.On)
										{
											num19 = num18;
											variable22 = variable21;
											num = 20;
											continue;
										}
										goto IL_07ba;
									case 36:
										variable20 = variable5;
										num17 = TraceRt.WI((num6), (508023358));
										goto IL_07da;
									case 7:
										variable19.isSkillID = (byte)num16 != 0;
										break;
									case 6:
										variable11 = variable14;
										variable12 = variable13;
										num12 = TraceRt.WI((num13), (291861791));
										goto IL_0860;
									case 1:
										variable15 = variable16;
										variable17 = variable18;
										num14 = TraceRt.WI((num15), (106568359));
										goto IL_081c;
									case 10:
										variable2.isReadonly = (byte)num3 != 0;
										break;
									case 4:
										variable9 = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bBool)).Name), ((((BBool)(bBool)).Value ? ((byte)1) : ((byte)0))) != 0);
										num10 = 1;
										if (TraceRt.On)
										{
											num11 = num10;
											variable10 = variable9;
											num = 8;
											continue;
										}
										goto IL_07fa;
									case 19:
										bListSkillID = current2 as BListSkillID;
										if (bListSkillID != null)
										{
											num = 24;
											continue;
										}
										break;
									case 37:
										variable7.isSkillID = (byte)num8 != 0;
										break;
									case 2:
										variable6.isReadonly = (byte)num7 != 0;
										break;
									case 35:
										variable5.isReadonly = (byte)num6 != 0;
										break;
									case 12:
										{
											variable = ((IBlackboard)(blackboard)).AddVariable((string)(((BParam)(bInt)).Name), (((BInt)(bInt)).Value));
											num2 = 1;
											if (TraceRt.On)
											{
												num3 = num2;
												variable2 = variable;
												num = 27;
												continue;
											}
											goto IL_075a;
										}
										IL_079a:
										num4 = num5;
										variable3 = variable4;
										num = 13;
										continue;
										IL_077a:
										num7 = num9;
										variable6 = variable8;
										num = 2;
										continue;
										IL_0860:
										num13 = num12;
										variable13 = variable12;
										variable14 = variable11;
										num = 33;
										continue;
										IL_083e:
										num8 = num21;
										variable7 = variable24;
										num = 37;
										continue;
										IL_07fa:
										num11 = num10;
										variable10 = variable9;
										num = 16;
										continue;
										IL_07ba:
										num19 = num18;
										variable22 = variable21;
										num = 25;
										continue;
										IL_075a:
										num3 = num2;
										variable2 = variable;
										num = 10;
										continue;
										IL_07da:
										num6 = num17;
										variable5 = variable20;
										num = 35;
										continue;
										IL_0882:
										num16 = num20;
										variable19 = variable23;
										num = 7;
										continue;
										IL_081c:
										num15 = num14;
										variable18 = variable17;
										variable16 = variable15;
										num = 29;
										continue;
									}
									break;
								}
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
				}
				break;
				IL_001e:
				num = 0;
			}
			TraceRt.E0((3810525));
			goto IL_003a;
		}

		public static void SetToInstance(List<BParam> bParams, object instance)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0023;
			IL_0023:
			num = 0;
			goto IL_0009;
			IL_0009:
			switch (num)
			{
			case 0:
			{
				Type type = instance.GetType();
				List<BParam>.Enumerator enumerator = bParams.GetEnumerator();
				try
				{
					BFP bFP = default;
					BParam current = default;
					FieldInfo field4 = default;
					FieldInfo field2 = default;
					FieldInfo field = default;
					BSingle bSingle = default;
					FieldInfo field3 = default;
					BString bString = default;
					BInt bInt = default;
					while (true)
					{
						num = 6;
						while (true)
						{
							switch (num)
							{
							case 22:
								bFP = current as BFP;
								if (bFP == null)
								{
									break;
								}
								num = 20;
								continue;
							case 28:
								field4.SetValue(instance, ((BFP)(bFP)).Value);
								break;
							case 15:
								if (field4.FieldType != typeof(string))
								{
									goto IL_03b4;
								}
								num = 28;
								continue;
							default:
								current = enumerator.Current;
								if (!string.IsNullOrEmpty(((BParam)(current)).Name))
								{
									num = 24;
									continue;
								}
								break;
							case 23:
								if (!field2.FieldType.IsEnum)
								{
									num = 27;
									continue;
								}
								goto IL_0457;
							case 17:
								field = type.GetField(((BParam)(bSingle)).Name, (BindingFlags)(20));
								if (!(field == null))
								{
									num = 1;
									continue;
								}
								goto IL_0498;
							case 0:
								if (field3.FieldType != typeof(string))
								{
									goto IL_05aa;
								}
								num = 25;
								continue;
							case 26:
								field.SetValue(instance, (FP)(((BSingle)(bSingle)).Value));
								break;
							case 19:
								field3 = type.GetField(((BParam)(bString)).Name, (BindingFlags)(20));
								if (!(field3 == null))
								{
									num = 0;
									continue;
								}
								goto IL_05aa;
							case 12:
								field2 = type.GetField(((BParam)(bInt)).Name, (BindingFlags)ExprUtility.Multiply((-875938825), (1760768908)));
								if (!(field2 == null))
								{
									num = 4;
									continue;
								}
								goto IL_0178;
							case 11:
								num = ((field.FieldType == typeof(FP)) ? 26 : 2);
								continue;
							case 3:
								num = ((field2.FieldType == typeof(bool)) ? 8 : 14);
								continue;
							case 8:
								field2.SetValue(instance, (uint)((BInt)(bInt)).Value > (uint)(0));
								break;
							case 13:
								bString = current as BString;
								num = ((bString == null) ? 22 : 19);
								continue;
							case 24:
								bInt = current as BInt;
								num = ((bInt != null) ? 12 : 9);
								continue;
							case 9:
								bSingle = current as BSingle;
								num = ((bSingle != null) ? 17 : 13);
								continue;
							case 27:
								if (field2.FieldType != typeof(bool))
								{
									goto IL_0178;
								}
								goto IL_0457;
							case 1:
								if (field.FieldType != typeof(float))
								{
									num = 7;
									continue;
								}
								goto IL_01b2;
							case 6:
								if (enumerator.MoveNext())
								{
									num = 18;
									continue;
								}
								return;
							case 7:
								if (!(field.FieldType != typeof(FP)))
								{
									goto IL_01b2;
								}
								goto IL_0498;
							case 10:
								Log.Error((string)(ZString.Format((string)("参数错误：name = {0}, type = int/Enum/Bool"), (string)(((BParam)(bInt)).Name))));
								break;
							case 16:
								Log.Error((string)(ZString.Format((string)("参数错误：name = {0}, type = string"), (string)(((BParam)(bFP)).Name))));
								break;
							case 5:
								Log.Error((string)(ZString.Format((string)("参数错误：name = {0}, type = float"), (string)(((BParam)(bSingle)).Name))));
								break;
							case 20:
								field4 = type.GetField(((BParam)(bFP)).Name, (BindingFlags)(20));
								if (!(field4 == null))
								{
									num = 15;
									continue;
								}
								goto IL_03b4;
							case 21:
								Log.Error((string)(ZString.Format((string)("参数错误：name = {0}, type = string"), (string)(((BParam)(bString)).Name))));
								break;
							case 25:
								field3.SetValue(instance, ((BString)(bString)).Value);
								break;
							case 4:
								if (field2.FieldType != typeof(int))
								{
									num = 23;
									continue;
								}
								goto IL_0457;
							case 14:
								field2.SetValue(instance, ((BInt)(bInt)).Value);
								break;
							case 2:
								{
									field.SetValue(instance, ((BSingle)(bSingle)).Value);
									break;
								}
								IL_0178:
								num = 10;
								continue;
								IL_01b2:
								num = 11;
								continue;
								IL_05aa:
								num = 21;
								continue;
								IL_03b4:
								num = 16;
								continue;
								IL_0498:
								num = 5;
								continue;
								IL_0457:
								num = 3;
								continue;
							}
							break;
						}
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
			TraceRt.E0((ExprUtility.Xor((1616681953), (1876899823))));
			goto IL_0023;
		}

		public static void SetToBlackboard(Dictionary<string, object> paramList, IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 1;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if (paramList != null)
					{
						goto IL_003e;
					}
					return;
				case 2:
				{
					Dictionary<string, object>.Enumerator enumerator = paramList.GetEnumerator();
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
							KeyValuePair<string, object> current = enumerator.Current;
							((IBlackboard)(blackboard)).SetVariableValue((string)(current.Key), (current.Value));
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
				IL_003e:
				num = 2;
			}
			TraceRt.E0((285259120));
			goto IL_001c;
		}
	}
}
