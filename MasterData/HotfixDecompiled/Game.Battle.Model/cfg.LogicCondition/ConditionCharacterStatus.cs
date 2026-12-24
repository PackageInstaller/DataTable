namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色是否具备指定状态", 0)]
	public sealed class ConditionCharacterStatus : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		[fsSerializeAs("StatusID")]
		[LubanName("StatusID")]
		private int __StatusID;

		public const int __ID__ = 2074469201;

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

		public int ShowOrder
		{
			get
			{
				return __ShowOrder;
			}
			set
			{
				__ShowOrder = value;
			}
		}

		public int StatusID
		{
			get
			{
				return __StatusID;
			}
			set
			{
				__StatusID = value;
			}
		}

		public ConditionCharacterStatus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterStatus)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterStatus)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterStatus)(this)).StatusID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterStatus)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterStatus)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterStatus)(this)).StatusID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterStatus DeserializeConditionCharacterStatus(ByteBuf _buf)
		{
			return new ConditionCharacterStatus(_buf);
		}

		public override int GetTypeId()
		{
			return 2074469201;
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
			array[0] = "{ IpID:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterStatus)(this)).IpID.ToString();
			array[2] = ",ShowOrder:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterStatus)(this)).ShowOrder.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",StatusID:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterStatus)(this)).StatusID.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
