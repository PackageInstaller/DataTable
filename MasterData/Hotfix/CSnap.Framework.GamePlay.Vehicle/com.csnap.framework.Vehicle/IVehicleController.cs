using CSnap.Math;

namespace com.csnap.framework.Vehicle;

public interface IVehicleController
{
	bool TryInitVehicleInfo();

	void VehicleInput(float2 input);

	void VehicleUpdate();

	void VehicleMoveUpdate();

	void AllWheelModelsUpdate();
}
