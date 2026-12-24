namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色到达压力值", 0)]
	public sealed class StatusCharacterPressure : CultivationConditionBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("PressurePercent")]
		[LubanName("PressurePercent")]
		private int __PressurePercent;

		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		public const int __ID__ = -1826572802;

		public cfg.ip_character.IPCharacterEnum IpId
		{
			get
			{
				return __IpId;
			}
			set
			{
				__IpId = value;
			}
		}

		public int PressurePercent
		{
			get
			{
				return __PressurePercent;
			}
			set
			{
				__PressurePercent = value;
			}
		}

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

		public StatusCharacterPressure(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.StatusCharacterPressure)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.StatusCharacterPressure)(this)).PressurePercent = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.StatusCharacterPressure)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.StatusCharacterPressure)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.StatusCharacterPressure)(this)).PressurePercent = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.StatusCharacterPressure)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StatusCharacterPressure DeserializeStatusCharacterPressure(ByteBuf _buf)
		{
			return new StatusCharacterPressure(_buf);
		}

		public override int GetTypeId()
		{
			return -1826572802;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.StatusCharacterPressure)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.StatusCharacterPressure)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ IpId:";
			array[1] = ((cfg.CommonCondition.StatusCharacterPressure)(this)).IpId.ToString();
			array[2] = ",PressurePercent:";
			array[3] = ((cfg.CommonCondition.StatusCharacterPressure)(this)).PressurePercent.ToString();
			array[4] = ",ScriptID:";
			array[5] = ((cfg.CommonCondition.StatusCharacterPressure)(this)).ScriptID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
