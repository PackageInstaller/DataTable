namespace cfg.CommonEffect
{
	[Serializable]
	[Name("棋子PSkill二元组", 0)]
	public sealed class ChessPSkillPair : BeanBase
	{
		[fsSerializeAs("SkillId")]
		[LubanName("SkillId")]
		private int __SkillId;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		public const int __ID__ = -451963191;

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

		public ChessPSkillPair(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessPSkillPair)(this)).SkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessPSkillPair)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessPSkillPair)(this)).SkillId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessPSkillPair)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessPSkillPair DeserializeChessPSkillPair(ByteBuf _buf)
		{
			return new ChessPSkillPair(_buf);
		}

		public override int GetTypeId()
		{
			return -451963191;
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
			array[0] = "{ SkillId:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.ChessPSkillPair)(this)).SkillId.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.CommonEffect.ChessPSkillPair)(this)).Level.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
