namespace cfg.StoryArchive
{
	[Serializable]
	[Name("", 0)]
	public sealed class CSpecialSkip : BeanBase
	{
		[fsSerializeAs("StoryID")]
		[LubanName("StoryID")]
		private int __StoryID;

		[fsSerializeAs("SpecialSkipList")]
		[LubanName("SpecialSkipList")]
		private List<SpecialNodeItem> __SpecialSkipList;

		public const int __ID__ = 1577458614;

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

		public List<SpecialNodeItem> SpecialSkipList
		{
			get
			{
				return __SpecialSkipList;
			}
			set
			{
				__SpecialSkipList = value;
			}
		}

		public CSpecialSkip(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((CSpecialSkip)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CSpecialSkip)(this)).SpecialSkipList = (List<SpecialNodeItem>)(new List<SpecialNodeItem>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					SpecialNodeItem item = SpecialNodeItem.DeserializeSpecialNodeItem((ByteBuf)(_buf));
					((CSpecialSkip)(this)).SpecialSkipList.Add(item);
					num2 += 1;
					break;
				}
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1533_default;
			__obf_state_1533_default:
				((CSpecialSkip)(this)).StoryID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CSpecialSkip)(this)).SpecialSkipList = (List<SpecialNodeItem>)(new List<SpecialNodeItem>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_001a;
			__obf_state_1533_1:
				{
					SpecialNodeItem item = SpecialNodeItem.DeserializeSpecialNodeItem((ByteBuf)(_buf));
					((CSpecialSkip)(this)).SpecialSkipList.Add(item);
					num2 += 1;
					goto IL_001a;
				}
			__obf_state_1533_0:
				{
					if (num2 >= num3)
					{
						return;
					}
					goto __obf_state_1533_1;
				}
			IL_001a:
				goto __obf_state_1533_0;


		}

		public static CSpecialSkip DeserializeCSpecialSkip(ByteBuf _buf)
		{
			return new CSpecialSkip(_buf);
		}

		public override int GetTypeId()
		{
			return 1577458614;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SpecialNodeItem>.Enumerator enumerator = ((CSpecialSkip)(this)).SpecialSkipList.GetEnumerator();
				try
				{
					SpecialNodeItem specialNodeItem = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((SpecialNodeItem)(specialNodeItem)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
							case 1:
								break;
							default:
							{
								SpecialNodeItem current = enumerator.Current;
								if (current == null)
								{
									specialNodeItem = current;
									num = 1;
								}
								else
								{
									specialNodeItem = current;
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
				List<SpecialNodeItem>.Enumerator enumerator = ((CSpecialSkip)(this)).SpecialSkipList.GetEnumerator();
				try
				{
					SpecialNodeItem specialNodeItem = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((SpecialNodeItem)(specialNodeItem)).TranslateText((Func<string, string, string>)(translator));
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
								SpecialNodeItem current = enumerator.Current;
								if (current == null)
								{
									specialNodeItem = current;
									num = 1;
								}
								else
								{
									specialNodeItem = current;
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ StoryID:";
			array[1] = ((CSpecialSkip)(this)).StoryID.ToString();
			array[2] = ",SpecialSkipList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<SpecialNodeItem>)(((CSpecialSkip)(this)).SpecialSkipList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
