using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSubLevelUIController : JiuRuTowerLevelDescBaseUIController
{
	private int m_levelId;

	private GameObjectPool<JiuRuTowerHeroIconWithEmptyUIController> m_heroIconPool = new GameObjectPool<JiuRuTowerHeroIconWithEmptyUIController>();

	private GameObjectPool<JiuRuTowerHeroIconWithEmptyUIController> m_recommendHeroIconPool = new GameObjectPool<JiuRuTowerHeroIconWithEmptyUIController>();

	[AutoBind("./Detail/ButtonGroup/Rightbutton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_nextLevelButton;

	[AutoBind("./Detail/ButtonGroup/Leftbutton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_preLevelButton;

	[AutoBind("./Detail/RevertButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetButton;

	[AutoBind("./Detail/RevertButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_resetButtonStateCtrl;

	[AutoBind("./Detail/HeroGroup/HeroIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconRoot;

	[AutoBind("./Detail/HeroGroup/HeroIconGroup/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconPrefab;

	[AutoBind("./Detail/HeroGroup2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recommendHeroRoot;

	[AutoBind("./Detail/HeroGroup2/HeroIconGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recommendHeroIconRoot;

	[AutoBind("./Detail/HeroGroup2/HeroIconGroup/Hero1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_recommendHeroIconPrefab;

	[AutoBind("./Detail/HeroGroup2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_recommendSingleHeroCapacity;

	[AutoBind("./Detail/TongGuanImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_clearTip;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerHeroIconWithEmptyUIController>(m_heroIconPrefab);
		m_heroIconPool.Setup(m_heroIconPrefab, m_heroIconRoot);
		m_heroIconPrefab.SetActiveSafely(_1: false);
		GameObjectUtility.AddControllerToGameObject<JiuRuTowerHeroIconWithEmptyUIController>(m_recommendHeroIconPrefab);
		m_recommendHeroIconPool.Setup(m_recommendHeroIconPrefab, m_recommendHeroIconRoot);
		m_recommendHeroIconPrefab.SetActiveSafely(_1: false);
		m_resetButton.SetActiveSafely(_1: false);
	}

	public override UIProcess GetShowOrCloseUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, (!JiuRuTowerUtil.IsLevelClear(m_levelId)) ? (_1 ? "Show" : "Close") : (_1 ? "ShowRepeat" : "CloseRepeat")));
	}

	public void UpdatePanel(int _1, int _1, JiuruTowerType _1, List<int> _1)
	{
		m_levelId = _1;
		ConfigDataJiuruSubLevelInfo configDataJiuruSubLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(_1);
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(_1);
		UpdatePanel(_1, configDataJiuruSubLevelInfo.NameStrKey, configDataJiuruSubLevelInfo.BattleSceneId, _1, JiuRuTowerUtil.GetVisibleAffixIdList(configDataJiuruSubLevelInfo.AffixIdList), configDataJiuruTowerLevelInfo.EnergyCost);
		bool flag = JiuRuTowerUtil.IsLevelClear(_1);
		if (!flag)
		{
			m_heroIconPool.Deactive();
			for (int i = 0; i < configDataJiuruSubLevelInfo.TeamMaxCount; i++)
			{
				if (_1 != null && i < _1.Count && _1.get_Item(i) > 0)
				{
					m_heroIconPool.Allocate(out var _).UpdateHeroIcon(_1.get_Item(i));
				}
				else
				{
					m_heroIconPool.Allocate(out var _).UpdateEmptyIcon();
				}
			}
			m_clearTip.SetActiveSafely(_1: false);
		}
		else
		{
			m_clearTip.SetActiveSafely(_1: true);
		}
		RepeatedField<int> recommendHeroIdList = configDataJiuruSubLevelInfo.RecommendHeroIdList;
		m_recommendHeroRoot.SetActiveSafely(recommendHeroIdList != null && recommendHeroIdList.Count > 0);
		m_recommendHeroIconPool.Deactive();
		for (int j = 0; j < configDataJiuruSubLevelInfo.TeamMaxCount; j++)
		{
			if (recommendHeroIdList != null && j < recommendHeroIdList.Count && recommendHeroIdList.get_Item(j) > 0)
			{
				m_recommendHeroIconPool.Allocate(out var _).UpdateHeroIcon(recommendHeroIdList.get_Item(j));
			}
			else
			{
				m_recommendHeroIconPool.Allocate(out var _).UpdateEmptyIcon();
			}
		}
		m_recommendSingleHeroCapacity.text = string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_RecommendSingleCharCapacity), configDataJiuruSubLevelInfo.TeamCapacity);
		bool flag2 = _1 != null && _1.Count > 0;
		m_resetButtonStateCtrl.SetToUIStateExtra(flag2 ? "Normal" : "Gray");
		m_resetButton.SetActiveSafely(!flag);
	}

	public void UpdateButtonGroup(int _1, List<int> _1)
	{
		int num = _1.IndexOf(_1);
		m_nextLevelButton.SetActiveSafely(num < _1.Count - 1);
		m_preLevelButton.SetActiveSafely(num > 0);
	}
}
