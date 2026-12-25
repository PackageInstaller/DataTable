using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorAchievement
{
	void _0024KLd(int p1);

	IEnumerable<ILBStaticActorProcessingAchievement> _0024lLd();

	IEnumerable<ILBStaticActorProcessingAchievement> _0024LLd(CharacterAchievementType p1);

	ILBStaticActorProcessingAchievement _0024mLd(int p1);

	void _0024MLd();

	bool _0024nLd(int p1);

	int _0024NLd();

	void _0024oLd(int p1, GameFunctionType p2, string p3);

	bool _0024OLd(int p1, int p2 = 0);

	bool _0024pLd(int p1);

	bool _0024PLd();

	bool _0024qLd(int p1);
}
