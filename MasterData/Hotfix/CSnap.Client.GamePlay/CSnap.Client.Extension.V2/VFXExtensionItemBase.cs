using CustomGamePlay;

namespace CSnap.Client.Extension.V2;

public abstract class VFXExtensionItemBase
{
	protected bool _initialized;

	public virtual void OnInit(VFXBase owner, VFXBaseSpawnParam spawnParam)
	{
		_initialized = true;
	}

	public virtual void OnDispose()
	{
		_initialized = false;
	}

	public virtual void OnUpdate(float deltaTime)
	{
	}
}
