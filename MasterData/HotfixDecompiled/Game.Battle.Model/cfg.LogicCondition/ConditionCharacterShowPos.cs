namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色是否在指定站位", 0)]
	public sealed class ConditionCharacterShowPos : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		public const int __ID__ = -446530920;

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

		public ConditionCharacterShowPos(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterShowPos)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterShowPos)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterShowPos)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterShowPos)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterShowPos DeserializeConditionCharacterShowPos(ByteBuf _buf)
		{
			return new ConditionCharacterShowPos(_buf);
		}

		public override int GetTypeId()
		{
			return -446530920;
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
			array[0] = "{ IpID:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterShowPos)(this)).IpID.ToString();
			array[2] = ",ShowOrder:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterShowPos)(this)).ShowOrder.ToString();
			array[4] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
