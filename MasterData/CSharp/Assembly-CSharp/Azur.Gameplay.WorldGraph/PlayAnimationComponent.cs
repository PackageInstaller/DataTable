using System;
using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.WorldGraph;

public class PlayAnimationComponent : IGraphOperateComponent, IClass
{
	private Dictionary<int, List<int>> m_SetAnimBoolToEntityIdDict = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> m_SetAnimIntToEntityIdDict = new Dictionary<int, List<int>>();

	private Dictionary<EGraphAnimOperateType, Action<GraphOwnerAnimSetParamBase>> m_OperateFuncDict = new Dictionary<EGraphAnimOperateType, Action<GraphOwnerAnimSetParamBase>>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public EOperateType GetOperateType()
	{
		return EOperateType.GraphAnim;
	}

	public void Init(GraphOperateData data)
	{
		m_OperateFuncDict.Add(EGraphAnimOperateType.SetBoolParam, SetAnimBoolParam);
		m_OperateFuncDict.Add(EGraphAnimOperateType.SetIntParam, SetAnimIntParam);
		m_OperateFuncDict.Add(EGraphAnimOperateType.ClearParam, ClearAnimParam);
	}

	public void SetParam(GraphOperateData data)
	{
		if (data is GraphOwnerAnimSetParamBase graphOwnerAnimSetParamBase && m_OperateFuncDict.TryGetValue(graphOwnerAnimSetParamBase.GraphAnimOperateType(), out var value))
		{
			value(graphOwnerAnimSetParamBase);
		}
	}

	public void OnReset()
	{
		ClearAnimBoolDict();
		ClearAnimIntDict();
		m_OperateFuncDict.Clear();
	}

	private void SetAnimIntParam(GraphOperateData param)
	{
		if (param is GraphOwnerAnimSetIntParam graphOwnerAnimSetIntParam)
		{
			SetAnimIntToEntityId(graphOwnerAnimSetIntParam.entityId, graphOwnerAnimSetIntParam.animKey, graphOwnerAnimSetIntParam.animInt);
		}
	}

	private void SetAnimBoolParam(GraphOperateData param)
	{
		if (param is GraphOwnerAnimSetBoolParam graphOwnerAnimSetBoolParam)
		{
			SetAnimBoolToEntityId(graphOwnerAnimSetBoolParam.entityId, graphOwnerAnimSetBoolParam.animKey, graphOwnerAnimSetBoolParam.animBool);
		}
	}

	private void ClearAnimParam(GraphOperateData param)
	{
		if (param is GraphOwnerAnimClearParam graphOwnerAnimClearParam)
		{
			ClearAnimBoolToEntityId(graphOwnerAnimClearParam.entityId);
			ClearAnimIntToEntityId(graphOwnerAnimClearParam.entityId);
		}
	}

	private void SetAnimBoolToEntityId(int entityId, int key, bool bl)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.entity != null)
		{
			entity.entity.data.animator.SetBool(key, bl);
			if (!m_SetAnimIntToEntityIdDict.TryGetValue(entityId, out var value))
			{
				value = new List<int>();
				m_SetAnimIntToEntityIdDict.Add(entityId, value);
			}
			if (!value.Contains(key))
			{
				value.Add(key);
			}
		}
	}

	private void SetAnimIntToEntityId(int entityId, int key, int value)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.entity != null)
		{
			entity.entity.data.animator.SetInteger(key, value);
			if (!m_SetAnimBoolToEntityIdDict.TryGetValue(entityId, out var value2))
			{
				value2 = new List<int>();
				m_SetAnimBoolToEntityIdDict.Add(entityId, value2);
			}
			if (!value2.Contains(key))
			{
				value2.Add(key);
			}
		}
	}

	private void ClearAnimBoolToEntityId(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.entity != null && m_SetAnimBoolToEntityIdDict.TryGetValue(entityId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				entity.entity.data.animator.SetBool(value.get_Item(i), value: false);
			}
		}
	}

	private void ClearAnimIntToEntityId(int entityId)
	{
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.entity != null && m_SetAnimIntToEntityIdDict.TryGetValue(entityId, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				entity.entity.data.animator.SetInteger(value.get_Item(i), 0);
			}
		}
	}

	private void ClearAnimBoolDict()
	{
		foreach (KeyValuePair<int, List<int>> item in m_SetAnimBoolToEntityIdDict)
		{
			EntityHandle entity = EntityManager.GetEntity(item.Key);
			if (entity != null && entity.entity != null)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					entity.entity.data.animator.SetBool(item.Value.get_Item(i), value: false);
				}
			}
		}
	}

	private void ClearAnimIntDict()
	{
		foreach (KeyValuePair<int, List<int>> item in m_SetAnimIntToEntityIdDict)
		{
			EntityHandle entity = EntityManager.GetEntity(item.Key);
			if (entity != null && entity.entity != null)
			{
				for (int i = 0; i < item.Value.Count; i++)
				{
					entity.entity.data.animator.SetInteger(item.Value.get_Item(i), 0);
				}
			}
		}
	}

	public GraphReturnData GetData(GraphGetParamData data)
	{
		return null;
	}

	public bool Operate(GraphOperateData data, ref GraphOperateReturnData returnData)
	{
		throw new NotImplementedException();
	}
}
