using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public interface IPredictSkillAIAgent : ICastSkillAIAgent
{
	BattleGrid _0024uVc(int _1, int _1);

	bool _0024UVc(ref ActorSkillBase _1);

	bool _0024vVc(List<SkillCastPreview> _1);

	bool _0024VVc(BattleGrid _1, ActorSkillBase _1, ref List<SkillCastPreview> _1);

	bool _0024wVc(ActorSkillBase _1);
}
