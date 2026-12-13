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

	public void UpdateView(BattleResultDataCollection _1)
	{
		ConfigDataMoziBossInfo configDataMoziBossInfo = ConfigDataLoader.Instance.GetConfigDataMoziBossInfo(_1.moziBossInfoId);
		ConfigDataMoziContent configDataMoziContent = ConfigDataLoader.Instance.GetConfigDataMoziContent(MoziRoadUITask.s_moziContentId);
		if (configDataMoziBossInfo == null)
		{
			m_canStart = false;
			return;
		}
		m_canStart = true;
		m_collection = _1;
		m_memberCountText.text = GetFormationCount().ToString();
		m_turnCountText.text = GetTurnCount().ToString();
		m_stepCountText.text = GetStepCount().ToString();
		m_aliveCountText.text = GetAliveCount().ToString();
		m_finalScoreText.text = _1.finalScore.ToString();
		m_coreTitleText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziScoreboardCoreName), ConfigDataUtils._0024MGb(configDataMoziContent.CoreTitleStrKey));
		m_skillTitleText.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_MoziScoreboardPartName), ConfigDataUtils._0024MGb(configDataMoziContent.SkillTitleStrKey));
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
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024gCd();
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
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024gCd();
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
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024gCd();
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
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024gCd();
				if (battleResultStatInfo != null)
				{
					return battleResultStatInfo._0024mEb(BattleStaticVar.hostUserId);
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

	private void OnUnitItemInit(GameObjectPool.PoolObjHolder _1)
	{
		BattleResultMoziItemIconUIController battleResultMoziItemIconUIController = GameObjectUtility.AddControllerToGameObject<BattleResultMoziItemIconUIController>(_1.obj);
		_1.AddComponent(battleResultMoziItemIconUIController);
	}
}
