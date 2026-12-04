using CustomGamePlay;
using UnityEngine;

namespace CSnap.Client.Extension.V2;

[ExecuteInEditMode]
[RequireComponent(typeof(VFXBase))]
public abstract class VFXExtensionBase : MonoBehaviour
{
	protected VFXBase _owner;

	public virtual int Priority => 0;

	public virtual void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		_owner = owner;
	}

	public abstract void OnDispose();
}
