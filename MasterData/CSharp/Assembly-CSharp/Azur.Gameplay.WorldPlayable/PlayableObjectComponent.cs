using Azur.Gameplay.Units;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;

namespace Azur.Gameplay.WorldPlayable;

public abstract class PlayableObjectComponent : AzurUnitComponent
{
	public virtual PlayableObject playableObject => m_Target as PlayableObject;

	public virtual IPlayableObject iPlayableObject => m_Target as IPlayableObject;

	public virtual PlayableObjectBase playableObjectBase => m_Target as PlayableObjectBase;

	public void Init()
	{
		OnInit();
	}

	protected virtual void OnInit()
	{
	}
}
