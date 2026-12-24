namespace cfg.CommonCondition
{
	[Serializable]
	[Name("激活共振", 0)]
	public sealed class CumulativeCoreBoxActivation : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("ResonateType")]
		[LubanName("ResonateType")]
		private int __ResonateType;

		[fsSerializeAs("MiniQualityType")]
		[LubanName("MiniQualityType")]
		private int __MiniQualityType;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		public const int __ID__ = 971916657;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public cfg.Cultivation.CCultivationScript ScriptID_Ref { get; private set; }

		public int ResonateType
		{
			get
			{
				return __ResonateType;
			}
			set
			{
				__ResonateType = value;
			}
		}

		public int MiniQualityType
		{
			get
			{
				return __MiniQualityType;
			}
			set
			{
				__MiniQualityType = value;
			}
		}

		public int FinishNum
		{
			get
			{
				return __FinishNum;
			}
			set
			{
				__FinishNum = value;
			}
		}

		public CumulativeCoreBoxActivation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ResonateType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).MiniQualityType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ResonateType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).MiniQualityType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CumulativeCoreBoxActivation DeserializeCumulativeCoreBoxActivation(ByteBuf _buf)
		{
			return new CumulativeCoreBoxActivation(_buf);
		}

		public override int GetTypeId()
		{
			return 971916657;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[9];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ScriptID.ToString();
			array[2] = ",ResonateType:";
			array[3] = ((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).ResonateType.ToString();
			array[4] = ",MiniQualityType:";
			array[5] = ((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).MiniQualityType.ToString();
			array[6] = ",FinishNum:";
			array[7] = ((cfg.CommonCondition.CumulativeCoreBoxActivation)(this)).FinishNum.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
