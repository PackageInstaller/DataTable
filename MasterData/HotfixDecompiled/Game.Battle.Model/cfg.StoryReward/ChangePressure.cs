namespace cfg.StoryReward
{
	[Serializable]
	[Name("修改压力值", 0)]
	public sealed class ChangePressure : RewardBase
	{
		[fsSerializeAs("ChangeValue")]
		[LubanName("ChangeValue")]
		private int __ChangeValue;

		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = 2044714239;

		public int ChangeValue
		{
			get
			{
				return __ChangeValue;
			}
			set
			{
				__ChangeValue = value;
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

		public ChangePressure(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryReward.ChangePressure)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangePressure)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangePressure)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryReward.ChangePressure)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangePressure)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangePressure)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ChangePressure DeserializeChangePressure(ByteBuf _buf)
		{
			return new ChangePressure(_buf);
		}

		public override int GetTypeId()
		{
			return 2044714239;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.StoryReward.RewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.StoryReward.RewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "{ ChangeValue:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.StoryReward.ChangePressure)(this)).ChangeValue.ToString();
			array[2] = ",ShowOrder:";
			array[3] = ((cfg.StoryReward.ChangePressure)(this)).ShowOrder.ToString();
			array[4] = ",IpId:";
			array[5] = ((cfg.StoryReward.ChangePressure)(this)).IpId.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
