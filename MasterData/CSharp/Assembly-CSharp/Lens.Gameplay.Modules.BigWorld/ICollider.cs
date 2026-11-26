using System;
using System.Collections.Generic;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ICollider
{
	T AddCollider<T>(string name, bool isTrigger) where T : Collider;

	void RemoveCollider(string name);

	void ActiveCollider(string name, bool isActive);

	void ActiveAllCollider(bool isActive);

	Collider GetCollider(string name);

	Collider GetContainsPointCollider(Vector3 targetPos);

	Collider GetCollider(int colliderIndex);

	bool HasCollier();

	void GetAllCollider(Action<Collider, int> callback);

	void GetAllCollider(Action<Collider> callback);

	void GetAllColliders(List<Collider> colliders);

	void AddTriggerEnterHandler(string name, Action<Collider> callback);

	void RemoveTriggerEnterHandler(string name, Action<Collider> callback);

	void AddTriggerExitHandler(string name, Action<Collider> callback);

	void RemoveTriggerExitHandler(string name, Action<Collider> callback);

	void AddTriggerStayHandler(string name, Action<Collider> callback);

	void RemoveTriggerStayHandler(string name, Action<Collider> callback);

	void AddCollisionProbeEnterHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb);

	void RemoveCollisionProbeEnterHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb);

	void AddCollisionProbeExitHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb);

	void RemoveCollisionProbeExitHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb);

	void AddCollisionProbeStayHandler(string name, bool isTrigger, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb);

	void RemoveCollisionProbeStayHandler(string name, ECollisionMask collisionMask, Action<ICollisionProbe> probeCb);
}
