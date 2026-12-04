using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class Interact3DUIDataComponent : BaseComponent
{
	public float StartTime;

	public float TotalTime;

	public int ShowsSceneIcon;

	public override void OnReset()
	{
		StartTime = 0f;
		TotalTime = 0f;
		ShowsSceneIcon = 0;
	}
}
