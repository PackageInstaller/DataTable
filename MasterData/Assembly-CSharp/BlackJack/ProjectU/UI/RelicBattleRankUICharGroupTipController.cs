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
		m_charObj.SetActiveSafely(_1: false);
	}

	public void UpdatePanel(RelicBattleLevelRecordInfo _1, int _1, int _1)
	{
		if (_1 != null)
		{
			m_damageTxt.SetTextSafely(RelicBattleMainUtil.GetNumWithUnit(_1, _1: true));
			int num = 0;
			ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(_1);
			for (int i = 0; i < 5; i++)
			{
				RelicBattleRankHeroIconUIController relicBattleRankHeroIconUIController = m_heroPool.Refresh(num++, out var _);
				CharSimpleInfo charSimpleInfo = ((i < _1.CharInfos.Count) ? _1.CharInfos.get_Item(i) : null);
				bool flag = charSimpleInfo != null && configDataRelicBattleEntryInfo.AllYongCharIds.Contains(charSimpleInfo.CharId);
				bool flag2 = charSimpleInfo != null && _1.RelicCharId == charSimpleInfo.CharId;
				relicBattleRankHeroIconUIController.UpdateItem(charSimpleInfo, flag, flag2);
			}
			m_heroPool.DeactiveFrom(num);
		}
	}
}
