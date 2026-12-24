namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断当天比赛MVP为指定角色", 0)]
	public sealed class ConditionBattleMvpIpId : ConditionBase
	{
		[fsSerializeAs("MvpOrSvp")]
		[LubanName("MvpOrSvp")]
		private int __MvpOrSvp;

		[fsSerializeAs("BattleType")]
		[LubanName("BattleType")]
		private int __BattleType;

		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		public const int __ID__ = -31937113;

		public int MvpOrSvp
		{
			get
			{
				return __MvpOrSvp;
			}
			set
			{
				__MvpOrSvp = value;
			}
		}

		public int BattleType
		{
			get
			{
				return __BattleType;
			}
			set
			{
				__BattleType = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum IpID
		{
			get
			{
				return __IpID;
			}
			set
			{
				__IpID = value;
			}
		}

		public ConditionBattleMvpIpId(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).MvpOrSvp = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).BattleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).MvpOrSvp = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).BattleType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionBattleMvpIpId DeserializeConditionBattleMvpIpId(ByteBuf _buf)
		{
			return new ConditionBattleMvpIpId(_buf);
		}

		public override int GetTypeId()
		{
			return -31937113;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ MvpOrSvp:";
			array[1] = ((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).MvpOrSvp.ToString();
			array[2] = ",BattleType:";
			array[3] = ((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).BattleType.ToString();
			array[4] = ",IpID:";
			array[5] = ((cfg.LogicCondition.ConditionBattleMvpIpId)(this)).IpID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
