using UnityEngine;

namespace Flux;

public class FSequenceTrack : FTrack
{
	private FSequence _ownerSequence;

	private FSequence OwnerSequence
	{
		get
		{
			if (_ownerSequence == null)
			{
				_ownerSequence = Owner.GetComponent<FSequence>();
			}
			return _ownerSequence;
		}
	}

	public override CacheMode RequiredCacheMode => CacheMode.Editor | CacheMode.RuntimeBackwards;

	public override CacheMode AllowedCacheMode => RequiredCacheMode | CacheMode.RuntimeForward;

	public override void CreateCache()
	{
		if (!HasCache)
		{
			Cache = new FSequenceTrackCache(this);
			Cache.Build();
		}
	}

	public override void ClearCache()
	{
		if (HasCache)
		{
			Cache.Clear();
			Cache = null;
		}
	}

	public override void Init()
	{
		base.Init();
		if (Application.isPlaying)
		{
			enabled = true;
		}
	}
}
