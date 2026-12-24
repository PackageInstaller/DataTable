namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色是否解锁专属RP", 0)]
	public sealed class CharacterUnlockRP : CultivationStatusConditionBase
	{
		[fsSerializeAs("MustUnlock")]
		[LubanName("MustUnlock")]
		private bool __MustUnlock;

		public const int __ID__ = -639578227;

		public bool MustUnlock
		{
			get
			{
				return __MustUnlock;
			}
			set
			{
				__MustUnlock = value;
			}
		}

		public CharacterUnlockRP(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterUnlockRP)(this)).MustUnlock = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterUnlockRP)(this)).MustUnlock = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CharacterUnlockRP DeserializeCharacterUnlockRP(ByteBuf _buf)
		{
			return new CharacterUnlockRP(_buf);
		}

		public override int GetTypeId()
		{
			return -639578227;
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
			return "{ MustUnlock:" + ((cfg.CommonCondition.CharacterUnlockRP)(this)).MustUnlock + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
