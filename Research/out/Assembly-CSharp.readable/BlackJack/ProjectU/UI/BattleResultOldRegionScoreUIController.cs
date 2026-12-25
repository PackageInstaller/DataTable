using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleResultOldRegionScoreUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./TeamPowerGroup/ScoreAddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_memberCountText;

	[AutoBind("./LiveCountGroup/ScoreAddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_turnCountText;

	[AutoBind("./KillScoreGroup/ScoreAddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stepCountText;

	[AutoBind("./RoundScoreGroup/ScoreAddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_aliveText;

	[AutoBind("./FinalTitleText/FinalScoreText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_finalScoreText;

	[AutoBind("./YingLingRenShu", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_relicGo;

	[AutoBind("./YingLingRenShu/ScoreAddText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_relicActorNumText;

	private bool m_canStart;

	private BattleResultDataCollection m_collection;

	public override bool canStart => m_canStart;

	protected override void OnStartProcess()
	{
		End();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_canStart = true;
		m_collection = p1;
		m_memberCountText.text = GetFormationCount().ToString();
		m_turnCountText.text = GetAliveCount().ToString();
		m_stepCountText.text = GetTurnCount().ToString();
		m_aliveText.text = GetStepCount().ToString();
		m_finalScoreText.text = p1.finalScore.ToString();
		m_relicGo.SetActiveSafely(p2: false);
		if (p1.battleType == BattleType.BattleType_GDTribulation)
		{
			m_relicGo.SetActiveSafely(p2: true);
			m_relicActorNumText.SetTextSafely(GetRelicActorCount());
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

	private int GetRelicActorCount()
	{
		int num = 0;
		if (Singleton<BattleManager>.HasInstance)
		{
			BattleBase mainBattle = Singleton<BattleManager>.Instance.mainBattle;
			if (mainBattle != null)
			{
				BattleResultStatInfo battleResultStatInfo = mainBattle._0024iDd();
				if (battleResultStatInfo != null)
				{
					if (!m_collection.GetIntParam("entryId", out var p))
					{
						return num;
					}
					foreach (int item in battleResultStatInfo._0024Rfb(BattleStaticVar.hostUserId))
					{
						if (GDTribulationMainUtil.IsSPCharacter(p, item))
						{
							num++;
						}
					}
				}
			}
		}
		return num;
	}

	private int GetAliveCount()
	{
		return GetFormationCount() - GetDeadCount();
	}

	public void PlayShow()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
	}
}
