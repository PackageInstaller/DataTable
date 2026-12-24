namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationRating : BeanBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("CultivationRatingList")]
		[LubanName("CultivationRatingList")]
		private List<CultivationRating> __CultivationRatingList;

		public const int __ID__ = 343061320;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public List<CultivationRating> CultivationRatingList
		{
			get
			{
				return __CultivationRatingList;
			}
			set
			{
				__CultivationRatingList = value;
			}
		}

		public CCultivationRating(ByteBuf _buf)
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
					((cfg.Cultivation.CCultivationRating)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList = (List<cfg.Cultivation.CultivationRating>)(new List<CultivationRating>(num3));
					num2 = 0;
					break;
				case 1:
				{
					CultivationRating item = cfg.Cultivation.CultivationRating.DeserializeCultivationRating((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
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
				case 0:
					if (num3 >= num2)
					{
						return;
					}
					num = 1;
					continue;
				case 1:
				{
					CultivationRating item = cfg.Cultivation.CultivationRating.DeserializeCultivationRating((ByteBuf)(_buf));
					((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList.Add(item);
					num3 += 1;
					break;
				}
				default:
					((cfg.Cultivation.CCultivationRating)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList = (List<cfg.Cultivation.CultivationRating>)(new List<CultivationRating>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public static CCultivationRating DeserializeCCultivationRating(ByteBuf _buf)
		{
			return new CCultivationRating(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1934310955), (-1871561256));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CultivationRating>.Enumerator enumerator = ((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList.GetEnumerator();
				try
				{
					CultivationRating cultivationRating = default;
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 3:
								((cfg.Cultivation.CultivationRating)(cultivationRating)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 1:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							default:
							{
								CultivationRating current = enumerator.Current;
								if (current == null)
								{
									cultivationRating = current;
									num = 2;
								}
								else
								{
									cultivationRating = current;
									num = 3;
								}
								continue;
							}
							case 2:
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
				List<CultivationRating>.Enumerator enumerator = ((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList.GetEnumerator();
				try
				{
					CultivationRating cultivationRating = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								((cfg.Cultivation.CultivationRating)(cultivationRating)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								CultivationRating current = enumerator.Current;
								if (current == null)
								{
									cultivationRating = current;
									num = 1;
								}
								else
								{
									cultivationRating = current;
									num = 3;
								}
								continue;
							}
							case 2:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ScriptID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Cultivation.CCultivationRating)(this)).ScriptID.ToString();
			array[2] = ",CultivationRatingList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.CultivationRating>)(((cfg.Cultivation.CCultivationRating)(this)).CultivationRatingList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
