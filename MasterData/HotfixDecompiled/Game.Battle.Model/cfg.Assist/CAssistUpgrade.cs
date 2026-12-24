namespace cfg.Assist
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAssistUpgrade : BeanBase
	{
		[fsSerializeAs("CardId")]
		[LubanName("CardId")]
		private int __CardId;

		[fsSerializeAs("CardUpgrade")]
		[LubanName("CardUpgrade")]
		private List<CAssistUpgrad> __CardUpgrade;

		public const int __ID__ = 334393845;

		public int CardId
		{
			get
			{
				return __CardId;
			}
			set
			{
				__CardId = value;
			}
		}

		public List<CAssistUpgrad> CardUpgrade
		{
			get
			{
				return __CardUpgrade;
			}
			set
			{
				__CardUpgrade = value;
			}
		}

		public CAssistUpgrade(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1740_default;
			__obf_state_1740_default:
				base..ctor();
				((cfg.Assist.CAssistUpgrade)(this)).CardId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade = (List<cfg.Assist.CAssistUpgrad>)(new List<CAssistUpgrad>(num3));
				num2 = 0;
				goto IL_0081;
			__obf_state_1740_0:
				if (num2 < num3)
				{
					goto __obf_state_1740_2;
				}
				return;
			__obf_state_1740_2:
				{
					CAssistUpgrad item = cfg.Assist.CAssistUpgrad.DeserializeCAssistUpgrad((ByteBuf)(_buf));
					((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade.Add(item);
					num2 += 1;
					goto IL_0081;
				}
			IL_0081:
				goto __obf_state_1740_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1741_default;
			__obf_state_1741_0:
				{
					CAssistUpgrad item = cfg.Assist.CAssistUpgrad.DeserializeCAssistUpgrad((ByteBuf)(_buf));
					((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_001a;
				}
			__obf_state_1741_1:
				if (num3 < num2)
				{
					goto __obf_state_1741_0;
				}
				return;
			__obf_state_1741_default:
				{
					((cfg.Assist.CAssistUpgrade)(this)).CardId = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade = (List<cfg.Assist.CAssistUpgrad>)(new List<CAssistUpgrad>(num2));
					num3 = 0;
					goto IL_001a;
				}
			IL_001a:
				goto __obf_state_1741_1;


		}

		public static CAssistUpgrade DeserializeCAssistUpgrade(ByteBuf _buf)
		{
			return new CAssistUpgrade(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-851955074), (1186348919));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAssistUpgrad>.Enumerator enumerator = ((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade.GetEnumerator();
				try
				{
					CAssistUpgrad cAssistUpgrad = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.Assist.CAssistUpgrad)(cAssistUpgrad)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 2;
								continue;
							case 3:
								break;
							default:
							{
								CAssistUpgrad current = enumerator.Current;
								if (current == null)
								{
									cAssistUpgrad = current;
									num = 3;
								}
								else
								{
									cAssistUpgrad = current;
									num = 1;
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
				List<CAssistUpgrad>.Enumerator enumerator = ((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade.GetEnumerator();
				try
				{
					CAssistUpgrad cAssistUpgrad = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								CAssistUpgrad current = enumerator.Current;
								if (current == null)
								{
									cAssistUpgrad = current;
									num = 3;
								}
								else
								{
									cAssistUpgrad = current;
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
								((cfg.Assist.CAssistUpgrad)(cAssistUpgrad)).TranslateText((Func<string, string, string>)(translator));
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
			array[0] = "{ CardId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Assist.CAssistUpgrade)(this)).CardId.ToString();
			array[2] = ",CardUpgrade:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Assist.CAssistUpgrad>)(((cfg.Assist.CAssistUpgrade)(this)).CardUpgrade));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
