using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class PeakArenaKORwdUIController : UIControllerBase
{
	public int m_iRound = -1;

	private List<PeakArenaKORewardItem> m_RwdItemList = new List<PeakArenaKORewardItem>(32);

	[AutoBind("./InfoScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PRRwdItemListRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void UpdateContent()
	{
		_ = GameManager.Instance.PlayerContext;
		int num = m_PRRwdItemListRoot.transform.childCount - ConfigDataLoader.Instance.GetAllConfigDataPeakArenaPlayOffRankingRewardInfo().Count;
		if (m_RwdItemList.Count == 0)
		{
			for (int i = 0; i < m_PRRwdItemListRoot.transform.childCount; i++)
			{
				GameObject gameObject = m_PRRwdItemListRoot.transform.GetChild(i).gameObject;
				if (i < num)
				{
					gameObject.transform.SetActiveSafely(_1: false);
				}
				else
				{
					m_RwdItemList.Add(GameObjectUtility.AddControllerToGameObject<PeakArenaKORewardItem>(gameObject));
				}
			}
			List<KeyValuePair<int, ConfigDataPeakArenaPlayOffRankingRewardInfo>> list = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaPlayOffRankingRewardInfo().ToList();
			list.Sort((KeyValuePair<int, ConfigDataPeakArenaPlayOffRankingRewardInfo> keyValuePair, KeyValuePair<int, ConfigDataPeakArenaPlayOffRankingRewardInfo> keyValuePair2) => -(keyValuePair.Key - keyValuePair2.Key));
			int num2 = 0;
			foreach (KeyValuePair<int, ConfigDataPeakArenaPlayOffRankingRewardInfo> item in list)
			{
				if (num2 >= m_RwdItemList.Count)
				{
					break;
				}
				m_RwdItemList.get_Item(num2++).Create(item.Value);
			}
		}
		for (int num3 = 0; num3 < m_PRRwdItemListRoot.transform.childCount; num3++)
		{
			GameObject gameObject2 = m_PRRwdItemListRoot.transform.GetChild(num3).gameObject;
			if (num3 < num)
			{
				gameObject2.transform.SetActiveSafely(_1: false);
			}
		}
		for (int num4 = 0; num4 < m_RwdItemList.Count; num4++)
		{
			UpdateItemState(m_RwdItemList.get_Item(num4));
		}
	}

	public void ClearItem()
	{
		for (int i = 0; i < m_RwdItemList.Count; i++)
		{
			m_RwdItemList.get_Item(i).ClearItem();
		}
	}

	public void UpdateItemState(PeakArenaKORewardItem _1)
	{
		_1.gameObject.SetActiveSafely(_1: true);
		if (_1.m_cfg != null)
		{
			_1.CreateItem();
			(GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024AFD();
			_1.SetNormal(PeakArenaUtils.GetKORank(m_iRound) == _1.m_cfg.Rank);
		}
	}

	public void OnClose()
	{
	}
}
