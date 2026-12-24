namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色拥有指定状态", 0)]
	public sealed class CharacterHasStatus : CultivationStatusConditionBase
	{
		[fsSerializeAs("StatusID")]
		[LubanName("StatusID")]
		private int __StatusID;

		public const int __ID__ = -675304063;

		public int StatusID
		{
			get
			{
				return __StatusID;
			}
			set
			{
				__StatusID = value;
			}
		}

		public CharacterHasStatus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterHasStatus)(this)).StatusID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterHasStatus)(this)).StatusID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterHasStatus DeserializeCharacterHasStatus(ByteBuf _buf)
		{
			return new CharacterHasStatus(_buf);
		}

		public override int GetTypeId()
		{
			return -675304063;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ StatusID:" + ((cfg.CommonCondition.CharacterHasStatus)(this)).StatusID + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
