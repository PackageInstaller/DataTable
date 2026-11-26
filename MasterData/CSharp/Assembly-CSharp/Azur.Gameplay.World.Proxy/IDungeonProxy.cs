using Azur.Gameplay.Core;

namespace Azur.Gameplay.World.Proxy;

public interface IDungeonProxy
{
	int GetDungeonId();

	void UpdateBlackboardValue(VarList data);
}
