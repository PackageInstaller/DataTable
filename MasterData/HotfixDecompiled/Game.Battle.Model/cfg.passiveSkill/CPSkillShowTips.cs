namespace cfg.passiveSkill
{
	[Serializable]
	[Name("", 0)]
	public sealed class CPSkillShowTips : BeanBase
	{
		[fsSerializeAs("NumericSkillId")]
		[LubanName("NumericSkillId")]
		private int __NumericSkillId;

		[fsSerializeAs("ShowState")]
		[LubanName("ShowState")]
		private int __ShowState;

		[fsSerializeAs("NextShowState")]
		[LubanName("NextShowState")]
		private int __NextShowState;

		[fsSerializeAs("ShowNumericSkillId")]
		[LubanName("ShowNumericSkillId")]
		private int __ShowNumericSkillId;

		[fsSerializeAs("BattleDesc")]
		[LubanName("BattleDesc")]
		private string __BattleDesc;

		public const int __ID__ = -317669547;

		public int NumericSkillId
		{
			get
			{
				return __NumericSkillId;
			}
			set
			{
				__NumericSkillId = value;
			}
		}

		public int ShowState
		{
			get
			{
				return __ShowState;
			}
			set
			{
				__ShowState = value;
			}
		}

		public int NextShowState
		{
			get
			{
				return __NextShowState;
			}
			set
			{
				__NextShowState = value;
			}
		}

		public int ShowNumericSkillId
		{
			get
			{
				return __ShowNumericSkillId;
			}
			set
			{
				__ShowNumericSkillId = value;
			}
		}

		public string BattleDesc
		{
			get
			{
				return __BattleDesc;
			}
			set
			{
				__BattleDesc = value;
			}
		}

		public CPSkillShowTips(ByteBuf _buf)
		{
			((cfg.passiveSkill.CPSkillShowTips)(this)).NumericSkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).ShowState = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).NextShowState = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).ShowNumericSkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).BattleDesc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.passiveSkill.CPSkillShowTips)(this)).NumericSkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).ShowState = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).NextShowState = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).ShowNumericSkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.CPSkillShowTips)(this)).BattleDesc = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CPSkillShowTips DeserializeCPSkillShowTips(ByteBuf _buf)
		{
			return new CPSkillShowTips(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-1782294050), (2027218571));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ NumericSkillId:";
			array[1] = ((cfg.passiveSkill.CPSkillShowTips)(this)).NumericSkillId.ToString();
			array[2] = ",ShowState:";
			array[3] = ((cfg.passiveSkill.CPSkillShowTips)(this)).ShowState.ToString();
			array[4] = ",NextShowState:";
			array[5] = ((cfg.passiveSkill.CPSkillShowTips)(this)).NextShowState.ToString();
			array[6] = ",ShowNumericSkillId:";
			array[7] = ((cfg.passiveSkill.CPSkillShowTips)(this)).ShowNumericSkillId.ToString();
			array[8] = ",BattleDesc:";
			array[9] = ((cfg.passiveSkill.CPSkillShowTips)(this)).BattleDesc;
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.passiveSkill.CPSkillShowTips)(this)).BattleDesc.ToString();
		}
	}
}
