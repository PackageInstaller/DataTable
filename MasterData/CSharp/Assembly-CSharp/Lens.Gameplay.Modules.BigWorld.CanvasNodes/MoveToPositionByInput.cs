using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/模拟摇杆移动")]
[Description("命令该单位向指定坐标做模拟摇杆的移动")]
[Name("模拟摇杆移动", 0)]
[Icon("WheelchairMove", false, "")]
public class MoveToPositionByInput : ActionTask
{
	public enum EMoveType
	{
		[InspectorName("移向目标移动")]
		TargetEntity,
		[InspectorName("基于自身镜头移动")]
		CameraForward,
		[InspectorName("指定坐标移动")]
		TargetPos
	}

	[Name("移动类型", 0)]
	public EMoveType MoveType;

	[Name("Entity", 0)]
	[ShowIf("MoveType", 0, false)]
	public BBParameter<EntityWrap> TargetEntity;

	[Name("目标位置向自己偏移(米)时停止", 0)]
	[ShowIf("MoveType", 0, false)]
	public BBParameter<float> Offset;

	[Name("目标位置向自己偏移(米)时停止", 0)]
	[ShowIf("MoveType", 2, false)]
	public BBParameter<float> PosOffset;

	[Name("偏移方向", 0)]
	[ShowIf("MoveType", 1, false)]
	public BBParameter<Vector3> ForwardOffset;

	[Name("移动时间", 0)]
	[ShowIf("MoveType", 1, false)]
	public BBParameter<float> MoveTime;

	private Vector2 _targetDir = Vector2.zero;

	private Transform _cameraTransform;

	private float _offsetDistance;

	private float _moveTime;

	protected override void OnExecute()
	{
		_offsetDistance = -1f;
		switch (MoveType)
		{
		case EMoveType.TargetEntity:
			_offsetDistance = ((Offset.value != 0f) ? Offset.value : 1f);
			break;
		case EMoveType.TargetPos:
			_offsetDistance = ((PosOffset.value != 0f) ? PosOffset.value : 1f);
			break;
		}
		_moveTime = ((MoveType == EMoveType.TargetEntity) ? (-1f) : MoveTime.value);
		_cameraTransform = CameraManager.mainCamera.transform;
		WalkMoveUtility.TrySetupMainControlRunState(entity);
		entity.GetEntity<HeroEntity>()?.handler.onHeroAutoFightModeChange.Add(OnAutoFightModeChange);
	}

	protected override void OnUpdate()
	{
		if (_offsetDistance > 0f)
		{
			MoveToTarget();
		}
		else if (_moveTime > 0f)
		{
			MoveWithCamera();
		}
		else
		{
			EndAction(success: false);
		}
	}

	private void MoveToTarget()
	{
		Vector3 direction = GetDirection();
		if (direction == Vector3.zero || direction.magnitude <= Offset.value)
		{
			EndAction();
		}
		else
		{
			Move(direction);
		}
	}

	private void MoveWithCamera()
	{
		_moveTime -= TimeManager.globalDeltaTime;
		Move(ForwardOffset.value);
		if (_moveTime <= 0f)
		{
			EndAction();
		}
	}

	private void Move(Vector3 dir)
	{
		Vector3 vector = Quaternion.Euler(0f, _cameraTransform.rotation.eulerAngles.y, 0f) * Vector3.forward;
		Vector3 vector2 = Vector3.Cross(vector, dir);
		float x = Vector3.Angle(vector, dir);
		_targetDir.x = ((vector2.y > 1f) ? 1 : ((vector2.y < -1f) ? (-1) : 0));
		_targetDir.y = ((!(math.abs(x) > 90f)) ? 1 : (-1));
		if (EntityManager.ControllingEntity.entity.data.entityId == entity.entity.data.entityId)
		{
			EntityManager.GetPlayer(entity.GetData<AliveData>().playerId).GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(_targetDir);
		}
		else
		{
			entity.GetEntity<AliveEntity>().state.globalData.movementInput = _targetDir;
		}
	}

	protected override void OnStop()
	{
		if (EntityManager.ControllingEntity.entity.data.entityId == entity.entity.data.entityId)
		{
			EntityManager.GetPlayer(entity.GetData<AliveData>()?.playerId ?? 0)?.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(Vector2.zero);
		}
		entity.GetEntity<AliveEntity>().state.globalData.movementInput = Vector2.zero;
		entity.GetEntity<HeroEntity>()?.handler.onHeroAutoFightModeChange.Remove(OnAutoFightModeChange);
	}

	private void OnAutoFightModeChange(bool isOpen)
	{
		if (!isOpen)
		{
			if (EntityManager.ControllingEntity.entity.data.entityId == entity.entity.data.entityId)
			{
				EntityManager.GetPlayer(entity.GetData<AliveData>()?.playerId ?? 0)?.GetEntity<PlayerEntity>().data.SetPlayerMoveAxis(Vector2.zero);
			}
			entity.GetEntity<AliveEntity>().state.globalData.movementInput = Vector2.zero;
		}
	}

	private Vector3 GetDirection()
	{
		Vector3 zero = Vector3.zero;
		Vector3 position = entity.GetEntity<AliveEntity>().transform.position;
		AliveEntity aliveEntity = TargetEntity.value.entity.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return zero;
		}
		zero = aliveEntity.transform.position - position;
		zero.y = 0f;
		return zero;
	}
}
