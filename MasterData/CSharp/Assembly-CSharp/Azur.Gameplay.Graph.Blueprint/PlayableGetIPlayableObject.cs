using Azur.Gameplay.WorldPlayable;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("通用玩法 获取玩法子对象", 0)]
[Category("世界/玩法")]
[Description("获取玩法子对象")]
public class PlayableGetIPlayableObject : BasePlayableObjNode
{
	private IPlayableObject m_CurPlayableObject;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		m_Out = AddFlowOutput("Out");
		AddValueOutput("Id", GetCurPlayableObjectId);
		AddValueOutput("Tag", GetCurPlayableObjectTag);
		AddValueOutput("Position", GetCurPlayableObjectPosition);
		AddValueOutput("Rotation", GetCurPlayableObjectRotation);
		AddValueOutput("WorldPosition", GetCurPlayableObjectWorldPosition);
		AddValueOutput("EntityId", GetCurPlayableObjectEntityId);
		AddValueOutput("Entity", GetCurPlayableObjectEntity);
		AddValueOutput("EnemyGroup", GetCurPlayableEnemyGroup);
		AddValueOutput("State", GetCurPlayableObjectState);
		AddValueOutput("Complete", GetCurPlayableObjectComplete);
	}

	protected override void OnStart()
	{
		ReGetCurPlayableObject();
	}

	protected override void OnStop()
	{
		m_CurPlayableObject = null;
	}

	private void OnFlowInput(Flow flow)
	{
		ReGetCurPlayableObject();
		m_Out.Call(flow);
	}

	private void ReGetCurPlayableObject()
	{
		m_CurPlayableObject = GetPlayableObject();
	}

	private IPlayableObject GetCurPlayableObject()
	{
		if (m_CurPlayableObject != null)
		{
			if (selectMode == EObjectSelectMode.Tag && m_CurPlayableObject.tag == subObjectTag.value)
			{
				return m_CurPlayableObject;
			}
			if (selectMode == EObjectSelectMode.Id && m_CurPlayableObject.id == subObjectId.value)
			{
				return m_CurPlayableObject;
			}
		}
		ReGetCurPlayableObject();
		return m_CurPlayableObject;
	}

	private int GetCurPlayableObjectId()
	{
		return GetCurPlayableObject()?.id ?? (-1);
	}

	private int GetCurPlayableObjectEntityId()
	{
		IPlayableObject curPlayableObject = GetCurPlayableObject();
		if (curPlayableObject != null && curPlayableObject.TryGetWorldEntity(out var entityHandle))
		{
			return entityHandle.entity.data.entityId;
		}
		return 0;
	}

	private EntityHandle GetCurPlayableObjectEntity()
	{
		IPlayableObject curPlayableObject = GetCurPlayableObject();
		if (curPlayableObject != null && curPlayableObject.TryGetWorldEntity(out var entityHandle))
		{
			return entityHandle;
		}
		return null;
	}

	private EnemyGroupUnit GetCurPlayableEnemyGroup()
	{
		IPlayableObject curPlayableObject = GetCurPlayableObject();
		if (curPlayableObject != null && curPlayableObject.TryGetEnemyGroupUnit(out var enemyGroupUnit))
		{
			return enemyGroupUnit;
		}
		return null;
	}

	private string GetCurPlayableObjectTag()
	{
		return GetCurPlayableObject()?.tag;
	}

	private Vector3 GetCurPlayableObjectPosition()
	{
		return GetCurPlayableObject()?.Pos ?? Vector3.zero;
	}

	private Vector3 GetCurPlayableObjectWorldPosition()
	{
		return GetCurPlayableObject()?.GetWorldPosition() ?? Vector3.zero;
	}

	private Vector3 GetCurPlayableObjectRotation()
	{
		IPlayableObject curPlayableObject = GetCurPlayableObject();
		if (curPlayableObject != null && curPlayableObject.TryGetWorldEntity(out var entityHandle))
		{
			return entityHandle.entity.data.transform.eulerAngles;
		}
		return Vector3.zero;
	}

	private int GetCurPlayableObjectState()
	{
		return GetCurPlayableObject()?.StateStep ?? 0;
	}

	private bool GetCurPlayableObjectComplete()
	{
		return GetCurPlayableObject()?.StateComplete ?? false;
	}
}
