namespace cfg.Assist
{
	[Serializable]
	[Name("", 0)]
	public sealed class CAssistConf : BeanBase
	{
		[fsSerializeAs("CardId")]
		[LubanName("CardId")]
		private int __CardId;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("CardArtwork")]
		[LubanName("CardArtwork")]
		private string __CardArtwork;

		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private CardRarityEnum __Rarity;

		[fsSerializeAs("MaxLevel")]
		[LubanName("MaxLevel")]
		private int __MaxLevel;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("effectDesc")]
		[LubanName("effectDesc")]
		private string __effectDesc;

		[fsSerializeAs("shouldPush")]
		[LubanName("shouldPush")]
		private int __shouldPush;

		[fsSerializeAs("Exchange")]
		[LubanName("Exchange")]
		private int __Exchange;

		[fsSerializeAs("AssistEffectId")]
		[LubanName("AssistEffectId")]
		private int __AssistEffectId;

		[fsSerializeAs("AssistStarList")]
		[LubanName("AssistStarList")]
		private List<CAssistStarCfg> __AssistStarList;

		[fsSerializeAs("CardArtworkBig")]
		[LubanName("CardArtworkBig")]
		private string __CardArtworkBig;

		[fsSerializeAs("CardArtworkState")]
		[LubanName("CardArtworkState")]
		private int __CardArtworkState;

		public const int __ID__ = 22973931;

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

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string CardArtwork
		{
			get
			{
				return __CardArtwork;
			}
			set
			{
				__CardArtwork = value;
			}
		}

		public CardRarityEnum Rarity
		{
			get
			{
				return __Rarity;
			}
			set
			{
				__Rarity = value;
			}
		}

		public int MaxLevel
		{
			get
			{
				return __MaxLevel;
			}
			set
			{
				__MaxLevel = value;
			}
		}

		public string Desc
		{
			get
			{
				return __Desc;
			}
			set
			{
				__Desc = value;
			}
		}

		public string EffectDesc
		{
			get
			{
				return __effectDesc;
			}
			set
			{
				__effectDesc = value;
			}
		}

		public int ShouldPush
		{
			get
			{
				return __shouldPush;
			}
			set
			{
				__shouldPush = value;
			}
		}

		public int Exchange
		{
			get
			{
				return __Exchange;
			}
			set
			{
				__Exchange = value;
			}
		}

		public int AssistEffectId
		{
			get
			{
				return __AssistEffectId;
			}
			set
			{
				__AssistEffectId = value;
			}
		}

		public List<CAssistStarCfg> AssistStarList
		{
			get
			{
				return __AssistStarList;
			}
			set
			{
				__AssistStarList = value;
			}
		}

		public string CardArtworkBig
		{
			get
			{
				return __CardArtworkBig;
			}
			set
			{
				__CardArtworkBig = value;
			}
		}

		public int CardArtworkState
		{
			get
			{
				return __CardArtworkState;
			}
			set
			{
				__CardArtworkState = value;
			}
		}

		public CAssistConf(ByteBuf _buf)
		{
			int num = 3;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = ((num2 >= num3) ? 0 : 2);
					break;
				default:
					base..ctor();
					((cfg.Assist.CAssistConf)(this)).CardId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).CardArtwork = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).Rarity = (cfg.Assist.CardRarityEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).MaxLevel = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).EffectDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).ShouldPush = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).Exchange = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistConf)(this)).AssistStarList = (List<cfg.Assist.CAssistStarCfg>)(new List<CAssistStarCfg>(num3));
					num2 = 0;
					goto IL_0154;
				case 2:
				{
					CAssistStarCfg item = cfg.Assist.CAssistStarCfg.DeserializeCAssistStarCfg((ByteBuf)(_buf));
					((cfg.Assist.CAssistConf)(this)).AssistStarList.Add(item);
					num2 += 1;
					goto IL_0154;
				}
				case 0:
					{
						((cfg.Assist.CAssistConf)(this)).CardArtworkBig = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Assist.CAssistConf)(this)).CardArtworkState = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0154:
					num = 1;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 3;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					((cfg.Assist.CAssistConf)(this)).CardId = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).CardArtwork = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).Rarity = (cfg.Assist.CardRarityEnum)(((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).MaxLevel = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).EffectDesc = (string)(((ByteBuf)(_buf)).ReadString());
					((cfg.Assist.CAssistConf)(this)).ShouldPush = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).Exchange = (((ByteBuf)(_buf)).ReadInt());
					((cfg.Assist.CAssistConf)(this)).AssistEffectId = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Assist.CAssistConf)(this)).AssistStarList = (List<cfg.Assist.CAssistStarCfg>)(new List<CAssistStarCfg>(num3));
					num2 = 0;
					goto IL_0026;
				case 0:
					num = ((num2 < num3) ? 1 : 2);
					break;
				case 1:
				{
					CAssistStarCfg item = cfg.Assist.CAssistStarCfg.DeserializeCAssistStarCfg((ByteBuf)(_buf));
					((cfg.Assist.CAssistConf)(this)).AssistStarList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0026;
				}
				case 2:
					{
						((cfg.Assist.CAssistConf)(this)).CardArtworkBig = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.Assist.CAssistConf)(this)).CardArtworkState = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0026:
					num = 0;
					break;
				}
			}
		}

		public static CAssistConf DeserializeCAssistConf(ByteBuf _buf)
		{
			return new CAssistConf(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1906765628), (1929739559));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CAssistStarCfg>.Enumerator enumerator = ((cfg.Assist.CAssistConf)(this)).AssistStarList.GetEnumerator();
				try
				{
					CAssistStarCfg cAssistStarCfg = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							case 3:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								CAssistStarCfg current = enumerator.Current;
								if (current == null)
								{
									cAssistStarCfg = current;
									num = 0;
								}
								else
								{
									cAssistStarCfg = current;
									num = 2;
								}
								continue;
							}
							case 2:
								((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).Resolve((Dictionary<string, object>)(_tables));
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
				List<CAssistStarCfg>.Enumerator enumerator = ((cfg.Assist.CAssistConf)(this)).AssistStarList.GetEnumerator();
				try
				{
					CAssistStarCfg cAssistStarCfg = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 2:
								break;
							case 0:
								((cfg.Assist.CAssistStarCfg)(cAssistStarCfg)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								CAssistStarCfg current = enumerator.Current;
								if (current == null)
								{
									cAssistStarCfg = current;
									num = 2;
								}
								else
								{
									cAssistStarCfg = current;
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

		public override string ToString()
		{
			string[] array = new string[0x663CB294 ^ 1715253903];
			array[0] = "{ CardId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.Assist.CAssistConf)(this)).CardId.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.Assist.CAssistConf)(this)).Name;
			array[4] = ",CardArtwork:";
			array[5] = ((cfg.Assist.CAssistConf)(this)).CardArtwork;
			array[6] = ",Rarity:";
			array[7] = ((cfg.Assist.CAssistConf)(this)).Rarity.ToString();
			array[8] = ",MaxLevel:";
			array[9] = ((cfg.Assist.CAssistConf)(this)).MaxLevel.ToString();
			array[10] = ",Desc:";
			array[11] = ((cfg.Assist.CAssistConf)(this)).Desc;
			array[12] = ",EffectDesc:";
			array[13] = ((cfg.Assist.CAssistConf)(this)).EffectDesc;
			array[14] = ",ShouldPush:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.Assist.CAssistConf)(this)).ShouldPush.ToString();
			array[16] = ",Exchange:";
			array[17] = ((cfg.Assist.CAssistConf)(this)).Exchange.ToString();
			array[18] = ",AssistEffectId:";
			array[19] = ((cfg.Assist.CAssistConf)(this)).AssistEffectId.ToString();
			array[ExprUtility.Multiply((-875938825), (1760768908))] = ",AssistStarList:";
			array[ExprUtility.Add((-225272162), (225272183))] = StringUtil.CollectionToString((IEnumerable<cfg.Assist.CAssistStarCfg>)(((cfg.Assist.CAssistConf)(this)).AssistStarList));
			array[22] = ",CardArtworkBig:";
			array[23] = ((cfg.Assist.CAssistConf)(this)).CardArtworkBig;
			array[ExprUtility.Xor((-1461353317), (-1461353341))] = ",CardArtworkState:";
			array[25] = ((cfg.Assist.CAssistConf)(this)).CardArtworkState.ToString();
			array[26] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.Assist.CAssistConf)(this)).Name.ToString();
		}
	}
}
