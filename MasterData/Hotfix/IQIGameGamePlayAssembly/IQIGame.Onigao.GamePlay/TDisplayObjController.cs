using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class TDisplayObjController : TModuleController
{
	protected BVHTree2D<SceneDisplayObject> _triggerBVHTree;

	protected Dictionary<int, SceneDisplayObject> _objects = new Dictionary<int, SceneDisplayObject>();

	protected HashSet<SceneDisplayObject> _curObjInRange = new HashSet<SceneDisplayObject>();

	protected HashSet<SceneDisplayObject> _objNoLongerInRange = new HashSet<SceneDisplayObject>();

	protected bool _activeUpdate;

	protected float _checkTime;

	protected abstract Action<Func<UniTask>> AddPreloadAfterScene { get; }

	protected abstract Rect terrainBoundsRect { get; }

	protected abstract TViewEntity playerAvatarEntity { get; }

	protected override void OnModuleGameplayInit()
	{
		SceneDisplayObject.RegisterCustomAction(SceneObjectTriggerActionType.RepoGuidePointCollision, OnRepoGuidePoint);
		AddPreloadAfterScene(Preload);
	}

	private void OnRepoGuidePoint(IReadOnlyList<float> dynParams, bool isRevert)
	{
		int arg = (int)dynParams.get_Item(0);
		bool arg2 = !isRevert;
		MsgDispatcher.Broadcast(MsgEventType.RepoGuidePointCollision, arg, arg2);
	}

	protected virtual UniTask Preload()
	{
		_triggerBVHTree = new BVHTree2D<SceneDisplayObject>(BVHBounds2D.FromRect(terrainBoundsRect));
		return UniTask.CompletedTask;
	}

	protected override void OnSceneLoaded()
	{
		_activeUpdate = true;
	}

	public void OnSceneBlockChanged(bool isToRemoved, GameObject blockGameObject)
	{
		if (blockGameObject == null)
		{
			return;
		}
		ViewObjTriggerActionComponent[] componentsInChildren = blockGameObject.GetComponentsInChildren<ViewObjTriggerActionComponent>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			return;
		}
		if (!isToRemoved)
		{
			ViewObjTriggerActionComponent[] array = componentsInChildren;
			foreach (ViewObjTriggerActionComponent viewObjTriggerActionComponent in array)
			{
				float[] dynamicParam = viewObjTriggerActionComponent.dynamicParam.ConvertToFloatArray('|');
				AddObject(viewObjTriggerActionComponent.gameObject, viewObjTriggerActionComponent.triggerRange, (SceneObjectTriggerActionType)viewObjTriggerActionComponent.actionType, viewObjTriggerActionComponent.restoreOnFarAway, dynamicParam);
			}
		}
		else
		{
			ViewObjTriggerActionComponent[] array = componentsInChildren;
			foreach (ViewObjTriggerActionComponent viewObjTriggerActionComponent2 in array)
			{
				RemoveObject(viewObjTriggerActionComponent2.gameObject);
			}
		}
	}

	protected void AddObject(GameObject gameObject, Bounds triggerRange, SceneObjectTriggerActionType actionType, bool restoreOnFarAway, IReadOnlyList<float> dynamicParam)
	{
		SceneDisplayObject sceneDisplayObject = ClassPool.Get<SceneDisplayObject>();
		if (sceneDisplayObject.Init(gameObject, triggerRange, actionType, restoreOnFarAway, dynamicParam))
		{
			_objects.Add(gameObject.GetInstanceID(), sceneDisplayObject);
			InsertIntoBvhTree(sceneDisplayObject);
		}
	}

	protected void RemoveObject(GameObject gameObject)
	{
		int instanceID = gameObject.GetInstanceID();
		if (_objects.TryGetValue(instanceID, out var value))
		{
			_objects.Remove(instanceID);
			RemoveFromBvhTree(value);
			ClassPool.Put(value);
		}
	}

	public static BVHBounds2D GetBVHBounds(SceneDisplayObject obj)
	{
		Vector3 vector = obj.gameObject.transform.position + obj.triggerRange.center;
		Vector2 pos = new Vector2(vector.x, vector.z);
		Vector2 size = new Vector2(obj.triggerRange.size.x, obj.triggerRange.size.z);
		if (obj.isTriggerRotate)
		{
			return BVHBounds2D.FromPosSizeRotationY(pos, size, obj.gameObject.transform.rotation.eulerAngles.y);
		}
		return BVHBounds2D.FromPosSize(pos, size);
	}

	protected void InsertIntoBvhTree(SceneDisplayObject obj)
	{
		obj.bvhBounds = GetBVHBounds(obj);
		_triggerBVHTree.Insert(obj);
	}

	protected void UpdateBvhTree(SceneDisplayObject obj)
	{
		_triggerBVHTree.Update(obj, GetBVHBounds(obj));
	}

	protected void RemoveFromBvhTree(SceneDisplayObject obj)
	{
		_triggerBVHTree.Remove(obj);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (_activeUpdate)
		{
			_checkTime += deltaTime;
			if (_checkTime >= 0.2f)
			{
				_checkTime = 0f;
				CheckLogic();
			}
		}
	}

	protected void CheckLogic()
	{
		TViewEntity tViewEntity = playerAvatarEntity;
		if (tViewEntity == null)
		{
			return;
		}
		Vector3 unityPosOfData = tViewEntity.unityPosOfData;
		List<SceneDisplayObject> list = ListPool<SceneDisplayObject>.Get();
		if (_objects.Count > 0)
		{
			BVHBounds2D queryBounds = BVHBounds2D.FromPosSize(unityPosOfData, ViewEntityConst.CharacterObbSize);
			_triggerBVHTree.RetrieveObjects(list, queryBounds);
		}
		foreach (SceneDisplayObject item in _curObjInRange)
		{
			_objNoLongerInRange.Add(item);
		}
		if (list.Count > 0)
		{
			OBBRect oBBRect = new OBBRect(unityPosOfData, ViewEntityConst.CharacterObbSize, 0f);
			foreach (SceneDisplayObject item2 in list)
			{
				if (!item2.IsInHeightRange(unityPosOfData.y, ViewEntityConst.CharacterObbSize.y))
				{
					continue;
				}
				Vector3 vector = (item2.isTriggerRotate ? (item2.gameObject.transform.rotation * item2.triggerRange.center) : item2.triggerRange.center);
				float yRotation = (item2.isTriggerRotate ? item2.gameObject.transform.rotation.eulerAngles.y : 0f);
				OBBRect other = new OBBRect(item2.position + vector, item2.triggerRange.size, yRotation);
				if (!oBBRect.IsIntersecting(other))
				{
					continue;
				}
				if (_objNoLongerInRange.Count > 0)
				{
					_objNoLongerInRange.Remove(item2);
				}
				if (item2.DoAction())
				{
					if (item2.restoreOnFarAway)
					{
						_curObjInRange.Add(item2);
					}
					else
					{
						RemoveObject(item2.gameObject);
					}
				}
			}
		}
		foreach (SceneDisplayObject item3 in _objNoLongerInRange)
		{
			item3.DoRevertAction();
			_curObjInRange.Remove(item3);
		}
		_objNoLongerInRange.Clear();
		ListPool<SceneDisplayObject>.Put(list);
	}

	protected override void OnDispose()
	{
		SceneDisplayObject.UnregisterCustomAction(SceneObjectTriggerActionType.RepoGuidePointCollision);
		_triggerBVHTree?.Clear();
		_triggerBVHTree = null;
		foreach (KeyValuePair<int, SceneDisplayObject> @object in _objects)
		{
			ClassPool.Put(@object.Value);
		}
		_objects.Clear();
	}
}
