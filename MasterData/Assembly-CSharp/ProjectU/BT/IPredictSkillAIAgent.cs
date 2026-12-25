using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public interface IPredictSkillAIAgent : ICastSkillAIAgent
{
	BattleGrid GetBattleGrid(int p1, int p2);

	bool GetNextSkillFromNextTurnByAll(ref ActorSkillBase p1);

	bool GenerateCastPredictSkillCmd(List<SkillCastPreview> p1);

	bool CanCastNextTurnSkill(BattleGrid p1, ActorSkillBase p2, ref List<SkillCastPreview> p3);

	bool IsPredictSkill(ActorSkillBase p1);
}
