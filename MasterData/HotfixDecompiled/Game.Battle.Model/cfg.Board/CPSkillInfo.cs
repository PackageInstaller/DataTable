namespace cfg.Board
{
	[Serializable]
	public sealed class CPSkillInfo : BeanBase
	{
		[fsSerializeAs("ID")]
		[LubanName("ID")]
		private int __ID;

		[fsSerializeAs("Level")]
		[LubanName("Level")]
		private int __Level;

		public const int __ID__ = 83235210;

		public int ID
		{
			get
			{
				return __ID;
			}
			set
			{
				__ID = value;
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

		public CPSkillInfo(ByteBuf _buf)
		{
			((cfg.Board.CPSkillInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CPSkillInfo)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Board.CPSkillInfo)(this)).ID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.Board.CPSkillInfo)(this)).Level = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CPSkillInfo DeserializeCPSkillInfo(ByteBuf _buf)
		{
			return new CPSkillInfo(_buf);
		}

		public override int GetTypeId()
		{
			return 83235210;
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
			array[0] = "{ ID:";
			array[1] = ((cfg.Board.CPSkillInfo)(this)).ID.ToString();
			array[2] = ",Level:";
			array[3] = ((cfg.Board.CPSkillInfo)(this)).Level.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
