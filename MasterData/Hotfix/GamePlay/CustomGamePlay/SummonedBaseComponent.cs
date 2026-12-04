using CSnap.Core;

namespace CustomGamePlay;

public abstract class SummonedBaseComponent : BaseComponent
{
	public void Init(SummonedInfoComponent _infoComponent)
	{
		OnInit(_infoComponent);
	}

	public virtual void OnInit(SummonedInfoComponent _infoComponent)
	{
	}
}
