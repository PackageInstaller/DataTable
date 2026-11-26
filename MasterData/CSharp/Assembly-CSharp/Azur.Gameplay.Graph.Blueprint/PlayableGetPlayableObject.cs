using System;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Name("通用玩法 获取玩法子模块", 0)]
[Category("世界/玩法")]
[Description("获取玩法子模块，Index传入-1，会返回当前蓝图的子模块\n如果勾选了“使用Entity查找”，需要传入Entity对象")]
public class PlayableGetPlayableObject : WorldFlowNode
{
	private ValueInput<int> m_ValueIndex;

	private ValueInput<EntityHandle> m_ValueInputEntity;

	[Name("使用Entity查找", 0)]
	[GatherPortsCallback]
	public bool useInputEntity;

	private FlowOutput m_Out;

	private PlayableObject m_CurPlayableObject;

	private int m_CurPlayableObjectIndex = -100;

	private EntityHandle m_CurPlayableObjectEntity;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnFlowInput);
		if (useInputEntity)
		{
			m_ValueInputEntity = AddValueInput<EntityHandle>("Entity");
		}
		else
		{
			m_ValueIndex = AddValueInput<int>("Index");
		}
		m_Out = AddFlowOutput("Out");
		AddValueOutput("PlayableObject", () => GetCurPlayableObject());
		AddValueOutput("Index", GetCurPlayableObjectId);
		AddValueOutput("Position", GetCurPlayableObjectPosition);
		AddValueOutput("EntityId", GetCurPlayableObjectEntityId);
		AddValueOutput("Tag", GetCurPlayableObjectTag);
		AddValueOutput("Entity", () => GetCurPlayableObject()?.entityHandle);
		AddValueOutput("EnemyGroup", () => GetCurPlayableObject()?.enemyGroup);
		AddValueOutput("DataInt", GetCurPlayableObjectCustomDataInt);
		AddValueOutput("State", GetCurPlayableObjectState);
		AddValueOutput("Complete", GetCurPlayableObjectComplete);
	}

	private void OnFlowInput(Flow flow)
	{
		ReGetCurPlayableObject();
		if (m_CurPlayableObject != null)
		{
			m_Out.Call(flow);
		}
	}

	private void ReGetCurPlayableObject()
	{
		m_CurPlayableObject = null;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var playableObject);
		if (playableUnit == null)
		{
			return;
		}
		if (useInputEntity)
		{
			m_CurPlayableObjectEntity = m_ValueInputEntity.value;
			PlayableUnitHelper.GetEntityPlayableObject(m_CurPlayableObjectEntity.GetEntity<WorldEntity>(), out m_CurPlayableObject);
			return;
		}
		m_CurPlayableObjectIndex = m_ValueIndex.value;
		if (m_ValueIndex.value == -1)
		{
			m_CurPlayableObject = playableObject;
		}
		else
		{
			m_CurPlayableObject = playableUnit.FindPlayableObject(m_ValueIndex.value);
		}
		_ = m_CurPlayableObject;
	}

	private PlayableObject GetCurPlayableObject()
	{
		if (m_CurPlayableObject != null)
		{
			if (useInputEntity)
			{
				if (m_CurPlayableObjectEntity == m_ValueInputEntity.value)
				{
					return m_CurPlayableObject;
				}
			}
			else if (m_CurPlayableObjectIndex == m_ValueIndex.value)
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
		return GetCurPlayableObject()?.entityId ?? 0;
	}

	private string GetCurPlayableObjectTag()
	{
		PlayableObject curPlayableObject = GetCurPlayableObject();
		if (curPlayableObject != null)
		{
			return curPlayableObject.tag;
		}
		return "";
	}

	private Vector3 GetCurPlayableObjectPosition()
	{
		return GetCurPlayableObject()?.Pos ?? Vector3.zero;
	}

	private int GetCurPlayableObjectCustomDataInt()
	{
		return GetCurPlayableObject()?.CustomDataInt ?? 0;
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
