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

public class JianghuPathPointDescUIController : UIControllerBase
{
	private List<CommonItemIconUIController> m_itemList = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Detail/TopPart", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clickArea;

	[AutoBind("./Detail/TopPart/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imageRoot;

	[AutoBind("./Detail/TopPart/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/TopPart/DetailText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/RewardGroup/LayoutGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemRoot;

	[AutoBind("./Detail/RewardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Detail/AchGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./Detail/AchGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemList.Clear();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemRoot.transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		foreach (GameObject child in m_itemRoot.GetChildren())
		{
			CommonItemIconUIController component = GameObjectInstanteUtil.Instantiate(gameObject, child.transform).GetComponent<CommonItemIconUIController>();
			component.RegisterDefaultItemClick();
			m_itemList.Add(component);
		}
		Object.Destroy(gameObject);
		CrosswordPointDescComponent crosswordPointDescComponent = GameObjectUtility.AddControllerToGameObject<CrosswordPointDescComponent>(base.gameObject);
		crosswordPointDescComponent.SetGameObject(base.gameObject, _1: true, null, m_clickArea);
		crosswordPointDescComponent.EventOnClose += HideItem;
	}

	public void ShowItem(int _1, Vector3 _1)
	{
		gameObject.transform.localPosition = _1;
		m_stateCtrl.SetToUIStateExtra("Show");
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		m_titleText.text = ConfigDataUtils._0024MGb(configDataCliqueChallengeLevelInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024MGb(configDataCliqueChallengeLevelInfo.DescStrKey);
		Sprite sprite = AssetUtility.GetSprite(configDataCliqueChallengeLevelInfo.BgResPath);
		if (sprite != null)
		{
			m_imageRoot.sprite = sprite;
		}
		List<ItemInfo> list = DropHelper._0024vGb(configDataCliqueChallengeLevelInfo.FirstPassDropId);
		for (int i = 0; i < m_itemList.Count; i++)
		{
			if (i < list.Count)
			{
				m_itemList.get_Item(i).SetItemInfo(list.get_Item(i), _1: false);
				m_itemList.get_Item(i).SetActiveSafely(_1: true);
			}
			else
			{
				m_itemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataCliqueChallengeLevelInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			int num = 0;
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (GameStaticVar.gamePlayer._0024wJd(battleAchievementId))
				{
					num++;
				}
			}
			m_achievementText.text = num + "/" + configDataBattleSceneInfo.BattleAchievementIds.Count;
			m_achievementButton.SetActiveSafely(configDataBattleSceneInfo.BattleAchievementIds.Count != 0);
		}
		else
		{
			m_achievementButton.SetActiveSafely(_1: false);
		}
		m_rewardRoot.SetActiveSafely(!JianghuPracticeUtil.IsLevelPass(_1) && configDataBattleSceneInfo != null);
	}

	public void HideItem()
	{
		gameObject.SetActiveSafely(_1: false);
	}

	public void SwitchItemState(int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1) == null)
		{
			HideItem();
		}
		if (gameObject.activeSelf)
		{
			HideItem();
		}
		else
		{
			ShowItem(_1, gameObject.transform.localPosition);
		}
	}
}
