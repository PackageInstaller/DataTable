namespace cfg.token
{
	[Serializable]
	[Name("", 0)]
	public sealed class CTokenTemplete : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("defaultBoxType")]
		[LubanName("defaultBoxType")]
		private EBoxType __defaultBoxType;

		[fsSerializeAs("CostTokens")]
		[LubanName("CostTokens")]
		private List<CostToken> __CostTokens;

		public const int __ID__ = -311692887;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public EBoxType DefaultBoxType
		{
			get
			{
				return __defaultBoxType;
			}
			set
			{
				__defaultBoxType = value;
			}
		}

		public List<CostToken> CostTokens
		{
			get
			{
				return __CostTokens;
			}
			set
			{
				__CostTokens = value;
			}
		}

		public CTokenTemplete(ByteBuf _buf)
		{
			int num2 = default;
			int num3 = default;
						goto __obf_state_1754_default;
			__obf_state_1754_0:
				{
					CostToken item = cfg.token.CostToken.DeserializeCostToken((ByteBuf)(_buf));
					((cfg.token.CTokenTemplete)(this)).CostTokens.Add(item);
					num2 += 1;
					goto IL_004f;
				}
			__obf_state_1754_default:
				base..ctor();
				((cfg.token.CTokenTemplete)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
				((cfg.token.CTokenTemplete)(this)).DefaultBoxType = (cfg.token.EBoxType)(((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.token.CTokenTemplete)(this)).CostTokens = (List<cfg.token.CostToken>)(new List<CostToken>(num3));
				num2 = 0;
				goto IL_004f;
			__obf_state_1754_1:
				{
					if (num2 < num3)
					{
						goto __obf_state_1754_0;
					}
					return;
				}
			IL_004f:
				goto __obf_state_1754_1;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1755_default;
			__obf_state_1755_0:
				{
					CostToken item = cfg.token.CostToken.DeserializeCostToken((ByteBuf)(_buf));
					((cfg.token.CTokenTemplete)(this)).CostTokens.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0058;
				}
			__obf_state_1755_2:
				if (num3 < num2)
				{
					goto __obf_state_1755_0;
				}
				return;
			__obf_state_1755_default:
				{
					((cfg.token.CTokenTemplete)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.token.CTokenTemplete)(this)).DefaultBoxType = (cfg.token.EBoxType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.token.CTokenTemplete)(this)).CostTokens = (List<cfg.token.CostToken>)(new List<CostToken>(num2));
					num3 = 0;
					goto IL_0058;
				}
			IL_0058:
				goto __obf_state_1755_2;


		}

		public static CTokenTemplete DeserializeCTokenTemplete(ByteBuf _buf)
		{
			return new CTokenTemplete(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((102641747), (-843921773));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<CostToken>.Enumerator enumerator = ((cfg.token.CTokenTemplete)(this)).CostTokens.GetEnumerator();
				try
				{
					CostToken costToken = default;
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
							case 2:
								((cfg.token.CostToken)(costToken)).Resolve((Dictionary<string, object>)(_tables));
								break;
							default:
							{
								CostToken current = enumerator.Current;
								if (current == null)
								{
									costToken = current;
									num = 0;
								}
								else
								{
									costToken = current;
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

		public void TranslateText(Func<string, string, string> translator)
		{
			switch (0)
			{
			default:
			{
				List<CostToken>.Enumerator enumerator = ((cfg.token.CTokenTemplete)(this)).CostTokens.GetEnumerator();
				try
				{
					CostToken costToken = default;
					while (true)
					{
						int num = 3;
						while (true)
						{
							switch (num)
							{
							case 0:
								break;
							case 2:
								((cfg.token.CostToken)(costToken)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							default:
							{
								CostToken current = enumerator.Current;
								if (current == null)
								{
									costToken = current;
									num = 0;
								}
								else
								{
									costToken = current;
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Id:";
			array[1] = ((cfg.token.CTokenTemplete)(this)).Id.ToString();
			array[2] = ",DefaultBoxType:";
			array[3] = ((cfg.token.CTokenTemplete)(this)).DefaultBoxType.ToString();
			array[4] = ",CostTokens:";
			array[5] = StringUtil.CollectionToString((IEnumerable<cfg.token.CostToken>)(((cfg.token.CTokenTemplete)(this)).CostTokens));
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
