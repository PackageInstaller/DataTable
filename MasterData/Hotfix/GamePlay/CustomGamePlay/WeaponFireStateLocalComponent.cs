using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

[Game]
public class WeaponFireStateLocalComponent : BaseComponent
{
	internal float CurrentMainStateElapseTime;

	internal uint CurrentMainStateFrame;

	public EWeaponMainStateType SyncMainStateTypeId;

	internal uint m_BeginFireFrame;

	public float lastFireStateEndTime;

	public bool hasReloadedAmmo;

	public bool StartFireDownInState;

	public bool IsEmptyReload;

	public float3 bulletMoveEndPoint;

	public bool bHasRotationMoveDuringFireState;

	public float3 LastMove_CamRot;

	public bool bAutoAimEtcHappenedDuringFireState;

	public bool IsJustAfterAds;

	public override void OnReset()
	{
		CurrentMainStateElapseTime = 0f;
		CurrentMainStateFrame = 0u;
		SyncMainStateTypeId = EWeaponMainStateType.WS_Active;
		m_BeginFireFrame = 0u;
		hasReloadedAmmo = false;
		StartFireDownInState = false;
		bHasRotationMoveDuringFireState = false;
		bAutoAimEtcHappenedDuringFireState = false;
		IsEmptyReload = false;
		IsJustAfterAds = false;
	}
}
