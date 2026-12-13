using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SBSectRankRewardItemUIController : UIControllerBase
{
	private List<ItemInfo> m_tempList = new List<ItemInfo>();

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_styleCtrl;

	[AutoBind("./NumState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numCtrl;

	[AutoBind("./NumState/Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./NumState/Force/ForceNum", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceTxt;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemParent;

	public void UpdateView(ConfigDataSelfBuildSectSeasonRankRewardInfo _1, int _1)
	{
		m_styleCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "White" : "Empty");
		string text = "Num";
		if (_1.RankRange.Count == 1)
		{
			if (_1.RankRange.get_Item(0) == 1)
			{
				text = "one";
			}
			if (_1.RankRange.get_Item(0) == 2)
			{
				text = "two";
			}
			if (_1.RankRange.get_Item(0) == 3)
			{
				text = "three";
			}
		}
		if (text == "Num")
		{
			string empty = string.Empty;
			empty = ((_1.RankRange.Count <= 1 || _1.RankRange.Contains(-1)) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_NotInRank) : (_1.RankRange.get_Item(0) + "-" + _1.RankRange.get_Item(1)));
			m_numTxt.text = empty;
		}
		m_numCtrl.SetToUIStateExtra(text);
		UpdateRewardItems(_1.RewardMailTemplateId);
	}

	public void UpdateView(ConfigDataSelfBuildSectWeekRankRewardInfo _1, int _1)
	{
		m_styleCtrl.SetToUIStateExtra((_1 % 2 == 0) ? "White" : "Empty");
		m_numCtrl.SetToUIStateExtra("ForceNum");
		m_forceTxt.text = _1.ForceShow;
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
