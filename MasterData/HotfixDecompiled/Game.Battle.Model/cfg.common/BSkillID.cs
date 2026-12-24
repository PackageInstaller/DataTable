namespace cfg.common
{
	[Serializable]
	[Name("skillID", 0)]
	public sealed class BSkillID : BParam
	{
		[fsSerializeAs("value")]
		[LubanName("value")]
		private int __value;

		public const int __ID__ = 1505324333;

		public int Value
		{
			get
			{
				return __value;
			}
			set
			{
				__value = value;
			}
		}

		public BSkillID(string name, int value)
			: base(name)
		{
			__value = value;
		}

		public BSkillID(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.common.BSkillID)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BSkillID)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BSkillID DeserializeBSkillID(ByteBuf _buf)
		{
			return new BSkillID(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-827311498), (-1760995493));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.common.BParam)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.common.BParam)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[5];
			array[0] = "{ Name:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.common.BParam)(this)).Name;
			array[2] = ",Value:";
			array[3] = ((cfg.common.BSkillID)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			return (BSkillID)MemberwiseClone();
		}
	}
}
