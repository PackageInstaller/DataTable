namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CFavorLevelReward : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("IPID")]
		[LubanName("IPID")]
		private IPCharacterEnum __IPID;

		[fsSerializeAs("LevelID")]
		[LubanName("LevelID")]
		private int __LevelID;

		[fsSerializeAs("RewardID")]
		[LubanName("RewardID")]
		private int __RewardID;

		public const int __ID__ = -1452108165;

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

		public IPCharacterEnum IPID
		{
			get
			{
				return __IPID;
			}
			set
			{
				__IPID = value;
			}
		}

		public int LevelID
		{
			get
			{
				return __LevelID;
			}
			set
			{
				__LevelID = value;
			}
		}

		public int RewardID
		{
			get
			{
				return __RewardID;
			}
			set
			{
				__RewardID = value;
			}
		}

		public CFavorLevelReward(ByteBuf _buf)
		{
			((cfg.ip_character.CFavorLevelReward)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CFavorLevelReward)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CFavorLevelReward)(this)).LevelID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CFavorLevelReward)(this)).RewardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CFavorLevelReward)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CFavorLevelReward)(this)).IPID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CFavorLevelReward)(this)).LevelID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CFavorLevelReward)(this)).RewardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CFavorLevelReward DeserializeCFavorLevelReward(ByteBuf _buf)
		{
			return new CFavorLevelReward(_buf);
		}

		public override int GetTypeId()
		{
			return -1452108165;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ ID:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.ip_character.CFavorLevelReward)(this)).ID.ToString();
			array[2] = ",IPID:";
			array[3] = ((cfg.ip_character.CFavorLevelReward)(this)).IPID.ToString();
			array[4] = ",LevelID:";
			array[5] = ((cfg.ip_character.CFavorLevelReward)(this)).LevelID.ToString();
			array[6] = ",RewardID:";
			array[7] = ((cfg.ip_character.CFavorLevelReward)(this)).RewardID.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
