namespace VGame.Battle.Model
{
	internal static class CSubSkillOverrideSupport
	{
		internal static List<cfg.common.BParam> CloneBParams(List<cfg.common.BParam> source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0044;
			IL_0044:
			num = 1;
			goto IL_0008;
			IL_0008:
			List<cfg.common.BParam> list3 = default;
			object obj = default;
			List<cfg.common.BParam> list2 = default;
			cfg.common.BParam current = default;
			List<cfg.common.BParam> list6 = default;
			object obj4 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (source != null)
					{
						goto IL_005d;
					}
					return null;
				case 2:
				{
					List<cfg.common.BParam> list = new List<cfg.common.BParam>(source.Count);
					List<cfg.common.BParam>.Enumerator enumerator = source.GetEnumerator();
					try
					{
						while (true)
						{
							num = 4;
							while (true)
							{
								List<cfg.common.BParam> list4;
								object obj2;
								List<cfg.common.BParam> list5;
								object obj3;
								switch (num)
								{
								case 6:
									list4 = list3;
									obj2 = obj;
									TraceRt.WS((425260734));
									goto IL_0154;
								case 0:
									list5 = list2;
									obj3 = ((cfg.common.BParam)(current)).DeepClone();
									goto IL_0136;
								case 3:
									list4 = list6;
									obj2 = obj4;
									if (TraceRt.On)
									{
										obj = obj2;
										list3 = list4;
										num = 6;
										continue;
									}
									goto IL_0154;
								case 4:
									if (enumerator.MoveNext())
									{
										num = 5;
										continue;
									}
									return list;
								case 2:
									list5 = list2;
									obj3 = null;
									goto IL_0136;
								case 1:
									break;
								default:
									{
										current = enumerator.Current;
										if (current == null)
										{
											list2 = list;
											num = 2;
										}
										else
										{
											list2 = list;
											num = 0;
										}
										continue;
									}
									IL_0154:
									obj = obj2;
									list3 = list4;
									num = 1;
									continue;
									IL_0136:
									obj4 = obj3;
									list6 = list5;
									num = 3;
									continue;
								}
								break;
							}
							list3.Add((cfg.common.BParam)obj);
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
				IL_005d:
				num = 2;
			}
			TraceRt.E0((ExprUtility.Add((1744361112), (-1596750873))));
			goto IL_0044;
		}

		internal static List<T> CloneList<T>(List<T> source)
		{
			if (source != null)
			{
				return new List<T>(source);
			}
			return null;
		}

		internal static bool ListEquals<T>(List<T> left, List<T> right)
		{
			if (left != right)
			{
				if (left != null && right != null && left.Count == right.Count)
				{
					return left.SequenceEqual(right);
				}
				return (byte)(0) != 0;
			}
			return (byte)(1) != 0;
		}

		internal static bool BParamListsEqual(List<cfg.common.BParam> left, List<cfg.common.BParam> right)
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 5:
					num = ((num2 < left.Count) ? 4 : 2);
					break;
				case 9:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					if (left == right)
					{
						num = 9;
						break;
					}
					if (left != null && right != null)
					{
						num = 7;
						break;
					}
					goto IL_005d;
				case 7:
					if (left.Count == right.Count)
					{
						num = 1;
						break;
					}
					goto IL_005d;
				case 1:
					num2 = 0;
					goto IL_0124;
				case 4:
					num = (CSubSkillOverrideSupport.BParamEquals((cfg.common.BParam)(left[num2]), (cfg.common.BParam)(right[num2])) ? 8 : 3);
					break;
				case 8:
					num2 += 1;
					goto IL_0124;
				case 2:
					{
						return (byte)(1) != 0;
					}
					IL_0124:
					num = 5;
					break;
					IL_005d:
					num = 0;
					break;
				}
			}
		}

		private static bool BParamEquals(cfg.common.BParam left, cfg.common.BParam right)
		{
			int num = 28;
			cfg.common.BListInt bListInt2 = default;
			cfg.common.BString bString2 = default;
			cfg.common.BSingle bSingle = default;
			cfg.common.BFP bFP = default;
			cfg.common.BFP bFP2 = default;
			cfg.common.BSingle bSingle2 = default;
			cfg.common.BInt bInt2 = default;
			cfg.common.BListSkillID bListSkillID = default;
			cfg.common.BSkillID bSkillID = default;
			cfg.common.BString bString = default;
			cfg.common.BListSkillID bListSkillID2 = default;
			cfg.common.BBool bBool = default;
			cfg.common.BBool bBool2 = default;
			cfg.common.BSkillID bSkillID2 = default;
			cfg.common.BListInt bListInt = default;
			cfg.common.BInt bInt = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					bListInt2 = right as cfg.common.BListInt;
					if (bListInt2 == null)
					{
						goto IL_0454;
					}
					num = 12;
					break;
				case 22:
					bString2 = left as cfg.common.BString;
					num = ((bString2 != null) ? 25 : 0);
					break;
				case 24:
					bSingle = right as cfg.common.BSingle;
					if (bSingle == null)
					{
						goto IL_0454;
					}
					num = 6;
					break;
				default:
					if (left == right)
					{
						num = 29;
						break;
					}
					if (left != null && right != null)
					{
						num = 20;
						break;
					}
					goto IL_00a1;
				case 19:
					if (((cfg.common.BParam)(left)).Name != ((cfg.common.BParam)(right)).Name)
					{
						goto IL_00a1;
					}
					num = 5;
					break;
				case 8:
					return (byte)(0) != 0;
				case 29:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					return (((cfg.common.BFP)(bFP)).Value) == (((cfg.common.BFP)(bFP2)).Value);
				case 6:
					return ((cfg.common.BSingle)(bSingle2)).Value.Equals(((cfg.common.BSingle)(bSingle)).Value);
				case 16:
					bInt2 = right as cfg.common.BInt;
					if (bInt2 == null)
					{
						goto IL_0454;
					}
					num = 10;
					break;
				case 0:
					bListSkillID = left as cfg.common.BListSkillID;
					num = ((bListSkillID == null) ? 3 : 2);
					break;
				case 3:
					bSkillID = left as cfg.common.BSkillID;
					if (bSkillID != null)
					{
						num = 4;
						break;
					}
					goto IL_0454;
				case 14:
					bFP2 = right as cfg.common.BFP;
					if (bFP2 != null)
					{
						num = 13;
						break;
					}
					goto IL_0454;
				case 27:
					return ((cfg.common.BString)(bString2)).Value == ((cfg.common.BString)(bString)).Value;
				case 11:
					return CSubSkillOverrideSupport.ListEquals((List<int>)(((cfg.common.BListSkillID)(bListSkillID)).Value), (List<int>)(((cfg.common.BListSkillID)(bListSkillID2)).Value));
				case 17:
					bSingle2 = left as cfg.common.BSingle;
					num = ((bSingle2 != null) ? 24 : 22);
					break;
				case 1:
					return ((cfg.common.BBool)(bBool)).Value == ((cfg.common.BBool)(bBool2)).Value;
				case 9:
					return ((cfg.common.BSkillID)(bSkillID)).Value == ((cfg.common.BSkillID)(bSkillID2)).Value;
				case 2:
					bListSkillID2 = right as cfg.common.BListSkillID;
					if (bListSkillID2 != null)
					{
						num = 11;
						break;
					}
					goto IL_0454;
				case 7:
					bBool2 = right as cfg.common.BBool;
					if (bBool2 == null)
					{
						goto IL_0454;
					}
					num = 1;
					break;
				case 12:
					return CSubSkillOverrideSupport.ListEquals((List<int>)(((cfg.common.BListInt)(bListInt)).Value), (List<int>)(((cfg.common.BListInt)(bListInt2)).Value));
				case 5:
					bBool = left as cfg.common.BBool;
					num = ((bBool == null) ? 26 : 7);
					break;
				case 10:
					return ((cfg.common.BInt)(bInt)).Value == ((cfg.common.BInt)(bInt2)).Value;
				case 15:
					bListInt = left as cfg.common.BListInt;
					num = ((bListInt != null) ? 18 : 17);
					break;
				case 21:
					return (byte)(0) != 0;
				case 25:
					bString = right as cfg.common.BString;
					if (bString == null)
					{
						goto IL_0454;
					}
					num = 27;
					break;
				case 4:
					bSkillID2 = right as cfg.common.BSkillID;
					if (bSkillID2 == null)
					{
						goto IL_0454;
					}
					num = 9;
					break;
				case 20:
					if (!(left.GetType() != right.GetType()))
					{
						num = 19;
						break;
					}
					goto IL_00a1;
				case 23:
					bInt = left as cfg.common.BInt;
					num = ((bInt == null) ? 15 : 16);
					break;
				case 26:
					{
						bFP = left as cfg.common.BFP;
						num = ((bFP != null) ? 14 : 23);
						break;
					}
					IL_0454:
					num = 21;
					break;
					IL_00a1:
					num = 8;
					break;
				}
			}
		}
	}
}
