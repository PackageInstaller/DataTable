using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BotGameDamageAchievementController : UIControllerBase
{
	private readonly UIItemList<SoulAbyssDamageAchievementItemController> m_achievementItems = new UIItemList<SoulAbyssDamageAchievementItemController>();

	private readonly Dictionary<int, string> m_rarityStateDict = new Dictionary<int, string>
	{
		{ 1, "N" },
		{ 2, "R" },
		{ 3, "SR" },
		{ 4, "SSR" },
		{ 5, "SSSR" }
	};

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

	public void FillItems(List<BotBattleRewardInfo> p1, long p2 = 0L)
	{
		m_damagePanelState.SetToUIStateExtra("Boss", p2: true);
		m_achievementItems.ClearItem();
		List<BotBattleRewardInfo> list = p1.OrderByDescending((BotBattleRewardInfo botBattleRewardInfo) => botBattleRewardInfo.Score).ToList();
		int num = list.FindIndex((BotBattleRewardInfo botBattleRewardInfo) => p2 >= botBattleRewardInfo.Score);
		foreach (BotBattleRewardInfo item in list)
		{
			SoulAbyssDamageAchievementItemController soulAbyssDamageAchievementItemController = m_achievementItems.CreateItem();
			CommonLogicUtil.ConvertDropIdToBagItemBase(item.DropId, out var p3);
			soulAbyssDamageAchievementItemController.FillItem(p3, item.Score <= p2, item.Score, m_rarityStateDict.get_Item((int)item.Rarity), p5: true);
		}
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(p2);
		m_maxDamageNum.SetTextSafely(formatDamageNum);
		if (num < 0)
		{
			m_maxDamageLevelState.SetActiveSafely(p2: false);
			m_damageScroll.verticalNormalizedPosition = 0f;
			return;
		}
		m_maxDamageLevelState.SetActiveSafely(p2: true);
		m_rarityStateDict.TryGetValue((int)list.get_Item(num).Rarity, out var value);
		m_maxDamageLevelState.SetToUIStateExtra(value);
		m_damageScroll.verticalNormalizedPosition = 1f - 1f * (float)num / (float)(list.Count - 1);
	}
}
