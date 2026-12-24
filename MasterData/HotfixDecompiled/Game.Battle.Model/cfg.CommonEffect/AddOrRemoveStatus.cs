namespace cfg.CommonEffect
{
	[Serializable]
	[Name("增删状态", 0)]
	public sealed class AddOrRemoveStatus : CultivationEffectBase
	{
		[fsSerializeAs("AddOrRemoveType")]
		[LubanName("AddOrRemoveType")]
		private int __AddOrRemoveType;

		[fsSerializeAs("addType")]
		[LubanName("addType")]
		private int __addType;

		[fsSerializeAs("addTypeParam")]
		[LubanName("addTypeParam")]
		private int __addTypeParam;

		[fsSerializeAs("num")]
		[LubanName("num")]
		private int __num;

		public const int __ID__ = 950485000;

		public int AddOrRemoveType
		{
			get
			{
				return __AddOrRemoveType;
			}
			set
			{
				__AddOrRemoveType = value;
			}
		}

		public int AddType
		{
			get
			{
				return __addType;
			}
			set
			{
				__addType = value;
			}
		}

		public int AddTypeParam
		{
			get
			{
				return __addTypeParam;
			}
			set
			{
				__addTypeParam = value;
			}
		}

		public int Num
		{
			get
			{
				return __num;
			}
			set
			{
				__num = value;
			}
		}

		public AddOrRemoveStatus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddOrRemoveType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddTypeParam = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddOrRemoveType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddTypeParam = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.AddOrRemoveStatus)(this)).Num = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AddOrRemoveStatus DeserializeAddOrRemoveStatus(ByteBuf _buf)
		{
			return new AddOrRemoveStatus(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((1577128939), (1328129560));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ AddOrRemoveType:";
			array[1] = ((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddOrRemoveType.ToString();
			array[2] = ",AddType:";
			array[3] = ((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddType.ToString();
			array[4] = ",AddTypeParam:";
			array[5] = ((cfg.CommonEffect.AddOrRemoveStatus)(this)).AddTypeParam.ToString();
			array[6] = ",Num:";
			array[7] = ((cfg.CommonEffect.AddOrRemoveStatus)(this)).Num.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
