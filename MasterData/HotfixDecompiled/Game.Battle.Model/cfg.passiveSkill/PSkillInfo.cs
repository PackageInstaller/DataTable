namespace cfg.passiveSkill
{
	[Serializable]
	[Name("被动技索引", 0)]
	public sealed class PSkillInfo : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("level")]
		[LubanName("level")]
		private int __level;

		public const int __ID__ = 658864435;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public int Level
		{
			get
			{
				return __level;
			}
			set
			{
				__level = value;
			}
		}

		public PSkillInfo(ByteBuf _buf)
		{
			((cfg.passiveSkill.PSkillInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PSkillInfo)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.passiveSkill.PSkillInfo)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
			((cfg.passiveSkill.PSkillInfo)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PSkillInfo DeserializePSkillInfo(ByteBuf _buf)
		{
			return new PSkillInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 658864435;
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
			array[0] = "{ Id:";
			array[1] = ((cfg.passiveSkill.PSkillInfo)(this)).Id.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.passiveSkill.PSkillInfo)(this)).Level.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
