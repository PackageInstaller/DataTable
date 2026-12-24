namespace cfg.common
{
	[Serializable]
	[Name("fp", 0)]
	public sealed class BFP : BParam
	{
		[fsSerializeAs("value")]
		[LubanName("value")]
		private FP __value;

		public const int __ID__ = 1183327753;

		public FP Value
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

		public BFP(string name, FP value)
			: base(name)
		{
			__value = value;
		}

		public BFP(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.common.BFP)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BFP)(this)).Value = (((ByteBuf)(_buf)).ReadFP64());
		}

		public static BFP DeserializeBFP(ByteBuf _buf)
		{
			return new BFP(_buf);
		}

		public override int GetTypeId()
		{
			return 0x39A9DCB2 ^ 2132933307;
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
			array[3] = ((cfg.common.BFP)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			return (BFP)MemberwiseClone();
		}
	}
}
