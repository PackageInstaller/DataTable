using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace CSnap.Client;

public class VFXLifeCycleJobSystem : MonoUpdateSystemBase<Game>
{
	private VFXService _vfxService;

	private bool _isInit;

	public VFXLifeCycleJobSystem(IMatcher matcher)
		: base((IMatcher)null)
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		if (Init())
		{
			_vfxService.UpdateVFXsLifeCycle(deltaTime);
		}
	}

	private bool Init()
	{
		if (!_isInit)
		{
			if (GetWorld() == null)
			{
				return false;
			}
			if (_vfxService == null)
			{
				_vfxService = GetWorld().GetService<IVFXService>("VFXService") as VFXService;
			}
			_isInit = _vfxService != null;
		}
		return _isInit;
	}
}
