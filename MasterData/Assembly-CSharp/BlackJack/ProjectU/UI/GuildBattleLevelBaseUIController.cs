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

public class GuildBattleLevelBaseUIController : UIControllerBase
{
	protected List<GuildBattleGoalUIController> m_goalList = new List<GuildBattleGoalUIController>();

	private List<CommonItemIconUIController> m_rewardList = new List<CommonItemIconUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/TeamEditPanel/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Detail/AbstractPanel/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/SceneImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./Detail/PossiblePanel/ItemGroup/ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./Detail/GoalListPanel", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goalListRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject child in m_goalListRoot.GetChildren())
		{
			if (child.name.Contains("InfoGroup"))
			{
				m_goalList.Add(GameObjectUtility.AddControllerToGameObject<GuildBattleGoalUIController>(child));
			}
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), transform);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.SetActiveSafely(_1: false);
		foreach (GameObject child2 in m_rewardRoot.GetChildren())
		{
			CommonItemIconUIController component = GameObjectInstanteUtil.Instantiate(gameObject, child2.transform).GetComponent<CommonItemIconUIController>();
			component.RegisterDefaultItemClick();
			m_rewardList.Add(component);
		}
	}

	public virtual void UpdatePanel(int _1, List<ItemInfo> _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		m_image.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		m_titleText.text = ConfigDataUtils._0024MGb(configDataBattleSceneInfo.SceneNameStrKey);
		List<ConfigDataBattleAchievementInfo> battleAchievementInfos = configDataBattleSceneInfo.BattleAchievementInfos;
		for (int i = 0; i < m_goalList.Count; i++)
		{
			if (i < battleAchievementInfos.Count)
			{
				m_goalList.get_Item(i).UpdateItem(battleAchievementInfos.get_Item(i).DescStrKey, battleAchievementInfos.get_Item(i).ID, _1);
			}
		}
		for (int j = 0; j < m_rewardList.Count; j++)
		{
			if (j < _1.Count)
			{
				m_rewardList.get_Item(j).SetActiveSafely(_1: true);
				m_rewardList.get_Item(j).SetItemInfo(_1.get_Item(j));
			}
			else
			{
				m_rewardList.get_Item(j).SetActiveSafely(_1: false);
			}
		}
	}

	public virtual UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}
}
