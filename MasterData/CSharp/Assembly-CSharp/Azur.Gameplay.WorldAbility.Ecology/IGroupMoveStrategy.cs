using System.Collections.Generic;
using Lens.Framework;

namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IGroupMoveStrategy : IClass
{
	bool InitData(IEcologyMoveData data);

	void SetEnemyIds(IReadOnlyList<int> ids);

	void Stop();
}
