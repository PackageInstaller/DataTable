using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationRankRewardItemController : ScrollItemBaseUIController
{
	private List<ItemInfo> m_tempList = new List<ItemInfo>();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_styleCtrl;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numCtrl;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	public void UpdateItem(ConfigDataGDTribulationSeasonRankRewardInfo _1)
	{
		int itemIndex = ItemIndex;
		m_styleCtrl.SetToUIStateExtra((itemIndex % 2 == 0) ? "White" : "Empty");
		string text = "Common";
		if (text == "Common")
		{
			string empty = string.Empty;
			empty = ((_1.RankRange.Count <= 1 || _1.RankRange.Contains(-1)) ? ConfigDataUtils._0024nGb(StringTableId.StringTableId_NotInRank) : (_1.RankRange.get_Item(0) + "-" + _1.RankRange.get_Item(1)));
			m_numTxt.text = empty;
		}
		m_numCtrl.SetToUIStateExtra(text);
		UpdateRewardItems(_1.RewardMailTemplateId);
	}

	private void UpdateRewardItems(int _1)
	{
		m_tempList.Clear();
		ConfigDataMailInfo configDataMailInfo = ConfigDataLoader.Instance.GetConfigDataMailInfo(_1);
		if (configDataMailInfo != null && configDataMailInfo.Attachments != null && configDataMailInfo.Attachments.Count > 0)
		{
			m_tempList.AddRange(configDataMailInfo.Attachments);
		}
		GameObjectUtility.SetGameObjectChildrenActiveCount(m_itemParent.gameObject, m_tempList.Count);
		for (int i = 0; i < m_tempList.Count; i++)
		{
			if (m_itemParent.childCount <= i)
			{
				CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemParent));
				commonItemIconUIController.Init();
				commonItemIconUIController.RegisterDefaultItemClick();
			}
			m_itemParent.GetChild(i).GetComponentInChildren<CommonItemIconUIController>().SetItemInfo(m_tempList.get_Item(i));
		}
	}
}
