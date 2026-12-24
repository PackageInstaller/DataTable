namespace cfg.CommonEffect
{
	[Serializable]
	[Name("获得Numeric变动", 0)]
	public sealed class AddNumericSkill : CultivationEffectBase
	{
		[fsSerializeAs("NumericList")]
		[LubanName("NumericList")]
		private List<ChessNumericPair> __NumericList;

		[fsSerializeAs("DescTextID")]
		[LubanName("DescTextID")]
		private int __DescTextID;

		public const int __ID__ = -1474992141;

		public List<ChessNumericPair> NumericList
		{
			get
			{
				return __NumericList;
			}
			set
			{
				__NumericList = value;
			}
		}

		public int DescTextID
		{
			get
			{
				return __DescTextID;
			}
			set
			{
				__DescTextID = value;
			}
		}

		public Text DescTextID_Ref { get; private set; }

		public AddNumericSkill(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ChessNumericPair item = cfg.CommonEffect.ChessNumericPair.DeserializeChessNumericPair((ByteBuf)(_buf));
					((cfg.CommonEffect.AddNumericSkill)(this)).NumericList.Add(item);
					num3 += 1;
					goto IL_004b;
				}
				case 0:
					num = ((num3 >= num2) ? 2 : 1);
					break;
				default:
					base..ctor(_buf);
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddNumericSkill)(this)).NumericList = (List<cfg.CommonEffect.ChessNumericPair>)(new List<ChessNumericPair>(num2));
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004b;
				case 2:
					{
						((cfg.CommonEffect.AddNumericSkill)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_004b:
					num = 0;
					break;
				}
			}
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					ChessNumericPair item = cfg.CommonEffect.ChessNumericPair.DeserializeChessNumericPair((ByteBuf)(_buf));
					((cfg.CommonEffect.AddNumericSkill)(this)).NumericList.Add(item);
					num3 += 1;
					goto IL_0053;
				}
				case 2:
					num = ((num3 < num2) ? 1 : 0);
					break;
				default:
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.CommonEffect.AddNumericSkill)(this)).NumericList = (List<cfg.CommonEffect.ChessNumericPair>)(new List<ChessNumericPair>(num2));
					num3 = 0;
					goto IL_0053;
				case 0:
					{
						((cfg.CommonEffect.AddNumericSkill)(this)).DescTextID = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0053:
					num = 2;
					break;
				}
			}
		}

		public static AddNumericSkill DeserializeAddNumericSkill(ByteBuf _buf)
		{
			return new AddNumericSkill(_buf);
		}

		public override int GetTypeId()
		{
			return -1474992141;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			}
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			List<ChessNumericPair>.Enumerator enumerator = ((cfg.CommonEffect.AddNumericSkill)(this)).NumericList.GetEnumerator();
			try
			{
				ChessNumericPair chessNumericPair = default;
				while (true)
				{
					IL_0074:
					int num = 3;
					while (true)
					{
						switch (num)
						{
						default:
						{
							ChessNumericPair current = enumerator.Current;
							if (current == null)
							{
								chessNumericPair = current;
								num = 0;
							}
							else
							{
								chessNumericPair = current;
								num = 2;
							}
							continue;
						}
						case 3:
							if (!enumerator.MoveNext())
							{
								goto end_IL_003f;
							}
							num = 1;
							continue;
						case 0:
							break;
						case 2:
							((cfg.CommonEffect.ChessNumericPair)(chessNumericPair)).Resolve((Dictionary<string, object>)(_tables));
							break;
						}
						goto IL_0074;
						continue;
						end_IL_003f:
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
			}
			((cfg.CommonEffect.AddNumericSkill)(this)).DescTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.CommonEffect.AddNumericSkill)(this)).DescTextID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
				List<ChessNumericPair>.Enumerator enumerator = ((cfg.CommonEffect.AddNumericSkill)(this)).NumericList.GetEnumerator();
				try
				{
					ChessNumericPair chessNumericPair = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							default:
							{
								ChessNumericPair current = enumerator.Current;
								if (current == null)
								{
									chessNumericPair = current;
									num = 0;
								}
								else
								{
									chessNumericPair = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((cfg.CommonEffect.ChessNumericPair)(chessNumericPair)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 0:
								break;
							case 3:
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

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ NumericList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<cfg.CommonEffect.ChessNumericPair>)(((cfg.CommonEffect.AddNumericSkill)(this)).NumericList));
			array[2] = ",DescTextID:";
			array[3] = ((cfg.CommonEffect.AddNumericSkill)(this)).DescTextID.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.CommonEffect.AddNumericSkill)(this)).DescTextID.ToString();
		}
	}
}
