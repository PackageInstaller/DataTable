using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssNewHardDamageAchievementController : UIControllerBase
{
	private readonly UIItemList<SoulAbyssDamageAchievementItemController> m_achievementItems = new UIItemList<SoulAbyssDamageAchievementItemController>();

	[AutoBind("./TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_damagePanelState;

	[AutoBind("./TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_maxDamageNum;

	[AutoBind("./TitleGroup/LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_maxDamageLevelState;

	[AutoBind("./ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_damageScroll;

	[AutoBind("./ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemPool;

	[AutoBind("./ScrollView/Viewport/Content/ItemGroup1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemProto;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_achievementItems.Create(m_itemPool, m_itemPool.transform, m_itemProto, 5);
	}

	public void FillItems(AbyssChallengeRoundInfo p1)
	{
		m_achievementItems.ClearItem();
		m_damagePanelState.SetToUIStateExtra("Normal");
		long p2 = p1.SecondTopDamage;
		ConfigDataAbysslChallengeDamageInfo curTopStageConfig = GetCurTopStageConfig(p2);
		int num = curTopStageConfig?.StageIndex ?? (-1);
		List<ConfigDataAbysslChallengeDamageInfo> list = new List<ConfigDataAbysslChallengeDamageInfo>();
		list.AddRange(ConfigDataAbysslChallengeExtInfo.Default.DamageGroupInfo);
		list.Sort((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2, ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo) => configDataAbysslChallengeDamageInfo.StageIndex - configDataAbysslChallengeDamageInfo2.StageIndex);
		foreach (ConfigDataAbysslChallengeDamageInfo item in list)
		{
			SoulAbyssDamageAchievementItemController soulAbyssDamageAchievementItemController = m_achievementItems.CreateItem();
			CommonLogicUtil.ConvertDropIdToBagItemBase(item.FirstCompletedDropId, out var p3);
			soulAbyssDamageAchievementItemController.FillItem(p3, item.StageIndex <= num, item.StageDamage, item.DamageEvaluate);
		}
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(p2);
		m_maxDamageNum.SetTextSafely(formatDamageNum);
		if (curTopStageConfig == null)
		{
			m_maxDamageLevelState.SetActiveSafely(p2: false);
			m_damageScroll.verticalNormalizedPosition = 0f;
		}
		else
		{
			m_maxDamageLevelState.SetActiveSafely(p2: true);
			m_maxDamageLevelState.SetToUIStateExtra(curTopStageConfig.DamageEvaluate);
		}
		m_damageScroll.verticalNormalizedPosition = 1f * (float)num / (float)(list.Count - 1);
	}

	private ConfigDataAbysslChallengeDamageInfo GetCurTopStageConfig(long p1)
	{
		ConfigDataAbysslChallengeDamageInfo result = null;
		List<ConfigDataAbysslChallengeDamageInfo> list = new List<ConfigDataAbysslChallengeDamageInfo>();
		list.AddRange(ConfigDataAbysslChallengeExtInfo.Default.DamageGroupInfo);
		list.Sort((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo, ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2) => configDataAbysslChallengeDamageInfo.StageIndex - configDataAbysslChallengeDamageInfo2.StageIndex);
		foreach (ConfigDataAbysslChallengeDamageInfo item in list)
		{
			if (item.StageDamage <= p1)
			{
				result = item;
			}
		}
		return result;
	}
}
