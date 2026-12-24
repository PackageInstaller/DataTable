namespace cfg.passiveSkill
{
	[Serializable]
	[Name("技能释放属性判断条件", 0)]
	public sealed class PassiveSkillAttrCheckCondition : BeanBase
	{
		[fsSerializeAs("mineAttr")]
		[LubanName("mineAttr")]
		private cfg.passive.EPSkillAttrCheckSource __mineAttr;

		[fsSerializeAs("op")]
		[LubanName("op")]
		private cfg.passive.EPSkillAttrCheckOp __op;

		[fsSerializeAs("enemyAttr")]
		[LubanName("enemyAttr")]
		private cfg.passive.EPSkillAttrCheckSource __enemyAttr;

		[fsSerializeAs("target")]
		[LubanName("target")]
		private cfg.passive.EPSkillAttrCheckTarget __target;

		public const int __ID__ = 138136946;

		public cfg.passive.EPSkillAttrCheckSource MineAttr
		{
			get
			{
				return __mineAttr;
			}
			set
			{
				__mineAttr = value;
			}
		}

		public cfg.passive.EPSkillAttrCheckOp Op
		{
			get
			{
				return __op;
			}
			set
			{
				__op = value;
			}
		}

		public cfg.passive.EPSkillAttrCheckSource EnemyAttr
		{
			get
			{
				return __enemyAttr;
			}
			set
			{
				__enemyAttr = value;
			}
		}

		public cfg.passive.EPSkillAttrCheckTarget Target
		{
			get
			{
				return __target;
			}
			set
			{
				__target = value;
			}
		}

		public PassiveSkillAttrCheckCondition(ByteBuf _buf)
		{
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).MineAttr = (cfg.passive.EPSkillAttrCheckSource)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).Op = (cfg.passive.EPSkillAttrCheckOp)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr = (cfg.passive.EPSkillAttrCheckSource)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).Target = (cfg.passive.EPSkillAttrCheckTarget)(((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).MineAttr = (cfg.passive.EPSkillAttrCheckSource)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).Op = (cfg.passive.EPSkillAttrCheckOp)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr = (cfg.passive.EPSkillAttrCheckSource)(((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).Target = (cfg.passive.EPSkillAttrCheckTarget)(((ByteBuf)(_buf)).ReadInt());
		}

		public static PassiveSkillAttrCheckCondition DeserializePassiveSkillAttrCheckCondition(ByteBuf _buf)
		{
			return new PassiveSkillAttrCheckCondition(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-1074619163), (-617827702));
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ MineAttr:";
			array[1] = ((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).MineAttr.ToString();
			array[2] = ",Op:";
			array[3] = ((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).Op.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",EnemyAttr:";
			array[5] = ((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).EnemyAttr.ToString();
			array[6] = ",Target:";
			array[7] = ((cfg.passiveSkill.PassiveSkillAttrCheckCondition)(this)).Target.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
