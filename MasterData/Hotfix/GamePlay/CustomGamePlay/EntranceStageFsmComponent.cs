using CSnap.Core;

namespace CustomGamePlay;

[Game]
[DontSerialize]
public class EntranceStageFsmComponent : FSMComponent
{
	public bool OpenEntranceVFX;

	public bool LoadComplete;

	public bool isScaned => EntranceStage == EEntranceStage.End;

	public EEntranceStage EntranceStage
	{
		get
		{
			return (EEntranceStage)CurrentState;
		}
		set
		{
			CurrentState = (byte)value;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		LoadComplete = false;
		OpenEntranceVFX = false;
	}
}
