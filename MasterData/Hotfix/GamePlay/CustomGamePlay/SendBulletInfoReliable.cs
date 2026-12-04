using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class SendBulletInfoReliable : BaseReliableMsg
{
	public uint BulletEntityId;

	public float3 Position;

	public bool bIsNeedDestory;

	public override void OnReset()
	{
		BulletEntityId = 0u;
		Position = float3.zero;
		bIsNeedDestory = false;
	}
}
