namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CDanceSotry : BeanBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("DanceSotryList")]
		[LubanName("DanceSotryList")]
		private List<DanceSotryList> __DanceSotryList;

		public const int __ID__ = 1663171503;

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

		public List<DanceSotryList> DanceSotryList
		{
			get
			{
				return __DanceSotryList;
			}
			set
			{
				__DanceSotryList = value;
			}
		}

		public CDanceSotry(ByteBuf _buf)
		{
			int num = 1;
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
					num = 2;
					continue;
				case 2:
				{
					DanceSotryList item = cfg.Cultivation.DanceSotryList.DeserializeDanceSotryList((ByteBuf)(_buf));
					((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					break;
				}
				default:
					base..ctor();
					((cfg.Cultivation.CDanceSotry)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList = (List<cfg.Cultivation.DanceSotryList>)(new List<DanceSotryList>(num2));
					num3 = 0;
					break;
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1847_default;
			__obf_state_1847_default:
				((cfg.Cultivation.CDanceSotry)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList = (List<cfg.Cultivation.DanceSotryList>)(new List<DanceSotryList>(num3));
				num2 = 0;
				goto IL_0073;
			__obf_state_1847_0:
				{
					DanceSotryList item = cfg.Cultivation.DanceSotryList.DeserializeDanceSotryList((ByteBuf)(_buf));
					((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList.Add(item);
					num2 += 1;
					goto IL_0073;
				}
			__obf_state_1847_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1847_0;
					}
					return;
				}
			IL_0073:
				goto __obf_state_1847_1;


		}

		public static CDanceSotry DeserializeCDanceSotry(ByteBuf _buf)
		{
			return new CDanceSotry(_buf);
		}

		public override int GetTypeId()
		{
			return 1663171503;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<DanceSotryList>.Enumerator enumerator = ((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList.GetEnumerator();
				try
				{
					DanceSotryList danceSotryList = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 3:
								break;
							default:
							{
								DanceSotryList current = enumerator.Current;
								if (current == null)
								{
									danceSotryList = current;
									num = 3;
								}
								else
								{
									danceSotryList = current;
									num = 0;
								}
								continue;
							}
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 0:
								((cfg.Cultivation.DanceSotryList)(danceSotryList)).Resolve((Dictionary<string, object>)(_tables));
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
				List<DanceSotryList>.Enumerator enumerator = ((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList.GetEnumerator();
				try
				{
					DanceSotryList danceSotryList = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								((cfg.Cultivation.DanceSotryList)(danceSotryList)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								DanceSotryList current = enumerator.Current;
								if (current == null)
								{
									danceSotryList = current;
									num = 3;
								}
								else
								{
									danceSotryList = current;
									num = 2;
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.Cultivation.CDanceSotry)(this)).ScriptID.ToString();
			array[2] = ",DanceSotryList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.Cultivation.DanceSotryList>)(((cfg.Cultivation.CDanceSotry)(this)).DanceSotryList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
