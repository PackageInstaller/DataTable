using CSnap.Core;
using UnityEngine.Playables;

namespace CSnap.Client;

public abstract class PlayableAssetBase : PlayableAsset
{
	private World _world;

	public World _World
	{
		get
		{
			return _world;
		}
		set
		{
			_world = value;
		}
	}
}
