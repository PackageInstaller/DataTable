namespace cfg.VtuberChallenge
{
	[Serializable]
	public sealed class Cell : BeanBase
	{
		[fsSerializeAs("CellId")]
		[LubanName("CellId")]
		private int __CellId;

		[fsSerializeAs("Vector2IntList")]
		[LubanName("Vector2IntList")]
		private List<Vector2Int> __Vector2IntList;

		public const int __ID__ = -1594275291;

		public int CellId
		{
			get
			{
				return __CellId;
			}
			set
			{
				__CellId = value;
			}
		}

		public List<Vector2Int> Vector2IntList
		{
			get
			{
				return __Vector2IntList;
			}
			set
			{
				__Vector2IntList = value;
			}
		}

		public Cell(ByteBuf _buf)
		{
			int num = 1;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (num3 < num2)
					{
						num = 0;
						continue;
					}
					return;
				case 0:
				{
					Vector2Int item = cfg.VtuberChallenge.Vector2Int.DeserializeVector2Int((ByteBuf)(_buf));
					((cfg.VtuberChallenge.Cell)(this)).Vector2IntList.Add(item);
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				}
				default:
					base..ctor();
					((cfg.VtuberChallenge.Cell)(this)).CellId = (((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.VtuberChallenge.Cell)(this)).Vector2IntList = (List<cfg.VtuberChallenge.Vector2Int>)(new List<Vector2Int>(num2));
					num3 = 0;
					break;
				}
				num = 2;
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num3 = default;
			int num2 = default;
						goto __obf_state_1482_default;
			__obf_state_1482_default:
				((cfg.VtuberChallenge.Cell)(this)).CellId = (((ByteBuf)(_buf)).ReadInt());
				num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
				((cfg.VtuberChallenge.Cell)(this)).Vector2IntList = (List<cfg.VtuberChallenge.Vector2Int>)(new List<Vector2Int>(num3));
				num2 = 0;
				goto IL_00a8;
			__obf_state_1482_2:
				{
					Vector2Int item = cfg.VtuberChallenge.Vector2Int.DeserializeVector2Int((ByteBuf)(_buf));
					((cfg.VtuberChallenge.Cell)(this)).Vector2IntList.Add(item);
					num2 += 1;
					goto IL_00a8;
				}
			__obf_state_1482_0:
				{
					if (num2 < num3)
					{
						goto __obf_state_1482_2;
					}
					return;
				}
			IL_00a8:
				goto __obf_state_1482_0;


		}

		public static Cell DeserializeCell(ByteBuf _buf)
		{
			return new Cell(_buf);
		}

		public override int GetTypeId()
		{
			return -1594275291;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<Vector2Int>.Enumerator enumerator = ((cfg.VtuberChallenge.Cell)(this)).Vector2IntList.GetEnumerator();
				try
				{
					Vector2Int vector2Int = default;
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
								Vector2Int current = enumerator.Current;
								if (current == null)
								{
									vector2Int = current;
									num = 3;
								}
								else
								{
									vector2Int = current;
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
								((cfg.VtuberChallenge.Vector2Int)(vector2Int)).Resolve((Dictionary<string, object>)(_tables));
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
				List<Vector2Int>.Enumerator enumerator = ((cfg.VtuberChallenge.Cell)(this)).Vector2IntList.GetEnumerator();
				try
				{
					Vector2Int vector2Int = default;
					while (true)
					{
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 0:
								((cfg.VtuberChallenge.Vector2Int)(vector2Int)).TranslateText((Func<string, string, string>)(translator));
								break;
							case 3:
								break;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								return;
							default:
							{
								Vector2Int current = enumerator.Current;
								if (current == null)
								{
									vector2Int = current;
									num = 3;
								}
								else
								{
									vector2Int = current;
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
			string[] array = new string[5];
			array[0] = "{ CellId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.VtuberChallenge.Cell)(this)).CellId.ToString();
			array[2] = ",Vector2IntList:";
			array[3] = StringUtil.CollectionToString((IEnumerable<cfg.VtuberChallenge.Vector2Int>)(((cfg.VtuberChallenge.Cell)(this)).Vector2IntList));
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
