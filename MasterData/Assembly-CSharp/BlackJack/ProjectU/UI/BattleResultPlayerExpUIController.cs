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
			this.SetActiveSafely(_1: true);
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

	public void UpdateView(BattleResultDataCollection _1)
	{
		m_collection = _1;
		this.SetActiveSafely(_1: false);
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		int prePlayerLevel = _1.prePlayerLevel;
		int prePlayerExp = _1.prePlayerExp;
		int num = projectUPlayerContext.GamePlayer._0024uiD();
		int num2 = projectUPlayerContext.GamePlayer._0024viD();
		m_canStart = prePlayerLevel != num || prePlayerExp != num2;
		m_expCtrl.Ready(_1.prePlayerLevel, _1.prePlayerExp, projectUPlayerContext.GamePlayer._0024uiD(), projectUPlayerContext.GamePlayer._0024viD(), LevelExpUtility.GetPlayerMaxLevel());
	}

	private void OnLevelChanged(bool _1)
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
			CommonUITask.Instance.HandlePlayerLevelUp(projectUPlayerContext.GamePlayer._0024uiD(), OnPlayerLevelUpEnd);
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
