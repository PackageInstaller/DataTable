namespace cfg.CommonEffect
{
	[Serializable]
	[Name("心得卡升级费用打折", 0)]
	public sealed class ChessCardUpgradeCostModification : CultivationEffectBase
	{
		[fsSerializeAs("EffectTimes")]
		[LubanName("EffectTimes")]
		private int __EffectTimes;

		[fsSerializeAs("ModificationType")]
		[LubanName("ModificationType")]
		private cfg.Cultivation.EValueModifierType __ModificationType;

		[fsSerializeAs("ModificationValue")]
		[LubanName("ModificationValue")]
		private int __ModificationValue;

		public const int __ID__ = -1324539833;

		public int EffectTimes
		{
			get
			{
				return __EffectTimes;
			}
			set
			{
				__EffectTimes = value;
			}
		}

		public cfg.Cultivation.EValueModifierType ModificationType
		{
			get
			{
				return __ModificationType;
			}
			set
			{
				__ModificationType = value;
			}
		}

		public int ModificationValue
		{
			get
			{
				return __ModificationValue;
			}
			set
			{
				__ModificationValue = value;
			}
		}

		public ChessCardUpgradeCostModification(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).EffectTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).ModificationType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).ModificationValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).EffectTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).ModificationType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).ModificationValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessCardUpgradeCostModification DeserializeChessCardUpgradeCostModification(ByteBuf _buf)
		{
			return new ChessCardUpgradeCostModification(_buf);
		}

		public override int GetTypeId()
		{
			return -1324539833;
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
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ EffectTimes:";
			array[1] = ((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).EffectTimes.ToString();
			array[2] = ",ModificationType:";
			array[3] = ((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).ModificationType.ToString();
			array[4] = ",ModificationValue:";
			array[5] = ((cfg.CommonEffect.ChessCardUpgradeCostModification)(this)).ModificationValue.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
