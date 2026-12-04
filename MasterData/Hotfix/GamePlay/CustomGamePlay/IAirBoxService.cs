using CSnap.Core;

namespace CustomGamePlay;

public interface IAirBoxService : IService
{
	void OpenFixedAirBox(World _world);

	void CloseFixedAirBox(World _world);

	bool OpenDynamicAirBox(World _world, int _groupId);

	void CloseDynamicAirBox(World _world, int _groupId);

	void OpenForceDynamicAirBox(World _world, int _groupId);

	void OpenForceDynamicAirBox(World _world, ForceAirBoxData _forceData);

	void CloseAll(World _world);
}
