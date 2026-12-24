namespace cfg.StoryVariable
{
	[Serializable]
	[Name("", 0)]
	public sealed class StoryVarCmd : BeanBase
	{
		[fsSerializeAs("StoryRewardInfo")]
		[LubanName("StoryRewardInfo")]
		private cfg.StoryReward.RewardBase __StoryRewardInfo;

		[fsSerializeAs("ShowTips")]
		[LubanName("ShowTips")]
		private bool __ShowTips;

		[fsSerializeAs("TipsTextID")]
		[LubanName("TipsTextID")]
		private int __TipsTextID;

		public const int __ID__ = 808979915;

		public cfg.StoryReward.RewardBase StoryRewardInfo
		{
			get
			{
				return __StoryRewardInfo;
			}
			set
			{
				__StoryRewardInfo = value;
			}
		}

		public bool ShowTips
		{
			get
			{
				return __ShowTips;
			}
			set
			{
				__ShowTips = value;
			}
		}

		public int TipsTextID
		{
			get
			{
				return __TipsTextID;
			}
			set
			{
				__TipsTextID = value;
			}
		}

		public StoryVarCmd(ByteBuf _buf)
		{
			((cfg.StoryVariable.StoryVarCmd)(this)).StoryRewardInfo = (cfg.StoryReward.RewardBase)(cfg.StoryReward.RewardBase.DeserializeRewardBase((ByteBuf)(_buf)));
			((cfg.StoryVariable.StoryVarCmd)(this)).ShowTips = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((cfg.StoryVariable.StoryVarCmd)(this)).TipsTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			((cfg.StoryVariable.StoryVarCmd)(this)).StoryRewardInfo = (cfg.StoryReward.RewardBase)(cfg.StoryReward.RewardBase.DeserializeRewardBase((ByteBuf)(_buf)));
			((cfg.StoryVariable.StoryVarCmd)(this)).ShowTips = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
			((cfg.StoryVariable.StoryVarCmd)(this)).TipsTextID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StoryVarCmd DeserializeStoryVarCmd(ByteBuf _buf)
		{
			return new StoryVarCmd(_buf);
		}

		public override int GetTypeId()
		{
			return 808979915;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
			int num = 2;
			cfg.StoryReward.RewardBase rewardBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((cfg.StoryReward.RewardBase)(rewardBase)).Resolve((Dictionary<string, object>)(_tables));
					return;
				}
				cfg.StoryReward.RewardBase rewardBase2 = ((cfg.StoryVariable.StoryVarCmd)(this)).StoryRewardInfo;
				if (rewardBase2 == null)
				{
					rewardBase = rewardBase2;
					num = 0;
				}
				else
				{
					rewardBase = rewardBase2;
					num = 1;
				}
			}
		}

		public void TranslateText(Func<string, string, string> translator)
		{
			int num = 2;
			cfg.StoryReward.RewardBase rewardBase = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((cfg.StoryReward.RewardBase)(rewardBase)).TranslateText((Func<string, string, string>)(translator));
					return;
				}
				cfg.StoryReward.RewardBase rewardBase2 = ((cfg.StoryVariable.StoryVarCmd)(this)).StoryRewardInfo;
				if (rewardBase2 == null)
				{
					rewardBase = rewardBase2;
					num = 0;
				}
				else
				{
					rewardBase = rewardBase2;
					num = 1;
				}
			}
		}

		public override string ToString()
		{
			int num = 3;
			string[] array5 = default;
			string[] array7 = default;
			int num4 = default;
			cfg.StoryReward.RewardBase rewardBase = default;
			string[] array2 = default;
			string[] array3 = default;
			int num2 = default;
			object obj = default;
			while (true)
			{
				string[] array4;
				string[] array6;
				int num3;
				object obj2;
				switch (num)
				{
				case 0:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = rewardBase.ToString();
					goto IL_00a4;
				case 1:
					array4 = array5;
					array6 = array7;
					num3 = num4;
					obj2 = null;
					goto IL_00a4;
				case 2:
					{
						string[] array = array2;
						array3[num2] = (string)obj;
						array[2] = ",ShowTips:";
						array[3] = ((cfg.StoryVariable.StoryVarCmd)(this)).ShowTips.ToString();
						array[4] = ",TipsTextID:";
						array[5] = ((cfg.StoryVariable.StoryVarCmd)(this)).TipsTextID.ToString();
						array[6] = ",}";
						return string.Concat(array);
					}
					IL_00a4:
					obj = obj2;
					num2 = num3;
					array3 = array6;
					array2 = array4;
					num = 2;
					continue;
				}
				string[] array8 = new string[7];
				array8[0] = "{ StoryRewardInfo:";
				int num5 = ExprUtility.Xor((-2097817526), (-2097817525));
				cfg.StoryReward.RewardBase rewardBase2 = ((cfg.StoryVariable.StoryVarCmd)(this)).StoryRewardInfo;
				if (rewardBase2 == null)
				{
					rewardBase = rewardBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 1;
				}
				else
				{
					rewardBase = rewardBase2;
					num4 = num5;
					array7 = array8;
					array5 = array8;
					num = 0;
				}
			}
		}

		public string DisplayName()
		{
			return ToString();
		}
	}
}
