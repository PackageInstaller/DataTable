using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;

namespace BlackJack.ProjectU.Battle;

public abstract class ModeOfActionBase : ModeBase
{
	protected BattleModeHandler m_modeHandler;

	protected Grid2D m_clickGrid;

	protected void FuncOfConfirm()
	{
		if (m_modeHandler == null)
		{
			Debug.LogErrorFormat("[Error] m_modeHandler == null: {0}", m_modeHandler == null);
			return;
		}
		if (m_modeHandler.ActionActor == null)
		{
			Debug.LogErrorFormat("[Error] m_modeHandler.ActionActor == null: {0}", m_modeHandler.ActionActor == null);
			m_modeHandler.TryToClosePreBattleActorInfo();
			m_modeHandler.SetUIState2Default();
			return;
		}
		if (!m_modeHandler.ActionActor._0024rub(m_clickGrid))
		{
			Debug.LogError("[Error] 普攻释放技能失败 CharacterId: " + m_modeHandler.ActionActor.CharacterId);
			m_modeHandler.TryToClosePreBattleActorInfo();
			m_modeHandler.SetUIState2Default();
			return;
		}
		Debug.Log(string.Format("[BattleAction] {0} ({3}_{4}) start cast NormalSkill, RawLocation {1}, TargetGrid: {2}", m_modeHandler.ActionActor.Name, m_modeHandler.ActionActor.RawLocation, m_clickGrid, m_modeHandler.ActionActor.CharacterId, m_modeHandler.ActionActor.ActorId));
		BattlePerformUITask.Instance.ShowOrHideActorSignState(p1: false);
		m_modeHandler.ActionEnd(p1: false);
		m_modeHandler.IsCanClickGridToMove = true;
	}

	protected void FuncOfCancel()
	{
		if (m_modeHandler != null)
		{
			m_modeHandler.SetCommonButtonState(BattleUILayoutEnum.Actor_Skill);
			m_modeHandler.IsCanClickGridToMove = true;
		}
	}

	protected bool CanUseNormalSkill(BattleActorInfo p1)
	{
		if (p1 == null || p1.NormalSkill == null)
		{
			return false;
		}
		int p2;
		return p1.NormalSkill._0024bTC(out p2);
	}
}
