namespace cfg.CommonEffect
{
	[Serializable]
	[Name("获得战斗技能", 0)]
	public sealed class BattleSkill : CultivationEffectBase
	{
		[fsSerializeAs("SkillId")]
		[LubanName("SkillId")]
		private int __SkillId;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		public const int __ID__ = 154077415;

		public int SkillId
		{
			get
			{
				return __SkillId;
			}
			set
			{
				__SkillId = value;
			}
		}

		public int Level
		{
			get
			{
				return __Level;
			}
			set
			{
				__Level = value;
			}
		}

		public BattleSkill(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.BattleSkill)(this)).SkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleSkill)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.BattleSkill)(this)).SkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleSkill)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BattleSkill DeserializeBattleSkill(ByteBuf _buf)
		{
			return new BattleSkill(_buf);
		}

		public override int GetTypeId()
		{
			return 154077415;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ SkillId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.BattleSkill)(this)).SkillId.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.CommonEffect.BattleSkill)(this)).Level.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
