using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public interface IGameAntiCheatEventHandler : IResetable
{
	void Initialize();

	void ProcessAntiEvent(World world, GameAntiCheatDetailComponent comp);
}
