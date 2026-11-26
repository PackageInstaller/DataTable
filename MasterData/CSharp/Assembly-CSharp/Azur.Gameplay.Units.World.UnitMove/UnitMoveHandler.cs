using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Framework;

namespace Azur.Gameplay.Units.World.UnitMove;

public class UnitMoveHandler : IClass
{
	private bool m_IsUpdating;

	private List<BaseSteeringBehaviour> m_SteeringBehaviours = new List<BaseSteeringBehaviour>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int ID { get; private set; }

	public WorldUnit Owner { get; private set; }

	public void OnReset()
	{
		foreach (BaseSteeringBehaviour steeringBehaviour in m_SteeringBehaviours)
		{
			ClassManager.Free(steeringBehaviour);
		}
		m_SteeringBehaviours.Clear();
		Owner = null;
		ID = 0;
		m_IsUpdating = false;
	}

	public void Bind(int id, WorldUnit owner)
	{
		ID = id;
		Owner = owner;
	}

	public void AddBehaviour<T>(VarList varList = null) where T : BaseSteeringBehaviour
	{
		T val = ClassManager.Get<T>();
		val.Init(Owner, varList);
		m_SteeringBehaviours.Add(val);
	}

	public T GetBehaviour<T>() where T : BaseSteeringBehaviour
	{
		return m_SteeringBehaviours.Find((BaseSteeringBehaviour x) => x is T) as T;
	}

	public void Update(UnitMoveState moveState, float deltaTime)
	{
		if (!m_IsUpdating)
		{
			for (int i = 0; i < m_SteeringBehaviours.Count; i++)
			{
				m_SteeringBehaviours.get_Item(i).Start();
			}
			m_IsUpdating = true;
		}
		for (int j = 0; j < m_SteeringBehaviours.Count; j++)
		{
			m_SteeringBehaviours.get_Item(j).Update(moveState, deltaTime);
		}
	}

	public bool IsFinished()
	{
		for (int i = 0; i < m_SteeringBehaviours.Count; i++)
		{
			if (m_SteeringBehaviours.get_Item(i).IsFinished())
			{
				return true;
			}
		}
		return false;
	}
}
