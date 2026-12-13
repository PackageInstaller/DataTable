using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace ProjectU.BT;

public interface IPredictSkillAIAgent : ICastSkillAIAgent
{
	BattleGrid _0024qaC(int _1, int _1);

	bool _0024QaC(ref ActorSkillBase _1);

	bool _0024raC(List<SkillCastPreview> _1);

	bool _0024RaC(BattleGrid _1, ActorSkillBase _1, ref List<SkillCastPreview> _1);

	bool _0024saC(ActorSkillBase _1);
}
