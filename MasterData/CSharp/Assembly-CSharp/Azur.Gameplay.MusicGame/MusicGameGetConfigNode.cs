using System.Collections.Generic;
using Azur.Gameplay.Graph.Blueprint;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.MusicGame;

[Name("音乐节奏玩法 获取玩法配置", 0)]
[Category("世界/玩法")]
[Description("音乐节奏玩法 获取玩法配置, 专用获取配置")]
public class MusicGameGetConfigNode : WorldFlowNode
{
	private ValueInput<EntityHandle> m_PlayerEntity;

	protected override void RegisterPorts()
	{
		m_PlayerEntity = AddValueInput<EntityHandle>("玩家Entity");
		AddValueOutput("玩家旋转角度", GetRotateAngle);
		AddValueOutput("玩家旋转角度向量", GetRotateAngleVec);
		AddValueOutput("移动目标Entity", GetMoveTargetEntity);
		AddValueOutput("移动目标坐标", GetMoveTargetPosition);
		AddValueOutput("注视目标", GetLookAtTarget);
		AddValueOutput("相机位置", GetCameraPos);
		AddValueOutput("结算相机位置", GetResultCameraPos);
		AddValueOutput("结算相机注视目标", GetResultLookAtTarget);
	}

	private bool GetEntityByPlayableTag(string objTag, out EntityHandle entityHandle)
	{
		entityHandle = null;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return false;
		}
		List<PlayableObject> list = playableUnit.FindPlayableObjects(objTag);
		if (list.Count > 0)
		{
			entityHandle = list.get_Item(0)?.entityHandle;
		}
		if (entityHandle != null)
		{
			return entityHandle.IsValid();
		}
		return false;
	}

	private float GetRotateAngle()
	{
		EntityHandle value = m_PlayerEntity.value;
		if (value == null || !value.IsValid())
		{
			return 0f;
		}
		if (!GetEntityByPlayableTag("movePos", out var entityHandle))
		{
			return 0f;
		}
		Vector3 worldEulerAngles = value.entity.transform.worldEulerAngles;
		return entityHandle.entity.transform.worldEulerAngles.y - worldEulerAngles.y;
	}

	private Vector3 GetRotateAngleVec()
	{
		EntityHandle value = m_PlayerEntity.value;
		if (value == null || !value.IsValid())
		{
			return Vector3.zero;
		}
		if (!GetEntityByPlayableTag("movePos", out var entityHandle))
		{
			return Vector3.zero;
		}
		_ = value.entity.transform.worldEulerAngles;
		return new Vector3(0f, entityHandle.entity.transform.worldEulerAngles.y, 0f);
	}

	private EntityHandle GetMoveTargetEntity()
	{
		if (GetEntityByPlayableTag("movePos", out var entityHandle))
		{
			return entityHandle;
		}
		return null;
	}

	private Vector3 GetMoveTargetPosition()
	{
		if (GetEntityByPlayableTag("movePos", out var entityHandle))
		{
			return entityHandle.entity.transform.position;
		}
		return Vector3.zero;
	}

	private Transform GetLookAtTarget()
	{
		if (GetEntityByPlayableTag("cameraTarget", out var entityHandle))
		{
			return entityHandle.entity.transform?.GetRawTransform();
		}
		return null;
	}

	private Transform GetCameraPos()
	{
		if (GetEntityByPlayableTag("cameraPos", out var entityHandle))
		{
			return entityHandle.entity.transform?.GetRawTransform();
		}
		return null;
	}

	private EntityHandle GetCameraPosEntity()
	{
		if (GetEntityByPlayableTag("cameraPos", out var entityHandle))
		{
			return entityHandle;
		}
		return null;
	}

	private Transform GetResultCameraPos()
	{
		if (GetEntityByPlayableTag("resultCameraPos", out var entityHandle))
		{
			return entityHandle.entity.transform?.GetRawTransform();
		}
		return null;
	}

	private Transform GetResultLookAtTarget()
	{
		if (GetEntityByPlayableTag("resultCameraTarget", out var entityHandle))
		{
			return entityHandle.entity.transform?.GetRawTransform();
		}
		return null;
	}
}
