using System;
using UnityEngine;

namespace Lens.Framework.Utility;

public class GameObjectDataFactory : ICaptureDataFactory
{
	public Type DataType => typeof(GameObjectData);

	public Type ComponentType => null;

	public ICaptureData TryCapture(Transform transform)
	{
		GameObjectData gameObjectData = new GameObjectData();
		gameObjectData.Capture(transform.gameObject);
		return gameObjectData;
	}
}
