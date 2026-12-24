namespace cfg.VtuberChallenge
{
	[Serializable]
	[Name("词条和BUFF", 0)]
	public sealed class CEntryAndBuff : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Name")]
		[LubanName("Name")]
		private string __Name;

		[fsSerializeAs("Desc")]
		[LubanName("Desc")]
		private string __Desc;

		[fsSerializeAs("FeatureId")]
		[LubanName("FeatureId")]
		private int __FeatureId;

		[fsSerializeAs("Difficulty")]
		[LubanName("Difficulty")]
		private int __Difficulty;

		[fsSerializeAs("CellBuffType")]
		[LubanName("CellBuffType")]
		private cfg.Board.ECellBuff __CellBuffType;

		[fsSerializeAs("RegionIconTag")]
		[LubanName("RegionIconTag")]
		private string __RegionIconTag;

		public const int __ID__ = 369772696;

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

		public string Name
		{
			get
			{
				return __Name;
			}
			set
			{
				__Name = value;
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

		public int FeatureId
		{
			get
			{
				return __FeatureId;
			}
			set
			{
				__FeatureId = value;
			}
		}

		public int Difficulty
		{
			get
			{
				return __Difficulty;
			}
			set
			{
				__Difficulty = value;
			}
		}

		public cfg.Board.ECellBuff CellBuffType
		{
			get
			{
				return __CellBuffType;
			}
			set
			{
				__CellBuffType = value;
			}
		}

		public string RegionIconTag
		{
			get
			{
				return __RegionIconTag;
			}
			set
			{
				__RegionIconTag = value;
			}
		}

		public CEntryAndBuff(ByteBuf _buf)
		{
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).FeatureId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).CellBuffType = (cfg.Board.ECellBuff)(((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).RegionIconTag = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).FeatureId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).CellBuffType = (cfg.Board.ECellBuff)(((ByteBuf)(_buf)).ReadInt());
			((cfg.VtuberChallenge.CEntryAndBuff)(this)).RegionIconTag = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CEntryAndBuff DeserializeCEntryAndBuff(ByteBuf _buf)
		{
			return new CEntryAndBuff(_buf);
		}

		public override int GetTypeId()
		{
			return 369772696;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[0] = "{ ID:";
			array[1] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).ID.ToString();
			array[2] = ",Name:";
			array[3] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).Name;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Desc:";
			array[5] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).Desc;
			array[6] = ",FeatureId:";
			array[7] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).FeatureId.ToString();
			array[8] = ",Difficulty:";
			array[9] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).Difficulty.ToString();
			array[10] = ",CellBuffType:";
			array[11] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).CellBuffType.ToString();
			array[12] = ",RegionIconTag:";
			array[13] = ((cfg.VtuberChallenge.CEntryAndBuff)(this)).RegionIconTag;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.VtuberChallenge.CEntryAndBuff)(this)).Name.ToString();
		}
	}
}
