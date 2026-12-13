using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IStaticActorAchievement
{
	void _0024IKd(int _1);

	IEnumerable<ILBStaticActorProcessingAchievement> _0024jKd();

	IEnumerable<ILBStaticActorProcessingAchievement> _0024JKd(CharacterAchievementType _1);

	ILBStaticActorProcessingAchievement _0024kKd(int _1);

	void _0024KKd();

	bool _0024lKd(int _1);

	int _0024LKd();

	void _0024mKd(int _1, GameFunctionType _1, string _1);

	bool _0024MKd(int _1, int _1 = 0);

	bool _0024nKd(int _1);

	bool _0024NKd();

	bool _0024oKd(int _1);
}
