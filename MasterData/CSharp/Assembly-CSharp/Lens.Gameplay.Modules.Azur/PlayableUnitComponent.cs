using Azur.Gameplay.Units;

namespace Lens.Gameplay.Modules.Azur;

public abstract class PlayableUnitComponent : AzurUnitComponent, IPlayableNodeEventHandler
{
	public virtual bool removeWhenPlayableNodeDispose { get; }

	public virtual bool removeWhenPlayableStopped { get; }

	public PlayableUnit playableUnit => m_Target as PlayableUnit;

	public virtual void OnPlayableInit()
	{
	}

	public virtual void OnPlayableStart()
	{
	}

	public virtual void OnPlayableStop()
	{
	}

	public virtual void OnPlayableStopped()
	{
	}

	public virtual void OnPlayableReset()
	{
	}

	public virtual void OnPlayableNodeInitialized()
	{
	}

	public virtual void OnPlayableNodeStartInit(PlayableConfig config)
	{
	}

	public virtual void OnPlayableNodeDispose()
	{
	}
}
