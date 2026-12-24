namespace cfg.token
{
	[Serializable]
	public sealed class CostToken : BeanBase
	{
		[fsSerializeAs("Type")]
		[LubanName("Type")]
		private ETokenType __Type;

		[fsSerializeAs("bEnemy")]
		[LubanName("bEnemy")]
		private bool __bEnemy;

		public const int __ID__ = -1499087785;

		public ETokenType Type
		{
			get
			{
				return __Type;
			}
			set
			{
				__Type = value;
			}
		}

		public bool BEnemy
		{
			get
			{
				return __bEnemy;
			}
			set
			{
				__bEnemy = value;
			}
		}

		public CostToken(ByteBuf _buf)
		{
			((cfg.token.CostToken)(this)).Type = (cfg.token.ETokenType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.token.CostToken)(this)).BEnemy = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.token.CostToken)(this)).Type = (cfg.token.ETokenType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.token.CostToken)(this)).BEnemy = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CostToken DeserializeCostToken(ByteBuf _buf)
		{
			return new CostToken(_buf);
		}

		public override int GetTypeId()
		{
			return -1499087785;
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
			array[0] = "{ Type:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.token.CostToken)(this)).Type.ToString();
			array[2] = ",BEnemy:";
			array[3] = ((cfg.token.CostToken)(this)).BEnemy.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
