using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuSweepItemInfoLinBao : JianghuSweepItemInfo
{
	private int m_id;

	private int m_itemCount;

	public override int Energy => ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLinBaoMatCollectInfo(m_id)?.SweepEnergyCost ?? 0;

	public new virtual CliqueChallengeCliqueType CliqueType => CliqueChallengeCliqueType.CliqueChallengeCliqueType_Unknow;

	public JianghuSweepItemInfoLinBao(int _1)
	{
		m_id = _1;
		ConfigDataCliqueChallengeLinBaoMatCollectInfo configDataCliqueChallengeLinBaoMatCollectInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLinBaoMatCollectInfo(m_id);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataCliqueChallengeLinBaoMatCollectInfo.MatDropId, list);
		ItemId = ((list != null && list.Count > 0) ? list.get_Item(0).ItemId : 0);
		SweepGroupIndex = 0;
		m_itemCount = ((list != null && list.Count > 0) ? list.get_Item(0).Count : 0);
	}

	public override int GetCurStoryLevelItemCount()
	{
		return m_itemCount;
	}
}
