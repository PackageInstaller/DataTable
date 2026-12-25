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

public class BattleResultMoziRoadScoreUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./UseItemGroup/Item", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_coreItemObj;

	[AutoBind("./ItemScoreGroup/List", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_unitItemPool;

	[AutoBind("./NumOfMembersGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_memberCountText;

	[AutoBind("./NumOfSurvivorsGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_aliveCountText;

	[AutoBind("./RoundsOfKillGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_turnCountText;

	[AutoBind("./NumOfRoundsActionGroup/LiveValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stepCountText;

	[AutoBind("./FinalTitleText/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_finalScoreText;

	[AutoBind("./UseItemGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_coreTitleText;

	[AutoBind("./ItemScoreGroup/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_skillTitleText;

	private bool m_canStart;

	private BattleResultDataCollection m_collection;

	private BattleResultMoziItemIconUIController m_coreItemCtrl;

	public override bool canStart => m_canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_coreItemCtrl = GameObjectUtility.AddControllerToGameObject<BattleResultMoziItemIconUIController>(m_coreItemObj);
		m_unitItemPool.Init(OnUnitItemInit);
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
		m_canStart = true;
		m_collection = p1;
		m_memberCountText.text = GetFormationCount().ToString();
		m_turnCountText.text = GetTurnCount().ToString();
		m_stepCountText.text = GetStepCount().ToString();
		m_aliveCountText.text = GetAliveCount().ToString();
		m_finalScoreText.text = p1.finalScore.ToString();
		m_coreTitleText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziScoreboardCoreName), ConfigDataUtils._0024Shb(configDataMoziContent.CoreTitleStrKey));
		m_skillTitleText.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_MoziScoreboardPartName), ConfigDataUtils._0024Shb(configDataMoziContent.SkillTitleStrKey));
		m_coreItemCtrl.UpdateCoreView(configDataMoziBossInfo.Core);
		m_unitItemPool.ReleaseAll();
		int[] array = new int[3] { configDataMoziBossInfo.Unit1, configDataMoziBossInfo.Unit2, configDataMoziBossInfo.Unit3 };
		for (int i = 0; i < array.Length; i++)
		{
			m_unitItemPool.FetchComponent<BattleResultMoziItemIconUIController>().UpdateUnitView(array[i]);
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
