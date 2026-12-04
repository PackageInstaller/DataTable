using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SendCreateLaserInfoReliable : BaseReliableMsg
{
	public float3 startPoint;

	public float3 endPoint;

	public uint casterID;

	public uint ownerID;

	public int laserID;

	public bool bIsClientEntity;

	public uint NetOwnerID;

	public override void OnReset()
	{
		startPoint = float3.zero;
		endPoint = float3.zero;
		casterID = 0u;
		ownerID = 0u;
		laserID = 0;
		bIsClientEntity = false;
		NetOwnerID = 0u;
	}
}
