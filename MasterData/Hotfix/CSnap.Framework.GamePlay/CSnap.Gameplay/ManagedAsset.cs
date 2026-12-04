using System;
using UnityEngine;

namespace CSnap.Gameplay;

public class ManagedAsset : MonoBehaviour
{
	private GameObjectPool m_Pool;

	private Action _onDespawnCallback;

	public GameObjectPool Pool => m_Pool;

	public Action OnDespawnCallback
	{
		get
		{
			return _onDespawnCallback;
		}
		set
		{
			_onDespawnCallback = value;
		}
	}

	public virtual void Init()
	{
	}

	public virtual void ShutDown()
	{
	}
}
