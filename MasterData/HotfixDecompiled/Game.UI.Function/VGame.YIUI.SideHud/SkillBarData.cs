namespace VGame.YIUI.SideHud
{
	public static class SkillBarData
	{
		public struct Runtime
		{
			public bool AttrInsufficient;

			public int CurCharge;

			public int CostCharge;

			public int UseCount;
		}

		public static BattleWorldSnapshot ReadSnapshot()
		{
			int num = 3;
			Scene scene = default;
			object obj2 = default;
			while (true)
			{
				object obj3;
				switch (num)
				{
				case 1:
					obj3 = ((Scene)(scene)).CurrentScene();
					goto IL_0054;
				case 2:
					obj3 = null;
					goto IL_0054;
				case 0:
					{
						object obj = obj2;
						TraceRt.ViewEnter((292012536));
						BattleWorldSnapshot result = BattleWorldView.Read((Scene)(obj));
						TraceRt.ViewExit();
						return result;
					}
					IL_0054:
					obj2 = obj3;
					num = 0;
					continue;
				}
				Scene clientScene = YIUIComponent.ClientScene;
				if (clientScene == null)
				{
					scene = clientScene;
					num = 2;
				}
				else
				{
					scene = clientScene;
					num = 1;
				}
			}
		}

		public unsafe static bool TryResolve(BattleWorldSnapshot snap, int skillStart, int skillCount, int pskillId, int level, out Runtime result)
		{
			int num = 1;
			int num4 = default;
			ref BattleWorldSkill reference = default;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0074;
				case 5:
					if (reference.SkillId == pskillId)
					{
						num = 2;
						break;
					}
					goto IL_018b;
				case 7:
					if (skillCount <= ExprUtility.Multiply((-1691519837), (0)) || pskillId == 0)
					{
						goto IL_0131;
					}
					num = 10;
					break;
				case 3:
					num = ((num4 >= num3) ? 0 : 12);
					break;
				case 4:
					return (byte)(0) != 0;
				case 2:
					num = ((reference.Level == level) ? 6 : 13);
					break;
				case 13:
					if (num2 < 0)
					{
						num2 = num4;
					}
					goto IL_018b;
				case 12:
					reference = ref ((BattleWorldSnapshot)(snap)).SkillAt((num4));
					if (reference.SourceType == (EPSkillSourceType)3)
					{
						num = 5;
						break;
					}
					goto IL_018b;
				case 6:
					SkillBarData.Copy(in *(BattleWorldSkill*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reference)), ref result);
					return (byte)(1) != 0;
				default:
					result = default;
					if (snap != null)
					{
						num = 7;
						break;
					}
					goto IL_0131;
				case 11:
					return (byte)(0) != 0;
				case 0:
					num = ((num2 < 0) ? 4 : 8);
					break;
				case 10:
					num3 = skillStart + skillCount;
					num2 = -1;
					num4 = skillStart;
					goto IL_0074;
				case 8:
					{
						SkillBarData.Copy(in *(BattleWorldSkill*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref ((BattleWorldSnapshot)(snap)).SkillAt((num2)))), ref result);
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0074:
					num = 3;
					break;
					IL_018b:
					num = 9;
					break;
					IL_0131:
					num = 11;
					break;
				}
			}
		}

		private static void Copy(in BattleWorldSkill skill, ref Runtime result)
		{
			result.AttrInsufficient = skill.AttrInsufficient;
			result.CurCharge = skill.CurCharge;
			result.CostCharge = skill.CostCharge;
			result.UseCount = skill.UseCount;
		}

		public static bool HasRuntimeSkills(BattleWorldSnapshot snap, int skillStart, int skillCount)
		{
			int num;
			if (snap != null)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_00ec;
			IL_00ec:
			num = 1;
			goto IL_000b;
			IL_000b:
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((((BattleWorldSnapshot)(snap)).SkillAt((num2)).SourceType != (EPSkillSourceType)3) ? 3 : 5);
					continue;
				case 0:
					num3 = ExprUtility.Add((skillStart), (skillCount));
					num2 = skillStart;
					goto IL_006b;
				case 5:
					return (byte)(1) != 0;
				case 6:
					num = ((num2 >= num3) ? 4 : 7);
					continue;
				case 3:
					num2 += 1;
					goto IL_006b;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_006b:
					num = 6;
					continue;
				}
				if (skillCount <= 0)
				{
					break;
				}
				num = 0;
			}
			goto IL_00ec;
		}

		public unsafe static void BuildBar(BattleWorldSnapshot snap, in BattleWorldUnit unit, List<Item_SkillBar_SkillData> skills, out Item_SkillBar_SkillData ultimate, string logTag)
		{
			switch (0)
			{
			default:
			{
				skills.Clear();
				ultimate = default;
				int style = unit.Style;
				Dictionary<int, CNumericSkill> dictionary = default;
				VGame.Core.Pool.PooledObject<Dictionary<int, CNumericSkill>> pooledObject = VGame.Core.Pool.DictionaryPool<int, CNumericSkill>.Get(out dictionary);
				try
				{
					int num = 10;
					ref BattleWorldSkill reference = default;
					int num3 = default;
					CNumericSkill cNumericSkill2 = default;
					ECharacterPassiveType eCharacterPassiveType2 = default;
					int num4 = default;
					CNumericSkill cNumericSkill3 = default;
					CNumericSkill value3 = default;
					int num2 = default;
					HashSet<int> hashSet = default;
					TeamPresetComponent teamPresetComponent = default;
					List<CNumericSkill> list = default;
					CNumericSkill current = default;
					ECharacterPassiveType eCharacterPassiveType = default;
					CNumericSkill value = default;
					KeyValuePair<int, CNumericSkill> current2 = default;
					CNumericSkill cNumericSkill = default;
					CNumericSkill current3 = default;
					while (true)
					{
						switch (num)
						{
						case 5:
							reference = ref ((BattleWorldSnapshot)(snap)).SkillAt((unit.SkillStart + num3));
							if (reference.SourceType == (EPSkillSourceType)3)
							{
								num = 14;
								break;
							}
							goto IL_02f6;
						default:
							cNumericSkill2 = null;
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_0180;
						case 11:
							if (eCharacterPassiveType2 == (ECharacterPassiveType)5)
							{
								goto IL_00a5;
							}
							num = 9;
							break;
						case 17:
							num4 = ((CNumericSkill)(cNumericSkill3)).PSkillID;
							if (num4 != 0)
							{
								num = 15;
								break;
							}
							goto IL_02f6;
						case 9:
							if (eCharacterPassiveType2 == (ECharacterPassiveType)(4))
							{
								num = 17;
								break;
							}
							goto IL_02f6;
						case 6:
							num3 = ExprUtility.Add((num3), (1));
							goto IL_0180;
						case 15:
							num = (dictionary.TryGetValue(num4, out value3) ? 0 : 8);
							break;
						case 12:
							cNumericSkill2 = cNumericSkill3;
							goto IL_02f6;
						case 8:
							dictionary[num4] = cNumericSkill3;
							goto IL_02f6;
						case 18:
							dictionary[num4] = cNumericSkill3;
							goto IL_02f6;
						case 2:
							eCharacterPassiveType2 = SkillBarData.SkillTypeOf((CNumericSkill)(cNumericSkill3));
							if (!((CNumericSkill)(cNumericSkill3)).BSuperSkill)
							{
								num = 11;
								break;
							}
							goto IL_00a5;
						case 4:
							if (((CNumericSkill)(cNumericSkill3)).UnlockValue < ((CNumericSkill)(cNumericSkill2)).UnlockValue)
							{
								goto IL_02f6;
							}
							goto IL_0302;
						case 0:
							if (((CNumericSkill)(cNumericSkill3)).UnlockValue >= ((CNumericSkill)(value3)).UnlockValue)
							{
								num = 18;
								break;
							}
							goto IL_02f6;
						case 1:
							num2 = ((TbConstant)(((Tables)(CfgManager.tables)).TbConstant)).RoleSkillUnlock;
							if (num2 < 0)
							{
								num = 3;
								break;
							}
							goto IL_036b;
						case 13:
							ultimate = SkillBarData.ToSkillData((CNumericSkill)(cNumericSkill2), (ECharacterPassiveType)(5), (((byte)(0))) != 0);
							goto IL_031d;
						case 3:
							num2 = 0;
							goto IL_036b;
						case 14:
							cNumericSkill3 = ((TBNumericSkill)(((Tables)(CfgManager.tables)).TBNumericSkill)).GetOrDefault((reference.SourceId));
							if (cNumericSkill3 != null)
							{
								num = 2;
								break;
							}
							goto IL_02f6;
						case 7:
							if (num3 >= unit.SkillCount)
							{
								if (cNumericSkill2 != null)
								{
									num = 13;
									break;
								}
								goto IL_031d;
							}
							num = 5;
							break;
						case 16:
							{
								VGame.Core.Pool.PooledObject<HashSet<int>> pooledObject2 = VGame.Core.Pool.HashSetPool<int>.Get(out hashSet);
								try
								{
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
										{
											if (((TeamPresetComponent)(teamPresetComponent)).numericSkillList.TryGetValue(new Vector2_Int(unit.ConfigId, style), out var value2))
											{
												list = value2;
											}
											goto IL_03ff;
										}
										default:
											list = null;
											teamPresetComponent = ((Entity)(YIUIComponent.ClientScene)).GetComponent<TeamPresetComponent>();
											if (teamPresetComponent != null)
											{
												num = 2;
												continue;
											}
											goto IL_03ff;
										case 1:
											{
												List<CNumericSkill>.Enumerator enumerator = list.GetEnumerator();
												try
												{
													while (true)
													{
														IL_054d:
														num = 4;
														while (true)
														{
															switch (num)
															{
															case 4:
																if (!enumerator.MoveNext())
																{
																	goto end_IL_041d;
																}
																num = 5;
																continue;
															case 6:
																skills.Add(SkillBarData.ToSkillData((CNumericSkill)(current), (ECharacterPassiveType)(ExprUtility.Add((2018297415), (-2018297411))), (((byte)(1))) != 0));
																goto IL_05ce;
															case 10:
																ultimate = SkillBarData.ToSkillData((CNumericSkill)(current), (ECharacterPassiveType)(5), (((byte)(1))) != 0);
																break;
															case 9:
																if (eCharacterPassiveType == (ECharacterPassiveType)ExprUtility.Add((2018297415), (-2018297411)))
																{
																	num = 7;
																	continue;
																}
																break;
															case 0:
																if (((CNumericSkill)(current)).PSkillID != 0)
																{
																	num = 2;
																	continue;
																}
																break;
															case 1:
																num = (dictionary.TryGetValue(((CNumericSkill)(current)).PSkillID, out value) ? 8 : 6);
																continue;
															case 7:
																if (((HashSet<int>)(hashSet)).Add((((CNumericSkill)(current)).PSkillID)))
																{
																	num = 1;
																	continue;
																}
																break;
															case 8:
																skills.Add(SkillBarData.ToSkillData((CNumericSkill)(value), (ECharacterPassiveType)(ExprUtility.Add((2018297415), (-2018297411))), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0));
																goto IL_05ce;
															case 12:
																if (eCharacterPassiveType == (ECharacterPassiveType)5)
																{
																	goto IL_05da;
																}
																num = 9;
																continue;
															default:
																current = enumerator.Current;
																if (current != null)
																{
																	num = 0;
																	continue;
																}
																break;
															case 11:
																if (ultimate.ID == 0)
																{
																	num = 10;
																	continue;
																}
																break;
															case 2:
																eCharacterPassiveType = SkillBarData.SkillTypeOf((CNumericSkill)(current));
																if (!((CNumericSkill)(current)).BSuperSkill)
																{
																	num = 12;
																	continue;
																}
																goto IL_05da;
															case 3:
																{
																	if (skills.Count < num2)
																	{
																		break;
																	}
																	goto end_IL_041d;
																}
																IL_05ce:
																num = 3;
																continue;
																IL_05da:
																num = 11;
																continue;
															}
															goto IL_054d;
															continue;
															end_IL_041d:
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
												break;
											}
											IL_03ff:
											if (list != null)
											{
												num = 1;
												continue;
											}
											break;
										}
										break;
									}
									num = 0;
									while (true)
									{
										switch (num)
										{
										default:
											if (skills.Count < num2)
											{
												goto IL_06c5;
											}
											break;
										case 1:
										{
											Dictionary<int, CNumericSkill>.Enumerator enumerator2 = dictionary.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0738:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (enumerator2.MoveNext())
															{
																num = 2;
																continue;
															}
															goto end_IL_06df;
														default:
															current2 = enumerator2.Current;
															if (((HashSet<int>)(hashSet)).Add((current2.Key)))
															{
																num = 1;
																continue;
															}
															break;
														case 1:
															skills.Add(SkillBarData.ToSkillData((CNumericSkill)(current2.Value), (ECharacterPassiveType)(ExprUtility.Add((2018297415), (-2018297411))), (((byte)(0))) != 0));
															if (skills.Count < num2)
															{
																break;
															}
															goto end_IL_06df;
														}
														goto IL_0738;
														continue;
														end_IL_06df:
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
													((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											break;
										}
										}
										break;
										IL_06c5:
										num = 1;
									}
									while (true)
									{
										num = 4;
										while (true)
										{
											switch (num)
											{
											case 4:
												if (skills.Count < num2 && list != null)
												{
													switch (0)
													{
													}
													cNumericSkill = null;
													List<CNumericSkill>.Enumerator enumerator = list.GetEnumerator();
													try
													{
														while (true)
														{
															IL_0825:
															num = 3;
															while (true)
															{
																switch (num)
																{
																default:
																	current3 = enumerator.Current;
																	if (current3 != null)
																	{
																		num = 2;
																		continue;
																	}
																	break;
																case 6:
																	if (((CNumericSkill)(current3)).UnlockValue >= ((CNumericSkill)(cNumericSkill)).UnlockValue)
																	{
																		break;
																	}
																	goto IL_08f9;
																case 3:
																	if (enumerator.MoveNext())
																	{
																		num = 5;
																		continue;
																	}
																	goto end_IL_07e5;
																case 4:
																	if (!((HashSet<int>)(hashSet)).Contains((((CNumericSkill)(current3)).PSkillID)))
																	{
																		num = 1;
																		continue;
																	}
																	break;
																case 1:
																	if (!((CNumericSkill)(current3)).BSuperSkill)
																	{
																		num = 0;
																		continue;
																	}
																	break;
																case 0:
																	if (SkillBarData.SkillTypeOf((CNumericSkill)(current3)) != (ECharacterPassiveType)(4))
																	{
																		break;
																	}
																	if (cNumericSkill != null)
																	{
																		num = 6;
																		continue;
																	}
																	goto IL_08f9;
																case 2:
																	{
																		if (((CNumericSkill)(current3)).PSkillID != 0)
																		{
																			num = 4;
																			continue;
																		}
																		break;
																	}
																	IL_08f9:
																	cNumericSkill = current3;
																	break;
																}
																goto IL_0825;
																continue;
																end_IL_07e5:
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
													if (cNumericSkill != null)
													{
														num = 1;
														continue;
													}
												}
												num = 5;
												continue;
											case 3:
												skills.RemoveRange(num2, skills.Count - num2);
												goto IL_09ae;
											case 2:
												if (skills.Count < num2)
												{
													num = 0;
													continue;
												}
												return;
											case 5:
												if (skills.Count > num2)
												{
													num = 3;
													continue;
												}
												goto IL_09ae;
											case 0:
												{
													Log.Warning((string)(ZString.Format((string)("{0}技能数量不足 期望={1} 实际={2} vType={3} style={4} 技能槽={5}"), (string)(logTag), (num2), (skills.Count), (unit.ConfigId), (style), (unit.SkillCount))));
													return;
												}
												IL_09ae:
												num = 2;
												continue;
											}
											break;
										}
										skills.Add(SkillBarData.ToSkillData((CNumericSkill)(cNumericSkill), (ECharacterPassiveType)(4), (((byte)(1))) != 0));
										((HashSet<int>)(hashSet)).Add((((CNumericSkill)(cNumericSkill)).PSkillID));
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)pooledObject2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
							}
							IL_0180:
							num = 7;
							break;
							IL_031d:
							num = 1;
							break;
							IL_036b:
							num = 16;
							break;
							IL_00a5:
							if (cNumericSkill2 != null)
							{
								num = 4;
								break;
							}
							goto IL_0302;
							IL_02f6:
							num = 6;
							break;
							IL_0302:
							num = 12;
							break;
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
		}

		public unsafe static void FillRuntime(BattleWorldSnapshot snap, in BattleWorldUnit unit, List<Item_SkillBar_SkillData> skills, ref Item_SkillBar_SkillData ultimate)
		{
			int num2 = default;
						goto __obf_state_240_default;
			__obf_state_240_0:
				{
					Item_SkillBar_SkillData value = skills[num2];
					SkillBarData.FillOne((BattleWorldSnapshot)(snap), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref unit)), ref value);
					skills[num2] = value;
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_006a;
				}
			__obf_state_240_2:
				if (num2 < skills.Count)
				{
					goto __obf_state_240_0;
				}
				return;
			__obf_state_240_default:
				{
					SkillBarData.FillOne((BattleWorldSnapshot)(snap), in *(BattleWorldUnit*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref unit)), ref ultimate);
					num2 = 0;
					goto IL_006a;
				}
			IL_006a:
				goto __obf_state_240_2;


		}

		private unsafe static void FillOne(BattleWorldSnapshot snap, in BattleWorldUnit unit, ref Item_SkillBar_SkillData data)
		{
			int num = 4;
			Runtime runtime = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (data.ID == 0)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					data.CntKey = data.ID;
					if (!SkillBarData.TryResolve((BattleWorldSnapshot)(snap), (unit.SkillStart), (unit.SkillCount), (data.ID), (data.Level), out runtime))
					{
						return;
					}
					num = 2;
					break;
				case 1:
					data.isSilenced = unit.Silenced;
					num = (data.isLock ? 3 : 0);
					break;
				case 3:
					data.isInsufficient = (byte)(0) != 0;
					return;
				case 2:
					data.isInsufficient = runtime.AttrInsufficient;
					data.Charge = runtime.CurCharge;
					data.MaxCharge = runtime.CostCharge;
					data.Cnt = runtime.UseCount;
					return;
				}
			}
		}

		public static int IndexOfSkill(List<Item_SkillBar_SkillData> skills, int pskillId, int level)
		{
			int num2 = default;
						goto __obf_state_241_default;
			__obf_state_241_4:
				if (num2 < skills.Count)
				{
					goto __obf_state_241_3;
				}
				return -1;
			__obf_state_241_0:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0056;
			__obf_state_241_3:
				if (skills[num2].ID == pskillId)
				{
					goto __obf_state_241_2;
				}
				goto IL_002d;
			__obf_state_241_2:
				if (skills[num2].Level == level)
				{
					return num2;
				}
				goto IL_002d;
			__obf_state_241_default:
				{
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_241_4;
			IL_002d:
				goto __obf_state_241_0;


		}

		private static ECharacterPassiveType SkillTypeOf(CNumericSkill conf)
		{
			int num = 0;
			CharacterPassiveSkill characterPassiveSkill = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (ECharacterPassiveType)(0);
				case 1:
					return ((CharacterPassiveSkill)(characterPassiveSkill)).SkillType;
				}
				characterPassiveSkill = ((TBPassiveSkill)(((Tables)(CfgManager.tables)).TBPassiveSkill)).Get((((CNumericSkill)(conf)).PSkillID), (((CNumericSkill)(conf)).PSkillLevel)) as CharacterPassiveSkill;
				num = ((characterPassiveSkill == null) ? 2 : 1);
			}
		}

		public static Item_SkillBar_SkillData ToSkillData(CNumericSkill conf, ECharacterPassiveType skillType, bool isLock = false)
		{
			return new Item_SkillBar_SkillData
			{
				ID = ((CNumericSkill)(conf)).PSkillID,
				Icon = ((CNumericSkill)(conf)).Icon,
				Name = ((CNumericSkill)(conf)).Name,
				NumericSkillId = ((CNumericSkill)(conf)).Id,
				DescriptionKind = (NumericSkillDescriptionKind)(1),
				Level = ((CNumericSkill)(conf)).PSkillLevel,
				EChangeSkillType = skillType,
				isLock = isLock
			};
		}
	}
}
