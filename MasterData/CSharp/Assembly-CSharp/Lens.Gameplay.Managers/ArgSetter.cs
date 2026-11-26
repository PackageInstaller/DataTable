using System;

namespace Lens.Gameplay.Managers;

[Serializable]
public class ArgSetter<TVal, TLayer, TArg> : Setter<TVal, TLayer>
{
	public TArg arg { get; private set; }

	public void Initialize(TArg arg, IConflictResolver<TVal, TLayer> resolver = null)
	{
		this.arg = arg;
	}

	public override void OnReset()
	{
		base.OnReset();
		arg = default;
	}
}
