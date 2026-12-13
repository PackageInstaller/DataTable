using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArenaDefendMapItemUIController : UIControllerBase
{
	private bool m_isOpenButtonGroup;

	private bool m_isInit;

	private ArenaPlayerInfo m_arenaPlayerInfo;

	private ArenaDefensiveInfo m_arenaDefensiveInfo;

	private readonly List<ArenaDefendMapAchievementItemUIController> m_mapAchievementList = new List<ArenaDefendMapAchievementItemUIController>();

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected ToggleEx m_mapToggle;

	[AutoBind("./MapImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_sceneMapImage;

	[AutoBind("./DefenseTip", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_sign;

	[AutoBind("./OpenButton", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_openUIState;

	[AutoBind("./OpenButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_openButton;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_titleText;

	[AutoBind("./WinCondition/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_winConditionText;

	[AutoBind("./ScenePorprety/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_scenePorpretyText;

	[AutoBind("./DefenseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_defendFormationButton;

	[AutoBind("./RedMark1", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_redMark1;

	[AutoBind("./RedMark2", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_redMark2;

	[AutoBind("./MapAchievementParent", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_mapAchievementParent;

	[AutoBind("./Prefabs/MapAchievementItem", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_mapAchievementItem;

	public event Action<int> EventOnDefendMapSelectCallBack;

	public event Action<int> EventOnDefendFormationClickCallBack;

	public event Action<int, int> EventOnGetDefendAchievementRewardClickCallBack;

	public event Action<int> EventOnClickDefendMapItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_isInit = false;
		SetButtonClickListener("m_defendFormationButton", OnDefendFormationClick);
		SetButtonClickListener("m_openButton", OnAchievementToggleButtonClick);
		SetToggleValueChangedListener("m_mapToggle", OnDefendMapSelectCallBack);
		m_isOpenButtonGroup = false;
		m_mapAchievementParent.SetActiveSafely(_1: false);
		m_openUIState.SetToUIStateExtra("Up");
	}

	public override void Clear()
	{
		base.Clear();
		m_isInit = false;
		m_arenaPlayerInfo = null;
		m_arenaDefensiveInfo = null;
		EventOnDefendMapSelectCallBack = null;
		EventOnDefendFormationClickCallBack = null;
		EventOnGetDefendAchievementRewardClickCallBack = null;
	}

	public void Hide()
	{
		m_isInit = false;
		m_arenaPlayerInfo = null;
		m_arenaDefensiveInfo = null;
		m_isOpenButtonGroup = false;
		m_redMark1.SetActiveSafely(_1: false);
		m_redMark2.SetActiveSafely(_1: false);
		m_sign.SetActiveSafely(_1: false);
		m_mapToggle.isOn = false;
		gameObject.SetActiveSafely(_1: false);
	}

	public void UpdateInfo(ArenaPlayerInfo _1, ArenaDefensiveInfo _1, bool _1, bool _1 = false)
	{
		gameObject.SetActiveSafely(_1: true);
		m_arenaPlayerInfo = _1;
		m_arenaDefensiveInfo = _1;
		m_sign.SetActiveSafely(_1);
		m_mapToggle.isOn = _1;
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(m_arenaDefensiveInfo.ArenaBattleId);
		if (configDataArenaBattleInfo != null)
		{
			m_sceneMapImage.sprite = AssetUtility.GetSprite(configDataArenaBattleInfo.Image);
			m_titleText.text = ConfigDataUtils._0024MGb(configDataArenaBattleInfo.NameStrKey);
			m_winConditionText.text = configDataArenaBattleInfo.DefendWinCond;
			ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataArenaBattleInfo.BattleSceneId);
			if (configDataBattleSceneInfo != null)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataBattleSceneInfo.DefendBatteAssistId);
				if (configDataBattleAssistInfo != null)
				{
					m_scenePorpretyText.text = ConfigDataUtils._0024MGb(configDataBattleAssistInfo.AssistDescStrKey);
				}
			}
		}
		UpdateRedPoint(GameStaticVar.gamePlayer._0024jGD());
		m_isInit = true;
		if (_1)
		{
			m_isOpenButtonGroup = false;
			m_mapAchievementParent.SetActiveSafely(_1: false);
			m_openUIState.SetToUIStateExtra("Up");
		}
		if (m_isOpenButtonGroup)
		{
			UpdateDefendMapAchievement();
		}
	}

	public void UpdateRedPoint(ArenaPlayerInfo _1)
	{
		if (ArenaHelper._0024NDb(m_arenaDefensiveInfo.ArenaBattleId))
		{
			m_redMark1.SetActiveSafely(_1: true);
			m_redMark1.SetActiveSafely(_1: false);
		}
		else if (ArenaHelper._0024nDb(_1, m_arenaDefensiveInfo.ArenaBattleId))
		{
			m_redMark1.SetActiveSafely(_1: false);
			m_redMark2.SetActiveSafely(_1: true);
		}
		else
		{
			m_redMark1.SetActiveSafely(_1: false);
			m_redMark2.SetActiveSafely(_1: false);
		}
	}

	private void OnDefendMapSelectCallBack(UIControllerBase _1, bool _1)
	{
		if (m_isInit & _1)
		{
			OnClickDefendMapItem();
			if (EventOnDefendMapSelectCallBack != null)
			{
				EventOnDefendMapSelectCallBack(m_arenaDefensiveInfo.ArenaBattleId);
			}
		}
	}

	private void OnDefendFormationClick(UIControllerBase _1)
	{
		OnClickDefendMapItem();
		if (EventOnDefendFormationClickCallBack != null)
		{
			EventOnDefendFormationClickCallBack(m_arenaDefensiveInfo.ArenaBattleId);
		}
	}

	private void OnAchievementToggleButtonClick(UIControllerBase _1)
	{
		OnClickDefendMapItem();
		m_isOpenButtonGroup = !m_isOpenButtonGroup;
		m_openUIState.SetToUIStateExtra(m_isOpenButtonGroup ? "Down" : "Up");
		m_mapAchievementParent.SetActiveSafely(m_isOpenButtonGroup);
		if (m_isOpenButtonGroup)
		{
			UpdateDefendMapAchievement();
		}
	}

	private void UpdateDefendMapAchievement()
	{
		m_arenaPlayerInfo.DefendMapId2SuccessTimes.TryGetValue(m_arenaDefensiveInfo.ArenaBattleId, out var value);
		List<int> achievements = new List<int>();
		ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(m_arenaDefensiveInfo.ArenaBattleId).DefendAchievementIds.ForEach((int item) =>
		{
			achievements.Add(item);
		});
		List<int> receivedAwardachievements = new List<int>();
		m_arenaPlayerInfo.DefendAchievementReceivedIds.ForEach((int item) =>
		{
			receivedAwardachievements.Add(item);
		});
		int num = 0;
		foreach (int item in achievements)
		{
			ArenaDefendMapAchievementItemUIController arenaDefendMapAchievementItemUIController;
			if (num >= m_mapAchievementList.Count)
			{
				arenaDefendMapAchievementItemUIController = GameObjectUtility.AddControllerToGameObject<ArenaDefendMapAchievementItemUIController>(GameObjectInstanteUtil.Instantiate(m_mapAchievementItem, m_mapAchievementParent));
				arenaDefendMapAchievementItemUIController.EventOnGetDefendAchievementRewardClickCallBack += EventOnGetDefendAchievementRewardCallBack;
				m_mapAchievementList.Add(arenaDefendMapAchievementItemUIController);
			}
			else
			{
				arenaDefendMapAchievementItemUIController = m_mapAchievementList.get_Item(num);
			}
			arenaDefendMapAchievementItemUIController.UpdateView(num, item, value, receivedAwardachievements.Contains(item));
			num++;
		}
		while (num < m_mapAchievementList.Count)
		{
			m_mapAchievementList.get_Item(num++).Hide();
		}
	}

	private void EventOnGetDefendAchievementRewardCallBack(int _1)
	{
		OnClickDefendMapItem();
		if (EventOnGetDefendAchievementRewardClickCallBack != null)
		{
			EventOnGetDefendAchievementRewardClickCallBack(m_arenaDefensiveInfo.ArenaBattleId, _1);
		}
	}

	private void OnClickDefendMapItem()
	{
		if (EventOnClickDefendMapItem != null)
		{
			EventOnClickDefendMapItem(m_arenaDefensiveInfo.ArenaBattleId);
		}
		UpdateRedPoint(m_arenaPlayerInfo);
	}
}
