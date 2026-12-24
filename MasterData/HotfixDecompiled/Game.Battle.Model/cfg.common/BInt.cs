namespace cfg.common
{
	[Serializable]
	[Name("int", 0)]
	public sealed class BInt : BParam
	{
		[fsSerializeAs("value")]
		[LubanName("value")]
		private int __value;

		public const int __ID__ = -1971541392;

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

		public BInt(string name, int value)
			: base(name)
		{
			__value = value;
		}

		public BInt(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.common.BInt)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BInt)(this)).Value = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BInt DeserializeBInt(ByteBuf _buf)
		{
			return new BInt(_buf);
		}

		public override int GetTypeId()
		{
			return 0x521B0B3 ^ -1889723709;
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
			array[1] = ((cfg.common.BParam)(this)).Name;
			array[2] = ",Value:";
			array[3] = ((cfg.common.BInt)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			return (BInt)MemberwiseClone();
		}
	}
}
