using System;

namespace Pathfinding;

[Serializable]
public abstract class MonoModifier : VersionedMonoBehaviour, IPathModifier
{
	[NonSerialized]
	public Seeker seeker;

	public abstract int Order { get; }

	public void OnEnable()
	{
	}

	public void OnDisable()
	{
	}

	protected override void Awake()
	{
		base.Awake();
		seeker = GetComponent<Seeker>();
		if (seeker != null)
		{
			seeker.RegisterModifier(this);
		}
	}

	public virtual void OnDestroy()
	{
		if (seeker != null)
		{
			seeker.DeregisterModifier(this);
		}
	}

	public virtual void PreProcess(Path p)
	{
	}

	public abstract void Apply(Path p);
}
