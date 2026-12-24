namespace cfg.ChessBagConf
{
	[Serializable]
	[Name("", 0)]
	public sealed class CChessBagConf : BeanBase
	{
		[fsSerializeAs("ChessBagId")]
		[LubanName("ChessBagId")]
		private int __ChessBagId;

		[fsSerializeAs("BagUnlockItemId")]
		[LubanName("BagUnlockItemId")]
		private int __BagUnlockItemId;

		[fsSerializeAs("BagUnlockPrice")]
		[LubanName("BagUnlockPrice")]
		private int __BagUnlockPrice;

		[fsSerializeAs("ChessInfoList")]
		[LubanName("ChessInfoList")]
		private List<ChessInfo> __ChessInfoList;

		public const int __ID__ = -1093830163;

		public int ChessBagId
		{
			get
			{
				return __ChessBagId;
			}
			set
			{
				__ChessBagId = value;
			}
		}

		public int BagUnlockItemId
		{
			get
			{
				return __BagUnlockItemId;
			}
			set
			{
				__BagUnlockItemId = value;
			}
		}

		public int BagUnlockPrice
		{
			get
			{
				return __BagUnlockPrice;
			}
			set
			{
				__BagUnlockPrice = value;
			}
		}

		public List<ChessInfo> ChessInfoList
		{
			get
			{
				return __ChessInfoList;
			}
			set
			{
				__ChessInfoList = value;
			}
		}

		public CChessBagConf(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1676_default;
			__obf_state_1676_default:
				base..ctor();
				((cfg.ChessBagConf.CChessBagConf)(this)).ChessBagId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.ChessBagConf.CChessBagConf)(this)).BagUnlockItemId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.ChessBagConf.CChessBagConf)(this)).BagUnlockPrice = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList = (List<cfg.ChessBagConf.ChessInfo>)(new List<ChessInfo>(num3));
				num2 = 0;
				goto IL_00e3;
			__obf_state_1676_2:
				{
					ChessInfo item = cfg.ChessBagConf.ChessInfo.DeserializeChessInfo((ByteBuf)(_buf));
					((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					goto IL_00e3;
				}
			__obf_state_1676_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1676_2;
					}
					return;
				}
			IL_00e3:
				goto __obf_state_1676_0;


		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1677_default;
			__obf_state_1677_default:
				((cfg.ChessBagConf.CChessBagConf)(this)).ChessBagId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.ChessBagConf.CChessBagConf)(this)).BagUnlockItemId = (((ByteBuf)(_buf)).ReadInt());
				((cfg.ChessBagConf.CChessBagConf)(this)).BagUnlockPrice = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList = (List<cfg.ChessBagConf.ChessInfo>)(new List<ChessInfo>(num3));
				num2 = 0;
				goto IL_00d4;
			__obf_state_1677_2:
				{
					ChessInfo item = cfg.ChessBagConf.ChessInfo.DeserializeChessInfo((ByteBuf)(_buf));
					((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList.Add(item);
					num2 += 1;
					goto IL_00d4;
				}
			__obf_state_1677_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1677_2;
					}
					return;
				}
			IL_00d4:
				goto __obf_state_1677_0;


		}

		public static CChessBagConf DeserializeCChessBagConf(ByteBuf _buf)
		{
			return new CChessBagConf(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-672952522), (1764685531));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<ChessInfo>.Enumerator enumerator = ((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList.GetEnumerator();
				try
				{
					ChessInfo chessInfo = default;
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
								ChessInfo current = enumerator.Current;
								if (current == null)
								{
									chessInfo = current;
									num = 3;
								}
								else
								{
									chessInfo = current;
									num = 2;
								}
								continue;
							}
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							case 2:
								((cfg.ChessBagConf.ChessInfo)(chessInfo)).Resolve((Dictionary<string, object>)(_tables));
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
				List<ChessInfo>.Enumerator enumerator = ((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList.GetEnumerator();
				try
				{
					ChessInfo chessInfo = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							case 3:
								break;
							case 2:
								((cfg.ChessBagConf.ChessInfo)(chessInfo)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								ChessInfo current = enumerator.Current;
								if (current == null)
								{
									chessInfo = current;
									num = 3;
								}
								else
								{
									chessInfo = current;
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
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChessBagId:";
			array[1] = ((cfg.ChessBagConf.CChessBagConf)(this)).ChessBagId.ToString();
			array[2] = ",BagUnlockItemId:";
			array[3] = ((cfg.ChessBagConf.CChessBagConf)(this)).BagUnlockItemId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",BagUnlockPrice:";
			array[5] = ((cfg.ChessBagConf.CChessBagConf)(this)).BagUnlockPrice.ToString();
			array[6] = ",ChessInfoList:";
			array[7] = StringUtil.CollectionToString((IEnumerable<cfg.ChessBagConf.ChessInfo>)(((cfg.ChessBagConf.CChessBagConf)(this)).ChessInfoList));
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
