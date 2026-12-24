namespace cfg.NewbieGuideConf
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTutorialTipsConf : BeanBase
	{
		[fsSerializeAs("TipsID")]
		[LubanName("TipsID")]
		private int __TipsID;

		[fsSerializeAs("BgMaskDelayMs")]
		[LubanName("BgMaskDelayMs")]
		private int __BgMaskDelayMs;

		[fsSerializeAs("CardList")]
		[LubanName("CardList")]
		private List<TutorialCard> __CardList;

		public const int __ID__ = 1115302353;

		public int TipsID
		{
			get
			{
				return __TipsID;
			}
			set
			{
				__TipsID = value;
			}
		}

		public int BgMaskDelayMs
		{
			get
			{
				return __BgMaskDelayMs;
			}
			set
			{
				__BgMaskDelayMs = value;
			}
		}

		public List<TutorialCard> CardList
		{
			get
			{
				return __CardList;
			}
			set
			{
				__CardList = value;
			}
		}

		public CTutorialTipsConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1602_default;
			__obf_state_1602_default:
				base..ctor();
				((CTutorialTipsConf)(this)).TipsID = (((ByteBuf)(_buf)).ReadInt());
				((CTutorialTipsConf)(this)).BgMaskDelayMs = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((CTutorialTipsConf)(this)).CardList = (List<TutorialCard>)(new List<TutorialCard>(num3));
				num2 = 0;
				goto IL_0092;
			__obf_state_1602_0:
				if (num2 < num3)
				{
					goto __obf_state_1602_2;
				}
				return;
			__obf_state_1602_2:
				{
					TutorialCard item = TutorialCard.DeserializeTutorialCard((ByteBuf)(_buf));
					((CTutorialTipsConf)(this)).CardList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0092;
				}
			IL_0092:
				goto __obf_state_1602_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1603_default;
			__obf_state_1603_0:
				if (num3 < num2)
				{
					goto __obf_state_1603_2;
				}
				return;
			__obf_state_1603_2:
				{
					TutorialCard item = TutorialCard.DeserializeTutorialCard((ByteBuf)(_buf));
					((CTutorialTipsConf)(this)).CardList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0022;
				}
			__obf_state_1603_default:
				{
					((CTutorialTipsConf)(this)).TipsID = (((ByteBuf)(_buf)).ReadInt());
					((CTutorialTipsConf)(this)).BgMaskDelayMs = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((CTutorialTipsConf)(this)).CardList = (List<TutorialCard>)(new List<TutorialCard>(num2));
					num3 = 0;
					goto IL_0022;
				}
			IL_0022:
				goto __obf_state_1603_0;


		}

		public static CTutorialTipsConf DeserializeCTutorialTipsConf(ByteBuf _buf)
		{
			return new CTutorialTipsConf(_buf);
		}

		public override int GetTypeId()
		{
			return 0x21C9BDBA ^ 1672713323;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<TutorialCard>.Enumerator enumerator = ((CTutorialTipsConf)(this)).CardList.GetEnumerator();
				try
				{
					TutorialCard tutorialCard = default;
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
								TutorialCard current = enumerator.Current;
								if (current == null)
								{
									tutorialCard = current;
									num = 3;
								}
								else
								{
									tutorialCard = current;
									num = 0;
								}
								continue;
							}
							case 0:
								((TutorialCard)(tutorialCard)).Resolve((Dictionary<string, object>)(_tables));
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
				List<TutorialCard>.Enumerator enumerator = ((CTutorialTipsConf)(this)).CardList.GetEnumerator();
				try
				{
					TutorialCard tutorialCard = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								TutorialCard current = enumerator.Current;
								if (current == null)
								{
									tutorialCard = current;
									num = 3;
								}
								else
								{
									tutorialCard = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((TutorialCard)(tutorialCard)).TranslateText((Func<string, string, string>)(translator));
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
			string[] array = new string[7];
			array[0] = "{ TipsID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CTutorialTipsConf)(this)).TipsID.ToString();
			array[2] = ",BgMaskDelayMs:";
			array[3] = ((CTutorialTipsConf)(this)).BgMaskDelayMs.ToString();
			array[4] = ",CardList:";
			array[5] = StringUtil.CollectionToString((IEnumerable<TutorialCard>)(((CTutorialTipsConf)(this)).CardList));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
