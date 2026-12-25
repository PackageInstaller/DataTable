using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EightDiagramEnterLvCtrl : UIControllerBase
{
	public Action<ConfigDataEightDiagramLevelInfo> EventOnAttack;

	public ConfigDataEightDiagramLevelInfo m_confSection;

	public bool m_isHard;

	private List<EightDiagramEnterHeroItemCtrl> m_heroCtrls = new List<EightDiagramEnterHeroItemCtrl>();

	private PlayerCurrencyUIController m_playerCurrency;

	private GameObjectPool<EightDiagramRewardItemController> m_bossRewardItemPool = new GameObjectPool<EightDiagramRewardItemController>();

	private GameObjectPool<EightDiagramRewardItemController> m_normalRewardItemPool = new GameObjectPool<EightDiagramRewardItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_blackBGButton;

	[AutoBind("./Detail/LevelTypeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelTypeState;

	[AutoBind("./Detail/DifficultyState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_difficultyState;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/StoryGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_conditionText;

	[AutoBind("./Detail/StageInfoGroup/DifficultyGroup/NormalButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_normalButton;

	[AutoBind("./Detail/StageInfoGroup/DifficultyGroup/HardButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_hardButton;

	[AutoBind("./Detail/StageInfoGroup/CharImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_charImage1;

	[AutoBind("./Detail/StageInfoGroup/CharImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_charImage2;

	[AutoBind("./Detail/StageInfoGroup/CharImage3", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_charImage3;

	[AutoBind("./Detail/StageInfoGroup/ResetButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_resetButton;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_attackButton;

	[AutoBind("./Detail/StageInfoGroup/DetailButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_detailButton;

	[AutoBind("./Detail/StageInfoGroup/NormalIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_normalIcon;

	[AutoBind("./Detail/StageInfoGroup/BossIcon", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bossIcon;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/StageInfoGroup/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton/EnergyImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_energyImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gradeImage;

	[AutoBind("./Detail/StageInfoGroup/GradeImage2", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_gradeImage2;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultValueText;

	[AutoBind("./Detail/StageInfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_lockText;

	[AutoBind("./Detail/StageInfoGroup/Text2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_forceUpText;

	[AutoBind("./Detail/PlayerCurrencyPanel", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_playerCurrencyPanel;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_bossRewardProto;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bossRewardRoot;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ScrollView01/Viewport/Content/Item", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_normalRewardProto;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ScrollView01/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalRewardRoot;

	public void ShowView(ConfigDataEightDiagramLevelInfo p1, bool p2 = false)
	{
		m_confSection = p1;
		if (m_confSection == null)
		{
			Debug.LogError("in EightDiagramEnterLvCtrl, get conf error !!!");
			return;
		}
		m_isHard = p2;
		m_panelState.SetToUIStateExtra("Show");
		ShowInternal();
	}

	public void CleanCache()
	{
	}

	public void ShowInternal()
	{
		m_levelTypeState.SetToUIStateExtra(m_confSection.Boss ? "Boss" : "Normal", p2: true);
		m_difficultyState.SetToUIStateExtra(m_isHard ? "Hard" : "Normal", p2: true);
		UpdateInfo();
		if (m_confSection.Boss)
		{
			ShowBossDropItems();
		}
		else
		{
			ShowNormalDropItems();
		}
		ShowHeroLst();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_attackButton.onClick.AddListener(OnAttackCb);
		m_normalButton.onClick.AddListener(() =>
		{
			ChgDifficult(p1: false);
		});
		m_hardButton.onClick.AddListener(() =>
		{
			ChgDifficult(p1: true);
		});
		List<Button> list = new List<Button> { m_charImage1, m_charImage2, m_charImage3 };
		for (int num = 0; num < list.Count; num++)
		{
			EightDiagramEnterHeroItemCtrl item = GameObjectUtility.AddControllerToGameObject<EightDiagramEnterHeroItemCtrl>(list.get_Item(num).gameObject);
			m_heroCtrls.Add(item);
		}
		m_playerCurrency = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_playerCurrencyPanel.gameObject);
		if (null != m_playerCurrency)
		{
			m_playerCurrency.InitCurrencyInfo(ShowCurrencyType.Energy);
			m_playerCurrency.UpdatePlayerResource();
		}
		m_bossRewardItemPool.Setup(m_bossRewardProto, m_bossRewardRoot);
		m_normalRewardItemPool.Setup(m_normalRewardProto, m_normalRewardRoot);
	}

	private void ChgDifficult(bool p1)
	{
		if (m_isHard != p1)
		{
			ChangeDifficult(p1);
		}
	}

	private void UpdateInfo()
	{
		EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024dWd(m_confSection.ID);
		bool p = false;
		if (eightDiagramRewardInfo != null)
		{
			p = (m_isHard ? eightDiagramRewardInfo.GotHardReward : eightDiagramRewardInfo.GotNormalReward);
		}
		int p2 = (m_isHard ? m_confSection.HardSceneId : m_confSection.NormalSceneId);
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p2);
		if (!string.IsNullOrEmpty(configDataBattleSceneInfo.MinMap))
		{
			m_mapImage.sprite = AssetUtility.GetSprite(configDataBattleSceneInfo.MinMap);
		}
		if (m_confSection.Boss && !string.IsNullOrEmpty(m_confSection.BosImage))
		{
			m_mapImage.sprite = AssetUtility.GetSprite(m_confSection.BosImage);
		}
		string text = ConfigDataUtils._0024Shb(m_confSection.DescStrKey);
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_descText.text = text;
		m_nameText.text = ConfigDataUtils._0024Shb(m_confSection.NameStrKey);
		m_gradeImage.SetActiveSafely(p);
		m_conditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_energyValueText.text = m_confSection.CostEnergy.ToString();
		bool flag = eightDiagramRewardInfo?.GotHardReward ?? false;
		m_energyImage.SetActiveSafely(p2: false);
		if (m_isHard)
		{
			m_energyImage.SetActiveSafely(!flag);
			m_energyValueText.SetActiveSafely(!flag);
		}
		m_difficultValueText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLevel) + configDataBattleSceneInfo.DefaultNpcLevel;
		EightDiagramFightRecord eightDiagramFightRecord = GameStaticVar.gamePlayer._0024CWd(m_confSection.ID);
		m_resetButton.SetActiveSafely(eightDiagramFightRecord != null && eightDiagramFightRecord.UsedAssistId > 0);
		m_lockText.SetActiveSafely(!m_confSection.Boss);
		m_forceUpText.SetActiveSafely(m_confSection.Boss);
		m_detailButton.SetActiveSafely(p2: false);
		m_playerCurrency.SetActiveSafely(m_isHard);
	}

	private void ShowNormalDropItems()
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_confSection.NormalDropId, out var p);
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_confSection.HardDropId, out var p2);
		EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024dWd(m_confSection.ID);
		if (eightDiagramRewardInfo == null)
		{
			eightDiagramRewardInfo = new EightDiagramRewardInfo();
		}
		m_normalRewardItemPool.Deactive();
		foreach (BagItem item in p)
		{
			m_normalRewardItemPool.Allocate().FillInfo(item, p2: true, eightDiagramRewardInfo.GotNormalReward);
		}
		foreach (BagItem item2 in p2)
		{
			m_normalRewardItemPool.Allocate().FillInfo(item2, p2: false, eightDiagramRewardInfo.GotHardReward);
		}
	}

	private void ShowBossDropItems()
	{
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_confSection.NormalDropId, out var p);
		CommonLogicUtil.ConvertDropIdToBagItemBase(m_confSection.HardDropId, out var p2);
		EightDiagramRewardInfo eightDiagramRewardInfo = GameStaticVar.gamePlayer._0024dWd(m_confSection.ID);
		if (eightDiagramRewardInfo == null)
		{
			eightDiagramRewardInfo = new EightDiagramRewardInfo();
		}
		m_bossRewardItemPool.Deactive();
		foreach (BagItem item in p)
		{
			m_bossRewardItemPool.Allocate().FillInfo(item, p2: true, eightDiagramRewardInfo.GotNormalReward);
		}
		foreach (BagItem item2 in p2)
		{
			m_bossRewardItemPool.Allocate().FillInfo(item2, p2: false, eightDiagramRewardInfo.GotHardReward);
		}
	}

	private void ShowHeroLst()
	{
		EightDiagramFightRecord eightDiagramFightRecord = GameStaticVar.gamePlayer._0024CWd(m_confSection.ID);
		if (m_confSection.Boss)
		{
			List<int> p = GameStaticVar.gamePlayer._0024DWd(0).ToList();
			int num = 0;
			{
				foreach (EightDiagramEnterHeroItemCtrl heroCtrl in m_heroCtrls)
				{
					int valueSafely = p.GetValueSafely(num, 0);
					heroCtrl.ShowItem(ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(valueSafely)?.EyeCharacter ?? 0);
					num++;
				}
				return;
			}
		}
		m_heroCtrls.get_Item(0).ShowItem(0);
		if (eightDiagramFightRecord != null && eightDiagramFightRecord.UsedAssistId > 0)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(eightDiagramFightRecord.UsedAssistId);
			m_heroCtrls.get_Item(0).ShowItem(configDataBattleAssistInfo.EyeCharacter);
		}
	}

	public void Close(Action p1)
	{
		m_panelState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			gameObject.SetActiveSafely(p2: false);
			if (p1 != null)
			{
				p1();
			}
		});
	}

	private void OnAttackCb()
	{
		if (EventOnAttack != null)
		{
			EventOnAttack(m_confSection);
		}
	}

	private void ChangeDifficult(bool p1)
	{
		m_isHard = p1;
		ShowInternal();
	}
}
