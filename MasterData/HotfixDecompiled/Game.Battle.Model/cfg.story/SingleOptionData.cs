namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class SingleOptionData : BeanBase
	{
		[fsSerializeAs("OptionID")]
		[LubanName("OptionID")]
		private int __OptionID;

		[fsSerializeAs("Content")]
		[LubanName("Content")]
		private string __Content;

		[fsSerializeAs("Probability")]
		[LubanName("Probability")]
		private int __Probability;

		[fsSerializeAs("IsAlwaysTrigger")]
		[LubanName("IsAlwaysTrigger")]
		private bool __IsAlwaysTrigger;

		[fsSerializeAs("StoryConditionList")]
		[LubanName("StoryConditionList")]
		private List<cfg.LogicCondition.ConditionBase> __StoryConditionList;

		[fsSerializeAs("StoryVarID")]
		[LubanName("StoryVarID")]
		private int __StoryVarID;

		[fsSerializeAs("Icon")]
		[LubanName("Icon")]
		private string __Icon;

		public const int __ID__ = 1460332576;

		public int OptionID
		{
			get
			{
				return __OptionID;
			}
			set
			{
				__OptionID = value;
			}
		}

		public string Content
		{
			get
			{
				return __Content;
			}
			set
			{
				__Content = value;
			}
		}

		public int Probability
		{
			get
			{
				return __Probability;
			}
			set
			{
				__Probability = value;
			}
		}

		public bool IsAlwaysTrigger
		{
			get
			{
				return __IsAlwaysTrigger;
			}
			set
			{
				__IsAlwaysTrigger = value;
			}
		}

		public List<cfg.LogicCondition.ConditionBase> StoryConditionList
		{
			get
			{
				return __StoryConditionList;
			}
			set
			{
				__StoryConditionList = value;
			}
		}

		public int StoryVarID
		{
			get
			{
				return __StoryVarID;
			}
			set
			{
				__StoryVarID = value;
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

		public SingleOptionData(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.story.SingleOptionData)(this)).OptionID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.story.SingleOptionData)(this)).Content = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.story.SingleOptionData)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
					((cfg.story.SingleOptionData)(this)).IsAlwaysTrigger = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.story.SingleOptionData)(this)).StoryConditionList = (List<cfg.LogicCondition.ConditionBase>)(new List<cfg.LogicCondition.ConditionBase>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d3;
				case 1:
					num = ((num2 < num3) ? 3 : 0);
					break;
				case 3:
				{
					cfg.LogicCondition.ConditionBase item = cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf));
					((cfg.story.SingleOptionData)(this)).StoryConditionList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d3;
				}
				case 0:
					{
						((cfg.story.SingleOptionData)(this)).StoryVarID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.SingleOptionData)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00d3:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.story.SingleOptionData)(this)).OptionID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.story.SingleOptionData)(this)).Content = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.story.SingleOptionData)(this)).Probability = (((ByteBuf)(_buf)).ReadInt());
					((cfg.story.SingleOptionData)(this)).IsAlwaysTrigger = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.story.SingleOptionData)(this)).StoryConditionList = (List<cfg.LogicCondition.ConditionBase>)(new List<cfg.LogicCondition.ConditionBase>(num3));
					num2 = 0;
					goto IL_00b9;
				case 2:
					num = ((num2 >= num3) ? 0 : 3);
					break;
				case 3:
				{
					cfg.LogicCondition.ConditionBase item = cfg.LogicCondition.ConditionBase.DeserializeConditionBase((ByteBuf)(_buf));
					((cfg.story.SingleOptionData)(this)).StoryConditionList.Add(item);
					num2 += 1;
					goto IL_00b9;
				}
				case 0:
					{
						((cfg.story.SingleOptionData)(this)).StoryVarID = (((ByteBuf)(_buf)).ReadInt());
						((cfg.story.SingleOptionData)(this)).Icon = (string)(((ByteBuf)(_buf)).ReadString());
						return;
					}
					IL_00b9:
					num = 2;
					break;
				}
			}
		}

		public static SingleOptionData DeserializeSingleOptionData(ByteBuf _buf)
		{
			return new SingleOptionData(_buf);
		}

		public override int GetTypeId()
		{
			return 1460332576;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.LogicCondition.ConditionBase>.Enumerator enumerator = ((cfg.story.SingleOptionData)(this)).StoryConditionList.GetEnumerator();
				try
				{
					cfg.LogicCondition.ConditionBase conditionBase = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								cfg.LogicCondition.ConditionBase current = enumerator.Current;
								if (current == null)
								{
									conditionBase = current;
									num = 1;
								}
								else
								{
									conditionBase = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 2:
								((cfg.LogicCondition.ConditionBase)(conditionBase)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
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
				List<cfg.LogicCondition.ConditionBase>.Enumerator enumerator = ((cfg.story.SingleOptionData)(this)).StoryConditionList.GetEnumerator();
				try
				{
					cfg.LogicCondition.ConditionBase conditionBase = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							case 0:
								((cfg.LogicCondition.ConditionBase)(conditionBase)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								cfg.LogicCondition.ConditionBase current = enumerator.Current;
								if (current == null)
								{
									conditionBase = current;
									num = 1;
								}
								else
								{
									conditionBase = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								return;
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
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ OptionID:";
			array[1] = ((cfg.story.SingleOptionData)(this)).OptionID.ToString();
			array[2] = ",Content:";
			array[3] = ((cfg.story.SingleOptionData)(this)).Content;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Probability:";
			array[5] = ((cfg.story.SingleOptionData)(this)).Probability.ToString();
			array[6] = ",IsAlwaysTrigger:";
			array[7] = ((cfg.story.SingleOptionData)(this)).IsAlwaysTrigger.ToString();
			array[8] = ",StoryConditionList:";
			array[9] = StringUtil.CollectionToString((IEnumerable<cfg.LogicCondition.ConditionBase>)(((cfg.story.SingleOptionData)(this)).StoryConditionList));
			array[10] = ",StoryVarID:";
			array[11] = ((cfg.story.SingleOptionData)(this)).StoryVarID.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",Icon:";
			array[13] = ((cfg.story.SingleOptionData)(this)).Icon;
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
