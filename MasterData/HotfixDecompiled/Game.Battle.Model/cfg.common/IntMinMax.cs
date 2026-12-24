namespace cfg.common
{
	[Serializable]
	public sealed class IntMinMax : BeanBase
	{
		[fsSerializeAs("min")]
		[LubanName("min")]
		private int __min;

		[fsSerializeAs("max")]
		[LubanName("max")]
		private int __max;

		public const int __ID__ = -1942350306;

		public int Min
		{
			get
			{
				return __min;
			}
			set
			{
				__min = value;
			}
		}

		public int Max
		{
			get
			{
				return __max;
			}
			set
			{
				__max = value;
			}
		}

		public IntMinMax(ByteBuf _buf)
		{
			((IntMinMax)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((IntMinMax)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((IntMinMax)(this)).Min = (((ByteBuf)(_buf)).ReadInt());
			((IntMinMax)(this)).Max = (((ByteBuf)(_buf)).ReadInt());
		}

		public static IntMinMax DeserializeIntMinMax(ByteBuf _buf)
		{
			return new IntMinMax(_buf);
		}

		public override int GetTypeId()
		{
			return -1942350306;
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
			array[0] = "{ Min:";
			array[1] = ((IntMinMax)(this)).Min.ToString();
			array[2] = ",Max:";
			array[3] = ((IntMinMax)(this)).Max.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
