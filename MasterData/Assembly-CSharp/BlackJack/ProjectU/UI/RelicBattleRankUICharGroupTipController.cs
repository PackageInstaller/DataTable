using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankUICharGroupTipController : UIControllerBase
{
	private GameObjectPool<RelicBattleRankHeroIconUIController> m_heroPool = new GameObjectPool<RelicBattleRankHeroIconUIController>();

	[AutoBind("./LayOutGroup/ShangHaiShuText", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_damageTxt;

	[AutoBind("./HeroItemPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_charObj;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroPool.Setup(m_charObj, gameObject);
		m_charObj.SetActiveSafely(p2: false);
	}

	public void UpdatePanel(RelicBattleLevelRecordInfo p1, int p2, int p3)
	{
		if (p1 != null)
		{
			m_damageTxt.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(p3, p2: true));
			int p4 = 0;
			ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(p2);
			for (int i = 0; i < 5; i++)
			{
				RelicBattleRankHeroIconUIController relicBattleRankHeroIconUIController = m_heroPool.Refresh(p4++, out var _);
				CharSimpleInfo charSimpleInfo = ((i < p1.CharInfos.Count) ? p1.CharInfos.get_Item(i) : null);
				bool p6 = charSimpleInfo != null && configDataRelicBattleEntryInfo.AllYongCharIds.Contains(charSimpleInfo.CharId);
				bool p7 = charSimpleInfo != null && p1.RelicCharId == charSimpleInfo.CharId;
				relicBattleRankHeroIconUIController.UpdateItem(charSimpleInfo, p6, p7);
			}
			m_heroPool.DeactiveFrom(p4);
		}
	}
}
