namespace cfg.story
{
	[Serializable]
	[Name("", 0)]
	public sealed class RandomOptionData : BeanBase
	{
		[fsSerializeAs("Id")]
		[LubanName("Id")]
		private int __Id;

		[fsSerializeAs("OptionList")]
		[LubanName("OptionList")]
		private List<SingleOptionData> __OptionList;

		public const int __ID__ = -1722864933;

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

		public List<SingleOptionData> OptionList
		{
			get
			{
				return __OptionList;
			}
			set
			{
				__OptionList = value;
			}
		}

		public RandomOptionData(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1776_default;
			__obf_state_1776_default:
				base..ctor();
				((cfg.story.RandomOptionData)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.story.RandomOptionData)(this)).OptionList = (List<cfg.story.SingleOptionData>)(new List<SingleOptionData>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0082;
			__obf_state_1776_0:
				if (num2 < num3)
				{
					goto __obf_state_1776_2;
				}
				return;
			__obf_state_1776_2:
				{
					SingleOptionData item = cfg.story.SingleOptionData.DeserializeSingleOptionData((ByteBuf)(_buf));
					((cfg.story.RandomOptionData)(this)).OptionList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0082;
				}
			IL_0082:
				goto __obf_state_1776_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1777_default;
			__obf_state_1777_default:
				((cfg.story.RandomOptionData)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.story.RandomOptionData)(this)).OptionList = (List<cfg.story.SingleOptionData>)(new List<SingleOptionData>(num3));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0022;
			__obf_state_1777_0:
				{
					SingleOptionData item = cfg.story.SingleOptionData.DeserializeSingleOptionData((ByteBuf)(_buf));
					((cfg.story.RandomOptionData)(this)).OptionList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0022;
				}
			__obf_state_1777_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1777_0;
					}
					return;
				}
			IL_0022:
				goto __obf_state_1777_1;


		}

		public static RandomOptionData DeserializeRandomOptionData(ByteBuf _buf)
		{
			return new RandomOptionData(_buf);
		}

		public override int GetTypeId()
		{
			return -1722864933;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<SingleOptionData>.Enumerator enumerator = ((cfg.story.RandomOptionData)(this)).OptionList.GetEnumerator();
				try
				{
					SingleOptionData singleOptionData = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								SingleOptionData current = enumerator.Current;
								if (current == null)
								{
									singleOptionData = current;
									num = 3;
								}
								else
								{
									singleOptionData = current;
									num = 2;
								}
								continue;
							}
							case 3:
								break;
							case 2:
								((cfg.story.SingleOptionData)(singleOptionData)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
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
				List<SingleOptionData>.Enumerator enumerator = ((cfg.story.RandomOptionData)(this)).OptionList.GetEnumerator();
				try
				{
					SingleOptionData singleOptionData = default;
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
								num = 1;
								continue;
							case 3:
								break;
							default:
							{
								SingleOptionData current = enumerator.Current;
								if (current == null)
								{
									singleOptionData = current;
									num = 3;
								}
								else
								{
									singleOptionData = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((cfg.story.SingleOptionData)(singleOptionData)).TranslateText((Func<string, string, string>)(translator));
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
			array[0] = "{ Id:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.story.RandomOptionData)(this)).Id.ToString();
			array[2] = ",OptionList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.story.SingleOptionData>)(((cfg.story.RandomOptionData)(this)).OptionList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
