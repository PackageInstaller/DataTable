using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultYunNiScoreUIController : BattleResultProcessUIController
{
	private GameObjectPoolIns m_recommondHeroPool = new GameObjectPoolIns();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./UseItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_coreItemObj;

	[AutoBind("./ItemScoreGroup/List", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_unitItemPool;

	[AutoBind("./NumGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_memberAndAliveCountText;

	[AutoBind("./RoundsOfKillGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_turnCountText;

	[AutoBind("./NumOfRoundsActionGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stepCountText;

	[AutoBind("./FinalTitleText/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_finalScoreText;

	[AutoBind("./FinalTitleText/AddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_extraScoreText;

	[AutoBind("./UseItemGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_coreTitleText;

	[AutoBind("./ItemScoreGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillTitleText;

	[AutoBind("./RecommendGroup/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroRoot;

	[AutoBind("./RecommendGroup/ScrollView/Viewport/Content/Item", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_heroIconObj;

	private bool m_canStart;

	private BattleResultDataCollection m_collection;

	private BattleResultMoziItemIconUIController m_coreItemCtrl;

	public override bool canStart => m_canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_coreItemCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultMoziItemIconUIController>(m_coreItemObj);
		m_unitItemPool.Init(OnUnitItemInit);
		m_recommondHeroPool.Setup(m_heroIconObj, m_heroRoot);
		m_heroIconObj.SetActiveSafely(p2: false);
	}

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(p1.moziBossInfoId);
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId);
		if (configDataMoziBossInfo == null)
		{
			m_canStart = false;
			return;
		}
		List<int> recommendHeroList = MoziRoadUtils.GetRecommendHeroList(configDataMoziBossInfo.ContentId);
		List<int> formationList = GetFormationList();
		List<int> list = new List<int>();
		int num = 0;
		foreach (int item in recommendHeroList)
		{
			ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossRecommendCharacterInfo(item);
			if (formationList.Contains(configDataMoziBossRecommendCharacterInfo.CharId))
			{
				list.Add(item);
				num += configDataMoziBossRecommendCharacterInfo.ScoreOfReward;
			}
		}
		m_canStart = true;
		m_collection = p1;
		m_memberAndAliveCountText.text = $"{GetAliveCount()}/{GetFormationCount()}";
		m_turnCountText.text = GetTurnCount().ToString();
		m_stepCountText.text = GetStepCount().ToString();
		m_finalScoreText.text = p1.finalScore.ToString();
		m_extraScoreText.text = $"+{num.ToString()}";
		m_coreTitleText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziScoreboardCoreName), ConfigDataUtils._0024Shb(configDataMoziContent.CoreTitleStrKey));
		m_skillTitleText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziScoreboardPartName), ConfigDataUtils._0024Shb(configDataMoziContent.SkillTitleStrKey));
		m_coreItemCtrl.UpdateCoreView(configDataMoziBossInfo.Core);
		m_unitItemPool.ReleaseAll();
		int[] array = new int[3] { configDataMoziBossInfo.Unit1, configDataMoziBossInfo.Unit2, configDataMoziBossInfo.Unit3 };
		for (int i = 0; i < array.Length; i++)
		{
			m_unitItemPool.FetchComponent<BattleResultMoziItemIconUIController>().UpdateUnitView(array[i]);
		}
		m_recommondHeroPool.Deactive();
		foreach (int item2 in list)
		{
			bool p2 = false;
			GameObject gameObject = m_recommondHeroPool.Allocate(out p2);
			Image component = gameObject.transform.Find("Image").GetComponent<Image>();
			Image component2 = gameObject.transform.Find("IconImage").GetComponent<Image>();
			Text component3 = gameObject.transform.Find("Text").GetComponent<Text>();
			Text component4 = gameObject.transform.Find("Text1").GetComponent<Text>();
			ConfigDataMoziBossRecommendCharacterInfo configDataMoziBossRecommendCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataMoziBossRecommendCharacterInfo(item2);
			UIUtility.SetSmallHeadIcon(component2, component, configDataMoziBossRecommendCharacterInfo2.CharId);
			component3.SetTextSafely($"+{configDataMoziBossRecommendCharacterInfo2.ScoreOfReward}");
			component4.SetTextSafely($"+{configDataMoziBossRecommendCharacterInfo2.ScoreOfReward}");
			component3.SetActiveSafely(configDataMoziBossRecommendCharacterInfo2.IsSpecial);
			component4.SetActiveSafely(!configDataMoziBossRecommendCharacterInfo2.IsSpecial);
		}
	}

	private int GetTurnCount()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo.m_battleTurnCount;
				}
			}
		}
		return 0;
	}

	private int GetStepCount()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo.m_actionCount;
				}
			}
		}
		return 0;
	}

	private int GetDeadCount()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo.m_deadAttackerCharIds.Count;
				}
			}
		}
		return 0;
	}

	private int GetFormationCount()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo._0024sfb(BattleStaticVar.hostUserId);
				}
			}
		}
		return 0;
	}

	private int GetAliveCount()
	{
		return GetFormationCount() - GetDeadCount();
	}

	private List<int> GetFormationList()
	{
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo._0024Rfb(BattleStaticVar.hostUserId).ToList();
				}
			}
		}
		return new List<int>();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}

	private void OnUnitItemInit(GameObjectPool.PoolObjHolder p1)
	{
		BattleResultMoziItemIconUIController p2 = GameObjectUtility.AddControllerToGameObject<BattleResultMoziItemIconUIController>(p1.obj);
		p1.AddComponent(p2);
	}
}
