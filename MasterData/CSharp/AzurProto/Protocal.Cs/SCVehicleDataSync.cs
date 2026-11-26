using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCVehicleDataSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "owned_vehicles")]
	public List<VehicleInfo> ownedVehicles { get; } = new List<VehicleInfo>();

	[ProtoMember(2, Name = "vehicle_roulette")]
	public ulong[] vehicleRoulettes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (VehicleInfo ownedVehicle in ownedVehicles)
		{
			if (ownedVehicle != null)
			{
				ProtoFactory.Recycle(ownedVehicle);
			}
		}
		ownedVehicles.Clear();
		vehicleRoulettes = null;
	}
}
