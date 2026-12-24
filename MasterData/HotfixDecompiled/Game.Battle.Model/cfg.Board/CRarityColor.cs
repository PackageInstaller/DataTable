namespace cfg.Board
{
	[Serializable]
	[Name("", 0)]
	public sealed class CRarityColor : BeanBase
	{
		[fsSerializeAs("Rarity")]
		[LubanName("Rarity")]
		private ERarityType __Rarity;

		[fsSerializeAs("color")]
		[LubanName("color")]
		private string __color;

		[fsSerializeAs("textColor")]
		[LubanName("textColor")]
		private string __textColor;

		[fsSerializeAs("FeatureBG")]
		[LubanName("FeatureBG")]
		private string __FeatureBG;

		[fsSerializeAs("MaxStar")]
		[LubanName("MaxStar")]
		private int __MaxStar;

		[fsSerializeAs("iconColor")]
		[LubanName("iconColor")]
		private string __iconColor;

		[fsSerializeAs("buffColor")]
		[LubanName("buffColor")]
		private string __buffColor;

		public const int __ID__ = -360343971;

		public ERarityType Rarity
		{
			get
			{
				return __Rarity;
			}
			set
			{
				__Rarity = value;
			}
		}

		public string Color
		{
			get
			{
				return __color;
			}
			set
			{
				__color = value;
			}
		}

		public string TextColor
		{
			get
			{
				return __textColor;
			}
			set
			{
				__textColor = value;
			}
		}

		public string FeatureBG
		{
			get
			{
				return __FeatureBG;
			}
			set
			{
				__FeatureBG = value;
			}
		}

		public int MaxStar
		{
			get
			{
				return __MaxStar;
			}
			set
			{
				__MaxStar = value;
			}
		}

		public string IconColor
		{
			get
			{
				return __iconColor;
			}
			set
			{
				__iconColor = value;
			}
		}

		public string BuffColor
		{
			get
			{
				return __buffColor;
			}
			set
			{
				__buffColor = value;
			}
		}

		public CRarityColor(ByteBuf _buf)
		{
			((CRarityColor)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
			((CRarityColor)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).TextColor = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).FeatureBG = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).MaxStar = (((ByteBuf)(_buf)).ReadInt());
			((CRarityColor)(this)).IconColor = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).BuffColor = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CRarityColor)(this)).Rarity = (cfg.Board.ERarityType)(((ByteBuf)(_buf)).ReadInt());
			((CRarityColor)(this)).Color = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).TextColor = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).FeatureBG = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).MaxStar = (((ByteBuf)(_buf)).ReadInt());
			((CRarityColor)(this)).IconColor = (string)(((ByteBuf)(_buf)).ReadString());
			((CRarityColor)(this)).BuffColor = (string)(((ByteBuf)(_buf)).ReadString());
		}

		public static CRarityColor DeserializeCRarityColor(ByteBuf _buf)
		{
			return new CRarityColor(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-2036562681), (1250030715));
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[ExprUtility.Xor((2145438344), (2145438343))];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ Rarity:";
			array[1] = ((CRarityColor)(this)).Rarity.ToString();
			array[2] = ",Color:";
			array[3] = ((CRarityColor)(this)).Color;
			array[4] = ",TextColor:";
			array[5] = ((CRarityColor)(this)).TextColor;
			array[6] = ",FeatureBG:";
			array[7] = ((CRarityColor)(this)).FeatureBG;
			array[8] = ",MaxStar:";
			array[9] = ((CRarityColor)(this)).MaxStar.ToString();
			array[10] = ",IconColor:";
			array[11] = ((CRarityColor)(this)).IconColor;
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",BuffColor:";
			array[13] = ((CRarityColor)(this)).BuffColor;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
