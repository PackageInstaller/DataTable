using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TianDiZhanJiChallengeSmallLevelBottomUIController : UIControllerBase
{
	private readonly List<ItemInfo> m_itemInfo = new List<ItemInfo>();

	private readonly List<CommonItemIconUIController> m_items = new List<CommonItemIconUIController>();

	[AutoBind("./Viewport/Content/ChapterDetailPrefab/Scroll View/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Viewport/Content/ChapterDetailPrefab/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy1;

	[AutoBind("./Viewport/Content/ChapterDetailPrefab/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy2;

	[AutoBind("./Viewport/Content/ChapterDetailPrefab/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy3;

	[AutoBind("./Viewport/Content/ChapterDetailPrefab/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_itemDummy4;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy1)));
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy2)));
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy3)));
		m_items.Add(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy4)));
		m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
		{
			commonItemIconUIController.RegisterDefaultItemClick();
		});
		m_items.ForEach((CommonItemIconUIController commonItemIconUIController) =>
		{
			commonItemIconUIController.SetActiveSafely(_1: false);
		});
	}

	public void RefreshView(int _1, bool _1)
	{
		m_itemInfo.Clear();
		ConfigDataTianDiZhanJiChallengeLevelInfo configDataTianDiZhanJiChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataTianDiZhanJiChallengeLevelInfo(_1);
		m_descText.text = configDataTianDiZhanJiChallengeLevelInfo.Desc;
		UIUtility.AddItemInfoToListByDropGroup(_1 ? configDataTianDiZhanJiChallengeLevelInfo.FirstRewardDropId : configDataTianDiZhanJiChallengeLevelInfo.SweepRewardDropId, m_itemInfo);
		for (int i = 0; i < m_items.Count; i++)
		{
			CommonItemIconUIController commonItemIconUIController = m_items.get_Item(i);
			if (i < m_itemInfo.Count)
			{
				commonItemIconUIController.SetItemInfo(m_itemInfo.get_Item(i));
				commonItemIconUIController.SetActiveSafely(_1: true);
			}
			else
			{
				commonItemIconUIController.SetActiveSafely(_1: false);
			}
		}
	}
}
