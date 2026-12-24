namespace cfg.Cultivation
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCultivationScheduleDifficulty : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Difficulty")]
		[LubanName("Difficulty")]
		private int __Difficulty;

		[fsSerializeAs("ExtraRewardTaskTextID")]
		[LubanName("ExtraRewardTaskTextID")]
		private int __ExtraRewardTaskTextID;

		public const int __ID__ = 822357725;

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

		public int ExtraRewardTaskTextID
		{
			get
			{
				return __ExtraRewardTaskTextID;
			}
			set
			{
				__ExtraRewardTaskTextID = value;
			}
		}

		public Text ExtraRewardTaskTextID_Ref { get; private set; }

		public CCultivationScheduleDifficulty(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCultivationScheduleDifficulty DeserializeCCultivationScheduleDifficulty(ByteBuf _buf)
		{
			return new CCultivationScheduleDifficulty(_buf);
		}

		public override int GetTypeId()
		{
			return 822357725;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID_Ref = (Text)(((TbText)(_tables["common.TbText"] as TbText)).GetOrDefault((((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID)));
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ID:";
			array[1] = ((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ID.ToString();
			array[2] = ",Difficulty:";
			array[3] = ((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).Difficulty.ToString();
			array[4] = ",ExtraRewardTaskTextID:";
			array[5] = ((cfg.Cultivation.CCultivationScheduleDifficulty)(this)).ExtraRewardTaskTextID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
