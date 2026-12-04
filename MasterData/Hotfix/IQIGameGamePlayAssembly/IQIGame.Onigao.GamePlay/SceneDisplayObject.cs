using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class SceneDisplayObject : IReusableClass, IBVHObject2D
{
	private static readonly int ImportantEntityLayer = LayerMask.NameToLayer("ImportantEntity");

	private static Dictionary<SceneObjectTriggerActionType, Action<IReadOnlyList<float>, bool>> customAction;

	private int _originalLayer;

	private SceneEffectMap _behaviourCom;

	private bool _isPlayed;

	private IReadOnlyList<float> _dynamicParam;

	public uint MaxStore => 100u;

	public GameObject gameObject { get; private set; }

	public Bounds triggerRange { get; private set; }

	public SceneObjectTriggerActionType actionType { get; private set; }

	public bool restoreOnFarAway { get; private set; }

	public BVHBounds2D bvhBounds { get; set; }

	public uint bvhQueryId { get; set; }

	public Vector3 position => gameObject.transform.position;

	public bool isTriggerRotate { get; private set; }

	public bool Init(GameObject gameObject, Bounds triggerRange, SceneObjectTriggerActionType actionType, bool restoreOnFarAway, IReadOnlyList<float> dynamicParam)
	{
		this.gameObject = gameObject;
		_originalLayer = gameObject.layer;
		this.triggerRange = triggerRange;
		this.actionType = actionType;
		this.restoreOnFarAway = restoreOnFarAway;
		_dynamicParam = dynamicParam;
		if (actionType == SceneObjectTriggerActionType.PlayDefaultBehaviour)
		{
			_behaviourCom = gameObject.GetComponentInChildren<SceneEffectMap>(includeInactive: true);
			if (_behaviourCom == null)
			{
				LogGame.LogError("场景显示对象触发的动作类型为[PlayDefaultBehaviour]，但该对象上找不到组件[SceneEffectMap]，对象名：" + gameObject.name);
				return false;
			}
		}
		if (restoreOnFarAway)
		{
			ResetAction();
		}
		return true;
	}

	public static void RegisterCustomAction(SceneObjectTriggerActionType triggerType, Action<IReadOnlyList<float>, bool> action)
	{
		if (customAction == null)
		{
			customAction = new Dictionary<SceneObjectTriggerActionType, Action<IReadOnlyList<float>, bool>>();
		}
		customAction.Add(triggerType, action);
	}

	public static void UnregisterCustomAction(SceneObjectTriggerActionType triggerType)
	{
		customAction?.Remove(triggerType);
	}

	public bool IsInHeightRange(float posY, float height)
	{
		float num = posY + height;
		Vector3 vector = gameObject.transform.position + triggerRange.center;
		float num2 = vector.y - triggerRange.extents.y;
		float num3 = vector.y + triggerRange.extents.y;
		if (num >= num2)
		{
			return posY <= num3;
		}
		return false;
	}

	public bool DoAction()
	{
		if (_isPlayed)
		{
			return false;
		}
		_isPlayed = true;
		switch (actionType)
		{
		case SceneObjectTriggerActionType.HilightOnCovered:
			gameObject.SetLayerRecursively(ImportantEntityLayer);
			break;
		case SceneObjectTriggerActionType.PlayDefaultBehaviour:
			_behaviourCom.Play();
			break;
		default:
			InvokeCustomAction(actionType, _dynamicParam, isRevert: false);
			break;
		}
		return true;
	}

	public bool DoRevertAction()
	{
		if (!_isPlayed)
		{
			return false;
		}
		_isPlayed = false;
		switch (actionType)
		{
		case SceneObjectTriggerActionType.HilightOnCovered:
			gameObject.SetLayerRecursively(_originalLayer);
			break;
		case SceneObjectTriggerActionType.PlayDefaultBehaviour:
			_behaviourCom.Resotre();
			break;
		default:
			InvokeCustomAction(actionType, _dynamicParam, isRevert: true);
			break;
		}
		return true;
	}

	private void InvokeCustomAction(SceneObjectTriggerActionType actionType, IReadOnlyList<float> dynamicParam, bool isRevert)
	{
		if (customAction != null && customAction.TryGetValue(actionType, out var value))
		{
			value(dynamicParam, isRevert);
		}
		else
		{
			LogGame.LogError($"没有找到动作类型对应的自定义函数。类型：{actionType}");
		}
	}

	public void ResetAction()
	{
	}

	public void OnReset()
	{
		gameObject = null;
		_behaviourCom = null;
		_isPlayed = false;
		triggerRange = default;
		actionType = SceneObjectTriggerActionType.None;
		restoreOnFarAway = false;
		bvhBounds = default;
		bvhQueryId = 0u;
		_dynamicParam = null;
		_originalLayer = 0;
	}
}
