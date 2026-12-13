using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HallBossUIController : UIControllerBase
{
	private GameObjectPool<HallBossTabItemUIController> m_tabItemPool = new GameObjectPool<HallBossTabItemUIController>();

	private List<HallBossTabItemUIController> m_tabCtrlList = new List<HallBossTabItemUIController>();

	private GameObjectPool<HallBossScoreItemUIController> m_scoreItemPool = new GameObjectPool<HallBossScoreItemUIController>();

	private List<CharacterSkillItemUIController> m_skillItemList = new List<CharacterSkillItemUIController>();

	public Action<int> EventOnTabItemClick;

	public Action<CharacterSkillItemUIController> EventOnSkillItemClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Detail/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_challengeButton;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabItemRoot;

	[AutoBind("./Detail/ScrollViewLeft/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tabItemObj;

	[AutoBind("./Detail/Rightcontent/HarmGroup/TitleGroup/Achieve/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementText;

	[AutoBind("./Detail/Rightcontent/HarmGroup/TitleGroup/Achieve", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_achievementButton;

	[AutoBind("./Detail/Rightcontent/HarmGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItemRoot;

	[AutoBind("./Detail/Rightcontent/HarmGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItemObj;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBGButton;

	[AutoBind("./Detail/Rightcontent/TalentGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/Rightcontent/TalentGroup/HeadImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./Detail/Rightcontent/TalentGroup/SkillGroup/Gift", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_skillRoot;

	[AutoBind("./Detail/Rightcontent/TalentGroup/SkillGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_talentImage;

	[AutoBind("./Detail/Rightcontent/TalentGroup/SkillGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_talentButton;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_skillItemResPath);
		m_skillItemList.Clear();
		foreach (GameObject child in m_skillRoot.GetChildren())
		{
			CharacterSkillItemUIController characterSkillItemUIController = GameObjectUtility.AddControllerToGameObject<CharacterSkillItemUIController>(GameObjectInstanteUtil.Instantiate(asset, child.transform));
			characterSkillItemUIController.EventOnSkillItemClick += OnSkillItemClick;
			m_skillItemList.Add(characterSkillItemUIController);
		}
		GameObjectUtility.AddControllerToGameObject<HallBossTabItemUIController>(m_tabItemObj);
		m_tabItemPool.Setup(m_tabItemObj, m_tabItemRoot);
		m_tabItemObj.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<HallBossScoreItemUIController>(m_scoreItemObj);
		m_scoreItemPool.Setup(m_scoreItemObj, m_scoreItemRoot);
		m_scoreItemObj.SetActiveSafely(_1: false);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, _1 ? "Show" : "Close"));
	}

	public void InitPanel(List<SouShenBossChallengeInfo> _1)
	{
		m_tabCtrlList.Clear();
		m_tabItemPool.Deactive();
		foreach (SouShenBossChallengeInfo item in _1)
		{
			HallBossTabItemUIController hallBossTabItemUIController = m_tabItemPool.Allocate(out var _2);
			if (_2)
			{
				hallBossTabItemUIController.Init(OnTabItemClick);
			}
			hallBossTabItemUIController.UpdateItem(item);
			m_tabCtrlList.Add(hallBossTabItemUIController);
		}
	}

	public void UpdatePanel(List<SouShenBossChallengeInfo> _1, int _1)
	{
		SouShenBossChallengeInfo souShenBossChallengeInfo = _1.Find((SouShenBossChallengeInfo souShenBossChallengeInfo2) => souShenBossChallengeInfo2.Id == _1);
		if (souShenBossChallengeInfo == null)
		{
			return;
		}
		int damageMax = souShenBossChallengeInfo.DamageMax;
		foreach (HallBossTabItemUIController tabCtrl in m_tabCtrlList)
		{
			tabCtrl.UpdateSelectState(_1);
		}
		ConfigDataSouShenBossChallengeInfo configDataSouShenBossChallengeInfo = ConfigDataLoader.Instance.GetConfigDataSouShenBossChallengeInfo(_1);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSouShenBossChallengeInfo.ShowBossId);
		m_nameText.text = configDataCharacterInfo.Name;
		m_iconImage.sprite = AssetUtility.GetSprite(configDataCharacterInfo.GetCharacterHeadIconPath());
		if (configDataCharacterInfo.StarSkillIdList.Count > 0)
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(configDataCharacterInfo.StarSkillIdList.get_Item(0));
			m_talentImage.sprite = AssetUtility.GetSprite(configDataPassiveSkillInfo.Icon);
		}
		List<int> list = new List<int>(configDataCharacterInfo.InitSkillIdList);
		for (int num = 0; num < m_skillItemList.Count; num++)
		{
			if (num < configDataCharacterInfo.InitSkillIdList.Count)
			{
				m_skillItemList.get_Item(num).SetActiveSafely(_1: true);
				m_skillItemList.get_Item(num).ShowSkillItemInfo(list.get_Item(num), SBSectMechanismUIUtil.GetSkillType(list.get_Item(num)));
			}
			else
			{
				m_skillItemList.get_Item(num).SetActiveSafely(_1: false);
			}
		}
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataSouShenBossChallengeInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			int num2 = 0;
			foreach (int battleAchievementId in configDataBattleSceneInfo.BattleAchievementIds)
			{
				if (GameStaticVar.gamePlayer._0024wJd(battleAchievementId))
				{
					num2++;
				}
			}
			m_achievementText.text = num2 + "/" + configDataBattleSceneInfo.BattleAchievementIds.Count;
			m_achievementButton.SetActiveSafely(configDataBattleSceneInfo.BattleAchievementIds.Count != 0);
		}
		else
		{
			m_achievementButton.SetActiveSafely(_1: false);
		}
		m_scoreItemPool.Deactive();
		foreach (BossDamageRewardInfo damageReward in configDataSouShenBossChallengeInfo.DamageRewards)
		{
			HallBossScoreItemUIController hallBossScoreItemUIController = m_scoreItemPool.Allocate(out var _2);
			if (_2)
			{
				hallBossScoreItemUIController.Init();
			}
			hallBossScoreItemUIController.UpdateItem((Rarity)damageReward.Rarity, damageReward.Damage, damageMax, damageReward.DropId);
		}
	}

	private void OnTabItemClick(int _1)
	{
		if (EventOnTabItemClick != null)
		{
			EventOnTabItemClick(_1);
		}
	}

	private void OnSkillItemClick(CharacterSkillItemUIController _1, IStaticActor _1)
	{
		if (EventOnSkillItemClick != null)
		{
			EventOnSkillItemClick(_1);
		}
	}
}
