using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Sirenix.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouHangUpRewardPreviewItemUIController : UIControllerBase
{
	private List<CommonItemIconUIController> m_rewardItemList = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollItemBaseUIController m_scrollItemCtrl;

	[AutoBind("./LevelDummy/LevelItemGroup/QuantityBg", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_titleStateCtrl;

	[AutoBind("./LevelDummy/LevelItemGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNameText;

	[AutoBind("./LevelDummy/LevelItemGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelNumText;

	[AutoBind("./RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemRoot.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		foreach (GameObject child2 in m_itemRoot.GetChildren())
		{
			Transform child = child2.transform.GetChild(0);
			GameObjectInstanteUtil.Instantiate(gameObject, child);
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	public void Init()
	{
		m_scrollItemCtrl.Init(this, p2: false);
		m_rewardItemList.Clear();
		foreach (GameObject child in m_itemRoot.GetChildren())
		{
			CommonItemIconUIController componentInChildren = child.GetComponentInChildren<CommonItemIconUIController>();
			if (componentInChildren != null)
			{
				componentInChildren.RegisterDefaultItemClick();
				m_rewardItemList.Add(componentInChildren);
			}
		}
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> p1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, p1);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(int p1, int p2)
	{
		ConfigDataSBSectHuanShouResourcePointRewardInfo configDataSBSectHuanShouResourcePointRewardInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointRewardInfo(p2);
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(p1);
		if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap.ContainsKey(configDataSBSectHuanShouResourcePointRewardInfo.SectLevel))
		{
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = sBSectReputationSeasonInfo.ReputationLevelInfoMap.get_Item(configDataSBSectHuanShouResourcePointRewardInfo.SectLevel);
			m_titleStateCtrl.SetToUIStateExtra(configDataSBSectReputationInfo.Quality.IsNullOrWhitespace() ? "N" : configDataSBSectReputationInfo.Quality);
			m_levelNumText.text = ConfigDataUtils._0024Shb(configDataSBSectReputationInfo.LevelNameStrKey);
			m_levelNameText.text = ConfigDataUtils._0024Shb(configDataSBSectReputationInfo.NameStrKey);
		}
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataSBSectHuanShouResourcePointRewardInfo.OnceProduction, list);
		list.Sort((ItemInfo itemInfo, ItemInfo itemInfo2) => -(itemInfo.Count * itemInfo2.Count));
		for (int num = 0; num < m_rewardItemList.Count; num++)
		{
			if (num < list.Count)
			{
				GetRootTrans(m_rewardItemList.get_Item(num).gameObject).SetActiveSafely(p2: true);
				m_rewardItemList.get_Item(num).SetItemInfo(list.get_Item(num), p2: false);
				Text countText = GetCountText(m_rewardItemList.get_Item(num).gameObject);
				if (countText != null)
				{
					if (list.get_Item(num).Count > 0)
					{
						countText.SetActiveSafely(p2: true);
						countText.text = list.get_Item(num).Count.ToString();
					}
					else
					{
						countText.SetActiveSafely(p2: false);
					}
				}
			}
			else
			{
				GetRootTrans(m_rewardItemList.get_Item(num).gameObject).SetActiveSafely(p2: false);
			}
		}
	}

	private GameObject GetRootTrans(GameObject p1)
	{
		return p1.transform.parent.parent.gameObject;
	}

	private Text GetCountText(GameObject p1)
	{
		if (p1 == null)
		{
			return null;
		}
		return p1.transform.parent.parent.Find("Text").GetComponent<Text>();
	}
}
