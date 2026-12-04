using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

public class ColliderHelper : MonoBehaviour
{
	[Serializable]
	public struct FireColliderData
	{
		public Collider collider;

		public string cachedName;

		public string cachedTag;
	}

	public List<FireColliderData> BakedFireColliders = new List<FireColliderData>();

	public List<GameObject> ColliderActorBinders = new List<GameObject>();
}
