using System;
using UnityEngine;

namespace Lens.Framework.Utility;

[Serializable]
public class GameObjectData : ICaptureData, IEquatable<ICaptureData>, IEquatable<GameObjectData>
{
	public bool activeSelf;

	public bool activeSelfIsValid;

	public void Capture(GameObject go)
	{
		activeSelf = go.activeSelf;
		activeSelfIsValid = true;
	}

	public void TryApplyTo(Transform transform)
	{
		if (transform.gameObject.activeSelf != activeSelf)
		{
			transform.gameObject.SetActive(activeSelf);
		}
		activeSelfIsValid = false;
	}

	public bool Equals(ICaptureData other)
	{
		return Equals(other as GameObjectData);
	}

	public bool Equals(GameObjectData o)
	{
		if (o == null)
		{
			return false;
		}
		return activeSelf == o.activeSelf;
	}

	public override bool Equals(object o)
	{
		return Equals(o as GameObjectData);
	}
}
