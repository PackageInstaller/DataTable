namespace cfg.action
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPerform : BeanBase
	{
		[fsSerializeAs("type")]
		[LubanName("type")]
		private cfg.Perform.EPerformType __type;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("bRoundPerform")]
		[LubanName("bRoundPerform")]
		private bool __bRoundPerform;

		[fsSerializeAs("DirectorSkillID")]
		[LubanName("DirectorSkillID")]
		private int __DirectorSkillID;

		[fsSerializeAs("Tag")]
		[LubanName("Tag")]
		private cfg.Perform.EPerformTag[] __Tag;

		[fsSerializeAs("PerformGroups")]
		[LubanName("PerformGroups")]
		private List<CPerformGroup> __PerformGroups;

		[fsSerializeAs("evt_tag")]
		[LubanName("evt_tag")]
		private cfg.battle_point_event.EBPTag[] __evt_tag;

		[fsSerializeAs("atkRangeState")]
		[LubanName("atkRangeState")]
		private cfg.battle_point_event.EStateTag[] __atkRangeState;

		[fsSerializeAs("defRangeState")]
		[LubanName("defRangeState")]
		private cfg.battle_point_event.EStateTag[] __defRangeState;

		[fsSerializeAs("GetExecutant")]
		[LubanName("GetExecutant")]
		private cfg.Perform.EGetExecutantType __GetExecutant;

		public const int __ID__ = 903433814;

		public cfg.Perform.EPerformType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public bool BRoundPerform
		{
			get
			{
				return __bRoundPerform;
			}
			set
			{
				__bRoundPerform = value;
			}
		}

		public int DirectorSkillID
		{
			get
			{
				return __DirectorSkillID;
			}
			set
			{
				__DirectorSkillID = value;
			}
		}

		public cfg.Perform.EPerformTag[] Tag
		{
			get
			{
				return __Tag;
			}
			set
			{
				__Tag = value;
			}
		}

		public List<CPerformGroup> PerformGroups
		{
			get
			{
				return __PerformGroups;
			}
			set
			{
				__PerformGroups = value;
			}
		}

		public cfg.battle_point_event.EBPTag[] EvtTag
		{
			get
			{
				return __evt_tag;
			}
			set
			{
				__evt_tag = value;
			}
		}

		public cfg.battle_point_event.EStateTag[] AtkRangeState
		{
			get
			{
				return __atkRangeState;
			}
			set
			{
				__atkRangeState = value;
			}
		}

		public cfg.battle_point_event.EStateTag[] DefRangeState
		{
			get
			{
				return __defRangeState;
			}
			set
			{
				__defRangeState = value;
			}
		}

		public cfg.Perform.EGetExecutantType GetExecutant
		{
			get
			{
				return __GetExecutant;
			}
			set
			{
				__GetExecutant = value;
			}
		}

		public CPerform(ByteBuf _buf)
		{
			int num = 14;
			int num9 = default;
			int num4 = default;
			int num3 = default;
			int num6 = default;
			int num7 = default;
			int num2 = default;
			int num11 = default;
			int num10 = default;
			int num5 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).EvtTag = (new cfg.battle_point_event.EBPTag[num9]);
					num4 = 0;
					goto IL_02c6;
				case 0:
					num = ((num3 < num6) ? 8 : 7);
					break;
				case 11:
				{
					cfg.battle_point_event.EStateTag eStateTag2 = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).DefRangeState[num7] = eStateTag2;
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0337;
				}
				case 3:
					num = ((num4 < num9) ? 1 : 15);
					break;
				case 2:
					num = ((num2 < num11) ? 9 : 6);
					break;
				case 5:
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).PerformGroups = (List<CPerformGroup>)(new List<CPerformGroup>(num11));
					num2 = 0;
					goto IL_034f;
				default:
					base..ctor();
					((CPerform)(this)).Type = (cfg.Perform.EPerformType)(((ByteBuf)(_buf)).ReadInt());
					((CPerform)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CPerform)(this)).BRoundPerform = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CPerform)(this)).DirectorSkillID = (((ByteBuf)(_buf)).ReadInt());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).Tag = (new cfg.Perform.EPerformTag[num10]);
					num5 = 0;
					goto IL_0065;
				case 7:
					num8 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).DefRangeState = (new cfg.battle_point_event.EStateTag[num8]);
					num7 = 0;
					goto IL_0337;
				case 13:
					num = ((num5 >= num10) ? 5 : 10);
					break;
				case 4:
					num = ((num7 < num8) ? 11 : 12);
					break;
				case 15:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).AtkRangeState = (new cfg.battle_point_event.EStateTag[num6]);
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005c;
				case 10:
				{
					cfg.Perform.EPerformTag ePerformTag = (cfg.Perform.EPerformTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).Tag[num5] = ePerformTag;
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0065;
				}
				case 1:
				{
					cfg.battle_point_event.EBPTag eBPTag = (cfg.battle_point_event.EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).EvtTag[num4] = eBPTag;
					num4 += 1;
					goto IL_02c6;
				}
				case 8:
				{
					cfg.battle_point_event.EStateTag eStateTag = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).AtkRangeState[num3] = eStateTag;
					num3 = ExprUtility.Add((num3), (1));
					goto IL_005c;
				}
				case 9:
				{
					CPerformGroup item = CPerformGroup.DeserializeCPerformGroup((ByteBuf)(_buf));
					((CPerform)(this)).PerformGroups.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_034f;
				}
				case 12:
					{
						((CPerform)(this)).GetExecutant = (cfg.Perform.EGetExecutantType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_005c:
					num = 0;
					break;
					IL_02c6:
					num = 3;
					break;
					IL_0065:
					num = 13;
					break;
					IL_034f:
					num = 2;
					break;
					IL_0337:
					num = 4;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 14;
			int num4 = default;
			int num11 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num6 = default;
			int num8 = default;
			int num7 = default;
			int num9 = default;
			int num10 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num4 >= num11) ? 0 : 5);
					break;
				default:
					((CPerform)(this)).Type = (cfg.Perform.EPerformType)(((ByteBuf)(_buf)).ReadInt());
					((CPerform)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CPerform)(this)).BRoundPerform = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CPerform)(this)).DirectorSkillID = (((ByteBuf)(_buf)).ReadInt());
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).Tag = (new cfg.Perform.EPerformTag[num11]);
					num4 = 0;
					goto IL_0249;
				case 13:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).EvtTag = (new cfg.battle_point_event.EBPTag[num3]);
					num2 = 0;
					goto IL_0154;
				case 0:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).PerformGroups = (List<CPerformGroup>)(new List<CPerformGroup>(num5));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bd;
				case 5:
				{
					cfg.Perform.EPerformTag ePerformTag = (cfg.Perform.EPerformTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).Tag[num4] = ePerformTag;
					num4 += 1;
					goto IL_0249;
				}
				case 4:
				{
					cfg.battle_point_event.EBPTag eBPTag = (cfg.battle_point_event.EBPTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).EvtTag[num2] = eBPTag;
					num2 += 1;
					goto IL_0154;
				}
				case 6:
					num = ((num8 >= num7) ? 12 : 1);
					break;
				case 1:
				{
					cfg.battle_point_event.EStateTag eStateTag2 = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).DefRangeState[num8] = eStateTag2;
					num8 = ExprUtility.Add((num8), (1));
					goto IL_0255;
				}
				case 10:
					num = ((num9 < num10) ? 2 : 7);
					break;
				case 3:
					num = ((num6 < num5) ? 8 : 13);
					break;
				case 15:
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).AtkRangeState = (new cfg.battle_point_event.EStateTag[num10]);
					num9 = 0;
					goto IL_013c;
				case 8:
				{
					CPerformGroup item = CPerformGroup.DeserializeCPerformGroup((ByteBuf)(_buf));
					((CPerform)(this)).PerformGroups.Add(item);
					num6 += 1;
					goto IL_01bd;
				}
				case 2:
				{
					cfg.battle_point_event.EStateTag eStateTag = (cfg.battle_point_event.EStateTag)((ByteBuf)(_buf)).ReadInt();
					((CPerform)(this)).AtkRangeState[num9] = eStateTag;
					num9 += 1;
					goto IL_013c;
				}
				case 7:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CPerform)(this)).DefRangeState = (new cfg.battle_point_event.EStateTag[num7]);
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0255;
				case 9:
					num = ((num2 < num3) ? 4 : 15);
					break;
				case 12:
					{
						((CPerform)(this)).GetExecutant = (cfg.Perform.EGetExecutantType)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_013c:
					num = 10;
					break;
					IL_01bd:
					num = 3;
					break;
					IL_0154:
					num = 9;
					break;
					IL_0255:
					num = 6;
					break;
					IL_0249:
					num = 11;
					break;
				}
			}
		}

		public static CPerform DeserializeCPerform(ByteBuf _buf)
		{
			return new CPerform(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((348559977), (554873837));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CPerformGroup>.Enumerator enumerator = ((CPerform)(this)).PerformGroups.GetEnumerator();
				try
				{
					CPerformGroup cPerformGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((CPerformGroup)(cPerformGroup)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CPerformGroup current = enumerator.Current;
								if (current == null)
								{
									cPerformGroup = current;
									num = 2;
								}
								else
								{
									cPerformGroup = current;
									num = 1;
								}
								continue;
							}
							case 2:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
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
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CPerformGroup>.Enumerator enumerator = ((CPerform)(this)).PerformGroups.GetEnumerator();
				try
				{
					CPerformGroup cPerformGroup = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((CPerformGroup)(cPerformGroup)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								break;
							default:
							{
								CPerformGroup current = enumerator.Current;
								if (current == null)
								{
									cPerformGroup = current;
									num = 2;
								}
								else
								{
									cPerformGroup = current;
									num = 1;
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Add((-225272162), (225272183))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Type:";
			array[1] = ((CPerform)(this)).Type.ToString();
			array[2] = ",Name:";
			array[3] = ((CPerform)(this)).Name;
			array[4] = ",BRoundPerform:";
			array[5] = ((CPerform)(this)).BRoundPerform.ToString();
			array[6] = ",DirectorSkillID:";
			array[7] = ((CPerform)(this)).DirectorSkillID.ToString();
			array[8] = ",Tag:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EPerformTag>)(((CPerform)(this)).Tag));
			array[ExprUtility.Add((-201418147), (201418157))] = ",PerformGroups:";
			array[11] = StringUtil.CollectionToString((IEnumerable<CPerformGroup>)(((CPerform)(this)).PerformGroups));
			array[12] = ",EvtTag:";
			array[13] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EBPTag>)(((CPerform)(this)).EvtTag));
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",AtkRangeState:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EStateTag>)(((CPerform)(this)).AtkRangeState));
			array[16] = ",DefRangeState:";
			array[17] = StringUtil.CollectionToString((IEnumerable<cfg.battle_point_event.EStateTag>)(((CPerform)(this)).DefRangeState));
			array[18] = ",GetExecutant:";
			array[19] = ((CPerform)(this)).GetExecutant.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CPerform)(this)).Name.ToString();
		}
	}
}
