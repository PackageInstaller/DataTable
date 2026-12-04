using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameSceneComponent : BaseComponent
{
	public bool FirstMainGameSceneLoaded;

	public string WaitingLoadSceneName = string.Empty;

	public string WaitingLoadScenePath = string.Empty;

	public bool isWithoutIDMSMode;

	public ESceneLoadState LoadState = ESceneLoadState.None;

	public override void OnReset()
	{
		LoadState = ESceneLoadState.None;
		FirstMainGameSceneLoaded = false;
		isWithoutIDMSMode = false;
		WaitingLoadSceneName = string.Empty;
		WaitingLoadScenePath = string.Empty;
	}
}
