using System;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public abstract class HUDDriver
{
	public abstract string Badge { get; }

	public abstract Type MixinType { get; }

	public abstract string GetBadge(IHUDContainer _container);

	public abstract void Initialize(HUDDispatchContext _context, IHUDContainer _container);

	public abstract void Tick(HUDDispatchContext _context, IHUDContainer _container, float _deltaTime);

	public abstract void Dispose(HUDDispatchContext _context, IHUDContainer _container);
}
public abstract class HUDDriver<T> : HUDDriver where T : IHUDMixin
{
	public abstract override string Badge { get; }

	public override Type MixinType => typeof(T);

	public override string GetBadge(IHUDContainer _container)
	{
		if (!(_container is T mixin))
		{
			return string.Empty;
		}
		return GetBadge(mixin);
	}

	public override void Initialize(HUDDispatchContext _context, IHUDContainer _container)
	{
		if (_container is T mixin)
		{
			Initialize(_context, mixin);
		}
	}

	public override void Tick(HUDDispatchContext _context, IHUDContainer _container, float _deltaTime)
	{
		if (_container is T mixin)
		{
			Tick(_context, mixin, _deltaTime);
		}
	}

	public override void Dispose(HUDDispatchContext _context, IHUDContainer _container)
	{
		if (_container is T mixin)
		{
			Dispose(_context, mixin);
		}
	}

	public abstract string GetBadge(T _mixin);

	public virtual void Initialize(HUDDispatchContext _context, T _mixin)
	{
	}

	public virtual void Tick(HUDDispatchContext _context, T _mixin, float _deltaTime)
	{
	}

	public virtual void Dispose(HUDDispatchContext _context, T _mixin)
	{
	}
}
