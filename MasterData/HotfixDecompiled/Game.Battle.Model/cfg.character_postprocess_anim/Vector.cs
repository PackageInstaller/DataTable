namespace cfg.character_postprocess_anim
{
	[Serializable]
	public sealed class Vector : BeanBase
	{
		[fsSerializeAs("x")]
		[LubanName("x")]
		private float __x;

		[fsSerializeAs("y")]
		[LubanName("y")]
		private float __y;

		[fsSerializeAs("z")]
		[LubanName("z")]
		private float __z;

		public const int __ID__ = -1508429222;

		public float X
		{
			get
			{
				return __x;
			}
			set
			{
				__x = value;
			}
		}

		public float Y
		{
			get
			{
				return __y;
			}
			set
			{
				__y = value;
			}
		}

		public float Z
		{
			get
			{
				return __z;
			}
			set
			{
				__z = value;
			}
		}

		public Vector(ByteBuf _buf)
		{
			((Vector)(this)).X = (((ByteBuf)(_buf)).ReadFloat());
			((Vector)(this)).Y = (((ByteBuf)(_buf)).ReadFloat());
			((Vector)(this)).Z = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((Vector)(this)).X = (((ByteBuf)(_buf)).ReadFloat());
			((Vector)(this)).Y = (((ByteBuf)(_buf)).ReadFloat());
			((Vector)(this)).Z = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static Vector DeserializeVector(ByteBuf _buf)
		{
			return new Vector(_buf);
		}

		public override int GetTypeId()
		{
			return -1508429222;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ X:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((Vector)(this)).X.ToString();
			array[2] = ",Y:";
			array[3] = ((Vector)(this)).Y.ToString();
			array[4] = ",Z:";
			array[5] = ((Vector)(this)).Z.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
