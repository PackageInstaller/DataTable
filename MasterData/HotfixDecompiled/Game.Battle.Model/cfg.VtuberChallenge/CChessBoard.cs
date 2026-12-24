namespace cfg.VtuberChallenge
{
	[Serializable]
	[Name("棋盘格子", 0)]
	public sealed class CChessBoard : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("CellList")]
		[LubanName("CellList")]
		private List<Cell> __CellList;

		public const int __ID__ = 284156518;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
			}
		}

		public List<Cell> CellList
		{
			get
			{
				return __CellList;
			}
			set
			{
				__CellList = value;
			}
		}

		public CChessBoard(ByteBuf _buf)
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						return;
					}
					num = 1;
					continue;
				default:
					base..ctor();
					((cfg.VtuberChallenge.CChessBoard)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.VtuberChallenge.CChessBoard)(this)).CellList = (List<cfg.VtuberChallenge.Cell>)(new List<Cell>(num3));
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 1:
				{
					Cell item = cfg.VtuberChallenge.Cell.DeserializeCell((ByteBuf)(_buf));
					((cfg.VtuberChallenge.CChessBoard)(this)).CellList.Add(item);
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 0;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num2 = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					Cell item = cfg.VtuberChallenge.Cell.DeserializeCell((ByteBuf)(_buf));
					((cfg.VtuberChallenge.CChessBoard)(this)).CellList.Add(item);
					num2 += 1;
					break;
				}
				default:
					((cfg.VtuberChallenge.CChessBoard)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.VtuberChallenge.CChessBoard)(this)).CellList = (List<cfg.VtuberChallenge.Cell>)(new List<Cell>(num3));
					num2 = 0;
					break;
				case 1:
					if (num2 < num3)
					{
						num = 2;
						continue;
					}
					return;
				}
				num = 1;
			}
		}

		public static CChessBoard DeserializeCChessBoard(ByteBuf _buf)
		{
			return new CChessBoard(_buf);
		}

		public override int GetTypeId()
		{
			return 284156518;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Cell>.Enumerator enumerator = ((cfg.VtuberChallenge.CChessBoard)(this)).CellList.GetEnumerator();
				try
				{
					Cell cell = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							default:
							{
								Cell current = enumerator.Current;
								if (current == null)
								{
									cell = current;
									num = 2;
								}
								else
								{
									cell = current;
									num = 1;
								}
								continue;
							}
							case 1:
								((cfg.VtuberChallenge.Cell)(cell)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 2:
								break;
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 3;
								continue;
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
				List<Cell>.Enumerator enumerator = ((cfg.VtuberChallenge.CChessBoard)(this)).CellList.GetEnumerator();
				try
				{
					Cell cell = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								break;
							case 2:
								((cfg.VtuberChallenge.Cell)(cell)).TranslateText((Func<string, string, string>)(translator));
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
								Cell current = enumerator.Current;
								if (current == null)
								{
									cell = current;
									num = 1;
								}
								else
								{
									cell = current;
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
			array[0] = "{ ID:";
			array[1] = ((cfg.VtuberChallenge.CChessBoard)(this)).ID.ToString();
			array[2] = ",CellList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.VtuberChallenge.Cell>)(((cfg.VtuberChallenge.CChessBoard)(this)).CellList));
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
