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
		m_scrollItemCtrl.Init(this, _1: false);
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

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemBaseUIController scrollItemCtrl = m_scrollItemCtrl;
		scrollItemCtrl.EventOnUIItemNeedFill = (Action<UIControllerBase>)Delegate.Combine(scrollItemCtrl.EventOnUIItemNeedFill, _1);
	}

	public int GetIndex()
	{
		return m_scrollItemCtrl.ItemIndex;
	}

	public void UpdateItem(int _1, int _1)
	{
		ConfigDataSBSectHuanShouResourcePointRewardInfo configDataSBSectHuanShouResourcePointRewardInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouResourcePointRewardInfo(_1);
		ConfigDataSBSectReputationSeasonInfo sBSectReputationSeasonInfo = ConfigDataSBSectReputationInfo.GetSBSectReputationSeasonInfo(_1);
		if (sBSectReputationSeasonInfo != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap != null && sBSectReputationSeasonInfo.ReputationLevelInfoMap.ContainsKey(configDataSBSectHuanShouResourcePointRewardInfo.SectLevel))
		{
			ConfigDataSBSectReputationInfo configDataSBSectReputationInfo = sBSectReputationSeasonInfo.ReputationLevelInfoMap.get_Item(configDataSBSectHuanShouResourcePointRewardInfo.SectLevel);
			m_titleStateCtrl.SetToUIStateExtra(configDataSBSectReputationInfo.Quality.IsNullOrWhitespace() ? "N" : configDataSBSectReputationInfo.Quality);
			m_levelNumText.text = ConfigDataUtils._0024MGb(configDataSBSectReputationInfo.LevelNameStrKey);
			m_levelNameText.text = ConfigDataUtils._0024MGb(configDataSBSectReputationInfo.NameStrKey);
		}
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataSBSectHuanShouResourcePointRewardInfo.OnceProduction, list);
		list.Sort((ItemInfo itemInfo, ItemInfo itemInfo2) => -(itemInfo.Count * itemInfo2.Count));
		for (int num = 0; num < m_rewardItemList.Count; num++)
		{
			if (num < list.Count)
			{
				GetRootTrans(m_rewardItemList.get_Item(num).gameObject).SetActiveSafely(_1: true);
				m_rewardItemList.get_Item(num).SetItemInfo(list.get_Item(num), _1: false);
				Text countText = GetCountText(m_rewardItemList.get_Item(num).gameObject);
				if (countText != null)
				{
					if (list.get_Item(num).Count > 0)
					{
						countText.SetActiveSafely(_1: true);
						countText.text = list.get_Item(num).Count.ToString();
					}
					else
					{
						countText.SetActiveSafely(_1: false);
					}
				}
			}
			else
			{
				GetRootTrans(m_rewardItemList.get_Item(num).gameObject).SetActiveSafely(_1: false);
			}
		}
	}

	private GameObject GetRootTrans(GameObject _1)
	{
		return _1.transform.parent.parent.gameObject;
	}

	private Text GetCountText(GameObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		return _1.transform.parent.parent.Find("Text").GetComponent<Text>();
	}
}
