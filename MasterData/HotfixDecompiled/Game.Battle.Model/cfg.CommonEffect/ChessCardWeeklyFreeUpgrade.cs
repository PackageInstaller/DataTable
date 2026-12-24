namespace cfg.CommonEffect
{
	[Serializable]
	[Name("史低促销", 0)]
	public sealed class ChessCardWeeklyFreeUpgrade : CultivationEffectBase
	{
		[fsSerializeAs("TriggerNeedBattleWin")]
		[LubanName("TriggerNeedBattleWin")]
		private bool __TriggerNeedBattleWin;

		[fsSerializeAs("FreeTimes")]
		[LubanName("FreeTimes")]
		private int __FreeTimes;

		[fsSerializeAs("ModificationType")]
		[LubanName("ModificationType")]
		private cfg.Cultivation.EValueModifierType __ModificationType;

		[fsSerializeAs("ModificationValue")]
		[LubanName("ModificationValue")]
		private int __ModificationValue;

		public const int __ID__ = 1451024465;

		public bool TriggerNeedBattleWin
		{
			get
			{
				return __TriggerNeedBattleWin;
			}
			set
			{
				__TriggerNeedBattleWin = value;
			}
		}

		public int FreeTimes
		{
			get
			{
				return __FreeTimes;
			}
			set
			{
				__FreeTimes = value;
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

		public ChessCardWeeklyFreeUpgrade(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ChessCardWeeklyFreeUpgrade DeserializeChessCardWeeklyFreeUpgrade(ByteBuf _buf)
		{
			return new ChessCardWeeklyFreeUpgrade(_buf);
		}

		public override int GetTypeId()
		{
			return 1451024465;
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
			array[0] = "{ TriggerNeedBattleWin:";
			array[1] = ((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).TriggerNeedBattleWin.ToString();
			array[2] = ",FreeTimes:";
			array[3] = ((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).FreeTimes.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",ModificationType:";
			array[5] = ((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationType.ToString();
			array[6] = ",ModificationValue:";
			array[7] = ((cfg.CommonEffect.ChessCardWeeklyFreeUpgrade)(this)).ModificationValue.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
