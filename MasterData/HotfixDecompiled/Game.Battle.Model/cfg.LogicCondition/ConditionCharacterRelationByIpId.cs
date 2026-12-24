namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色关系值按IpId", 0)]
	public sealed class ConditionCharacterRelationByIpId : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("TargetIpID")]
		[LubanName("TargetIpID")]
		private cfg.ip_character.IPCharacterEnum __TargetIpID;

		[fsSerializeAs("MinRelation")]
		[LubanName("MinRelation")]
		private int __MinRelation;

		[fsSerializeAs("MaxRelation")]
		[LubanName("MaxRelation")]
		private int __MaxRelation;

		public const int __ID__ = -1998740716;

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

		public cfg.ip_character.IPCharacterEnum TargetIpID
		{
			get
			{
				return __TargetIpID;
			}
			set
			{
				__TargetIpID = value;
			}
		}

		public int MinRelation
		{
			get
			{
				return __MinRelation;
			}
			set
			{
				__MinRelation = value;
			}
		}

		public int MaxRelation
		{
			get
			{
				return __MaxRelation;
			}
			set
			{
				__MaxRelation = value;
			}
		}

		public ConditionCharacterRelationByIpId(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).TargetIpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).MinRelation = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).MaxRelation = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).TargetIpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).MinRelation = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).MaxRelation = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterRelationByIpId DeserializeConditionCharacterRelationByIpId(ByteBuf _buf)
		{
			return new ConditionCharacterRelationByIpId(_buf);
		}

		public override int GetTypeId()
		{
			return -1998740716;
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
			string[] array = new string[9];
			array[0] = "{ IpID:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).IpID.ToString();
			array[2] = ",TargetIpID:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).TargetIpID.ToString();
			array[4] = ",MinRelation:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).MinRelation.ToString();
			array[6] = ",MaxRelation:";
			array[7] = ((cfg.LogicCondition.ConditionCharacterRelationByIpId)(this)).MaxRelation.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
