namespace cfg.Achievement
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAchievementProgress : BeanBase
	{
		[fsSerializeAs("Progress")]
		[LubanName("Progress")]
		private int __Progress;

		[fsSerializeAs("RewardList")]
		[LubanName("RewardList")]
		private List<Reward> __RewardList;

		public const int __ID__ = -1672466760;

		public int Progress
		{
			get
			{
				return __Progress;
			}
			set
			{
				__Progress = value;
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

		public CAchievementProgress(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					((cfg.Achievement.CAchievementProgress)(this)).Progress = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Achievement.CAchievementProgress)(this)).RewardList = (List<cfg.Achievement.Reward>)(new List<Reward>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
				{
					Reward item = cfg.Achievement.Reward.DeserializeReward((ByteBuf)(_buf));
					((cfg.Achievement.CAchievementProgress)(this)).RewardList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 1;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1750_default;
			__obf_state_1750_2:
				{
					Reward item = cfg.Achievement.Reward.DeserializeReward((ByteBuf)(_buf));
					((cfg.Achievement.CAchievementProgress)(this)).RewardList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b0;
				}
			__obf_state_1750_1:
				if (num3 >= num2)
				{
					return;
				}
				goto __obf_state_1750_2;
			__obf_state_1750_default:
				{
					((cfg.Achievement.CAchievementProgress)(this)).Progress = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Achievement.CAchievementProgress)(this)).RewardList = (List<cfg.Achievement.Reward>)(new List<Reward>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b0;
				}
			IL_00b0:
				goto __obf_state_1750_1;


		}

		public static CAchievementProgress DeserializeCAchievementProgress(ByteBuf _buf)
		{
			return new CAchievementProgress(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-717980357), (-809893720));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Reward>.Enumerator enumerator = ((cfg.Achievement.CAchievementProgress)(this)).RewardList.GetEnumerator();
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
							case 2:
								((cfg.Achievement.Reward)(reward)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							default:
							{
								Reward current = enumerator.Current;
								if (current == null)
								{
									reward = current;
									num = 1;
								}
								else
								{
									reward = current;
									num = 2;
								}
								continue;
							}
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
				List<Reward>.Enumerator enumerator = ((cfg.Achievement.CAchievementProgress)(this)).RewardList.GetEnumerator();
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
									num = 2;
								}
								else
								{
									reward = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((cfg.Achievement.Reward)(reward)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 2:
								break;
							case 0:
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
			string[] array = new string[5];
			array[0] = "{ Progress:";
			array[1] = ((cfg.Achievement.CAchievementProgress)(this)).Progress.ToString();
			array[2] = ",RewardList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Achievement.Reward>)(((cfg.Achievement.CAchievementProgress)(this)).RewardList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
