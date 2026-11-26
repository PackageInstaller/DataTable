using Azur.Gameplay.World.Service.Map;

namespace Azur.Gameplay.Units.World;

public interface IServerPresenceStateHandler
{
	void SetServerPresenceState(ulong agentUid, ESvrObjPresenceState state, int objIndex = -1);
}
