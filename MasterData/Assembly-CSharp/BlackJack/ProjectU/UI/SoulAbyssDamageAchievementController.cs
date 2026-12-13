using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssDamageAchievementController : UIControllerBase
{
	private readonly UIItemList<SoulAbyssDamageAchievementItemController> m_achievementItems = new UIItemList<SoulAbyssDamageAchievementItemController>();

	[AutoBind("./TitleGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_damagePanelState;

	[AutoBind("./TitleGroup/LiShi", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_lishiTag;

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

	public void FillItems(SoulAbyssGroupInfo _1)
	{
		m_achievementItems.ClearItem();
		m_damagePanelState.SetToUIStateExtra((_1.AbyssChangeLevel._0024yLE() == AbysslChallengeType.AbysslChallengeType_Hard) ? "Boss" : "Normal");
		long num = _1.AbyssChangeLevel._0024yfD();
		int num2 = _1.AbyssChangeLevel._0024fmE();
		List<ConfigDataAbysslChallengeDamageInfo> list = _1.AbyssChangeLevel._0024hmE().ToList();
		list.Sort((ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo3, ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo2) => configDataAbysslChallengeDamageInfo2.StageIndex - configDataAbysslChallengeDamageInfo3.StageIndex);
		foreach (ConfigDataAbysslChallengeDamageInfo item in list)
		{
			SoulAbyssDamageAchievementItemController soulAbyssDamageAchievementItemController = m_achievementItems.CreateItem();
			CommonLogicUtil.ConvertDropIdToBagItemBase(item.FirstCompletedDropId, out var _2);
			soulAbyssDamageAchievementItemController.FillItem(_2, item.StageIndex <= num2, item.StageDamage, item.DamageEvaluate);
		}
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(num);
		m_maxDamageNum.SetTextSafely(formatDamageNum);
		m_lishiTag.SetActiveSafely(_1.AbyssChangeLevel._0024bmE() < num);
		if (_1.AbyssChangeLevel._0024fmE() < 0)
		{
			m_maxDamageLevelState.SetActiveSafely(_1: false);
			m_damageScroll.verticalNormalizedPosition = 0f;
		}
		else
		{
			m_maxDamageLevelState.SetActiveSafely(_1: true);
			ConfigDataAbysslChallengeDamageInfo configDataAbysslChallengeDamageInfo = _1.AbyssChangeLevel._0024gmE();
			m_maxDamageLevelState.SetToUIStateExtra(configDataAbysslChallengeDamageInfo.DamageEvaluate);
		}
		m_damageScroll.verticalNormalizedPosition = Mathf.Clamp01(1f * (float)num2 / (float)(list.Count - 1));
	}
}
