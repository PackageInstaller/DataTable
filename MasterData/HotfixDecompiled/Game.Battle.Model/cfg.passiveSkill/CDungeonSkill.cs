namespace cfg.passiveSkill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDungeonSkill : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private cfg.DungeonConf.EDungeonType __Type;

		[fsSerializeAs("Num_Self")]
		[LubanName("Num_Self")]
		private List<NumGroup> __Num_Self;

		[fsSerializeAs("pSkill_Self")]
		[LubanName("pSkill_Self")]
		private List<PSkillInfo> __pSkill_Self;

		[fsSerializeAs("Num_Enemy")]
		[LubanName("Num_Enemy")]
		private List<NumGroup> __Num_Enemy;

		[fsSerializeAs("pSkill_Enemy")]
		[LubanName("pSkill_Enemy")]
		private List<PSkillInfo> __pSkill_Enemy;

		public const int __ID__ = 816033814;

		public cfg.DungeonConf.EDungeonType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public List<NumGroup> NumSelf
		{
			get
			{
				return __Num_Self;
			}
			set
			{
				__Num_Self = value;
			}
		}

		public List<PSkillInfo> PSkillSelf
		{
			get
			{
				return __pSkill_Self;
			}
			set
			{
				__pSkill_Self = value;
			}
		}

		public List<NumGroup> NumEnemy
		{
			get
			{
				return __Num_Enemy;
			}
			set
			{
				__Num_Enemy = value;
			}
		}

		public List<PSkillInfo> PSkillEnemy
		{
			get
			{
				return __pSkill_Enemy;
			}
			set
			{
				__pSkill_Enemy = value;
			}
		}

		public CDungeonSkill(ByteBuf _buf)
		{
			int num = 6;
			int num6 = default;
			int num9 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			int num8 = default;
			int num7 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num6 < num9) ? 10 : 7);
					break;
				default:
					base..ctor();
					((cfg.passiveSkill.CDungeonSkill)(this)).Type = (cfg.DungeonConf.EDungeonType)(((ByteBuf)(_buf)).ReadInt());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num9));
					num6 = 0;
					goto IL_02c5;
				case 0:
				{
					NumGroup item2 = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy.Add(item2);
					num5 += 1;
					goto IL_00f7;
				}
				case 9:
					num = ((num5 < num4) ? 0 : 2);
					break;
				case 5:
				{
					PSkillInfo item4 = cfg.passiveSkill.PSkillInfo.DeserializePSkillInfo((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy.Add(item4);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00e3;
				}
				case 4:
					num = ((num8 >= num7) ? 11 : 8);
					break;
				case 8:
				{
					PSkillInfo item3 = cfg.passiveSkill.PSkillInfo.DeserializePSkillInfo((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf.Add(item3);
					num8 += 1;
					goto IL_01b1;
				}
				case 7:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf = (List<cfg.passiveSkill.PSkillInfo>)(new List<PSkillInfo>(num7));
					num8 = 0;
					goto IL_01b1;
				case 3:
					if (num3 >= num2)
					{
						return;
					}
					num = 5;
					break;
				case 10:
				{
					NumGroup item = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf.Add(item);
					num6 += 1;
					goto IL_02c5;
				}
				case 11:
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num4));
					num5 = 0;
					goto IL_00f7;
				case 2:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy = (List<cfg.passiveSkill.PSkillInfo>)(new List<PSkillInfo>(num2));
						num3 = 0;
						goto IL_00e3;
					}
					IL_01b1:
					num = 4;
					break;
					IL_00f7:
					num = 9;
					break;
					IL_00e3:
					num = 3;
					break;
					IL_02c5:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num6 = default;
			int num5 = default;
			int num2 = default;
			int num4 = default;
			int num3 = default;
			int num9 = default;
			int num7 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num6 < num5) ? 1 : 7);
					break;
				case 10:
				{
					NumGroup item2 = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy.Add(item2);
					num2 += 1;
					goto IL_010a;
				}
				case 8:
				{
					PSkillInfo item = cfg.passiveSkill.PSkillInfo.DeserializePSkillInfo((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf.Add(item);
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e0;
				}
				case 6:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num3));
					num2 = 0;
					goto IL_010a;
				case 4:
					num = ((num4 < num9) ? 8 : 6);
					break;
				case 1:
				{
					NumGroup item4 = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf.Add(item4);
					num6 = ExprUtility.Add((num6), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_012e;
				}
				case 5:
				{
					PSkillInfo item3 = cfg.passiveSkill.PSkillInfo.DeserializePSkillInfo((ByteBuf)(_buf));
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy.Add(item3);
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02f8;
				}
				case 0:
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy = (List<cfg.passiveSkill.PSkillInfo>)(new List<PSkillInfo>(num8));
					num7 = 0;
					goto IL_02f8;
				case 7:
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf = (List<cfg.passiveSkill.PSkillInfo>)(new List<PSkillInfo>(num9));
					num4 = 0;
					goto IL_02e0;
				case 9:
					if (num7 >= num8)
					{
						return;
					}
					num = 5;
					break;
				default:
					((cfg.passiveSkill.CDungeonSkill)(this)).Type = (cfg.DungeonConf.EDungeonType)(((ByteBuf)(_buf)).ReadInt());
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num5));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_012e;
				case 2:
					{
						num = ((num2 < num3) ? 10 : 0);
						break;
					}
					IL_02e0:
					num = 4;
					break;
					IL_02f8:
					num = 9;
					break;
					IL_012e:
					num = 11;
					break;
					IL_010a:
					num = 2;
					break;
				}
			}
		}

		public static CDungeonSkill DeserializeCDungeonSkill(ByteBuf _buf)
		{
			return new CDungeonSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 816033814;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<NumGroup>.Enumerator enumerator = ((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf.GetEnumerator();
				try
				{
					NumGroup numGroup = default;
					while (true)
					{
						IL_0070:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							default:
							{
								NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 1;
								}
								else
								{
									numGroup = current;
									num = 0;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								((cfg.passiveSkill.NumGroup)(numGroup)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							goto IL_0070;
							continue;
							end_IL_0033:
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
					List<PSkillInfo>.Enumerator enumerator2 = ((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf.GetEnumerator();
					try
					{
						PSkillInfo pSkillInfo = default;
						while (true)
						{
							IL_011c:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 2:
									break;
								case 1:
									((cfg.passiveSkill.PSkillInfo)(pSkillInfo)).Resolve((Dictionary<string, object>)(_tables));
									break;
								default:
								{
									PSkillInfo current2 = enumerator2.Current;
									if (current2 == null)
									{
										pSkillInfo = current2;
										num = 2;
									}
									else
									{
										pSkillInfo = current2;
										num = 1;
									}
									continue;
								}
								case 0:
									if (enumerator2.MoveNext())
									{
										num = 3;
										continue;
									}
									goto end_IL_00f5;
								}
								goto IL_011c;
								continue;
								end_IL_00f5:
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
					switch (0)
					{
					default:
						enumerator = ((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy.GetEnumerator();
						try
						{
							NumGroup numGroup2 = default;
							while (true)
							{
								IL_01ef:
								int num = 3;
								while (true)
								{
									switch (num)
									{
									case 2:
										((cfg.passiveSkill.NumGroup)(numGroup2)).Resolve((Dictionary<string, object>)(_tables));
										break;
									case 1:
										break;
									case 3:
										if (enumerator.MoveNext())
										{
											num = 0;
											continue;
										}
										goto end_IL_01bb;
									default:
									{
										NumGroup current3 = enumerator.Current;
										if (current3 == null)
										{
											numGroup2 = current3;
											num = 1;
										}
										else
										{
											numGroup2 = current3;
											num = 2;
										}
										continue;
									}
									}
									goto IL_01ef;
									continue;
									end_IL_01bb:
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
							enumerator2 = ((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy.GetEnumerator();
							try
							{
								PSkillInfo pSkillInfo2 = default;
								while (true)
								{
									int num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (!enumerator2.MoveNext())
											{
												return;
											}
											num = 1;
											continue;
										case 0:
											break;
										case 3:
											((cfg.passiveSkill.PSkillInfo)(pSkillInfo2)).Resolve((Dictionary<string, object>)(_tables));
											break;
										default:
										{
											PSkillInfo current4 = enumerator2.Current;
											if (current4 == null)
											{
												pSkillInfo2 = current4;
												num = 0;
											}
											else
											{
												pSkillInfo2 = current4;
												num = 3;
											}
											continue;
										}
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
					}
				}
				}
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<NumGroup>.Enumerator enumerator = ((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf.GetEnumerator();
				try
				{
					NumGroup numGroup = default;
					while (true)
					{
						IL_005d:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								NumGroup current = enumerator.Current;
								if (current == null)
								{
									numGroup = current;
									num = 1;
								}
								else
								{
									numGroup = current;
									num = 2;
								}
								continue;
							}
							case 1:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							case 2:
								((cfg.passiveSkill.NumGroup)(numGroup)).TranslateText((Func<string, string, string>)(translator));
								break;
							}
							goto IL_005d;
							continue;
							end_IL_0033:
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
					List<PSkillInfo>.Enumerator enumerator2 = ((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf.GetEnumerator();
					try
					{
						PSkillInfo pSkillInfo = default;
						while (true)
						{
							IL_0123:
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 1:
									((cfg.passiveSkill.PSkillInfo)(pSkillInfo)).TranslateText((Func<string, string, string>)(translator));
									break;
								case 2:
									break;
								case 0:
									if (!enumerator2.MoveNext())
									{
										goto end_IL_00f5;
									}
									num = 3;
									continue;
								default:
								{
									PSkillInfo current2 = enumerator2.Current;
									if (current2 == null)
									{
										pSkillInfo = current2;
										num = 2;
									}
									else
									{
										pSkillInfo = current2;
										num = 1;
									}
									continue;
								}
								}
								goto IL_0123;
								continue;
								end_IL_00f5:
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
					switch (0)
					{
					default:
						enumerator = ((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy.GetEnumerator();
						try
						{
							NumGroup numGroup2 = default;
							while (true)
							{
								IL_0208:
								int num = 3;
								while (true)
								{
									switch (num)
									{
									case 3:
										if (!enumerator.MoveNext())
										{
											goto end_IL_01bb;
										}
										num = 2;
										continue;
									default:
									{
										NumGroup current3 = enumerator.Current;
										if (current3 == null)
										{
											numGroup2 = current3;
											num = 1;
										}
										else
										{
											numGroup2 = current3;
											num = 0;
										}
										continue;
									}
									case 0:
										((cfg.passiveSkill.NumGroup)(numGroup2)).TranslateText((Func<string, string, string>)(translator));
										break;
									case 1:
										break;
									}
									goto IL_0208;
									continue;
									end_IL_01bb:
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
							enumerator2 = ((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy.GetEnumerator();
							try
							{
								PSkillInfo pSkillInfo2 = default;
								while (true)
								{
									int num = 2;
									while (true)
									{
										switch (num)
										{
										default:
										{
											PSkillInfo current4 = enumerator2.Current;
											if (current4 == null)
											{
												pSkillInfo2 = current4;
												num = 0;
											}
											else
											{
												pSkillInfo2 = current4;
												num = 3;
											}
											continue;
										}
										case 3:
											((cfg.passiveSkill.PSkillInfo)(pSkillInfo2)).TranslateText((Func<string, string, string>)(translator));
											break;
										case 2:
											if (enumerator2.MoveNext())
											{
												num = 1;
												continue;
											}
											return;
										case 0:
											break;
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
									((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									break;
								}
							}
						}
					}
				}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ Type:";
			array[1] = ((cfg.passiveSkill.CDungeonSkill)(this)).Type.ToString();
			array[2] = ",NumSelf:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.NumGroup>)(((cfg.passiveSkill.CDungeonSkill)(this)).NumSelf));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",PSkillSelf:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.PSkillInfo>)(((cfg.passiveSkill.CDungeonSkill)(this)).PSkillSelf));
			array[6] = ",NumEnemy:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.NumGroup>)(((cfg.passiveSkill.CDungeonSkill)(this)).NumEnemy));
			array[8] = ",PSkillEnemy:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.PSkillInfo>)(((cfg.passiveSkill.CDungeonSkill)(this)).PSkillEnemy));
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
