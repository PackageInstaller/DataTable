namespace cfg.action
{
	[Serializable]
	public sealed class CAttackCombo : BeanBase, ICharacterExportData, IExcelExportData
	{
		[fsSerializeAs("ownerID")]
		[LubanName("ownerID")]
		private int __ownerID;

		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("InputList")]
		[LubanName("InputList")]
		private string __InputList;

		[fsSerializeAs("EnemyInputType")]
		[LubanName("EnemyInputType")]
		private cfg.Perform.EInputType __EnemyInputType;

		[fsSerializeAs("EnemyInputList")]
		[LubanName("EnemyInputList")]
		private string __EnemyInputList;

		[fsSerializeAs("cd")]
		[LubanName("cd")]
		private int __cd;

		[fsSerializeAs("Group")]
		[LubanName("Group")]
		private string __Group;

		[fsSerializeAs("bTeamCD")]
		[LubanName("bTeamCD")]
		private bool __bTeamCD;

		[fsSerializeAs("bGlobalCD")]
		[LubanName("bGlobalCD")]
		private bool __bGlobalCD;

		[fsSerializeAs("rangeMin")]
		[LubanName("rangeMin")]
		private FP __rangeMin;

		[fsSerializeAs("rangeMax")]
		[LubanName("rangeMax")]
		private FP __rangeMax;

		[fsSerializeAs("PoseDir")]
		[LubanName("PoseDir")]
		private cfg.attackCombo.EPoseDirection __PoseDir;

		[fsSerializeAs("bStartSkill")]
		[LubanName("bStartSkill")]
		private bool __bStartSkill;

		[fsSerializeAs("bRandom")]
		[LubanName("bRandom")]
		private bool __bRandom;

		[ExcelInLine(";")]
		[fsSerializeAs("DeriveList")]
		[LubanName("DeriveList")]
		private int[] __DeriveList;

		[ExcelInLine(";")]
		[fsSerializeAs("UnDeriveList")]
		[LubanName("UnDeriveList")]
		private int[] __UnDeriveList;

		[fsSerializeAs("ComboSelectorGroup")]
		[LubanName("ComboSelectorGroup")]
		private List<CComboCondition> __ComboSelectorGroup;

		[fsSerializeAs("ActionTag")]
		[LubanName("ActionTag")]
		private cfg.Perform.EActionTag[] __ActionTag;

		[HideInInspector]
		[fsSerializeAs("PrecastTime")]
		[LubanName("PrecastTime")]
		private FP __PrecastTime;

		[ExcelInLine(";")]
		[HideInInspector]
		[fsSerializeAs("Tag")]
		[LubanName("Tag")]
		private cfg.attackCombo.EComboTag[] __Tag;

		[HideInInspector]
		[fsSerializeAs("bDeriveChange")]
		[LubanName("bDeriveChange")]
		private bool __bDeriveChange;

		[HideInInspector]
		[fsSerializeAs("bDeriveSupport")]
		[LubanName("bDeriveSupport")]
		private bool __bDeriveSupport;

		[ExcelInLine(";")]
		[HideInInspector]
		[fsSerializeAs("SpChapterList")]
		[LubanName("SpChapterList")]
		private int[] __SpChapterList;

		[ExcelInLine(";")]
		[HideInInspector]
		[fsSerializeAs("FakeAtkList")]
		[LubanName("FakeAtkList")]
		private int[] __FakeAtkList;

		public const int __ID__ = 544203931;

		public TableBase Table => ((Tables)(CfgManager.tables)).TbAttackCombo;

		public int OwnerId => ((CAttackCombo)(this)).OwnerID;

		public string ExportDataName => "连击";

		public string IndexString => "ownerID+id";

		public string IndexKey => ZString.Concat((((CAttackCombo)(this)).OwnerID), (string)("_"), (((CAttackCombo)(this)).Id));

		public string ExportFileName => ZString.Concat((string)("AI_"), (string)(((IExcelExportData)(this)).OwnerName));

		public int OwnerID
		{
			get
			{
				return __ownerID;
			}
			set
			{
				__ownerID = value;
			}
		}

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
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string InputList
		{
			get
			{
				return __InputList;
			}
			set
			{
				__InputList = value;
			}
		}

		public cfg.Perform.EInputType EnemyInputType
		{
			get
			{
				return __EnemyInputType;
			}
			set
			{
				__EnemyInputType = value;
			}
		}

		public string EnemyInputList
		{
			get
			{
				return __EnemyInputList;
			}
			set
			{
				__EnemyInputList = value;
			}
		}

		public int Cd
		{
			get
			{
				return __cd;
			}
			set
			{
				__cd = value;
			}
		}

		public string Group
		{
			get
			{
				return __Group;
			}
			set
			{
				__Group = value;
			}
		}

		public bool BTeamCD
		{
			get
			{
				return __bTeamCD;
			}
			set
			{
				__bTeamCD = value;
			}
		}

		public bool BGlobalCD
		{
			get
			{
				return __bGlobalCD;
			}
			set
			{
				__bGlobalCD = value;
			}
		}

		public FP RangeMin
		{
			get
			{
				return __rangeMin;
			}
			set
			{
				__rangeMin = value;
			}
		}

		public FP RangeMax
		{
			get
			{
				return __rangeMax;
			}
			set
			{
				__rangeMax = value;
			}
		}

		public cfg.attackCombo.EPoseDirection PoseDir
		{
			get
			{
				return __PoseDir;
			}
			set
			{
				__PoseDir = value;
			}
		}

		public bool BStartSkill
		{
			get
			{
				return __bStartSkill;
			}
			set
			{
				__bStartSkill = value;
			}
		}

		public bool BRandom
		{
			get
			{
				return __bRandom;
			}
			set
			{
				__bRandom = value;
			}
		}

		public int[] DeriveList
		{
			get
			{
				return __DeriveList;
			}
			set
			{
				__DeriveList = value;
			}
		}

		public int[] UnDeriveList
		{
			get
			{
				return __UnDeriveList;
			}
			set
			{
				__UnDeriveList = value;
			}
		}

		public List<CComboCondition> ComboSelectorGroup
		{
			get
			{
				return __ComboSelectorGroup;
			}
			set
			{
				__ComboSelectorGroup = value;
			}
		}

		public cfg.Perform.EActionTag[] ActionTag
		{
			get
			{
				return __ActionTag;
			}
			set
			{
				__ActionTag = value;
			}
		}

		public FP PrecastTime
		{
			get
			{
				return __PrecastTime;
			}
			set
			{
				__PrecastTime = value;
			}
		}

		public cfg.attackCombo.EComboTag[] Tag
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

		public bool BDeriveChange
		{
			get
			{
				return __bDeriveChange;
			}
			set
			{
				__bDeriveChange = value;
			}
		}

		public bool BDeriveSupport
		{
			get
			{
				return __bDeriveSupport;
			}
			set
			{
				__bDeriveSupport = value;
			}
		}

		public int[] SpChapterList
		{
			get
			{
				return __SpChapterList;
			}
			set
			{
				__SpChapterList = value;
			}
		}

		public int[] FakeAtkList
		{
			get
			{
				return __FakeAtkList;
			}
			set
			{
				__FakeAtkList = value;
			}
		}

		public CAttackCombo()
		{
			((CAttackCombo)(this)).ComboSelectorGroup = (List<CComboCondition>)(new List<CComboCondition>());
			((CAttackCombo)(this)).DeriveList = (Array.Empty<int>());
			((CAttackCombo)(this)).Tag = (Array.Empty<cfg.attackCombo.EComboTag>());
			((CAttackCombo)(this)).SpChapterList = (Array.Empty<int>());
			((CAttackCombo)(this)).FakeAtkList = (Array.Empty<int>());
		}

		public CAttackCombo(ByteBuf _buf)
		{
			int num = 4;
			int num10 = default;
			int num11 = default;
			int num6 = default;
			int num7 = default;
			int num5 = default;
			int num4 = default;
			int num2 = default;
			int num3 = default;
			int num16 = default;
			int num15 = default;
			int num14 = default;
			int num12 = default;
			int num9 = default;
			int num8 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num10 >= num11) ? 10 : 1);
					break;
				case 9:
					num = ((num6 >= num7) ? 7 : 0);
					break;
				case 0:
				{
					cfg.attackCombo.EComboTag eComboTag = (cfg.attackCombo.EComboTag)((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).Tag[num6] = eComboTag;
					num6 += 1;
					goto IL_0536;
				}
				case 18:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).ActionTag = (new cfg.Perform.EActionTag[num5]);
					num4 = 0;
					goto IL_055a;
				case 5:
					num = ((num4 >= num5) ? 20 : 19);
					break;
				case 6:
				{
					int num19 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).SpChapterList[num2] = num19;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0566;
				}
				case 7:
					((CAttackCombo)(this)).BDeriveChange = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).BDeriveSupport = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).SpChapterList = (new int[num3]);
					num2 = 0;
					goto IL_0566;
				case 19:
				{
					cfg.Perform.EActionTag eActionTag = (cfg.Perform.EActionTag)((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).ActionTag[num4] = eActionTag;
					num4 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_055a;
				}
				case 16:
					if (num16 >= num15)
					{
						return;
					}
					num = 3;
					break;
				case 8:
					num14 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).ComboSelectorGroup = (List<CComboCondition>)(new List<CComboCondition>(num14));
					num12 = 0;
					goto IL_01dd;
				case 20:
					((CAttackCombo)(this)).PrecastTime = (((ByteBuf)(_buf)).ReadFP64());
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).Tag = (new cfg.attackCombo.EComboTag[num7]);
					num6 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0536;
				default:
					base..ctor();
					((CAttackCombo)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).EnemyInputType = (cfg.Perform.EInputType)(((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).EnemyInputList = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).Cd = (((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).Group = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).BTeamCD = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).BGlobalCD = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).RangeMin = (((ByteBuf)(_buf)).ReadFP64());
					((CAttackCombo)(this)).RangeMax = (((ByteBuf)(_buf)).ReadFP64());
					((CAttackCombo)(this)).PoseDir = (cfg.attackCombo.EPoseDirection)(((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).BStartSkill = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).BRandom = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).DeriveList = (new int[num11]);
					num10 = 0;
					goto IL_0070;
				case 1:
				{
					int num18 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).DeriveList[num10] = num18;
					num10 += 1;
					goto IL_0070;
				}
				case 10:
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).UnDeriveList = (new int[num9]);
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0067;
				case 3:
				{
					int num17 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).FakeAtkList[num16] = num17;
					num16 += 1;
					goto IL_009c;
				}
				case 17:
					num15 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).FakeAtkList = (new int[num15]);
					num16 = 0;
					goto IL_009c;
				case 14:
					num = ((num12 >= num14) ? 18 : 13);
					break;
				case 15:
				{
					int num13 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).UnDeriveList[num8] = num13;
					num8 = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0067;
				}
				case 13:
				{
					CComboCondition item = CComboCondition.DeserializeCComboCondition((ByteBuf)(_buf));
					((CAttackCombo)(this)).ComboSelectorGroup.Add(item);
					num12 = ExprUtility.Add((num12), (1));
					goto IL_01dd;
				}
				case 2:
					num = ((num8 < num9) ? 15 : 8);
					break;
				case 12:
					{
						num = ((num2 < num3) ? 6 : 17);
						break;
					}
					IL_055a:
					num = 5;
					break;
					IL_009c:
					num = 16;
					break;
					IL_0067:
					num = 2;
					break;
					IL_0070:
					num = 11;
					break;
					IL_01dd:
					num = 14;
					break;
					IL_0536:
					num = 9;
					break;
					IL_0566:
					num = 12;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 6;
			int num15 = default;
			int num16 = default;
			int num11 = default;
			int num12 = default;
			int num10 = default;
			int num9 = default;
			int num6 = default;
			int num7 = default;
			int num3 = default;
			int num5 = default;
			int num4 = default;
			int num14 = default;
			int num13 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((num15 < num16) ? 17 : 7);
					continue;
				case 16:
					num11 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).FakeAtkList = (new int[num11]);
					num12 = 0;
					goto IL_0520;
				case 5:
					if (num12 >= num11)
					{
						return;
					}
					num = 20;
					continue;
				case 19:
					num = ((num10 >= num9) ? 4 : 8);
					continue;
				default:
					((CAttackCombo)(this)).OwnerID = (((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).InputList = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).EnemyInputType = (cfg.Perform.EInputType)(((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).EnemyInputList = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).Cd = (((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).Group = (string)(((ByteBuf)(_buf)).ReadString());
					((CAttackCombo)(this)).BTeamCD = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).BGlobalCD = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).RangeMin = (((ByteBuf)(_buf)).ReadFP64());
					((CAttackCombo)(this)).RangeMax = (((ByteBuf)(_buf)).ReadFP64());
					((CAttackCombo)(this)).PoseDir = (cfg.attackCombo.EPoseDirection)(((ByteBuf)(_buf)).ReadInt());
					((CAttackCombo)(this)).BStartSkill = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					((CAttackCombo)(this)).BRandom = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).DeriveList = (new int[num9]);
					num10 = 0;
					break;
				case 4:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).UnDeriveList = (new int[num6]);
					num7 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_049b;
				case 1:
				{
					int num19 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).SpChapterList[num3] = num19;
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0514;
				}
				case 2:
					num5 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).ActionTag = (new cfg.Perform.EActionTag[num5]);
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0587;
				case 10:
					((CAttackCombo)(this)).PrecastTime = (((ByteBuf)(_buf)).ReadFP64());
					num16 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).Tag = (new cfg.attackCombo.EComboTag[num16]);
					num15 = 0;
					goto IL_042c;
				case 20:
				{
					int num18 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).FakeAtkList[num12] = num18;
					num12 = ExprUtility.Add((num12), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0520;
				}
				case 8:
				{
					int num17 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).DeriveList[num10] = num17;
					num10 += 1;
					break;
				}
				case 3:
				{
					cfg.Perform.EActionTag eActionTag = (cfg.Perform.EActionTag)((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).ActionTag[num4] = eActionTag;
					num4 += 1;
					goto IL_0587;
				}
				case 12:
				{
					CComboCondition item = CComboCondition.DeserializeCComboCondition((ByteBuf)(_buf));
					((CAttackCombo)(this)).ComboSelectorGroup.Add(item);
					num14 += 1;
					goto IL_04cd;
				}
				case 18:
					num = ((num14 < num13) ? 12 : 2);
					continue;
				case 17:
				{
					cfg.attackCombo.EComboTag eComboTag = (cfg.attackCombo.EComboTag)((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).Tag[num15] = eComboTag;
					num15 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_042c;
				}
				case 11:
					num13 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CAttackCombo)(this)).ComboSelectorGroup = (List<CComboCondition>)(new List<CComboCondition>(num13));
					num14 = 0;
					goto IL_04cd;
				case 14:
					num = ((num3 < num2) ? 1 : 16);
					continue;
				case 0:
					num = ((num7 >= num6) ? 11 : 15);
					continue;
				case 15:
				{
					int num8 = ((ByteBuf)(_buf)).ReadInt();
					((CAttackCombo)(this)).UnDeriveList[num7] = num8;
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_049b;
				}
				case 9:
					num = ((num4 < num5) ? 3 : 10);
					continue;
				case 7:
					{
						((CAttackCombo)(this)).BDeriveChange = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						((CAttackCombo)(this)).BDeriveSupport = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((CAttackCombo)(this)).SpChapterList = (new int[num2]);
						num3 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0514;
					}
					IL_049b:
					num = 0;
					continue;
					IL_0520:
					num = 5;
					continue;
					IL_04cd:
					num = 18;
					continue;
					IL_042c:
					num = 13;
					continue;
					IL_0587:
					num = 9;
					continue;
					IL_0514:
					num = 14;
					continue;
				}
				num = 19;
			}
		}

		public static CAttackCombo DeserializeCAttackCombo(ByteBuf _buf)
		{
			return new CAttackCombo(_buf);
		}

		public override int GetTypeId()
		{
			return 544203931;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CComboCondition>.Enumerator enumerator = ((CAttackCombo)(this)).ComboSelectorGroup.GetEnumerator();
				try
				{
					CComboCondition cComboCondition = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								CComboCondition current = enumerator.Current;
								if (current == null)
								{
									cComboCondition = current;
									num = 3;
								}
								else
								{
									cComboCondition = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 2:
								((CComboCondition)(cComboCondition)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CComboCondition>.Enumerator enumerator = ((CAttackCombo)(this)).ComboSelectorGroup.GetEnumerator();
				try
				{
					CComboCondition cComboCondition = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								CComboCondition current = enumerator.Current;
								if (current == null)
								{
									cComboCondition = current;
									num = 3;
								}
								else
								{
									cComboCondition = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((CComboCondition)(cComboCondition)).TranslateText((Func<string, string, string>)(translator));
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
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}

		public override string ToString()
		{
			string[] array = new string[51];
			array[0] = "{ OwnerID:";
			array[1] = ((CAttackCombo)(this)).OwnerID.ToString();
			array[2] = ",Id:";
			array[3] = ((CAttackCombo)(this)).Id.ToString();
			array[4] = ",Name:";
			array[5] = ((CAttackCombo)(this)).Name;
			array[6] = ",InputList:";
			array[7] = ((CAttackCombo)(this)).InputList;
			array[8] = ",EnemyInputType:";
			array[9] = ((CAttackCombo)(this)).EnemyInputType.ToString();
			array[10] = ",EnemyInputList:";
			array[11] = ((CAttackCombo)(this)).EnemyInputList;
			array[12] = ",Cd:";
			array[13] = ((CAttackCombo)(this)).Cd.ToString();
			array[14] = ",Group:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((CAttackCombo)(this)).Group;
			array[16] = ",BTeamCD:";
			array[17] = ((CAttackCombo)(this)).BTeamCD.ToString();
			array[18] = ",BGlobalCD:";
			array[19] = ((CAttackCombo)(this)).BGlobalCD.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",RangeMin:";
			array[21] = ((CAttackCombo)(this)).RangeMin.ToString();
			array[22] = ",RangeMax:";
			array[23] = ((CAttackCombo)(this)).RangeMax.ToString();
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",PoseDir:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = ((CAttackCombo)(this)).PoseDir.ToString();
			array[26] = ",BStartSkill:";
			array[0x663CB294 ^ 1715253903] = ((CAttackCombo)(this)).BStartSkill.ToString();
			array[28] = ",BRandom:";
			array[ExprUtility.Xor((886044102), (886044123))] = ((CAttackCombo)(this)).BRandom.ToString();
			array[0x23965891 ^ 597055631] = ",DeriveList:";
			array[31] = StringUtil.CollectionToString((IEnumerable<int>)(((CAttackCombo)(this)).DeriveList));
			array[32] = ",UnDeriveList:";
			array[33] = StringUtil.CollectionToString((IEnumerable<int>)(((CAttackCombo)(this)).UnDeriveList));
			array[34] = ",ComboSelectorGroup:";
			array[35] = StringUtil.CollectionToString((IEnumerable<CComboCondition>)(((CAttackCombo)(this)).ComboSelectorGroup));
			array[36] = ",ActionTag:";
			array[37] = StringUtil.CollectionToString((IEnumerable<cfg.Perform.EActionTag>)(((CAttackCombo)(this)).ActionTag));
			array[38] = ",PrecastTime:";
			array[ExprUtility.Add((211491680), (-211491641))] = ((CAttackCombo)(this)).PrecastTime.ToString();
			array[40] = ",Tag:";
			array[ExprUtility.Add((589979090), (-589979049))] = StringUtil.CollectionToString((IEnumerable<cfg.attackCombo.EComboTag>)(((CAttackCombo)(this)).Tag));
			array[ExprUtility.Add((-890109571), (890109613))] = ",BDeriveChange:";
			array[43] = ((CAttackCombo)(this)).BDeriveChange.ToString();
			array[44] = ",BDeriveSupport:";
			array[45] = ((CAttackCombo)(this)).BDeriveSupport.ToString();
			array[46] = ",SpChapterList:";
			array[47] = StringUtil.CollectionToString((IEnumerable<int>)(((CAttackCombo)(this)).SpChapterList));
			array[ExprUtility.Xor((2107430259), (2107430211))] = ",FakeAtkList:";
			array[ExprUtility.Multiply((1701099547), (-457783901))] = StringUtil.CollectionToString((IEnumerable<int>)(((CAttackCombo)(this)).FakeAtkList));
			array[50] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((CAttackCombo)(this)).Name.ToString();
		}
	}
}
