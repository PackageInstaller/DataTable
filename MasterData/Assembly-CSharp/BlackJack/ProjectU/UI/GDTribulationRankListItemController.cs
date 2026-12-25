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

	protected override void ShowPlayerInfoImp(UserSummary p1, RankingListType p2, int p3, string p4)
	{
		base.ShowPlayerInfoImp(p1, p2, p3, p4);
		m_serverName.SetTextSafely(FriendUtils.GetServerNameByUserId(p1.UserId));
		m_yulanTrans.SetActiveSafely(p2: false);
	}

	public override void ShowSelfInfo(RankingListType p1, RankingListInfo p2)
	{
		base.ShowSelfInfo(p1, p2);
		m_yulanTrans.SetActiveSafely(p2: false);
	}

	public void UpdateItem(ConfigDataGDTribulationSeasonRankRewardInfo p1)
	{
		m_yulanTrans.SetActiveSafely(p1 != null);
		if (p1 != null)
		{
			UpdateRewardItems(p1.RewardMailTemplateId);
		}
	}

	private void UpdateRewardItems(int p1)
	{
		m_tempList.Clear();
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(p1);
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
