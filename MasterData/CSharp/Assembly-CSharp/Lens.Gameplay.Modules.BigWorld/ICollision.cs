using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public interface ICollision
{
	void AddCollisionEnterHandler(string name, Action<Collision> callback);

	void RemoveCollisionEnterHandler(string name, Action<Collision> callback);

	void AddCollisionExitHandler(string name, Action<Collision> callback);

	void RemoveCollisionExitHandler(string name, Action<Collision> callback);

	void AddCollisionStayHandler(string name, Action<Collision> callback);

	void RemoveCollisionStayHandler(string name, Action<Collision> callback);
}
