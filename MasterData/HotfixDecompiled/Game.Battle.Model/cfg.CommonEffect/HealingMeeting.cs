namespace cfg.CommonEffect
{
	[Serializable]
	[Name("疗愈大会", 0)]
	public sealed class HealingMeeting : CultivationEffectBase
	{
		[fsSerializeAs("PressureValue")]
		[LubanName("PressureValue")]
		private int __PressureValue;

		[fsSerializeAs("Prob")]
		[LubanName("Prob")]
		private int __Prob;

		[fsSerializeAs("ProbNum")]
		[LubanName("ProbNum")]
		private int __ProbNum;

		[fsSerializeAs("ProbPressureValue")]
		[LubanName("ProbPressureValue")]
		private int __ProbPressureValue;

		public const int __ID__ = -1050785613;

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

		public int Prob
		{
			get
			{
				return __Prob;
			}
			set
			{
				__Prob = value;
			}
		}

		public int ProbNum
		{
			get
			{
				return __ProbNum;
			}
			set
			{
				__ProbNum = value;
			}
		}

		public int ProbPressureValue
		{
			get
			{
				return __ProbPressureValue;
			}
			set
			{
				__ProbPressureValue = value;
			}
		}

		public HealingMeeting(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.HealingMeeting)(this)).PressureValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.HealingMeeting)(this)).Prob = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.HealingMeeting)(this)).ProbNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.HealingMeeting)(this)).ProbPressureValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.HealingMeeting)(this)).PressureValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.HealingMeeting)(this)).Prob = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.HealingMeeting)(this)).ProbNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.HealingMeeting)(this)).ProbPressureValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static HealingMeeting DeserializeHealingMeeting(ByteBuf _buf)
		{
			return new HealingMeeting(_buf);
		}

		public override int GetTypeId()
		{
			return 0x10AB26CC ^ -772444545;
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
			array[0] = "{ PressureValue:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.HealingMeeting)(this)).PressureValue.ToString();
			array[2] = ",Prob:";
			array[3] = ((cfg.CommonEffect.HealingMeeting)(this)).Prob.ToString();
			array[4] = ",ProbNum:";
			array[5] = ((cfg.CommonEffect.HealingMeeting)(this)).ProbNum.ToString();
			array[6] = ",ProbPressureValue:";
			array[7] = ((cfg.CommonEffect.HealingMeeting)(this)).ProbPressureValue.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
