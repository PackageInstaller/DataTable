using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BuddhaMissionInfoUIController : UIControllerBase
{
	private GameObjectPool<BuddhaMonsterPropertyItemUIController> m_monsterPropertyPool = new GameObjectPool<BuddhaMonsterPropertyItemUIController>();

	private GameObjectPool<BuddhaMonsterPropertyItemUIController> m_leaderPropertyPool = new GameObjectPool<BuddhaMonsterPropertyItemUIController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./BGButtonImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bGButtonImage;

	[AutoBind("./Detail/MonsterPropertyGroup/ScorllVew/Viewport/Content/LeaderPropertyGroup/LeaderProperty", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterLeaderPropertyItem;

	[AutoBind("./Detail/MonsterPropertyGroup/ScorllVew/Viewport/Content/MonsterPropertyGroup/MonsterProperty", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterPropertyItem;

	[AutoBind("./Detail/MonsterPropertyGroup/ScorllVew/Viewport/Content/LeaderPropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterLeaderPropertyRoot;

	[AutoBind("./Detail/MonsterPropertyGroup/ScorllVew/Viewport/Content/MonsterPropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_monsterPropertyRoot;

	[AutoBind("./Detail/ChapterImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_chapterImage;

	[AutoBind("./Detail/ChapterDescGroup/ChapterDescScrollView/Viewport/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<BuddhaMonsterPropertyItemUIController>(m_monsterLeaderPropertyItem);
		GameObjectUtility.AddControllerToGameObject<BuddhaMonsterPropertyItemUIController>(m_monsterPropertyItem);
		m_leaderPropertyPool.Setup(m_monsterLeaderPropertyItem, m_monsterLeaderPropertyRoot);
		m_monsterPropertyPool.Setup(m_monsterPropertyItem, m_monsterPropertyRoot);
		m_monsterPropertyItem.SetActiveSafely(_1: false);
		m_monsterLeaderPropertyItem.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void UpdateMissionInfo(int _1, List<CharActorList> _1, List<CharActorList> _1)
	{
		m_monsterPropertyPool.Deactive();
		m_leaderPropertyPool.Deactive();
		for (int i = 0; i < _1.Count; i++)
		{
			m_leaderPropertyPool.Allocate(out var _).UpdateMonsterProperty(_1.get_Item(i));
		}
		m_monsterLeaderPropertyRoot.SetActiveSafely(_1.Count > 0);
		for (int j = 0; j < _1.Count; j++)
		{
			m_monsterPropertyPool.Allocate(out var _).UpdateMonsterProperty(_1.get_Item(j));
		}
		ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(_1);
		ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group);
		m_titleText.text = ConfigDataUtils._0024kGb(configDataBuddhaLevelGroupInfo.NameStrKey);
		m_descText.text = ConfigDataUtils._0024kGb(configDataBuddhaLevelGroupInfo.StrategyStrKey);
		m_chapterImage.sprite = AssetUtility.GetSprite(configDataBuddhaLevelGroupInfo.MiniMap);
	}
}
