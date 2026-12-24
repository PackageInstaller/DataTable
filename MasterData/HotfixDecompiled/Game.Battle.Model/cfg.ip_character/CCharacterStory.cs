namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterStory : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Sequence")]
		[LubanName("Sequence")]
		private int __Sequence;

		[fsSerializeAs("NameTextID")]
		[LubanName("NameTextID")]
		private int __NameTextID;

		[fsSerializeAs("StoryType")]
		[LubanName("StoryType")]
		private EStoryType __StoryType;

		[fsSerializeAs("StoryLogicID")]
		[LubanName("StoryLogicID")]
		private int __StoryLogicID;

		[fsSerializeAs("Locked")]
		[LubanName("Locked")]
		private string __Locked;

		[fsSerializeAs("Unlocked")]
		[LubanName("Unlocked")]
		private string __Unlocked;

		[fsSerializeAs("Completed")]
		[LubanName("Completed")]
		private string __Completed;

		[fsSerializeAs("BattleID")]
		[LubanName("BattleID")]
		private int __BattleID;

		[fsSerializeAs("BattleAreaName")]
		[LubanName("BattleAreaName")]
		private int __BattleAreaName;

		[fsSerializeAs("BattleName")]
		[LubanName("BattleName")]
		private int __BattleName;

		[fsSerializeAs("DescriptionTextID")]
		[LubanName("DescriptionTextID")]
		private int __DescriptionTextID;

		[fsSerializeAs("CompetitionLimitList")]
		[LubanName("CompetitionLimitList")]
		private List<cfg.CommonCondition.CultivationConditionBase> __CompetitionLimitList;

		[fsSerializeAs("RewardList")]
		[LubanName("RewardList")]
		private List<RewardBase> __RewardList;

		public const int __ID__ = -167979886;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public int Sequence
		{
			get
			{
				return __Sequence;
			}
			set
			{
				__Sequence = value;
			}
		}

		public int NameTextID
		{
			get
			{
				return __NameTextID;
			}
			set
			{
				__NameTextID = value;
			}
		}

		public EStoryType StoryType
		{
			get
			{
				return __StoryType;
			}
			set
			{
				__StoryType = value;
			}
		}

		public int StoryLogicID
		{
			get
			{
				return __StoryLogicID;
			}
			set
			{
				__StoryLogicID = value;
			}
		}

		public string Locked
		{
			get
			{
				return __Locked;
			}
			set
			{
				__Locked = value;
			}
		}

		public string Unlocked
		{
			get
			{
				return __Unlocked;
			}
			set
			{
				__Unlocked = value;
			}
		}

		public string Completed
		{
			get
			{
				return __Completed;
			}
			set
			{
				__Completed = value;
			}
		}

		public int BattleID
		{
			get
			{
				return __BattleID;
			}
			set
			{
				__BattleID = value;
			}
		}

		public int BattleAreaName
		{
			get
			{
				return __BattleAreaName;
			}
			set
			{
				__BattleAreaName = value;
			}
		}

		public int BattleName
		{
			get
			{
				return __BattleName;
			}
			set
			{
				__BattleName = value;
			}
		}

		public int DescriptionTextID
		{
			get
			{
				return __DescriptionTextID;
			}
			set
			{
				__DescriptionTextID = value;
			}
		}

		public List<cfg.CommonCondition.CultivationConditionBase> CompetitionLimitList
		{
			get
			{
				return __CompetitionLimitList;
			}
			set
			{
				__CompetitionLimitList = value;
			}
		}

		public List<RewardBase> RewardList
		{
			get
			{
				return __RewardList;
			}
			set
			{
				__RewardList = value;
			}
		}

		public CCharacterStory(ByteBuf _buf)
		{
			int num = 5;
			int num3 = default;
			int num5 = default;
			int num2 = default;
			int num4 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					RewardBase item2 = cfg.ip_character.RewardBase.DeserializeRewardBase((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterStory)(this)).RewardList.Add(item2);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_009e;
				}
				case 1:
				{
					cfg.CommonCondition.CultivationConditionBase item = cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList.Add(item);
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 4:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					continue;
				case 2:
					num = ((num5 < num4) ? 1 : 3);
					continue;
				default:
					base..ctor();
					((cfg.ip_character.CCharacterStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).StoryType = (cfg.ip_character.EStoryType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).StoryLogicID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).Locked = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterStory)(this)).Unlocked = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterStory)(this)).Completed = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterStory)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).BattleAreaName = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).BattleName = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList = (List<cfg.CommonCondition.CultivationConditionBase>)(new List<cfg.CommonCondition.CultivationConditionBase>(num4));
					num5 = 0;
					break;
				case 3:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.ip_character.CCharacterStory)(this)).RewardList = (List<cfg.ip_character.RewardBase>)(new List<RewardBase>(num2));
						num3 = 0;
						goto IL_009e;
					}
					IL_009e:
					num = 4;
					continue;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					RewardBase item = cfg.ip_character.RewardBase.DeserializeRewardBase((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterStory)(this)).RewardList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0101;
				}
				case 1:
				{
					cfg.CommonCondition.CultivationConditionBase item2 = cfg.CommonCondition.CultivationConditionBase.DeserializeCultivationConditionBase((ByteBuf)(_buf));
					((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList.Add(item2);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_002b;
				}
				case 0:
					num = ((num5 >= num4) ? 4 : 1);
					break;
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterStory)(this)).RewardList = (List<cfg.ip_character.RewardBase>)(new List<RewardBase>(num3));
					num2 = 0;
					goto IL_0101;
				default:
					((cfg.ip_character.CCharacterStory)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).Sequence = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).NameTextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).StoryType = (cfg.ip_character.EStoryType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).StoryLogicID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).Locked = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterStory)(this)).Unlocked = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterStory)(this)).Completed = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.ip_character.CCharacterStory)(this)).BattleID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).BattleAreaName = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).BattleName = (((ByteBuf)(_buf)).ReadInt());
					((cfg.ip_character.CCharacterStory)(this)).DescriptionTextID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList = (List<cfg.CommonCondition.CultivationConditionBase>)(new List<cfg.CommonCondition.CultivationConditionBase>(num4));
					num5 = 0;
					goto IL_002b;
				case 3:
					{
						if (num2 >= num3)
						{
							return;
						}
						num = 5;
						break;
					}
					IL_002b:
					num = 0;
					break;
					IL_0101:
					num = 3;
					break;
				}
			}
		}

		public static CCharacterStory DeserializeCCharacterStory(ByteBuf _buf)
		{
			return new CCharacterStory(_buf);
		}

		public override int GetTypeId()
		{
			return -167979886;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.CommonCondition.CultivationConditionBase>.Enumerator enumerator = ((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList.GetEnumerator();
				try
				{
					cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
					while (true)
					{
						IL_0064:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
							default:
							{
								cfg.CommonCondition.CultivationConditionBase current = enumerator.Current;
								if (current == null)
								{
									cultivationConditionBase = current;
									num = 2;
								}
								else
								{
									cultivationConditionBase = current;
									num = 1;
								}
								continue;
							}
							case 2:
								break;
							case 1:
								((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
							}
							goto IL_0064;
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
					List<RewardBase>.Enumerator enumerator2 = ((cfg.ip_character.CCharacterStory)(this)).RewardList.GetEnumerator();
					try
					{
						RewardBase rewardBase = default;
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
									num = 3;
									continue;
								case 1:
									break;
								case 0:
									((cfg.ip_character.RewardBase)(rewardBase)).Resolve((Dictionary<string, object>)(_tables));
									break;
								default:
								{
									RewardBase current2 = enumerator2.Current;
									if (current2 == null)
									{
										rewardBase = current2;
										num = 1;
									}
									else
									{
										rewardBase = current2;
										num = 0;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<cfg.CommonCondition.CultivationConditionBase>.Enumerator enumerator = ((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList.GetEnumerator();
				try
				{
					cfg.CommonCondition.CultivationConditionBase cultivationConditionBase = default;
					while (true)
					{
						IL_004b:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							default:
							{
								cfg.CommonCondition.CultivationConditionBase current = enumerator.Current;
								if (current == null)
								{
									cultivationConditionBase = current;
									num = 1;
								}
								else
								{
									cultivationConditionBase = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.CommonCondition.CultivationConditionBase)(cultivationConditionBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									goto end_IL_0033;
								}
								num = 3;
								continue;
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
				{
					List<RewardBase>.Enumerator enumerator2 = ((cfg.ip_character.CCharacterStory)(this)).RewardList.GetEnumerator();
					try
					{
						RewardBase rewardBase = default;
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator2.MoveNext())
									{
										return;
									}
									num = 3;
									continue;
								case 2:
									((cfg.ip_character.RewardBase)(rewardBase)).TranslateText((Func<string, string, string>)(translator));
									break;
								case 1:
									break;
								default:
								{
									RewardBase current2 = enumerator2.Current;
									if (current2 == null)
									{
										rewardBase = current2;
										num = 1;
									}
									else
									{
										rewardBase = current2;
										num = 2;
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

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((886044102), (886044123))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ID:";
			array[1] = ((cfg.ip_character.CCharacterStory)(this)).ID.ToString();
			array[2] = ",Sequence:";
			array[3] = ((cfg.ip_character.CCharacterStory)(this)).Sequence.ToString();
			array[4] = ",NameTextID:";
			array[5] = ((cfg.ip_character.CCharacterStory)(this)).NameTextID.ToString();
			array[6] = ",StoryType:";
			array[7] = ((cfg.ip_character.CCharacterStory)(this)).StoryType.ToString();
			array[8] = ",StoryLogicID:";
			array[9] = ((cfg.ip_character.CCharacterStory)(this)).StoryLogicID.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",Locked:";
			array[11] = ((cfg.ip_character.CCharacterStory)(this)).Locked;
			array[12] = ",Unlocked:";
			array[13] = ((cfg.ip_character.CCharacterStory)(this)).Unlocked;
			array[14] = ",Completed:";
			array[ExprUtility.Xor((2145438344), (2145438343))] = ((cfg.ip_character.CCharacterStory)(this)).Completed;
			array[16] = ",BattleID:";
			array[17] = ((cfg.ip_character.CCharacterStory)(this)).BattleID.ToString();
			array[18] = ",BattleAreaName:";
			array[ExprUtility.Add((-603827156), (603827175))] = ((cfg.ip_character.CCharacterStory)(this)).BattleAreaName.ToString();
			array[20] = ",BattleName:";
			array[ExprUtility.Add((-225272162), (225272183))] = ((cfg.ip_character.CCharacterStory)(this)).BattleName.ToString();
			array[22] = ",DescriptionTextID:";
			array[23] = ((cfg.ip_character.CCharacterStory)(this)).DescriptionTextID.ToString();
			array[24] = ",CompetitionLimitList:";
			array[ExprUtility.Xor((1470916642), (1470916667))] = StringUtil.CollectionToString((IEnumerable<cfg.CommonCondition.CultivationConditionBase>)(((cfg.ip_character.CCharacterStory)(this)).CompetitionLimitList));
			array[26] = ",RewardList:";
			array[0x663CB294 ^ 1715253903] = StringUtil.CollectionToString((IEnumerable<cfg.ip_character.RewardBase>)(((cfg.ip_character.CCharacterStory)(this)).RewardList));
			array[28] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.ip_character.CCharacterStory)(this)).NameTextID.ToString();
		}
	}
}
