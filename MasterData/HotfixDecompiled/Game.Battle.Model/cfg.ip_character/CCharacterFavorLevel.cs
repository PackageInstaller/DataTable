namespace cfg.ip_character
{
	[Serializable]
	[Name("", 0)]
	public sealed class CCharacterFavorLevel : BeanBase
	{
		[fsSerializeAs("LevelID")]
		[LubanName("LevelID")]
		private int __LevelID;

		[fsSerializeAs("Experience")]
		[LubanName("Experience")]
		private int __Experience;

		public const int __ID__ = -333544855;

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

		public int Experience
		{
			get
			{
				return __Experience;
			}
			set
			{
				__Experience = value;
			}
		}

		public CCharacterFavorLevel(ByteBuf _buf)
		{
			((cfg.ip_character.CCharacterFavorLevel)(this)).LevelID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CCharacterFavorLevel)(this)).Experience = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.ip_character.CCharacterFavorLevel)(this)).LevelID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.ip_character.CCharacterFavorLevel)(this)).Experience = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CCharacterFavorLevel DeserializeCCharacterFavorLevel(ByteBuf _buf)
		{
			return new CCharacterFavorLevel(_buf);
		}

		public override int GetTypeId()
		{
			return -333544855;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ LevelID:";
			array[1] = ((cfg.ip_character.CCharacterFavorLevel)(this)).LevelID.ToString();
			array[2] = ",Experience:";
			array[3] = ((cfg.ip_character.CCharacterFavorLevel)(this)).Experience.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
