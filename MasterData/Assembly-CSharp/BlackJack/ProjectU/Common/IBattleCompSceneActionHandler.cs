using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSceneActionHandler : IBattleCompBase
{
	bool HasAction { get; }

	bool _0024vAd();

	void _0024VAd(ConfigDataBattleSceneActionInfo _1);

	void _0024wAd(int _1);

	void _0024WAd(List<int> _1);

	void _0024xAd();

	bool _0024UAd();
}
