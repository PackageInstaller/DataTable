namespace cfg.CommonCondition
{
	[Serializable]
	[Name("角色宿舍战斗剧情", 0)]
	public sealed class VtuberOutSiderBattleStory : CultivationConditionBase
	{
		[fsSerializeAs("IpId")]
		[LubanName("IpId")]
		private cfg.ip_character.IPCharacterEnum __IpId;

		[fsSerializeAs("BattleStoryId")]
		[LubanName("BattleStoryId")]
		private int __BattleStoryId;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		public const int __ID__ = -424177286;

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

		public int BattleStoryId
		{
			get
			{
				return __BattleStoryId;
			}
			set
			{
				__BattleStoryId = value;
			}
		}

		public int FinishNum
		{
			get
			{
				return __FinishNum;
			}
			set
			{
				__FinishNum = value;
			}
		}

		public VtuberOutSiderBattleStory(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).BattleStoryId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).IpId = (cfg.ip_character.IPCharacterEnum)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).BattleStoryId = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static VtuberOutSiderBattleStory DeserializeVtuberOutSiderBattleStory(ByteBuf _buf)
		{
			return new VtuberOutSiderBattleStory(_buf);
		}

		public override int GetTypeId()
		{
			return -424177286;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[7];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ IpId:";
			array[1] = ((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).IpId.ToString();
			array[2] = ",BattleStoryId:";
			array[3] = ((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).BattleStoryId.ToString();
			array[4] = ",FinishNum:";
			array[5] = ((cfg.CommonCondition.VtuberOutSiderBattleStory)(this)).FinishNum.ToString();
			array[6] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
