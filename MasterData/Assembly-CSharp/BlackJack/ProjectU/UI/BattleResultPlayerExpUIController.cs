using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BattleResultPlayerExpUIController : BattleResultProcessUIController
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private FillAmountController m_expCtrl;

	private bool m_needShowLevelUp;

	private bool m_playerLevelUpEnd;

	private bool m_canStart;

	private BattleResultDataCollection m_collection;

	public override bool canStart => m_canStart;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_expCtrl.funcOnGetMaxValue = LevelExpUtility.GetPlayerLevelExp;
		m_expCtrl.actionOnIdChanged = OnLevelChanged;
		m_expCtrl.actionOnEnd = OnExpChangeEnd;
	}

	protected override void OnBeforeStartProcess()
	{
		if (m_collection.battleType != BattleType.BattleType_XiyouStory && m_collection.battleType != BattleType.BattleType_XiyouStoryBoss && m_collection.battleType != BattleType.BattleType_XiyouBoss)
		{
			this.SetActiveSafely(p2: true);
			base.OnBeforeStartProcess();
		}
	}

	protected override void OnStartProcess()
	{
		m_expCtrl.Play(1f);
	}

	protected override void OnSkipProcess()
	{
		m_needShowLevelUp = false;
		m_expCtrl.ImmediateEnd();
	}

	public void UpdateView(BattleResultDataCollection p1)
	{
		m_collection = p1;
		this.SetActiveSafely(p2: false);
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		int prePlayerLevel = p1.prePlayerLevel;
		int prePlayerExp = p1.prePlayerExp;
		int num = projectUPlayerContext.GamePlayer._0024wjD();
		int num2 = projectUPlayerContext.GamePlayer._0024xjD();
		m_canStart = prePlayerLevel != num || prePlayerExp != num2;
		m_expCtrl.Ready(p1.prePlayerLevel, p1.prePlayerExp, projectUPlayerContext.GamePlayer._0024wjD(), projectUPlayerContext.GamePlayer._0024xjD(), LevelExpUtility.GetPlayerMaxLevel());
	}

	private void OnLevelChanged(bool p1)
	{
		if (!Singleton<BattleManager>.Instance.IsActiveContinuousBattle)
		{
			m_needShowLevelUp = true;
		}
	}

	private void OnExpChangeEnd()
	{
		if (m_needShowLevelUp)
		{
			ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
			CommonUITask.Instance.HandlePlayerLevelUp(projectUPlayerContext.GamePlayer._0024wjD(), OnPlayerLevelUpEnd);
		}
		TryEnd();
	}

	private void OnPlayerLevelUpEnd()
	{
		m_playerLevelUpEnd = true;
		TryEnd();
	}

	private void TryEnd()
	{
		if (!m_needShowLevelUp || m_playerLevelUpEnd)
		{
			End();
		}
	}
}
