namespace cfg.StoryVariable
{
	[Serializable]
	[Name("", 0)]
	public sealed class CStoryVar : BeanBase
	{
		[fsSerializeAs("ChangeID")]
		[LubanName("ChangeID")]
		private int __ChangeID;

		[fsSerializeAs("ChangeList")]
		[LubanName("ChangeList")]
		private List<StoryVarCmd> __ChangeList;

		public const int __ID__ = -1180533736;

		public int ChangeID
		{
			get
			{
				return __ChangeID;
			}
			set
			{
				__ChangeID = value;
			}
		}

		public List<StoryVarCmd> ChangeList
		{
			get
			{
				return __ChangeList;
			}
			set
			{
				__ChangeList = value;
			}
		}

		public CStoryVar(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					StoryVarCmd item = cfg.StoryVariable.StoryVarCmd.DeserializeStoryVarCmd((ByteBuf)(_buf));
					((cfg.StoryVariable.CStoryVar)(this)).ChangeList.Add(item);
					num2 += 1;
					break;
				}
				default:
					base..ctor();
					((cfg.StoryVariable.CStoryVar)(this)).ChangeID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryVariable.CStoryVar)(this)).ChangeList = (List<cfg.StoryVariable.StoryVarCmd>)(new List<StoryVarCmd>(num3));
					num2 = 0;
					break;
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					StoryVarCmd item = cfg.StoryVariable.StoryVarCmd.DeserializeStoryVarCmd((ByteBuf)(_buf));
					((cfg.StoryVariable.CStoryVar)(this)).ChangeList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				default:
					((cfg.StoryVariable.CStoryVar)(this)).ChangeID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryVariable.CStoryVar)(this)).ChangeList = (List<cfg.StoryVariable.StoryVarCmd>)(new List<StoryVarCmd>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public static CStoryVar DeserializeCStoryVar(ByteBuf _buf)
		{
			return new CStoryVar(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1494345883), (-525101949));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<StoryVarCmd>.Enumerator enumerator = ((cfg.StoryVariable.CStoryVar)(this)).ChangeList.GetEnumerator();
				try
				{
					StoryVarCmd storyVarCmd = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							default:
							{
								StoryVarCmd current = enumerator.Current;
								if (current == null)
								{
									storyVarCmd = current;
									num = 2;
								}
								else
								{
									storyVarCmd = current;
									num = 3;
								}
								continue;
							}
							case 3:
								((cfg.StoryVariable.StoryVarCmd)(storyVarCmd)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<StoryVarCmd>.Enumerator enumerator = ((cfg.StoryVariable.CStoryVar)(this)).ChangeList.GetEnumerator();
				try
				{
					StoryVarCmd storyVarCmd = default;
					while (true)
					{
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
								return;
							default:
							{
								StoryVarCmd current = enumerator.Current;
								if (current == null)
								{
									storyVarCmd = current;
									num = 2;
								}
								else
								{
									storyVarCmd = current;
									num = 3;
								}
								continue;
							}
							case 2:
								break;
							case 3:
								((cfg.StoryVariable.StoryVarCmd)(storyVarCmd)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[5];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChangeID:";
			array[1] = ((cfg.StoryVariable.CStoryVar)(this)).ChangeID.ToString();
			array[2] = ",ChangeList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.StoryVariable.StoryVarCmd>)(((cfg.StoryVariable.CStoryVar)(this)).ChangeList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
