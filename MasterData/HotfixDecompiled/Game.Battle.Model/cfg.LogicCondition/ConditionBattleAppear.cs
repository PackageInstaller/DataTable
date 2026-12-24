namespace cfg.LogicCondition
{
	[Serializable]
	[Name("角色战斗上场", 0)]
	public sealed class ConditionBattleAppear : ConditionBase
	{
		[fsSerializeAs("DungeonId")]
		[LubanName("DungeonId")]
		private int __DungeonId;

		[fsSerializeAs("IpID")]
		[LubanName("IpID")]
		private cfg.ip_character.IPCharacterEnum __IpID;

		[fsSerializeAs("Compare")]
		[LubanName("Compare")]
		private int __Compare;

		public const int __ID__ = 1451020631;

		public int DungeonId
		{
			get
			{
				return __DungeonId;
			}
			set
			{
				__DungeonId = value;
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

		public int Compare
		{
			get
			{
				return __Compare;
			}
			set
			{
				__Compare = value;
			}
		}

		public ConditionBattleAppear(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionBattleAppear)(this)).DungeonId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleAppear)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleAppear)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionBattleAppear)(this)).DungeonId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleAppear)(this)).IpID = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.LogicCondition.ConditionBattleAppear)(this)).Compare = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ConditionBattleAppear DeserializeConditionBattleAppear(ByteBuf _buf)
		{
			return new ConditionBattleAppear(_buf);
		}

		public override int GetTypeId()
		{
			return 1451020631;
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
			array[0] = "{ DungeonId:";
			array[1] = ((cfg.LogicCondition.ConditionBattleAppear)(this)).DungeonId.ToString();
			array[2] = ",IpID:";
			array[3] = ((cfg.LogicCondition.ConditionBattleAppear)(this)).IpID.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",Compare:";
			array[5] = ((cfg.LogicCondition.ConditionBattleAppear)(this)).Compare.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
