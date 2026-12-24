namespace cfg.CommonEffect
{
	[Serializable]
	[Name("投资保险", 0)]
	public sealed class BattleFailCompensation : CultivationEffectBase
	{
		[fsSerializeAs("PointsModifyType")]
		[LubanName("PointsModifyType")]
		private cfg.Cultivation.EValueModifierType __PointsModifyType;

		[fsSerializeAs("PointsValue")]
		[LubanName("PointsValue")]
		private int __PointsValue;

		[fsSerializeAs("FansModifyType")]
		[LubanName("FansModifyType")]
		private cfg.Cultivation.EValueModifierType __FansModifyType;

		[fsSerializeAs("FansValue")]
		[LubanName("FansValue")]
		private int __FansValue;

		[fsSerializeAs("PressureModifyType")]
		[LubanName("PressureModifyType")]
		private cfg.Cultivation.EValueModifierType __PressureModifyType;

		[fsSerializeAs("PressureValue")]
		[LubanName("PressureValue")]
		private int __PressureValue;

		public const int __ID__ = -261604798;

		public cfg.Cultivation.EValueModifierType PointsModifyType
		{
			get
			{
				return __PointsModifyType;
			}
			set
			{
				__PointsModifyType = value;
			}
		}

		public int PointsValue
		{
			get
			{
				return __PointsValue;
			}
			set
			{
				__PointsValue = value;
			}
		}

		public cfg.Cultivation.EValueModifierType FansModifyType
		{
			get
			{
				return __FansModifyType;
			}
			set
			{
				__FansModifyType = value;
			}
		}

		public int FansValue
		{
			get
			{
				return __FansValue;
			}
			set
			{
				__FansValue = value;
			}
		}

		public cfg.Cultivation.EValueModifierType PressureModifyType
		{
			get
			{
				return __PressureModifyType;
			}
			set
			{
				__PressureModifyType = value;
			}
		}

		public int PressureValue
		{
			get
			{
				return __PressureValue;
			}
			set
			{
				__PressureValue = value;
			}
		}

		public BattleFailCompensation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.BattleFailCompensation)(this)).PointsModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).PointsValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).FansModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).FansValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).PressureModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).PressureValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.BattleFailCompensation)(this)).PointsModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).PointsValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).FansModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).FansValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).PressureModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.BattleFailCompensation)(this)).PressureValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BattleFailCompensation DeserializeBattleFailCompensation(ByteBuf _buf)
		{
			return new BattleFailCompensation(_buf);
		}

		public override int GetTypeId()
		{
			return -261604798;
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
			string[] array = new string[13];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ PointsModifyType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.BattleFailCompensation)(this)).PointsModifyType.ToString();
			array[2] = ",PointsValue:";
			array[3] = ((cfg.CommonEffect.BattleFailCompensation)(this)).PointsValue.ToString();
			array[4] = ",FansModifyType:";
			array[5] = ((cfg.CommonEffect.BattleFailCompensation)(this)).FansModifyType.ToString();
			array[6] = ",FansValue:";
			array[7] = ((cfg.CommonEffect.BattleFailCompensation)(this)).FansValue.ToString();
			array[8] = ",PressureModifyType:";
			array[9] = ((cfg.CommonEffect.BattleFailCompensation)(this)).PressureModifyType.ToString();
			array[10] = ",PressureValue:";
			array[11] = ((cfg.CommonEffect.BattleFailCompensation)(this)).PressureValue.ToString();
			array[ExprUtility.Xor((-2121671537), (-2121671549))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
