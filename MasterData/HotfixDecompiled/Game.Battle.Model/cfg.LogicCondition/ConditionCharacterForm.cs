namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色是否在队伍中及其状态", 0)]
	public sealed class ConditionCharacterForm : ConditionBase
	{
		[fsSerializeAs("ShowPos")]
		[LubanName("ShowPos")]
		private cfg.bubbleDialogue.Position __ShowPos;

		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("State")]
		[LubanName("State")]
		private int __State;

		public const int __ID__ = -261919773;

		public cfg.bubbleDialogue.Position ShowPos
		{
			get
			{
				return __ShowPos;
			}
			set
			{
				__ShowPos = value;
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

		public int State
		{
			get
			{
				return __State;
			}
			set
			{
				__State = value;
			}
		}

		public ConditionCharacterForm(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionCharacterForm)(this)).ShowPos = (cfg.bubbleDialogue.Position)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterForm)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterForm)(this)).State = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionCharacterForm)(this)).ShowPos = (cfg.bubbleDialogue.Position)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterForm)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionCharacterForm)(this)).State = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionCharacterForm DeserializeConditionCharacterForm(ByteBuf _buf)
		{
			return new ConditionCharacterForm(_buf);
		}

		public override int GetTypeId()
		{
			return -261919773;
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
			array[0] = "{ ShowPos:";
			array[1] = ((cfg.LogicCondition.ConditionCharacterForm)(this)).ShowPos.ToString();
			array[2] = ",IpID:";
			array[3] = ((cfg.LogicCondition.ConditionCharacterForm)(this)).IpID.ToString();
			array[4] = ",State:";
			array[5] = ((cfg.LogicCondition.ConditionCharacterForm)(this)).State.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
