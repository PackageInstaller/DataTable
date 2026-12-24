namespace cfg.CommonCondition
{
	[Serializable]
	[Name("战斗角色是否上场", 0)]
	public sealed class BattleCharacterAppear : CultivationStatusConditionBase
	{
		[fsSerializeAs("DungeonID")]
		[LubanName("DungeonID")]
		private int __DungeonID;

		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("Appear")]
		[LubanName("Appear")]
		private int __Appear;

		public const int __ID__ = 1560617480;

		public int DungeonID
		{
			get
			{
				return __DungeonID;
			}
			set
			{
				__DungeonID = value;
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

		public int Appear
		{
			get
			{
				return __Appear;
			}
			set
			{
				__Appear = value;
			}
		}

		public BattleCharacterAppear(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.BattleCharacterAppear)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleCharacterAppear)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleCharacterAppear)(this)).Appear = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.BattleCharacterAppear)(this)).DungeonID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleCharacterAppear)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.BattleCharacterAppear)(this)).Appear = (((ByteBuf)(_buf)).ReadInt());
		}

		public static BattleCharacterAppear DeserializeBattleCharacterAppear(ByteBuf _buf)
		{
			return new BattleCharacterAppear(_buf);
		}

		public override int GetTypeId()
		{
			return 1560617480;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ DungeonID:";
			array[1] = ((cfg.CommonCondition.BattleCharacterAppear)(this)).DungeonID.ToString();
			array[2] = ",IpId:";
			array[3] = ((cfg.CommonCondition.BattleCharacterAppear)(this)).IpId.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Appear:";
			array[5] = ((cfg.CommonCondition.BattleCharacterAppear)(this)).Appear.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
