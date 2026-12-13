using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankListItemController : RankingListItemController
{
	private List<ItemInfo> m_tempList = new List<ItemInfo>();

	[AutoBind("./Item/TextNewGroup/Text", AutoBindAttribute.InitState.NotInit, true)]
	public Text m_serverName;

	[AutoBind("./Item/YuLan", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_yulanTrans;

	[AutoBind("./Item/YuLan/ItemGroup", AutoBindAttribute.InitState.NotInit, true)]
	public Transform m_yulanItemsGroup;

	protected override void ShowPlayerInfoImp(UserSummary _1, RankingListType _1, int _1, string _1)
	{
		base.ShowPlayerInfoImp(_1, _1, _1, _1);
		m_serverName.SetTextSafely(FriendUtils.GetServerNameByUserId(_1.UserId));
		m_yulanTrans.SetActiveSafely(_1: false);
	}

	public override void ShowSelfInfo(RankingListType _1, RankingListInfo _1)
	{
		base.ShowSelfInfo(_1, _1);
		m_yulanTrans.SetActiveSafely(_1: false);
	}

	public void UpdateItem(ConfigDataGDTribulationSeasonRankRewardInfo _1)
	{
		m_yulanTrans.SetActiveSafely(_1 != null);
		if (_1 != null)
		{
			UpdateRewardItems(_1.RewardMailTemplateId);
		}
	}

	private void UpdateRewardItems(int _1)
	{
		m_tempList.Clear();
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(_1);
		if (configDataMailInfo != null && configDataMailInfo.Attachments != null && configDataMailInfo.Attachments.Count > 0)
		{
			m_tempList.AddRange(configDataMailInfo.Attachments);
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_yulanItemsGroup.gameObject, m_tempList.Count);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			if (m_yulanItemsGroup.childCount <= i)
			{
				CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_yulanItemsGroup));
				commonItemIconUIController.Init();
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			m_yulanItemsGroup.GetChild(i).GetComponentInChildren<CommonItemIconUIController>().SetItemInfo(m_tempList.get_Item(i));
		}
	}
}
