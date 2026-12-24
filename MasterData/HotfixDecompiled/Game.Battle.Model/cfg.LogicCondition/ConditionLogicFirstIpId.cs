namespace cfg.LogicCondition
{
	[Serializable]
	[Name("剧情第一个角色", 0)]
	public sealed class ConditionLogicFirstIpId : ConditionBase
	{
		[fsSerializeAs("LogicID")]
		[LubanName("LogicID")]
		private int __LogicID;

		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		public const int __ID__ = -561180642;

		public int LogicID
		{
			get
			{
				return __LogicID;
			}
			set
			{
				__LogicID = value;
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

		public ConditionLogicFirstIpId(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionLogicFirstIpId)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionLogicFirstIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionLogicFirstIpId)(this)).LogicID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionLogicFirstIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionLogicFirstIpId DeserializeConditionLogicFirstIpId(ByteBuf _buf)
		{
			return new ConditionLogicFirstIpId(_buf);
		}

		public override int GetTypeId()
		{
			return -561180642;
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
			string[] array = new string[5];
			array[0] = "{ LogicID:";
			array[1] = ((cfg.LogicCondition.ConditionLogicFirstIpId)(this)).LogicID.ToString();
			array[2] = ",IpID:";
			array[3] = ((cfg.LogicCondition.ConditionLogicFirstIpId)(this)).IpID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
