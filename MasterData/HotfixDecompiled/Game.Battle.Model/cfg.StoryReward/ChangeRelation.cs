namespace cfg.StoryReward
{
	[Serializable]
	[Name("修改好感度", 0)]
	public sealed class ChangeRelation : RewardBase
	{
		[fsSerializeAs("ChangeValue")]
		[LubanName("ChangeValue")]
		private int __ChangeValue;

		[fsSerializeAs("FirstShowOrder")]
		[LubanName("FirstShowOrder")]
		private int __FirstShowOrder;

		[fsSerializeAs("FirstIpId")]
		[LubanName("FirstIpId")]
		private cfg.ip_character.IPCharacterEnum __FirstIpId;

		[fsSerializeAs("SecondShowOrder")]
		[LubanName("SecondShowOrder")]
		private int __SecondShowOrder;

		[fsSerializeAs("SecondIpId")]
		[LubanName("SecondIpId")]
		private cfg.ip_character.IPCharacterEnum __SecondIpId;

		public const int __ID__ = -1528446794;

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

		public int FirstShowOrder
		{
			get
			{
				return __FirstShowOrder;
			}
			set
			{
				__FirstShowOrder = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum FirstIpId
		{
			get
			{
				return __FirstIpId;
			}
			set
			{
				__FirstIpId = value;
			}
		}

		public int SecondShowOrder
		{
			get
			{
				return __SecondShowOrder;
			}
			set
			{
				__SecondShowOrder = value;
			}
		}

		public cfg.ip_character.IPCharacterEnum SecondIpId
		{
			get
			{
				return __SecondIpId;
			}
			set
			{
				__SecondIpId = value;
			}
		}

		public ChangeRelation(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryReward.ChangeRelation)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).FirstShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).FirstIpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).SecondShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).SecondIpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryReward.ChangeRelation)(this)).ChangeValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).FirstShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).FirstIpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).SecondShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.ChangeRelation)(this)).SecondIpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static ChangeRelation DeserializeChangeRelation(ByteBuf _buf)
		{
			return new ChangeRelation(_buf);
		}

		public override int GetTypeId()
		{
			return -1528446794;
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
			string[] array = new string[11];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ ChangeValue:";
			array[1] = ((cfg.StoryReward.ChangeRelation)(this)).ChangeValue.ToString();
			array[2] = ",FirstShowOrder:";
			array[3] = ((cfg.StoryReward.ChangeRelation)(this)).FirstShowOrder.ToString();
			array[4] = ",FirstIpId:";
			array[5] = ((cfg.StoryReward.ChangeRelation)(this)).FirstIpId.ToString();
			array[6] = ",SecondShowOrder:";
			array[7] = ((cfg.StoryReward.ChangeRelation)(this)).SecondShowOrder.ToString();
			array[8] = ",SecondIpId:";
			array[9] = ((cfg.StoryReward.ChangeRelation)(this)).SecondIpId.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
