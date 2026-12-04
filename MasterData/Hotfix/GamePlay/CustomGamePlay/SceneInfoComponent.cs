using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class SceneInfoComponent : BaseComponent
{
	public string OldSceneName;

	public string LoadSceneName;

	public override void OnReset()
	{
		OldSceneName = "";
		LoadSceneName = "";
	}
}
