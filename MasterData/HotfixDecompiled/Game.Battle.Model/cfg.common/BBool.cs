namespace cfg.common
{
	[Serializable]
	[Name("bool", 0)]
	public sealed class BBool : BParam
	{
		[fsSerializeAs("value")]
		[LubanName("value")]
		private bool __value;

		public const int __ID__ = -988448631;

		public bool Value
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

		public BBool(string name, bool value)
			: base(name)
		{
			__value = value;
		}

		public BBool(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.common.BBool)(this)).Value = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.common.BBool)(this)).Value = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static BBool DeserializeBBool(ByteBuf _buf)
		{
			return new BBool(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((448309810), (-542256453));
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
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Name:";
			array[1] = ((cfg.common.BParam)(this)).Name;
			array[2] = ",Value:";
			array[3] = ((cfg.common.BBool)(this)).Value.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ((cfg.common.BParam)(this)).Name.ToString();
		}

		public override BParam DeepClone()
		{
			return (BBool)MemberwiseClone();
		}
	}
}
