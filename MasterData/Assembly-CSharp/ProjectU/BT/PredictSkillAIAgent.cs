using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public class PredictSkillAIAgent : CastSkillAIAgent
{
	private BattleGrid m_selectGrid;

	private readonly IPredictSkillAIAgent m_impl;

	public void _set_m_selectGrid(BattleGrid p1)
	{
		m_selectGrid = p1;
	}

	public BattleGrid _get_m_selectGrid()
	{
		return m_selectGrid;
	}

	public BattleGrid GetBattleGrid(int p1, int p2)
	{
		return m_impl.GetBattleGrid(p1, p2);
	}

	public bool GetNextSkillFromNextTurnByAll(ref ActorSkillBase p1)
	{
		return m_impl.GetNextSkillFromNextTurnByAll(ref p1);
	}

	public bool GenerateCastPredictSkillCmd(List<SkillCastPreview> p1)
	{
		return m_impl.GenerateCastPredictSkillCmd(p1);
	}

	public bool CanCastNextTurnSkill(BattleGrid p1, ActorSkillBase p2, ref List<SkillCastPreview> p3)
	{
		return m_impl.CanCastNextTurnSkill(p1, p2, ref p3);
	}

	public bool IsPredictSkill(ActorSkillBase p1)
	{
		return m_impl.IsPredictSkill(p1);
	}

	public PredictSkillAIAgent(string p1, IPredictSkillAIAgent p2)
		: base(p1, p2)
	{
		m_impl = p2;
	}

	public override void ResetState()
	{
		base.ResetState();
		_set_m_selectGrid(null);
	}
}
