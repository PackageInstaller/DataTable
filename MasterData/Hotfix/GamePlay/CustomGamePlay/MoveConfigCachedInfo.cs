using Entitas;

namespace CustomGamePlay;

public class MoveConfigCachedInfo : IResetable
{
	public MovementConfigInfoComponent ConfigInfoComponent;

	public int MoveConfigId;

	public string FileName;

	public void Reset()
	{
		FileName = "";
		ConfigInfoComponent = null;
		MoveConfigId = 0;
	}
}
