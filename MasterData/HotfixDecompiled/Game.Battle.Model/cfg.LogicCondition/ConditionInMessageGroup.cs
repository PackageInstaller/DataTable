namespace cfg.LogicCondition
{
	[Serializable]
	[Name("是否在群聊中", 0)]
	public sealed class ConditionInMessageGroup : ConditionBase
	{
		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		[fsSerializeAs("GroupId")]
		[LubanName("GroupId")]
		private int __GroupId;

		[fsSerializeAs("MustIn")]
		[LubanName("MustIn")]
		private bool __MustIn;

		public const int __ID__ = -466066713;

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

		public int GroupId
		{
			get
			{
				return __GroupId;
			}
			set
			{
				__GroupId = value;
			}
		}

		public bool MustIn
		{
			get
			{
				return __MustIn;
			}
			set
			{
				__MustIn = value;
			}
		}

		public ConditionInMessageGroup(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).GroupId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).MustIn = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).GroupId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionInMessageGroup)(this)).MustIn = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static ConditionInMessageGroup DeserializeConditionInMessageGroup(ByteBuf _buf)
		{
			return new ConditionInMessageGroup(_buf);
		}

		public override int GetTypeId()
		{
			return -466066713;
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
			array[1] = ((cfg.LogicCondition.ConditionInMessageGroup)(this)).IpID.ToString();
			array[2] = ",ShowOrder:";
			array[3] = ((cfg.LogicCondition.ConditionInMessageGroup)(this)).ShowOrder.ToString();
			array[4] = ",GroupId:";
			array[5] = ((cfg.LogicCondition.ConditionInMessageGroup)(this)).GroupId.ToString();
			array[6] = ",MustIn:";
			array[7] = ((cfg.LogicCondition.ConditionInMessageGroup)(this)).MustIn.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
