namespace cfg.passiveSkill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFeature : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		[fsSerializeAs("NormalDesc")]
		[LubanName("NormalDesc")]
		private string __NormalDesc;

		[fsSerializeAs("ShortDesc")]
		[LubanName("ShortDesc")]
		private string __ShortDesc;

		[fsSerializeAs("EffectCondiDesc")]
		[LubanName("EffectCondiDesc")]
		private string __EffectCondiDesc;

		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private cfg.Board.ERarityType __Rarity;

		[fsSerializeAs("cost")]
		[LubanName("cost")]
		private int __cost;

		[fsSerializeAs("AgainstTag")]
		[LubanName("AgainstTag")]
		private cfg.passive.EAgainstTag __AgainstTag;

		[ExcelCellLength(7)]
		[Space(10f)]
		[fsSerializeAs("ConditionList")]
		[LubanName("ConditionList")]
		private List<cfg.script.CConditionTask> __ConditionList;

		[fsSerializeAs("PSkillTarget")]
		[LubanName("PSkillTarget")]
		private cfg.passive.EPSkillTarget __PSkillTarget;

		[fsSerializeAs("PSkillTargetCT")]
		[LubanName("PSkillTargetCT")]
		private List<cfg.script.CConditionTask> __PSkillTargetCT;

		[fsSerializeAs("PSkillTargetValue")]
		[LubanName("PSkillTargetValue")]
		private List<int> __PSkillTargetValue;

		[fsSerializeAs("PSkillID")]
		[LubanName("PSkillID")]
		private int __PSkillID;

		[fsSerializeAs("BuildATTarget")]
		[LubanName("BuildATTarget")]
		private cfg.passive.EATTarget __BuildATTarget;

		[fsSerializeAs("BuildTargetCT")]
		[LubanName("BuildTargetCT")]
		private List<cfg.script.CConditionTask> __BuildTargetCT;

		[ExcelCellLength(7)]
		[Space(10f)]
		[fsSerializeAs("BuildAT")]
		[LubanName("BuildAT")]
		private List<cfg.script.CActionTask> __BuildAT;

		[fsSerializeAs("NumericTarget")]
		[LubanName("NumericTarget")]
		private cfg.passive.EPSkillTarget __NumericTarget;

		[fsSerializeAs("NumericTargetCT")]
		[LubanName("NumericTargetCT")]
		private List<cfg.script.CConditionTask> __NumericTargetCT;

		[fsSerializeAs("NumericTargetValue")]
		[LubanName("NumericTargetValue")]
		private List<int> __NumericTargetValue;

		[fsSerializeAs("Num")]
		[LubanName("Num")]
		private List<NumGroup> __Num;

		[fsSerializeAs("AgainstWinDesc")]
		[LubanName("AgainstWinDesc")]
		private string __AgainstWinDesc;

		[fsSerializeAs("NumericStarInterval")]
		[LubanName("NumericStarInterval")]
		private int __NumericStarInterval;

		public const int __ID__ = 1793011511;

		public string Desc { get; private set; }

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
			}
		}

		public string Icon
		{
			get
			{
				return __Icon;
			}
			set
			{
				__Icon = value;
			}
		}

		public string NormalDesc
		{
			get
			{
				return __NormalDesc;
			}
			set
			{
				__NormalDesc = value;
			}
		}

		public string ShortDesc
		{
			get
			{
				return __ShortDesc;
			}
			set
			{
				__ShortDesc = value;
			}
		}

		public string EffectCondiDesc
		{
			get
			{
				return __EffectCondiDesc;
			}
			set
			{
				__EffectCondiDesc = value;
			}
		}

		public cfg.Board.ERarityType Rarity
		{
			get
			{
				return __Rarity;
			}
			set
			{
				__Rarity = value;
			}
		}

		public int Cost
		{
			get
			{
				return __cost;
			}
			set
			{
				__cost = value;
			}
		}

		public cfg.passive.EAgainstTag AgainstTag
		{
			get
			{
				return __AgainstTag;
			}
			set
			{
				__AgainstTag = value;
			}
		}

		public List<cfg.script.CConditionTask> ConditionList
		{
			get
			{
				return __ConditionList;
			}
			set
			{
				__ConditionList = value;
			}
		}

		public cfg.passive.EPSkillTarget PSkillTarget
		{
			get
			{
				return __PSkillTarget;
			}
			set
			{
				__PSkillTarget = value;
			}
		}

		public List<cfg.script.CConditionTask> PSkillTargetCT
		{
			get
			{
				return __PSkillTargetCT;
			}
			set
			{
				__PSkillTargetCT = value;
			}
		}

		public List<int> PSkillTargetValue
		{
			get
			{
				return __PSkillTargetValue;
			}
			set
			{
				__PSkillTargetValue = value;
			}
		}

		public int PSkillID
		{
			get
			{
				return __PSkillID;
			}
			set
			{
				__PSkillID = value;
			}
		}

		public cfg.passive.EATTarget BuildATTarget
		{
			get
			{
				return __BuildATTarget;
			}
			set
			{
				__BuildATTarget = value;
			}
		}

		public List<cfg.script.CConditionTask> BuildTargetCT
		{
			get
			{
				return __BuildTargetCT;
			}
			set
			{
				__BuildTargetCT = value;
			}
		}

		public List<cfg.script.CActionTask> BuildAT
		{
			get
			{
				return __BuildAT;
			}
			set
			{
				__BuildAT = value;
			}
		}

		public cfg.passive.EPSkillTarget NumericTarget
		{
			get
			{
				return __NumericTarget;
			}
			set
			{
				__NumericTarget = value;
			}
		}

		public List<cfg.script.CConditionTask> NumericTargetCT
		{
			get
			{
				return __NumericTargetCT;
			}
			set
			{
				__NumericTargetCT = value;
			}
		}

		public List<int> NumericTargetValue
		{
			get
			{
				return __NumericTargetValue;
			}
			set
			{
				__NumericTargetValue = value;
			}
		}

		public List<NumGroup> Num
		{
			get
			{
				return __Num;
			}
			set
			{
				__Num = value;
			}
		}

		public string AgainstWinDesc
		{
			get
			{
				return __AgainstWinDesc;
			}
			set
			{
				__AgainstWinDesc = value;
			}
		}

		public int NumericStarInterval
		{
			get
			{
				return __NumericStarInterval;
			}
			set
			{
				__NumericStarInterval = value;
			}
		}

		internal void ResolveDesc(string againstWinTitle)
		{
			int num = 2;
			CFeature cFeature3 = default;
			CFeature cFeature = default;
			object obj = default;
			while (true)
			{
				CFeature cFeature2;
				string text;
				switch (num)
				{
				case 1:
					cFeature2 = cFeature3;
					text = ZString.Concat((string)(((cfg.passiveSkill.CFeature)(this)).NormalDesc), (string)("\n"), (string)(againstWinTitle), (string)("\n"), (string)(((cfg.passiveSkill.CFeature)(this)).AgainstWinDesc));
					goto IL_008c;
				case 3:
					cFeature2 = cFeature3;
					text = ((cfg.passiveSkill.CFeature)(this)).NormalDesc;
					goto IL_008c;
				case 0:
					{
						((cfg.passiveSkill.CFeature)(cFeature)).Desc = (string)(obj);
						return;
					}
					IL_008c:
					obj = text;
					cFeature = cFeature2;
					num = 0;
					continue;
				}
				if (!string.IsNullOrEmpty(((cfg.passiveSkill.CFeature)(this)).AgainstWinDesc))
				{
					cFeature3 = this;
					num = 1;
				}
				else
				{
					cFeature3 = this;
					num = 3;
				}
			}
		}

		public CFeature(ByteBuf _buf)
		{
			int num = 17;
			int num14 = default;
			int num16 = default;
			int num17 = default;
			int num15 = default;
			int num7 = default;
			int num6 = default;
			int num10 = default;
			int num5 = default;
			int num8 = default;
			int num4 = default;
			int num11 = default;
			int num9 = default;
			int num13 = default;
			int num3 = default;
			int num12 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
				{
					NumGroup item4 = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).Num.Add(item4);
					num14 = ExprUtility.Add((num14), (1));
					goto IL_0177;
				}
				case 23:
				{
					int item8 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetValue.Add(item8);
					num16 += 1;
					goto IL_052b;
				}
				case 14:
					num17 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetValue = (List<int>)(new List<int>(num17));
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_052b;
				case 12:
					num = ((num14 >= num15) ? 21 : 4);
					break;
				case 11:
					((cfg.passiveSkill.CFeature)(this)).PSkillTarget = (cfg.passive.EPSkillTarget)(((ByteBuf)(_buf)).ReadInt());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num7));
					num6 = 0;
					goto IL_0098;
				case 19:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.CFeature)(this)).NumericTargetValue.Add(item3);
					num10 += 1;
					goto IL_068c;
				}
				case 0:
				{
					cfg.script.CConditionTask item2 = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).NumericTargetCT.Add(item2);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_0080;
				}
				case 7:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).ConditionList.Add(item);
					num8 += 1;
					goto IL_0121;
				}
				case 10:
					num = ((num5 < num4) ? 0 : 6);
					break;
				case 5:
				{
					cfg.script.CConditionTask item7 = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT.Add(item7);
					num6 += 1;
					goto IL_0098;
				}
				case 9:
					num15 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num15));
					num14 = 0;
					goto IL_0177;
				case 3:
					num = ((num16 < num17) ? 23 : 2);
					break;
				case 13:
				{
					cfg.script.CConditionTask item6 = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).BuildTargetCT.Add(item6);
					num11 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0604;
				}
				default:
					base..ctor();
					((cfg.passiveSkill.CFeature)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).NormalDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).ShortDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).EffectCondiDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).Cost = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).AgainstTag = (cfg.passive.EAgainstTag)(((ByteBuf)(_buf)).ReadInt());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num9));
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0121;
				case 6:
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).NumericTargetValue = (List<int>)(new List<int>(num13));
					num10 = 0;
					goto IL_068c;
				case 1:
				{
					cfg.script.CActionTask item5 = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).BuildAT.Add(item5);
					num3 += 1;
					goto IL_0254;
				}
				case 2:
					((cfg.passiveSkill.CFeature)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).BuildATTarget = (cfg.passive.EATTarget)(((ByteBuf)(_buf)).ReadInt());
					num12 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).BuildTargetCT = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num12));
					num11 = 0;
					goto IL_0604;
				case 16:
					num = ((num10 >= num13) ? 9 : 19);
					break;
				case 8:
					num = ((num11 < num12) ? 13 : 20);
					break;
				case 15:
					num = ((num3 >= num2) ? 22 : 1);
					break;
				case 24:
					num = ((num8 < num9) ? 7 : 11);
					break;
				case 18:
					num = ((num6 < num7) ? 5 : 14);
					break;
				case 22:
					((cfg.passiveSkill.CFeature)(this)).NumericTarget = (cfg.passive.EPSkillTarget)(((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).NumericTargetCT = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num4));
					num5 = 0;
					goto IL_0080;
				case 20:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).BuildAT = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num2));
					num3 = 0;
					goto IL_0254;
				case 21:
					{
						((cfg.passiveSkill.CFeature)(this)).AgainstWinDesc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.passiveSkill.CFeature)(this)).NumericStarInterval = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CFeature)(this)).PostInit();
						return;
					}
					IL_0121:
					num = 24;
					break;
					IL_0080:
					num = 10;
					break;
					IL_068c:
					num = 16;
					break;
					IL_0098:
					num = 18;
					break;
					IL_0254:
					num = 15;
					break;
					IL_0604:
					num = 8;
					break;
					IL_0177:
					num = 12;
					break;
					IL_052b:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num4 = default;
			int num11 = default;
			int num6 = default;
			int num13 = default;
			int num5 = default;
			int num16 = default;
			int num3 = default;
			int num2 = default;
			int num9 = default;
			int num8 = default;
			int num10 = default;
			int num7 = default;
			int num14 = default;
			int num17 = default;
			int num15 = default;
			int num12 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((num4 < num11) ? 17 : 21);
					break;
				case 8:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.CFeature)(this)).NumericTargetValue.Add(item3);
					num6 += 1;
					goto IL_0103;
				}
				case 24:
				{
					cfg.script.CActionTask item7 = cfg.script.CActionTask.DeserializeCActionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).BuildAT.Add(item7);
					num13 += 1;
					goto IL_059c;
				}
				case 13:
					num = ((num6 < num5) ? 8 : 0);
					break;
				case 11:
				{
					int item6 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetValue.Add(item6);
					num16 += 1;
					goto IL_056c;
				}
				case 19:
					num = ((num3 >= num2) ? 14 : 5);
					break;
				default:
					((cfg.passiveSkill.CFeature)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).NormalDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).ShortDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).EffectCondiDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.passiveSkill.CFeature)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).Cost = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).AgainstTag = (cfg.passive.EAgainstTag)(((ByteBuf)(_buf)).ReadInt());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).ConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num9));
					num8 = 0;
					goto IL_036c;
				case 12:
				{
					cfg.script.CConditionTask item8 = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).ConditionList.Add(item8);
					num8 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_036c;
				}
				case 23:
					((cfg.passiveSkill.CFeature)(this)).NumericTarget = (cfg.passive.EPSkillTarget)(((ByteBuf)(_buf)).ReadInt());
					num10 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).NumericTargetCT = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num10));
					num7 = 0;
					goto IL_0584;
				case 7:
					num = ((num14 < num17) ? 15 : 18);
					break;
				case 9:
					num = ((num16 < num15) ? 11 : 4);
					break;
				case 22:
					num = ((num13 >= num12) ? 23 : 24);
					break;
				case 5:
				{
					cfg.script.CConditionTask item5 = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).BuildTargetCT.Add(item5);
					num3 += 1;
					goto IL_0483;
				}
				case 0:
					num17 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).Num = (List<cfg.passiveSkill.NumGroup>)(new List<NumGroup>(num17));
					num14 = 0;
					goto IL_015d;
				case 21:
					num15 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetValue = (List<int>)(new List<int>(num15));
					num16 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_056c;
				case 15:
				{
					NumGroup item4 = cfg.passiveSkill.NumGroup.DeserializeNumGroup((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).Num.Add(item4);
					num14 += 1;
					goto IL_015d;
				}
				case 14:
					num12 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).BuildAT = (List<cfg.script.CActionTask>)(new List<cfg.script.CActionTask>(num12));
					num13 = 0;
					goto IL_059c;
				case 16:
					((cfg.passiveSkill.CFeature)(this)).PSkillTarget = (cfg.passive.EPSkillTarget)(((ByteBuf)(_buf)).ReadInt());
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num11));
					num4 = 0;
					goto IL_0546;
				case 20:
					num = ((num7 >= num10) ? 10 : 3);
					break;
				case 1:
					num = ((num8 >= num9) ? 16 : 12);
					break;
				case 3:
				{
					cfg.script.CConditionTask item2 = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).NumericTargetCT.Add(item2);
					num7 += 1;
					goto IL_0584;
				}
				case 10:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).NumericTargetValue = (List<int>)(new List<int>(num5));
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0103;
				case 17:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT.Add(item);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_0546;
				}
				case 4:
					((cfg.passiveSkill.CFeature)(this)).PSkillID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.passiveSkill.CFeature)(this)).BuildATTarget = (cfg.passive.EATTarget)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.passiveSkill.CFeature)(this)).BuildTargetCT = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num2));
					num3 = 0;
					goto IL_0483;
				case 18:
					{
						((cfg.passiveSkill.CFeature)(this)).AgainstWinDesc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.passiveSkill.CFeature)(this)).NumericStarInterval = (((ByteBuf)(_buf)).ReadInt());
						((cfg.passiveSkill.CFeature)(this)).PostInit();
						return;
					}
					IL_036c:
					num = 1;
					break;
					IL_059c:
					num = 22;
					break;
					IL_0546:
					num = 6;
					break;
					IL_015d:
					num = 7;
					break;
					IL_0483:
					num = 19;
					break;
					IL_056c:
					num = 9;
					break;
					IL_0103:
					num = 13;
					break;
					IL_0584:
					num = 20;
					break;
				}
			}
		}

		public static CFeature DeserializeCFeature(ByteBuf _buf)
		{
			return new CFeature(_buf);
		}

		public override int GetTypeId()
		{
			return 1793011511;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.passiveSkill.CFeature)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						IL_0061:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0033;
							}
							goto IL_0061;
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
					enumerator = ((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT.GetEnumerator();
					try
					{
						cfg.script.CConditionTask cConditionTask2 = default;
						while (true)
						{
							IL_011c:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00f9;
									}
									num = 1;
									continue;
								case 2:
									break;
								default:
								{
									cfg.script.CConditionTask current2 = enumerator.Current;
									if (current2 == null)
									{
										cConditionTask2 = current2;
										num = 2;
									}
									else
									{
										cConditionTask2 = current2;
										num = 0;
									}
									continue;
								}
								case 0:
									((cfg.script.CConditionTask)(cConditionTask2)).Resolve((Dictionary<string, object>)(_tables));
									break;
								}
								goto IL_011c;
								continue;
								end_IL_00f9:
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
						enumerator = ((cfg.passiveSkill.CFeature)(this)).BuildTargetCT.GetEnumerator();
						try
						{
							cfg.script.CConditionTask cConditionTask3 = default;
							while (true)
							{
								IL_020c:
								int num = 0;
								while (true)
								{
									switch (num)
									{
									default:
									{
										cfg.script.CConditionTask current3 = enumerator.Current;
										if (current3 == null)
										{
											cConditionTask3 = current3;
											num = 2;
										}
										else
										{
											cConditionTask3 = current3;
											num = 3;
										}
										continue;
									}
									case 3:
										((cfg.script.CConditionTask)(cConditionTask3)).Resolve((Dictionary<string, object>)(_tables));
										break;
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_01bf;
									case 2:
										break;
									}
									goto IL_020c;
									continue;
									end_IL_01bf:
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
							List<cfg.script.CActionTask>.Enumerator enumerator2 = ((cfg.passiveSkill.CFeature)(this)).BuildAT.GetEnumerator();
							try
							{
								cfg.script.CActionTask cActionTask = default;
								while (true)
								{
									IL_02d0:
									int num = 2;
									while (true)
									{
										switch (num)
										{
										case 2:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0285;
											}
											num = 0;
											continue;
										default:
										{
											cfg.script.CActionTask current4 = enumerator2.Current;
											if (current4 == null)
											{
												cActionTask = current4;
												num = 3;
											}
											else
											{
												cActionTask = current4;
												num = 1;
											}
											continue;
										}
										case 1:
											((cfg.script.CActionTask)(cActionTask)).Resolve((Dictionary<string, object>)(_tables));
											break;
										case 3:
											break;
										}
										goto IL_02d0;
										continue;
										end_IL_0285:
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
								enumerator = ((cfg.passiveSkill.CFeature)(this)).NumericTargetCT.GetEnumerator();
								try
								{
									cfg.script.CConditionTask cConditionTask4 = default;
									while (true)
									{
										IL_037e:
										int num = 2;
										while (true)
										{
											switch (num)
											{
											default:
											{
												cfg.script.CConditionTask current5 = enumerator.Current;
												if (current5 == null)
												{
													cConditionTask4 = current5;
													num = 3;
												}
												else
												{
													cConditionTask4 = current5;
													num = 0;
												}
												continue;
											}
											case 3:
												break;
											case 0:
												((cfg.script.CConditionTask)(cConditionTask4)).Resolve((Dictionary<string, object>)(_tables));
												break;
											case 2:
												if (enumerator.MoveNext())
												{
													num = 1;
													continue;
												}
												goto end_IL_034b;
											}
											goto IL_037e;
											continue;
											end_IL_034b:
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
									List<NumGroup>.Enumerator enumerator3 = ((cfg.passiveSkill.CFeature)(this)).Num.GetEnumerator();
									try
									{
										NumGroup numGroup = default;
										while (true)
										{
											int num = 0;
											while (true)
											{
												switch (num)
												{
												case 0:
													if (!enumerator3.MoveNext())
													{
														return;
													}
													num = 2;
													continue;
												case 1:
													((cfg.passiveSkill.NumGroup)(numGroup)).Resolve((Dictionary<string, object>)(_tables));
													break;
												case 3:
													break;
												default:
												{
													NumGroup current6 = enumerator3.Current;
													if (current6 == null)
													{
														numGroup = current6;
														num = 3;
													}
													else
													{
														numGroup = current6;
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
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
			}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.passiveSkill.CFeature)(this)).ConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						IL_004b:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
									num = 1;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								goto end_IL_0033;
							}
							goto IL_004b;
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
					enumerator = ((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT.GetEnumerator();
					try
					{
						cfg.script.CConditionTask cConditionTask2 = default;
						while (true)
						{
							IL_011e:
							int num = 3;
							while (true)
							{
								switch (num)
								{
								case 3:
									if (!enumerator.MoveNext())
									{
										goto end_IL_00f9;
									}
									num = 2;
									continue;
								case 0:
									break;
								default:
								{
									cfg.script.CConditionTask current2 = enumerator.Current;
									if (current2 == null)
									{
										cConditionTask2 = current2;
										num = 0;
									}
									else
									{
										cConditionTask2 = current2;
										num = 1;
									}
									continue;
								}
								case 1:
									((cfg.script.CConditionTask)(cConditionTask2)).TranslateText((Func<string, string, string>)(translator));
									break;
								}
								goto IL_011e;
								continue;
								end_IL_00f9:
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
						enumerator = ((cfg.passiveSkill.CFeature)(this)).BuildTargetCT.GetEnumerator();
						try
						{
							cfg.script.CConditionTask cConditionTask3 = default;
							while (true)
							{
								IL_01e5:
								int num = 2;
								while (true)
								{
									switch (num)
									{
									default:
									{
										cfg.script.CConditionTask current3 = enumerator.Current;
										if (current3 == null)
										{
											cConditionTask3 = current3;
											num = 0;
										}
										else
										{
											cConditionTask3 = current3;
											num = 3;
										}
										continue;
									}
									case 0:
										break;
									case 3:
										((cfg.script.CConditionTask)(cConditionTask3)).TranslateText((Func<string, string, string>)(translator));
										break;
									case 2:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										goto end_IL_01bf;
									}
									goto IL_01e5;
									continue;
									end_IL_01bf:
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
							List<cfg.script.CActionTask>.Enumerator enumerator2 = ((cfg.passiveSkill.CFeature)(this)).BuildAT.GetEnumerator();
							try
							{
								cfg.script.CActionTask cActionTask = default;
								while (true)
								{
									IL_02bc:
									int num = 1;
									while (true)
									{
										switch (num)
										{
										case 0:
											((cfg.script.CActionTask)(cActionTask)).TranslateText((Func<string, string, string>)(translator));
											break;
										case 1:
											if (!enumerator2.MoveNext())
											{
												goto end_IL_0285;
											}
											num = 2;
											continue;
										case 3:
											break;
										default:
										{
											cfg.script.CActionTask current4 = enumerator2.Current;
											if (current4 == null)
											{
												cActionTask = current4;
												num = 3;
											}
											else
											{
												cActionTask = current4;
												num = 0;
											}
											continue;
										}
										}
										goto IL_02bc;
										continue;
										end_IL_0285:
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
								enumerator = ((cfg.passiveSkill.CFeature)(this)).NumericTargetCT.GetEnumerator();
								try
								{
									cfg.script.CConditionTask cConditionTask4 = default;
									while (true)
									{
										IL_0382:
										int num = 0;
										while (true)
										{
											switch (num)
											{
											case 0:
												if (!enumerator.MoveNext())
												{
													goto end_IL_034b;
												}
												num = 2;
												continue;
											default:
											{
												cfg.script.CConditionTask current5 = enumerator.Current;
												if (current5 == null)
												{
													cConditionTask4 = current5;
													num = 3;
												}
												else
												{
													cConditionTask4 = current5;
													num = 1;
												}
												continue;
											}
											case 3:
												break;
											case 1:
												((cfg.script.CConditionTask)(cConditionTask4)).TranslateText((Func<string, string, string>)(translator));
												break;
											}
											goto IL_0382;
											continue;
											end_IL_034b:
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
									List<NumGroup>.Enumerator enumerator3 = ((cfg.passiveSkill.CFeature)(this)).Num.GetEnumerator();
									try
									{
										NumGroup numGroup = default;
										while (true)
										{
											int num = 0;
											while (true)
											{
												switch (num)
												{
												default:
												{
													NumGroup current6 = enumerator3.Current;
													if (current6 == null)
													{
														numGroup = current6;
														num = 3;
													}
													else
													{
														numGroup = current6;
														num = 2;
													}
													continue;
												}
												case 0:
													if (enumerator3.MoveNext())
													{
														num = 1;
														continue;
													}
													return;
												case 2:
													((cfg.passiveSkill.NumGroup)(numGroup)).TranslateText((Func<string, string, string>)(translator));
													break;
												case 3:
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
											((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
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
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[47];
			array[0] = "{ Id:";
			array[1] = ((cfg.passiveSkill.CFeature)(this)).Id.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.passiveSkill.CFeature)(this)).Name;
			array[4] = ",Icon:";
			array[5] = ((cfg.passiveSkill.CFeature)(this)).Icon;
			array[6] = ",NormalDesc:";
			array[7] = ((cfg.passiveSkill.CFeature)(this)).NormalDesc;
			array[8] = ",ShortDesc:";
			array[9] = ((cfg.passiveSkill.CFeature)(this)).ShortDesc;
			array[ExprUtility.Add((-201418147), (201418157))] = ",EffectCondiDesc:";
			array[11] = ((cfg.passiveSkill.CFeature)(this)).EffectCondiDesc;
			array[12] = ",Rarity:";
			array[13] = ((cfg.passiveSkill.CFeature)(this)).Rarity.ToString();
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",Cost:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.passiveSkill.CFeature)(this)).Cost.ToString();
			array[16] = ",AgainstTag:";
			array[17] = ((cfg.passiveSkill.CFeature)(this)).AgainstTag.ToString();
			array[18] = ",ConditionList:";
			array[ExprUtility.Add((-603827156), (603827175))] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.passiveSkill.CFeature)(this)).ConditionList));
			array[20] = ",PSkillTarget:";
			array[21] = ((cfg.passiveSkill.CFeature)(this)).PSkillTarget.ToString();
			array[22] = ",PSkillTargetCT:";
			array[23] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.passiveSkill.CFeature)(this)).PSkillTargetCT));
			array[24] = ",PSkillTargetValue:";
			array[25] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.passiveSkill.CFeature)(this)).PSkillTargetValue));
			array[26] = ",PSkillID:";
			array[0x663CB294 ^ 1715253903] = ((cfg.passiveSkill.CFeature)(this)).PSkillID.ToString();
			array[28] = ",BuildATTarget:";
			array[ExprUtility.Xor((886044102), (886044123))] = ((cfg.passiveSkill.CFeature)(this)).BuildATTarget.ToString();
			array[0x23965891 ^ 597055631] = ",BuildTargetCT:";
			array[ExprUtility.Add((-883016648), (883016679))] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.passiveSkill.CFeature)(this)).BuildTargetCT));
			array[32] = ",BuildAT:";
			array[33] = StringUtil.CollectionToString((IEnumerable<cfg.script.CActionTask>)(((cfg.passiveSkill.CFeature)(this)).BuildAT));
			array[34] = ",NumericTarget:";
			array[35] = ((cfg.passiveSkill.CFeature)(this)).NumericTarget.ToString();
			array[36] = ",NumericTargetCT:";
			array[37] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.passiveSkill.CFeature)(this)).NumericTargetCT));
			array[38] = ",NumericTargetValue:";
			array[39] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.passiveSkill.CFeature)(this)).NumericTargetValue));
			array[ExprUtility.Add((878968331), (-878968291))] = ",Num:";
			array[ExprUtility.Add((589979090), (-589979049))] = StringUtil.CollectionToString((IEnumerable<cfg.passiveSkill.NumGroup>)(((cfg.passiveSkill.CFeature)(this)).Num));
			array[ExprUtility.Add((-890109571), (890109613))] = ",AgainstWinDesc:";
			array[43] = ((cfg.passiveSkill.CFeature)(this)).AgainstWinDesc;
			array[44] = ",NumericStarInterval:";
			array[45] = ((cfg.passiveSkill.CFeature)(this)).NumericStarInterval.ToString();
			array[ExprUtility.Xor((-1358065151), (-1358065105))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.CFeature)(this)).Name.ToString();
		}

		private void PostInit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((cfg.passiveSkill.CFeature)(this)).NumericStarInterval < 0)
					{
						break;
					}
					return;
				case 1:
					throw new ArgumentOutOfRangeException("NumericStarInterval", ((cfg.passiveSkill.CFeature)(this)).NumericStarInterval, $"Feature {((cfg.passiveSkill.CFeature)(this)).Id}: numeric star interval must not be negative.");
				}
				num = 1;
			}
		}
	}
}
