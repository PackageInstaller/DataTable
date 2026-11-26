using System.Collections.Generic;

namespace Azur.Gameplay.Timeline;

public struct InitLoadParams
{
	public string TimelinePath;

	public ETimelineMode Mode;

	public string StateConfigPath;

	public string InitState;

	public string InitClip;

	public ActorLoadSpec MainActor;

	public List<ActorLoadSpec> OtherActors;

	public string ScenePath;

	public int WeaponId;

	public string[] ExcludedStateIds;

	public bool isForce;

	private bool _playOnLoadedDisabled;

	public bool playOnLoaded
	{
		get
		{
			return !_playOnLoadedDisabled;
		}
		set
		{
			_playOnLoadedDisabled = !value;
		}
	}
}
