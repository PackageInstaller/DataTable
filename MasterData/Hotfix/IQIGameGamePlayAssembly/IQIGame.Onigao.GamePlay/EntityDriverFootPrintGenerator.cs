using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityDriverFootPrintGenerator
{
	public const int MaxPoolNum = 2;

	public const int MaxFootPrintNum = 6;

	public const int FootPrintStayMaxDuration = 5;

	public const string LeftBindPoint = "Bip001 L Foot";

	public const string RightBindPoint = "Bip001 R Foot";

	private EntityDriverFootPrintPool[] _footPools;

	private Queue<EntityDriverFootPrint> _footQueue = new Queue<EntityDriverFootPrint>();

	private string _curFootPath;

	private string _lastFootPath;

	private GameObject _gameObject;

	private Transform _leftFootTrans;

	private Transform _rightFootTrans;

	private float _refreshTimer;

	public void Init(GameObject entityGo)
	{
		_gameObject = entityGo;
		_leftFootTrans = BindPointUtil.FindBindPointRecursive("Bip001 L Foot", _gameObject.transform);
		_rightFootTrans = BindPointUtil.FindBindPointRecursive("Bip001 R Foot", _gameObject.transform);
		EnableFunction();
	}

	public async UniTaskVoid GenFootPrint(string prefabPath, int index)
	{
		if (prefabPath == null)
		{
			throw new ArgumentException("prefabPath is null.");
		}
		if (index == 0 || index == 1)
		{
			if (_footQueue.Count >= 6)
			{
				_footQueue.Dequeue().Put2Pool();
			}
			if (_curFootPath != prefabPath)
			{
				_lastFootPath = _curFootPath;
				_curFootPath = prefabPath;
			}
			EntityDriverFootPrint entityDriverFootPrint = GetPool(prefabPath).Obtain();
			_footQueue.Enqueue(entityDriverFootPrint);
			bool flag = index == 0;
			Vector3 pos = ((!(_leftFootTrans == null) && !(_rightFootTrans == null)) ? (flag ? _leftFootTrans : _rightFootTrans).position : (_gameObject.transform.position + (flag ? Vector3.left : Vector3.right) * 0.1f));
			pos.y = _gameObject.transform.position.y;
			await entityDriverFootPrint.Print(prefabPath, flag, pos, _gameObject.transform.rotation);
		}
	}

	public void OnEnable()
	{
		EnableFunction();
	}

	private void OnUpdate(float deltaTime, float unscaledDeltaTime)
	{
		_refreshTimer += deltaTime;
		if (_refreshTimer >= 5f)
		{
			_refreshTimer = 0f;
			if (_footQueue.Count > 0)
			{
				_footQueue.Dequeue().Put2Pool();
			}
		}
	}

	public void OnDisable()
	{
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		while (_footQueue.Count > 0)
		{
			_footQueue.Dequeue().Put2Pool();
		}
		for (int i = 0; i < _footPools.Length; i++)
		{
			ClassPool.Put(_footPools[i]);
			_footPools[i] = null;
		}
	}

	public void Dispose()
	{
		_footPools = null;
		_curFootPath = null;
		_lastFootPath = null;
		_gameObject = null;
		_leftFootTrans = null;
		_rightFootTrans = null;
	}

	private void EnableFunction()
	{
		if (_footPools == null)
		{
			_footPools = new EntityDriverFootPrintPool[2];
		}
		for (int i = 0; i < _footPools.Length; i++)
		{
			_footPools[i] = ClassPool<EntityDriverFootPrintPool>.Get();
		}
		ManagerCenter.MonoDriver.updateEvent -= OnUpdate;
		ManagerCenter.MonoDriver.updateEvent += OnUpdate;
	}

	private EntityDriverFootPrintPool GetPool(string prefabPath)
	{
		EntityDriverFootPrintPool entityDriverFootPrintPool = null;
		for (int i = 0; i < _footPools.Length; i++)
		{
			EntityDriverFootPrintPool entityDriverFootPrintPool2 = _footPools[i];
			if (entityDriverFootPrintPool2.prefabPath == prefabPath)
			{
				entityDriverFootPrintPool = entityDriverFootPrintPool2;
				break;
			}
		}
		if (entityDriverFootPrintPool == null)
		{
			for (int j = 0; j < _footPools.Length; j++)
			{
				EntityDriverFootPrintPool entityDriverFootPrintPool3 = _footPools[j];
				if (string.IsNullOrEmpty(entityDriverFootPrintPool3.prefabPath))
				{
					entityDriverFootPrintPool = entityDriverFootPrintPool3;
					break;
				}
			}
		}
		if (entityDriverFootPrintPool == null)
		{
			for (int k = 0; k < _footPools.Length; k++)
			{
				EntityDriverFootPrintPool entityDriverFootPrintPool4 = _footPools[k];
				if (entityDriverFootPrintPool4.prefabPath != _lastFootPath)
				{
					ClassPool.Put(entityDriverFootPrintPool4);
					entityDriverFootPrintPool = ClassPool<EntityDriverFootPrintPool>.Get();
					_footPools[k] = entityDriverFootPrintPool;
					break;
				}
			}
		}
		if (entityDriverFootPrintPool != null)
		{
			entityDriverFootPrintPool.prefabPath = prefabPath;
		}
		return entityDriverFootPrintPool;
	}
}
