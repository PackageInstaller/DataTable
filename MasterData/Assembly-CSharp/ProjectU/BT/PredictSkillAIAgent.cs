using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public class PredictSkillAIAgent : CastSkillAIAgent
{
	private BattleGrid m_selectGrid;

	private readonly IPredictSkillAIAgent m_impl;

	public void _set_m_selectGrid(BattleGrid _1)
	{
		m_selectGrid = _1;
	}

	public BattleGrid _get_m_selectGrid()
	{
		return m_selectGrid;
	}

	public BattleGrid GetBattleGrid(int _1, int _1)
	{
		return m_impl._0024qaC(_1, _1);
	}

	public bool GetNextSkillFromNextTurnByAll(ref ActorSkillBase _1)
	{
		return m_impl._0024QaC(ref _1);
	}

	public bool GenerateCastPredictSkillCmd(List<SkillCastPreview> _1)
	{
		return m_impl._0024raC(_1);
	}

	public bool CanCastNextTurnSkill(BattleGrid _1, ActorSkillBase _1, ref List<SkillCastPreview> _1)
	{
		return m_impl._0024RaC(_1, _1, ref _1);
	}

	public bool IsPredictSkill(ActorSkillBase _1)
	{
		return m_impl._0024saC(_1);
	}

	public PredictSkillAIAgent(string _1, IPredictSkillAIAgent _1)
		: base(_1, _1)
	{
		m_impl = _1;
	}

	public override void ResetState()
	{
		base.ResetState();
		_set_m_selectGrid(null);
	}
}
