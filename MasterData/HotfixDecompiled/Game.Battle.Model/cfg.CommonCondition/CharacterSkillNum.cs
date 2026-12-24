namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色激活技能", 0)]
	public sealed class CharacterSkillNum : CultivationConditionBase
	{
		[fsSerializeAs("CharacterNum")]
		[LubanName("CharacterNum")]
		private int __CharacterNum;

		[fsSerializeAs("SkillNum")]
		[LubanName("SkillNum")]
		private int __SkillNum;

		public const int __ID__ = 1713808000;

		public int CharacterNum
		{
			get
			{
				return __CharacterNum;
			}
			set
			{
				__CharacterNum = value;
			}
		}

		public int SkillNum
		{
			get
			{
				return __SkillNum;
			}
			set
			{
				__SkillNum = value;
			}
		}

		public CharacterSkillNum(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CharacterSkillNum)(this)).CharacterNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterSkillNum)(this)).SkillNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CharacterSkillNum)(this)).CharacterNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CharacterSkillNum)(this)).SkillNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CharacterSkillNum DeserializeCharacterSkillNum(ByteBuf _buf)
		{
			return new CharacterSkillNum(_buf);
		}

		public override int GetTypeId()
		{
			return 1713808000;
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ CharacterNum:";
			array[1] = ((cfg.CommonCondition.CharacterSkillNum)(this)).CharacterNum.ToString();
			array[2] = ",SkillNum:";
			array[3] = ((cfg.CommonCondition.CharacterSkillNum)(this)).SkillNum.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
