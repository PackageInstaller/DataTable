using System.Collections.Generic;

namespace Azur.Gameplay.WorldAbility.Ecology;

public interface IEcologyGroupActionData
{
	int GetEcologyId();

	void SetEcologyId(int id);

	IReadOnlyList<int> GetEnemyIds();

	void SetEnemyIds(IReadOnlyList<int> ids);
}
