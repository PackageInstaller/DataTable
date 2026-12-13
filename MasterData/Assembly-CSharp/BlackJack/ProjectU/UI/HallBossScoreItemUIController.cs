using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallBossScoreItemUIController : UIControllerBase
{
	private List<CommonItemIconUIController> m_rewardItemList = new List<CommonItemIconUIController>();

	[AutoBind("./TextGroup/Target/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./IconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./TextGroup/Reached", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_achieveObj;

	[AutoBind("./TextGroup/Text/Image01", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_rarityImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_rewardItemList.Clear();
		foreach (GameObject child in m_rewardItemRoot.GetChildren())
		{
			GameObject gameObject = child.FindChild("ItemDummy");
			if (gameObject != null)
			{
				GameObject gameObject2 = GameObjectInstanteUtil.Instantiate(asset, gameObject.transform);
				PrefabControllerCreater.CreateAllControllers(gameObject2);
				CommonItemIconUIController component = gameObject2.GetComponent<CommonItemIconUIController>();
				m_rewardItemList.Add(component);
			}
		}
	}

	public void Init()
	{
		foreach (GameObject child in m_rewardItemRoot.GetChildren())
		{
			CommonItemIconUIController componentInChildren = child.GetComponentInChildren<CommonItemIconUIController>();
			if (componentInChildren != null)
			{
				m_rewardItemList.Add(componentInChildren);
			}
		}
		foreach (CommonItemIconUIController rewardItem in m_rewardItemList)
		{
			rewardItem.RegisterDefaultItemClick();
		}
	}

	public void UpdateItem(Rarity _1, int _1, int _1, int _1)
	{
		m_achieveObj.SetActiveSafely(_1 <= _1);
		UIUtility.SetRareImg(m_rarityImage, _1);
		m_scoreText.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_SoulAbyssDamageUnit), _1 / 10000);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(_1, list);
		for (int i = 0; i < m_rewardItemList.Count; i++)
		{
			if (i < list.Count)
			{
				m_rewardItemList.get_Item(i).SetActiveSafely(_1: true);
				m_rewardItemList.get_Item(i).SetItemInfo(list.get_Item(i));
			}
			else
			{
				m_rewardItemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
	}
}
