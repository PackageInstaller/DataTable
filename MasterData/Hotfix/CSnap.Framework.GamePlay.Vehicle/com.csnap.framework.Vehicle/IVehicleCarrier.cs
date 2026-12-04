using CSnap.Math;

namespace com.csnap.framework.Vehicle;

public interface IVehicleCarrier
{
	uint CheckRoelOverlap();

	float3 GetCurrentVehiclePosition();

	float3 GetCurrentVehicleRotation();
}
