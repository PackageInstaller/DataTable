namespace cfg.StoryArchive
{
	[Serializable]
	[Name("", 0)]
	public sealed class CBranch : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("BranchItemList")]
		[LubanName("BranchItemList")]
		private List<BranchItem> __BranchItemList;

		public const int __ID__ = -163058428;

		public int StoryID
		{
			get
			{
				return __StoryID;
			}
			set
			{
				__StoryID = value;
			}
		}

		public List<BranchItem> BranchItemList
		{
			get
			{
				return __BranchItemList;
			}
			set
			{
				__BranchItemList = value;
			}
		}

		public CBranch(ByteBuf _buf)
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
					BranchItem item = cfg.StoryArchive.BranchItem.DeserializeBranchItem((ByteBuf)(_buf));
					((cfg.StoryArchive.CBranch)(this)).BranchItemList.Add(item);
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
					base..ctor();
					((cfg.StoryArchive.CBranch)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.StoryArchive.CBranch)(this)).BranchItemList = (List<cfg.StoryArchive.BranchItem>)(new List<BranchItem>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					break;
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1532_default;
			__obf_state_1532_1:
				{
					BranchItem item = cfg.StoryArchive.BranchItem.DeserializeBranchItem((ByteBuf)(_buf));
					((cfg.StoryArchive.CBranch)(this)).BranchItemList.Add(item);
					num2 += 1;
					goto IL_00a7;
				}
			__obf_state_1532_default:
				((cfg.StoryArchive.CBranch)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.StoryArchive.CBranch)(this)).BranchItemList = (List<cfg.StoryArchive.BranchItem>)(new List<BranchItem>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00a7;
			__obf_state_1532_2:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1532_1;
				}
			IL_00a7:
				goto __obf_state_1532_2;


		}

		public static CBranch DeserializeCBranch(ByteBuf _buf)
		{
			return new CBranch(_buf);
		}

		public override int GetTypeId()
		{
			return -163058428;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<BranchItem>.Enumerator enumerator = ((cfg.StoryArchive.CBranch)(this)).BranchItemList.GetEnumerator();
				try
				{
					BranchItem branchItem = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 0:
								((cfg.StoryArchive.BranchItem)(branchItem)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								break;
							default:
							{
								BranchItem current = enumerator.Current;
								if (current == null)
								{
									branchItem = current;
									num = 1;
								}
								else
								{
									branchItem = current;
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
				List<BranchItem>.Enumerator enumerator = ((cfg.StoryArchive.CBranch)(this)).BranchItemList.GetEnumerator();
				try
				{
					BranchItem branchItem = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								BranchItem current = enumerator.Current;
								if (current == null)
								{
									branchItem = current;
									num = 1;
								}
								else
								{
									branchItem = current;
									num = 2;
								}
								continue;
							}
							case 1:
								break;
							case 2:
								((cfg.StoryArchive.BranchItem)(branchItem)).TranslateText((Func<string, string, string>)(translator));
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
			array[0] = "{ StoryID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.StoryArchive.CBranch)(this)).StoryID.ToString();
			array[2] = ",BranchItemList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.StoryArchive.BranchItem>)(((cfg.StoryArchive.CBranch)(this)).BranchItemList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
