using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.BigWorld;

public interface IMountStrategy
{
	Lens.Gameplay.Modules.BigWorld.PlayableAnimator.PlayableAnimator animator { get; }

	Fsm state { get; }

	void Initialize(MountEntity entity);

	void InitCom();

	UniTask InitSystem(CancellationToken? token = null);

	void SetHeroEntity(EntityHandle entity);

	void FlyChangeSet();

	void ChangeMountStatus(WorldMapPlayerMountStatusType mountStatus, bool force = false);

	void DismountCheck();

	void PlaySolveEffectEx(float solveTime, float delaySolveTime, bool show);

	void EnterRide();

	void AttachSaddle();

	void EnterRideSetRider();

	void RideOffSetRider();

	void RideOff();

	void LeaveRide();

	void ReplaceLeaveMount(MountEntity next, WorldMapPlayerMountStatusType mountStatusType);

	void ForceEnterRide();

	void SetSelfColliderActive(bool active);

	void PlayerStateChangeEvent(EExternalEventType eventType, MountStateChangeEventArgs args = null);
}
