namespace cfg.StoryReward
{
	[Serializable]
	[Name("角色状态", 0)]
	public sealed class AddOrRemoveStatus : RewardBase
	{
		[fsSerializeAs("StatusID")]
		[LubanName("StatusID")]
		private int __StatusID;

		[fsSerializeAs("AddOrRemove")]
		[LubanName("AddOrRemove")]
		private bool __AddOrRemove;

		[fsSerializeAs("ShowOrder")]
		[LubanName("ShowOrder")]
		private int __ShowOrder;

		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		public const int __ID__ = 954703600;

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

		public bool AddOrRemove
		{
			get
			{
				return __AddOrRemove;
			}
			set
			{
				__AddOrRemove = value;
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

		public AddOrRemoveStatus(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.StoryReward.AddOrRemoveStatus)(this)).StatusID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.AddOrRemoveStatus)(this)).AddOrRemove = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((cfg.StoryReward.AddOrRemoveStatus)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.AddOrRemoveStatus)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryReward.AddOrRemoveStatus)(this)).StatusID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.AddOrRemoveStatus)(this)).AddOrRemove = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((cfg.StoryReward.AddOrRemoveStatus)(this)).ShowOrder = (((ByteBuf)(_buf)).ReadInt());
			((cfg.StoryReward.AddOrRemoveStatus)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
		}

		public static AddOrRemoveStatus DeserializeAddOrRemoveStatus(ByteBuf _buf)
		{
			return new AddOrRemoveStatus(_buf);
		}

		public override int GetTypeId()
		{
			return 954703600;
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
			string[] array = new string[9];
			array[0] = "{ StatusID:";
			array[1] = ((cfg.StoryReward.AddOrRemoveStatus)(this)).StatusID.ToString();
			array[2] = ",AddOrRemove:";
			array[3] = ((cfg.StoryReward.AddOrRemoveStatus)(this)).AddOrRemove.ToString();
			array[4] = ",ShowOrder:";
			array[5] = ((cfg.StoryReward.AddOrRemoveStatus)(this)).ShowOrder.ToString();
			array[6] = ",IpId:";
			array[7] = ((cfg.StoryReward.AddOrRemoveStatus)(this)).IpId.ToString();
			array[8] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
