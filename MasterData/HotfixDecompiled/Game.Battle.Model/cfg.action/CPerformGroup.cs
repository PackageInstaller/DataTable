namespace cfg.action
{
	[Serializable]
	public sealed class CPerformGroup : BeanBase
	{
		[fsSerializeAs("AtkPerformAction")]
		[LubanName("AtkPerformAction")]
		private cfg.Perform.EPerformAction __AtkPerformAction;

		[fsSerializeAs("DefPerformAction")]
		[LubanName("DefPerformAction")]
		private cfg.Perform.EPerformAction __DefPerformAction;

		[fsSerializeAs("bIgnoreDef")]
		[LubanName("bIgnoreDef")]
		private bool __bIgnoreDef;

		public const int __ID__ = 983973321;

		public cfg.Perform.EPerformAction AtkPerformAction
		{
			get
			{
				return __AtkPerformAction;
			}
			set
			{
				__AtkPerformAction = value;
			}
		}

		public cfg.Perform.EPerformAction DefPerformAction
		{
			get
			{
				return __DefPerformAction;
			}
			set
			{
				__DefPerformAction = value;
			}
		}

		public bool BIgnoreDef
		{
			get
			{
				return __bIgnoreDef;
			}
			set
			{
				__bIgnoreDef = value;
			}
		}

		public CPerformGroup(ByteBuf _buf)
		{
			((CPerformGroup)(this)).AtkPerformAction = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
			((CPerformGroup)(this)).DefPerformAction = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
			((CPerformGroup)(this)).BIgnoreDef = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((CPerformGroup)(this)).AtkPerformAction = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
			((CPerformGroup)(this)).DefPerformAction = (cfg.Perform.EPerformAction)(((ByteBuf)(_buf)).ReadInt());
			((CPerformGroup)(this)).BIgnoreDef = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static CPerformGroup DeserializeCPerformGroup(ByteBuf _buf)
		{
			return new CPerformGroup(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Add((-1941539982), (-1369453993));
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
			array[0] = "{ AtkPerformAction:";
			array[1] = ((CPerformGroup)(this)).AtkPerformAction.ToString();
			array[2] = ",DefPerformAction:";
			array[3] = ((CPerformGroup)(this)).DefPerformAction.ToString();
			array[4] = ",BIgnoreDef:";
			array[5] = ((CPerformGroup)(this)).BIgnoreDef.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
