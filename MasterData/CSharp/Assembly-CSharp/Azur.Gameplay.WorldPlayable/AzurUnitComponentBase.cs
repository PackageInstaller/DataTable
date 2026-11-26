using Azur.Gameplay.Units;

namespace Azur.Gameplay.WorldPlayable;

public abstract class AzurUnitComponentBase : AzurUnitComponent
{
	public PlayableObjectSpawner belongObject { get; private set; }

	public virtual void SetPlayableObject(PlayableObjectSpawner targetPlayableObj)
	{
		belongObject = targetPlayableObj;
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
		belongObject = null;
	}

	internal virtual void OnInit()
	{
	}

	internal virtual void OnStart()
	{
	}

	protected bool TryGetUnitWithType<T>(out T unit) where T : AzurUnit
	{
		unit = null;
		if (!(m_Target is T val))
		{
			return false;
		}
		unit = val;
		return true;
	}
}
