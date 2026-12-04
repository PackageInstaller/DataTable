using CSnap.Core;

namespace CustomGamePlay;

public abstract class MonsterBaseComponent : BaseComponent
{
	public void Init(MonsterInfoComponent infoComponent)
	{
		OnInit(infoComponent);
	}

	public virtual void OnInit(MonsterInfoComponent infoComponent)
	{
	}
}
