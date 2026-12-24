namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色宿舍好感度", 0)]
	public sealed class VtuberOutSiderFavorability : CultivationConditionBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("FavorabilityLevel")]
		[LubanName("FavorabilityLevel")]
		private int __FavorabilityLevel;

		public const int __ID__ = -957859217;

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public int FavorabilityLevel
		{
			get
			{
				return __FavorabilityLevel;
			}
			set
			{
				__FavorabilityLevel = value;
			}
		}

		public VtuberOutSiderFavorability(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.VtuberOutSiderFavorability)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.VtuberOutSiderFavorability)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel = (((ByteBuf)(_buf)).ReadInt());
		}

		public static VtuberOutSiderFavorability DeserializeVtuberOutSiderFavorability(ByteBuf _buf)
		{
			return new VtuberOutSiderFavorability(_buf);
		}

		public override int GetTypeId()
		{
			return -957859217;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ IpId:";
			array[1] = ((cfg.CommonCondition.VtuberOutSiderFavorability)(this)).IpId.ToString();
			array[2] = ",FavorabilityLevel:";
			array[3] = ((cfg.CommonCondition.VtuberOutSiderFavorability)(this)).FavorabilityLevel.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
