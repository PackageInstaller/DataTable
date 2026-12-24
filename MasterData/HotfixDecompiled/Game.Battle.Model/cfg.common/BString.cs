namespace cfg.common
{
	[Serializable]
	[Name("string", 0)]
	public sealed class BString : BParam
	{
		[fsSerializeAs("value")]
		[LubanName("value")]
		private string __value;

		public const int __ID__ = -219958800;

		public string Value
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

		public BString(string name, string value)
			: base(name)
		{
			__value = value;
		}

		public BString(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.common.BString)(this)).Value = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BString)(this)).Value = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static BString DeserializeBString(ByteBuf _buf)
		{
			return new BString(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((745520435), (1888560720));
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
			array[3] = ((cfg.common.BString)(this)).Value;
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			return (BString)MemberwiseClone();
		}
	}
}
