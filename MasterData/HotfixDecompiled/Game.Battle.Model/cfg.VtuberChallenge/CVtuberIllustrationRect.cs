namespace cfg.VtuberChallenge
{
	[Serializable]
	[Name("主播立绘展示配置", 0)]
	public sealed class CVtuberIllustrationRect : BeanBase
	{
		[fsSerializeAs("Ipid")]
		[LubanName("Ipid")]
		private cfg.ip_character.IPCharacterEnum __Ipid;

		[fsSerializeAs("llustrationType")]
		[LubanName("llustrationType")]
		private EllustrationType __llustrationType;

		[fsSerializeAs("Scale")]
		[LubanName("Scale")]
		private int __Scale;

		[fsSerializeAs("PosX")]
		[LubanName("PosX")]
		private float __PosX;

		[fsSerializeAs("PosY")]
		[LubanName("PosY")]
		private float __PosY;

		public const int __ID__ = -225212980;

		public cfg.ip_character.IPCharacterEnum Ipid
		{
			get
			{
				return __Ipid;
			}
			set
			{
				__Ipid = value;
			}
		}

		public EllustrationType LlustrationType
		{
			get
			{
				return __llustrationType;
			}
			set
			{
				__llustrationType = value;
			}
		}

		public int Scale
		{
			get
			{
				return __Scale;
			}
			set
			{
				__Scale = value;
			}
		}

		public float PosX
		{
			get
			{
				return __PosX;
			}
			set
			{
				__PosX = value;
			}
		}

		public float PosY
		{
			get
			{
				return __PosY;
			}
			set
			{
				__PosY = value;
			}
		}

		public CVtuberIllustrationRect(ByteBuf _buf)
		{
			((CVtuberIllustrationRect)(this)).Ipid = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CVtuberIllustrationRect)(this)).LlustrationType = (cfg.VtuberChallenge.EllustrationType)(((ByteBuf)(_buf)).ReadInt());
			((CVtuberIllustrationRect)(this)).Scale = (((ByteBuf)(_buf)).ReadInt());
			((CVtuberIllustrationRect)(this)).PosX = (((ByteBuf)(_buf)).ReadFloat());
			((CVtuberIllustrationRect)(this)).PosY = (((ByteBuf)(_buf)).ReadFloat());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CVtuberIllustrationRect)(this)).Ipid = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((CVtuberIllustrationRect)(this)).LlustrationType = (cfg.VtuberChallenge.EllustrationType)(((ByteBuf)(_buf)).ReadInt());
			((CVtuberIllustrationRect)(this)).Scale = (((ByteBuf)(_buf)).ReadInt());
			((CVtuberIllustrationRect)(this)).PosX = (((ByteBuf)(_buf)).ReadFloat());
			((CVtuberIllustrationRect)(this)).PosY = (((ByteBuf)(_buf)).ReadFloat());
		}

		public static CVtuberIllustrationRect DeserializeCVtuberIllustrationRect(ByteBuf _buf)
		{
			return new CVtuberIllustrationRect(_buf);
		}

		public override int GetTypeId()
		{
			return -225212980;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Ipid:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((CVtuberIllustrationRect)(this)).Ipid.ToString();
			array[2] = ",LlustrationType:";
			array[3] = ((CVtuberIllustrationRect)(this)).LlustrationType.ToString();
			array[4] = ",Scale:";
			array[5] = ((CVtuberIllustrationRect)(this)).Scale.ToString();
			array[6] = ",PosX:";
			array[7] = ((CVtuberIllustrationRect)(this)).PosX.ToString();
			array[8] = ",PosY:";
			array[9] = ((CVtuberIllustrationRect)(this)).PosY.ToString();
			array[10] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
