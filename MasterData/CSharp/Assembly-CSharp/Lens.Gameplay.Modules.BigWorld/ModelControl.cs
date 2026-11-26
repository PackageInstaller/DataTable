using System;
using System.Collections.Generic;
using Lens.Framework.Avatar;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class ModelControl : AvatarBehaviour, IModel, IAvatar, IPoolObject, ICollider, ICollision
{
	[Serializable]
	public class DefaultBoneData
	{
		public string key;

		public Transform defaultBone;
	}

	public AvatarRendererHashList rendererMap = new AvatarRendererHashList();

	public BoneTransformHashList boneMap = new BoneTransformHashList();

	public bool collisionSeparation;

	public List<TriggerCallback> triggerCallbacks = new List<TriggerCallback>();

	public List<string> triggerNames = new List<string>();

	public List<DefaultBoneData> defaultTrans = new List<DefaultBoneData>();

	public Transform[] trams = new Transform[0];

	public string[] tramsPath = new string[0];

	public Transform[] ikTargets = new Transform[0];

	public List<Component> components = new List<Component>();

	public bool useCustomRootMotion { get; set; }

	public int entityId { get; set; }

	public EEntityType entityType { get; set; }

	public float destroyTime { get; set; }

	public bool NeedUpdate { get; set; }

	long IModel.index { get; set; }

	void IModel.OnCreate()
	{
	}

	void IModel.OnFree()
	{
		m_effectAgent?.OnAvatarReset();
		m_colliderBev?.FreeAllColliders();
		destroyTime = 0f;
	}

	bool IModel.GetCollisionSeparation()
	{
		return collisionSeparation;
	}

	void IModel.OnUpdate()
	{
		bindPointBev.OnModelUpdate();
	}

	void IModel.OnUse()
	{
		effectAgent.OnAvatarLoadDone(this);
	}

	Transform IModel.Get(string name)
	{
		return transformBev.Get(name);
	}

	Transform IModel.GetTransform(string name, bool isDefault)
	{
		return transformBev.GetTransform(name, isDefault);
	}

	List<DefaultBoneData> IModel.GetDefaultTrans()
	{
		return defaultTrans;
	}

	Transform IModel.GetBindBone(string name)
	{
		return null;
	}

	T IModel.Get<T>()
	{
		return componentBev.Get<T>();
	}

	T IModel.Get<T>(string name)
	{
		return componentBev.Get<T>(name);
	}

	void IModel.Gets<T>(ref List<T> list)
	{
		componentBev.Gets(ref list);
	}

	void IModel.SetLayer(int layer)
	{
		transformBev.SetLayer(layer);
	}

	Transform IModel.GetIkTargets(int index)
	{
		return transformBev.GetIkTargets(index);
	}

	void IModel.ModifyBindPoint(ModifyBindBoneInfo info)
	{
		NeedUpdate = true;
		bindPointBev.ModifyBindPoint(info);
	}

	void IModel.RemoveModifyBindPoint(int hashCode)
	{
		bindPointBev.RemoveModifyBindPoint(hashCode);
	}

	bool IModel.IsValid()
	{
		return gameObject;
	}

	bool IModel.HasModifyPoint(string name)
	{
		return bindPointBev.HasModifyPoint(name);
	}

	Transform IModel.GetTransformContainModifyPoint(string name)
	{
		return bindPointBev.GetTransformContainModifyPoint(name);
	}

	public Transform GetTransByName(string name)
	{
		return transformBev.GetTransform(name);
	}

	public Component GetComponentByType(Type type)
	{
		return componentBev.GetByType(type);
	}

	public T AddCollider<T>(string name, bool isTrigger) where T : Collider
	{
		return colliderBev.AddCollider<T>(name, isTrigger);
	}

	public void RemoveCollider(string name)
	{
		colliderBev.RemoveCollider(name);
	}

	public void ActiveCollider(string name, bool isActive)
	{
		colliderBev.ActiveCollider(name, isActive);
	}

	public void ActiveAllCollider(bool isActive)
	{
		colliderBev.ActiveAllCollider(isActive);
	}

	public Collider GetCollider(string name)
	{
		return colliderBev.GetCollider(name);
	}

	public Collider GetContainsPointCollider(Vector3 targetPos)
	{
		return colliderBev.GetContainsPointCollider(targetPos);
	}

	public Collider GetCollider(int colliderIndex)
	{
		return colliderBev.GetCollider(colliderIndex);
	}

	public bool HasCollier()
	{
		return colliderBev.HasCollider();
	}

	public void GetAllCollider(Action<Collider, int> callback)
	{
		colliderBev.GetAllCollider(callback);
	}

	public void GetAllCollider(Action<Collider> callback)
	{
		colliderBev.GetAllCollider(callback);
	}

	public void GetAllColliders(List<Collider> colliders)
	{
		colliderBev.GetAllColliders(colliders);
	}

	public void AddTriggerEnterHandler(string name, Action<Collider> callback)
	{
		colliderBev.AddTriggerEnterHandler(name, callback);
	}

	public void RemoveTriggerEnterHandler(string name, Action<Collider> callback)
	{
		colliderBev.RemoveTriggerEnterHandler(name, callback);
	}

	public void AddTriggerExitHandler(string name, Action<Collider> callback)
	{
		colliderBev.AddTriggerExitHandler(name, callback);
	}

	public void RemoveTriggerExitHandler(string name, Action<Collider> callback)
	{
		colliderBev.RemoveTriggerExitHandler(name, callback);
	}

	public void AddTriggerStayHandler(string name, Action<Collider> callback)
	{
		colliderBev.AddTriggerStayHandler(name, callback);
	}

	public void RemoveTriggerStayHandler(string name, Action<Collider> callback)
	{
		colliderBev.RemoveTriggerStayHandler(name, callback);
	}

	public void AddCollisionProbeEnterHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		colliderBev.AddRangeDetectorEnterHandler(name, isTrigger, collisionMask, probeCb);
	}

	public void RemoveCollisionProbeEnterHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		colliderBev.RemoveCollisionProbeEnterHandler(name, collisionMask, probeCb);
	}

	public void AddCollisionProbeExitHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		colliderBev.AddCollisionProbeExitHandler(name, isTrigger, collisionMask, probeCb);
	}

	public void RemoveCollisionProbeExitHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		colliderBev.RemoveCollisionProbeExitHandler(name, collisionMask, probeCb);
	}

	public void AddCollisionProbeStayHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		colliderBev.AddCollisionProbeStayHandler(name, isTrigger, collisionMask, probeCb);
	}

	public void RemoveCollisionProbeStayHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb)
	{
		colliderBev.RemoveCollisionProbeStayHandler(name, collisionMask, probeCb);
	}

	public void AddCollisionEnterHandler(string name, Action<Collision> callback)
	{
		colliderBev.AddCollisionEnterHandler(name, callback);
	}

	public void RemoveCollisionEnterHandler(string name, Action<Collision> callback)
	{
		colliderBev.RemoveCollisionEnterHandler(name, callback);
	}

	public void AddCollisionExitHandler(string name, Action<Collision> callback)
	{
		colliderBev.AddCollisionExitHandler(name, callback);
	}

	public void RemoveCollisionExitHandler(string name, Action<Collision> callback)
	{
		colliderBev.RemoveCollisionExitHandler(name, callback);
	}

	public void AddCollisionStayHandler(string name, Action<Collision> callback)
	{
		colliderBev.AddCollisionStayHandler(name, callback);
	}

	public void RemoveCollisionStayHandler(string name, Action<Collision> callback)
	{
		colliderBev.RemoveCollisionStayHandler(name, callback);
	}

	public bool AddModelCallBack()
	{
		return colliderBev.AddModelCallBack();
	}
}
