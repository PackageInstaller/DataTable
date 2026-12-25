using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class DamageAchievementDataParser
{
	private sealed class SixXuanXuDamageAchievementData : IDamageAchievementData
	{
		private readonly SixXuanXuEntryInfo m_entryInfo;

		private readonly List<ConfigDataSixXuanXuDamageRewardInfo> m_rewardConfigs;

		private readonly int m_topRewardIndex;

		private readonly IList<IDamageAchievementItemData> m_itemDataList;

		public string PanelStateName => "Normal";

		public string TopDamageText { get; private set; }

		public bool ShowHistoryTag => false;

		public string TopLevelStateName
		{
			get
			{
				if (m_topRewardIndex < 0 || m_topRewardIndex >= m_rewardConfigs.Count)
				{
					return string.Empty;
				}
				return m_rewardConfigs.get_Item(m_topRewardIndex).DamageEvaluate;
			}
		}

		public bool ShowTopLevelState => m_topRewardIndex >= 0;

		public float ScrollNormalizedPosition
		{
			get
			{
				if (m_topRewardIndex < 0 || m_rewardConfigs.Count <= 1)
				{
					if (m_topRewardIndex < 0)
					{
						return 0f;
					}
					return 1f;
				}
				return 1f - 1f * (float)m_topRewardIndex / (float)(m_rewardConfigs.Count - 1);
			}
		}

		public IList<IDamageAchievementItemData> ItemDataList => m_itemDataList;

		public SixXuanXuDamageAchievementData(int p1)
		{
			m_entryInfo = SixXuanXuUtil.GetEntryInfo(p1);
			m_rewardConfigs = new List<ConfigDataSixXuanXuDamageRewardInfo>();
			m_itemDataList = new List<IDamageAchievementItemData>();
			ConfigDataSixXuanXuEntryInfo configDataSixXuanXuEntryInfo = ConfigDataLoader.Instance.GetConfigDataSixXuanXuEntryInfo(p1);
			Dictionary<int, ConfigDataSixXuanXuDamageRewardInfo> allConfigDataSixXuanXuDamageRewardInfo = ConfigDataLoader.Instance.GetAllConfigDataSixXuanXuDamageRewardInfo();
			if (configDataSixXuanXuEntryInfo != null && configDataSixXuanXuEntryInfo.DamageRewardGroupId > 0 && allConfigDataSixXuanXuDamageRewardInfo != null)
			{
				foreach (KeyValuePair<int, ConfigDataSixXuanXuDamageRewardInfo> item in allConfigDataSixXuanXuDamageRewardInfo)
				{
					ConfigDataSixXuanXuDamageRewardInfo value = item.Value;
					if (value != null && value.GroupId == configDataSixXuanXuEntryInfo.DamageRewardGroupId)
					{
						m_rewardConfigs.Add(value);
					}
				}
			}
			m_rewardConfigs.Sort((ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo3, ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo2) =>
			{
				int num2 = configDataSixXuanXuDamageRewardInfo2.NeedDamage.CompareTo(configDataSixXuanXuDamageRewardInfo3.NeedDamage);
				return (num2 == 0) ? configDataSixXuanXuDamageRewardInfo2.StageIndex.CompareTo(configDataSixXuanXuDamageRewardInfo3.StageIndex) : num2;
			});
			int bossLevelDamage = SixXuanXuUtil.GetBossLevelDamage(p1);
			TopDamageText = RelicBattleMainUtil.GetNumWithUnit(bossLevelDamage);
			m_topRewardIndex = -1;
			for (int num = 0; num < m_rewardConfigs.Count; num++)
			{
				ConfigDataSixXuanXuDamageRewardInfo configDataSixXuanXuDamageRewardInfo = m_rewardConfigs.get_Item(num);
				if (configDataSixXuanXuDamageRewardInfo != null)
				{
					SixXuanXuDamageAchievementItemData sixXuanXuDamageAchievementItemData = new SixXuanXuDamageAchievementItemData(m_entryInfo, configDataSixXuanXuDamageRewardInfo);
					m_itemDataList.Add(sixXuanXuDamageAchievementItemData);
					if (m_topRewardIndex < 0 && sixXuanXuDamageAchievementItemData.IsComplete)
					{
						m_topRewardIndex = num;
					}
				}
			}
		}
	}

	private sealed class SixXuanXuDamageAchievementItemData : IDamageAchievementItemData
	{
		private readonly SixXuanXuEntryInfo m_entryInfo;

		private readonly BagItem m_rewardItem;

		private readonly string m_damageText;

		public string DamageText => m_damageText;

		public string LevelStateName
		{
			get
			{
				if (RewardConfig == null)
				{
					return string.Empty;
				}
				return RewardConfig.DamageEvaluate;
			}
		}

		public BagItem RewardItem => m_rewardItem;

		public bool IsComplete
		{
			get
			{
				if (RewardConfig != null)
				{
					if (m_entryInfo != null && m_entryInfo.ClaimedDamageRewardStageIds != null)
					{
						return m_entryInfo.ClaimedDamageRewardStageIds.Contains(RewardConfig.ID);
					}
					return false;
				}
				return false;
			}
		}

		public bool ShowRewardCount => true;

		public ConfigDataSixXuanXuDamageRewardInfo RewardConfig { get; private set; }

		public SixXuanXuDamageAchievementItemData(SixXuanXuEntryInfo p1, ConfigDataSixXuanXuDamageRewardInfo p2)
		{
			m_entryInfo = p1;
			RewardConfig = p2;
			m_damageText = "0";
			if (RewardConfig != null && RewardConfig.Reward > 0)
			{
				m_damageText = RelicBattleMainUtil.GetNumWithUnit(RewardConfig.NeedDamage);
				CommonLogicUtil.ConvertDropIdToBagItemBase(RewardConfig.Reward, out var p3);
				if (p3 != null && p3.Count > 0)
				{
					m_rewardItem = p3.get_Item(0);
				}
			}
		}
	}

	public static IDamageAchievementData BuildSixXuanXuData(int p1)
	{
		return new SixXuanXuDamageAchievementData(p1);
	}
}
