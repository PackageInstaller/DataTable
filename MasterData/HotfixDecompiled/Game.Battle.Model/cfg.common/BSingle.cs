namespace cfg.common
{
	[Serializable]
	[Name("single", 0)]
	public sealed class BSingle : BParam
	{
		[fsSerializeAs("value")]
		[LubanName("value")]
		private float __value;

		public const int __ID__ = -230238681;

		public float Value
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

		public BSingle(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.common.BSingle)(this)).Value = (((ByteBuf)(_buf)).ReadFloat());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BSingle)(this)).Value = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static BSingle DeserializeBSingle(ByteBuf _buf)
		{
			return new BSingle(_buf);
		}

		public override int GetTypeId()
		{
			return -230238681;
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
			array[3] = ((cfg.common.BSingle)(this)).Value.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			return (BSingle)MemberwiseClone();
		}
	}
}
