namespace cfg.Board
{
	[Serializable]
	public sealed class CChessBuffEffect : BeanBase
	{
		[fsSerializeAs("BuffConditionList")]
		[LubanName("BuffConditionList")]
		private List<cfg.script.CConditionTask> __BuffConditionList;

		[fsSerializeAs("PowerStar")]
		[LubanName("PowerStar")]
		private int __PowerStar;

		[fsSerializeAs("BuffRange")]
		[LubanName("BuffRange")]
		private cfg.script.EChessCheckRange __BuffRange;

		[fsSerializeAs("IntervalBuffNumeric")]
		[LubanName("IntervalBuffNumeric")]
		private cfg.Cultivation.EAttributeType __IntervalBuffNumeric;

		[fsSerializeAs("IntervalBuffCheckRange")]
		[LubanName("IntervalBuffCheckRange")]
		private cfg.script.EChessCheckRange __IntervalBuffCheckRange;

		[fsSerializeAs("IntervalBuffValue")]
		[LubanName("IntervalBuffValue")]
		private FP __IntervalBuffValue;

		[fsSerializeAs("BuffConditionTag")]
		[LubanName("BuffConditionTag")]
		private EChessTag __BuffConditionTag;

		public const int __ID__ = 950305353;

		public List<cfg.script.CConditionTask> BuffConditionList
		{
			get
			{
				return __BuffConditionList;
			}
			set
			{
				__BuffConditionList = value;
			}
		}

		public int PowerStar
		{
			get
			{
				return __PowerStar;
			}
			set
			{
				__PowerStar = value;
			}
		}

		public cfg.script.EChessCheckRange BuffRange
		{
			get
			{
				return __BuffRange;
			}
			set
			{
				__BuffRange = value;
			}
		}

		public cfg.Cultivation.EAttributeType IntervalBuffNumeric
		{
			get
			{
				return __IntervalBuffNumeric;
			}
			set
			{
				__IntervalBuffNumeric = value;
			}
		}

		public cfg.script.EChessCheckRange IntervalBuffCheckRange
		{
			get
			{
				return __IntervalBuffCheckRange;
			}
			set
			{
				__IntervalBuffCheckRange = value;
			}
		}

		public FP IntervalBuffValue
		{
			get
			{
				return __IntervalBuffValue;
			}
			set
			{
				__IntervalBuffValue = value;
			}
		}

		public EChessTag BuffConditionTag
		{
			get
			{
				return __BuffConditionTag;
			}
			set
			{
				__BuffConditionTag = value;
			}
		}

		public CChessBuffEffect(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					base..ctor();
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChessBuffEffect)(this)).BuffConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					goto IL_005f;
				case 3:
					num = ((num2 >= num3) ? 2 : 1);
					break;
				case 1:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.Board.CChessBuffEffect)(this)).BuffConditionList.Add(item);
					num2 += 1;
					goto IL_005f;
				}
				case 2:
					{
						((cfg.Board.CChessBuffEffect)(this)).PowerStar = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).BuffRange = (cfg.script.EChessCheckRange)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric = (cfg.Cultivation.EAttributeType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange = (cfg.script.EChessCheckRange)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue = (((ByteBuf)(_buf)).ReadFP64());
						((cfg.Board.CChessBuffEffect)(this)).BuffConditionTag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_005f:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num3 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.Board.CChessBuffEffect)(this)).BuffConditionList = (List<cfg.script.CConditionTask>)(new List<cfg.script.CConditionTask>(num3));
					num2 = 0;
					goto IL_0061;
				case 2:
				{
					cfg.script.CConditionTask item = cfg.script.CConditionTask.DeserializeCConditionTask((ByteBuf)(_buf));
					((cfg.Board.CChessBuffEffect)(this)).BuffConditionList.Add(item);
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0061;
				}
				case 3:
					num = ((num2 >= num3) ? 1 : 2);
					break;
				case 1:
					{
						((cfg.Board.CChessBuffEffect)(this)).PowerStar = (((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).BuffRange = (cfg.script.EChessCheckRange)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric = (cfg.Cultivation.EAttributeType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange = (cfg.script.EChessCheckRange)(((ByteBuf)(_buf)).ReadInt());
						((cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue = (((ByteBuf)(_buf)).ReadFP64());
						((cfg.Board.CChessBuffEffect)(this)).BuffConditionTag = (cfg.Board.EChessTag)(((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0061:
					num = 3;
					break;
				}
			}
		}

		public static CChessBuffEffect DeserializeCChessBuffEffect(ByteBuf _buf)
		{
			return new CChessBuffEffect(_buf);
		}

		public override int GetTypeId()
		{
			return 950305353;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			switch (0)
			{
			default:
			{
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.Board.CChessBuffEffect)(this)).BuffConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 1:
								((cfg.script.CConditionTask)(cConditionTask)).Resolve((Dictionary<string, object>)(_tables));
								break;
							case 3:
								break;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 2;
									continue;
								}
								return;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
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
				List<cfg.script.CConditionTask>.Enumerator enumerator = ((cfg.Board.CChessBuffEffect)(this)).BuffConditionList.GetEnumerator();
				try
				{
					cfg.script.CConditionTask cConditionTask = default;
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
							case 3:
								break;
							case 2:
								((cfg.script.CConditionTask)(cConditionTask)).TranslateText((Func<string, string, string>)(translator));
								break;
							default:
							{
								cfg.script.CConditionTask current = enumerator.Current;
								if (current == null)
								{
									cConditionTask = current;
									num = 3;
								}
								else
								{
									cConditionTask = current;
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
			string[] array = new string[0x7FE0CA88 ^ 2145438343];
			array[0] = "{ BuffConditionList:";
			array[1] = StringUtil.CollectionToString((IEnumerable<cfg.script.CConditionTask>)(((cfg.Board.CChessBuffEffect)(this)).BuffConditionList));
			array[2] = ",PowerStar:";
			array[3] = ((cfg.Board.CChessBuffEffect)(this)).PowerStar.ToString();
			array[4] = ",BuffRange:";
			array[5] = ((cfg.Board.CChessBuffEffect)(this)).BuffRange.ToString();
			array[6] = ",IntervalBuffNumeric:";
			array[7] = ((cfg.Board.CChessBuffEffect)(this)).IntervalBuffNumeric.ToString();
			array[8] = ",IntervalBuffCheckRange:";
			array[9] = ((cfg.Board.CChessBuffEffect)(this)).IntervalBuffCheckRange.ToString();
			array[10] = ",IntervalBuffValue:";
			array[ExprUtility.Multiply((-1698596379), (-1555418321))] = ((cfg.Board.CChessBuffEffect)(this)).IntervalBuffValue.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",BuffConditionTag:";
			array[13] = ((cfg.Board.CChessBuffEffect)(this)).BuffConditionTag.ToString();
			array[14] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
