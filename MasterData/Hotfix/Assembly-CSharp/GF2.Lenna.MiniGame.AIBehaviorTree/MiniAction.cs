using System;
using BehaviorDesigner.Runtime;
using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

namespace GF2.Lenna.MiniGame.AIBehaviorTree;

public abstract class MiniAction : BehaviorDesigner.Runtime.Tasks.Action
{
	protected GameObject gameObject;

	protected Transform transform;

	public GameObject GameObject
	{
		set
		{
			gameObject = value;
		}
	}

	protected T GetComponent<T>() where T : Component
	{
		return gameObject.GetComponent<T>();
	}

	protected Component GetComponent(Type type)
	{
		return gameObject.GetComponent(type);
	}

	protected void TryGetComponent<T>(out T component) where T : Component
	{
		gameObject.TryGetComponent<T>(out component);
	}

	protected void TryGetComponent(Type type, out Component component)
	{
		gameObject.TryGetComponent(type, out component);
	}

	protected GameObject GetDefaultGameObject(GameObject go)
	{
		if (!(go == null))
		{
			return go;
		}
		return gameObject;
	}

	public override void OnStart()
	{
		base.OnStart();
		gameObject = GetSharedValue<SharedGameObject>("MonsterObject").Value;
		transform = gameObject.transform;
	}

	protected T GetSharedValue<T>(string key) where T : SharedVariable
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAC*/;
	}
}
