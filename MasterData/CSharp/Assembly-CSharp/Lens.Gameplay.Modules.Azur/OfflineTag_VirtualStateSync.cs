using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

[AddComponentMenu("禁止修改此物体[虚拟状态下标] (OfflineTag_VirtualStateSync)")]
public class OfflineTag_VirtualStateSync : MonoBehaviour, IOfflineTag
{
	public string references = "";

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(transform.position, "console.erroricon");
	}
}
