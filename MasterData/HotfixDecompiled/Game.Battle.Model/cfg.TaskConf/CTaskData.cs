namespace cfg.TaskConf
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTaskData : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ETaskType __Type;

		[fsSerializeAs("TextID")]
		[LubanName("TextID")]
		private int __TextID;

		[fsSerializeAs("ResetType")]
		[LubanName("ResetType")]
		private ResetType __ResetType;

		[fsSerializeAs("AutoReward")]
		[LubanName("AutoReward")]
		private AutoReward __AutoReward;

		[fsSerializeAs("TextDescriptionID")]
		[LubanName("TextDescriptionID")]
		private int __TextDescriptionID;

		[fsSerializeAs("PreTaskList")]
		[LubanName("PreTaskList")]
		private List<int> __PreTaskList;

		[fsSerializeAs("SubTaskList")]
		[LubanName("SubTaskList")]
		private List<int> __SubTaskList;

		[fsSerializeAs("TaskConditionList")]
		[LubanName("TaskConditionList")]
		private List<int> __TaskConditionList;

		[fsSerializeAs("RewardList")]
		[LubanName("RewardList")]
		private List<Reward> __RewardList;

		public const int __ID__ = -1153214739;

		public int Id
		{
			get
			{
				return __Id;
			}
			set
			{
				__Id = value;
			}
		}

		public ETaskType Type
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

		public int TextID
		{
			get
			{
				return __TextID;
			}
			set
			{
				__TextID = value;
			}
		}

		public ResetType ResetType
		{
			get
			{
				return __ResetType;
			}
			set
			{
				__ResetType = value;
			}
		}

		public AutoReward AutoReward
		{
			get
			{
				return __AutoReward;
			}
			set
			{
				__AutoReward = value;
			}
		}

		public int TextDescriptionID
		{
			get
			{
				return __TextDescriptionID;
			}
			set
			{
				__TextDescriptionID = value;
			}
		}

		public List<int> PreTaskList
		{
			get
			{
				return __PreTaskList;
			}
			set
			{
				__PreTaskList = value;
			}
		}

		public List<CTaskData> PreTaskList_Ref { get; private set; }

		public List<int> SubTaskList
		{
			get
			{
				return __SubTaskList;
			}
			set
			{
				__SubTaskList = value;
			}
		}

		public List<CTaskData> SubTaskList_Ref { get; private set; }

		public List<int> TaskConditionList
		{
			get
			{
				return __TaskConditionList;
			}
			set
			{
				__TaskConditionList = value;
			}
		}

		public List<Reward> RewardList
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

		public CTaskData(ByteBuf _buf)
		{
			int num = 5;
			int num9 = default;
			int num8 = default;
			int num3 = default;
			int num2 = default;
			int num5 = default;
			int num4 = default;
			int num7 = default;
			int num6 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).SubTaskList = (List<int>)(new List<int>(num9));
					num8 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
					if (num3 >= num2)
					{
						return;
					}
					num = 0;
					continue;
				case 8:
					num = ((num5 >= num4) ? 11 : 3);
					continue;
				case 4:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.TaskConf.CTaskData)(this)).SubTaskList.Add(item2);
					num8 += 1;
					break;
				}
				case 3:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.TaskConf.CTaskData)(this)).PreTaskList.Add(item4);
					num5 = ExprUtility.Add((num5), (1));
					goto IL_00a2;
				}
				case 6:
				{
					int item3 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.TaskConf.CTaskData)(this)).TaskConditionList.Add(item3);
					num7 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0205;
				}
				case 7:
					num = ((num7 < num6) ? 6 : 1);
					continue;
				case 9:
					num = ((num8 < num9) ? 4 : 10);
					continue;
				case 10:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).TaskConditionList = (List<int>)(new List<int>(num6));
					num7 = 0;
					goto IL_0205;
				default:
					base..ctor();
					((cfg.TaskConf.CTaskData)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).Type = (cfg.TaskConf.ETaskType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).ResetType = (cfg.TaskConf.ResetType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).AutoReward = (cfg.TaskConf.AutoReward)(((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).TextDescriptionID = (((ByteBuf)(_buf)).ReadInt());
					num4 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).PreTaskList = (List<int>)(new List<int>(num4));
					num5 = 0;
					goto IL_00a2;
				case 0:
				{
					Reward item = cfg.TaskConf.Reward.DeserializeReward((ByteBuf)(_buf));
					((cfg.TaskConf.CTaskData)(this)).RewardList.Add(item);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0179;
				}
				case 1:
					{
						num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
						((cfg.TaskConf.CTaskData)(this)).RewardList = (List<cfg.TaskConf.Reward>)(new List<Reward>(num2));
						num3 = 0;
						goto IL_0179;
					}
					IL_0179:
					num = 2;
					continue;
					IL_0205:
					num = 7;
					continue;
					IL_00a2:
					num = 8;
					continue;
				}
				num = 9;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 1;
			int num9 = default;
			int num2 = default;
			int num6 = default;
			int num5 = default;
			int num8 = default;
			int num4 = default;
			int num7 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.TaskConf.CTaskData)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).Type = (cfg.TaskConf.ETaskType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).TextID = (((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).ResetType = (cfg.TaskConf.ResetType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).AutoReward = (cfg.TaskConf.AutoReward)(((ByteBuf)(_buf)).ReadInt());
					((cfg.TaskConf.CTaskData)(this)).TextDescriptionID = (((ByteBuf)(_buf)).ReadInt());
					num9 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).PreTaskList = (List<int>)(new List<int>(num9));
					num2 = 0;
					goto IL_0040;
				case 11:
					num6 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).SubTaskList = (List<int>)(new List<int>(num6));
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01d3;
				case 9:
					num = ((num5 < num6) ? 2 : 3);
					break;
				case 8:
				{
					int item4 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.TaskConf.CTaskData)(this)).TaskConditionList.Add(item4);
					num8 = ExprUtility.Add((num8), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_02bd;
				}
				case 7:
					num = ((num2 >= num9) ? 11 : 10);
					break;
				case 6:
				{
					Reward item3 = cfg.TaskConf.Reward.DeserializeReward((ByteBuf)(_buf));
					((cfg.TaskConf.CTaskData)(this)).RewardList.Add(item3);
					num4 = ExprUtility.Add((num4), (1));
					goto IL_02b1;
				}
				case 2:
				{
					int item2 = ((ByteBuf)(_buf)).ReadInt();
					((cfg.TaskConf.CTaskData)(this)).SubTaskList.Add(item2);
					num5 += 1;
					goto IL_01d3;
				}
				case 5:
					num = ((num8 >= num7) ? 4 : 8);
					break;
				case 3:
					num7 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).TaskConditionList = (List<int>)(new List<int>(num7));
					num8 = 0;
					goto IL_02bd;
				case 0:
					if (num4 < num3)
					{
						num = 6;
						break;
					}
					return;
				case 4:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.TaskConf.CTaskData)(this)).RewardList = (List<cfg.TaskConf.Reward>)(new List<Reward>(num3));
					num4 = 0;
					goto IL_02b1;
				case 10:
					{
						int item = ((ByteBuf)(_buf)).ReadInt();
						((cfg.TaskConf.CTaskData)(this)).PreTaskList.Add(item);
						num2 += 1;
						goto IL_0040;
					}
					IL_0040:
					num = 7;
					break;
					IL_02b1:
					num = 0;
					break;
					IL_01d3:
					num = 9;
					break;
					IL_02bd:
					num = 5;
					break;
				}
			}
		}

		public static CTaskData DeserializeCTaskData(ByteBuf _buf)
		{
			return new CTaskData(_buf);
		}

		public override int GetTypeId()
		{
			return -1153214739;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				TbTaskData tbTaskData = (TbTaskData)_tables["TaskConf.TbTaskData"];
				((cfg.TaskConf.CTaskData)(this)).PreTaskList_Ref = (List<cfg.TaskConf.CTaskData>)(new List<CTaskData>());
				List<int>.Enumerator enumerator = ((cfg.TaskConf.CTaskData)(this)).PreTaskList.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0098:
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_0058;
							}
							int current = enumerator.Current;
							((cfg.TaskConf.CTaskData)(this)).PreTaskList_Ref.Add(((cfg.TaskConf.TbTaskData)(tbTaskData)).GetOrDefault((current)));
							goto IL_0098;
							continue;
							end_IL_0058:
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
					TbTaskData tbTaskData2 = (TbTaskData)_tables["TaskConf.TbTaskData"];
					((cfg.TaskConf.CTaskData)(this)).SubTaskList_Ref = (List<cfg.TaskConf.CTaskData>)(new List<CTaskData>());
					enumerator = ((cfg.TaskConf.CTaskData)(this)).SubTaskList.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0144:
							int num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0133;
									}
									num = 0;
									continue;
								}
								int current2 = enumerator.Current;
								((cfg.TaskConf.CTaskData)(this)).SubTaskList_Ref.Add(((cfg.TaskConf.TbTaskData)(tbTaskData2)).GetOrDefault((current2)));
								goto IL_0144;
								continue;
								end_IL_0133:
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
						List<Reward>.Enumerator enumerator2 = ((cfg.TaskConf.CTaskData)(this)).RewardList.GetEnumerator();
						try
						{
							Reward reward = default;
							while (true)
							{
								int num = 3;
								while (true)
								{
									switch (num)
									{
									default:
									{
										Reward current3 = enumerator2.Current;
										if (current3 == null)
										{
											reward = current3;
											num = 0;
										}
										else
										{
											reward = current3;
											num = 2;
										}
										continue;
									}
									case 3:
										if (enumerator2.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									case 2:
										((cfg.TaskConf.Reward)(reward)).Resolve((Dictionary<string, object>)(_tables));
										break;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<Reward>.Enumerator enumerator = ((cfg.TaskConf.CTaskData)(this)).RewardList.GetEnumerator();
				try
				{
					Reward reward = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								Reward current = enumerator.Current;
								if (current == null)
								{
									reward = current;
									num = 3;
								}
								else
								{
									reward = current;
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
								return;
							case 1:
								((cfg.TaskConf.Reward)(reward)).TranslateText((Func<string, string, string>)(translator));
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
			array[0] = "{ Id:";
			array[1] = ((cfg.TaskConf.CTaskData)(this)).Id.ToString();
			array[2] = ",Type:";
			array[3] = ((cfg.TaskConf.CTaskData)(this)).Type.ToString();
			array[4] = ",TextID:";
			array[5] = ((cfg.TaskConf.CTaskData)(this)).TextID.ToString();
			array[6] = ",ResetType:";
			array[7] = ((cfg.TaskConf.CTaskData)(this)).ResetType.ToString();
			array[8] = ",AutoReward:";
			array[9] = ((cfg.TaskConf.CTaskData)(this)).AutoReward.ToString();
			array[10] = ",TextDescriptionID:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.TaskConf.CTaskData)(this)).TextDescriptionID.ToString();
			array[12] = ",PreTaskList:";
			array[13] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.TaskConf.CTaskData)(this)).PreTaskList));
			array[14] = ",SubTaskList:";
			array[0x7FE0CA88 ^ 2145438343] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.TaskConf.CTaskData)(this)).SubTaskList));
			array[16] = ",TaskConditionList:";
			array[17] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.TaskConf.CTaskData)(this)).TaskConditionList));
			array[18] = ",RewardList:";
			array[19] = StringUtil.CollectionToString((IEnumerable<cfg.TaskConf.Reward>)(((cfg.TaskConf.CTaskData)(this)).RewardList));
			array[20] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.TaskConf.CTaskData)(this)).TextDescriptionID.ToString();
		}
	}
}
