using UnityEngine;

namespace Lens.Gameplay.Managers.CostumeChangeManager;

public class ColliderComponentAsset : ScriptableObject
{
	public Vector3 pos;

	public Quaternion qua;

	public int parentNameHash;

	public string nodeName;

	public int nodeHash;
}
