public class OnStatusEndParam : IParam
{
	public BaseUnitCtrl Target;

	public MapGridItemCtrl GridTarget;

	public int StatusId;

	public int StatusAttackerId;

	public bool InterruptRemove;

	public PerformData PerformData;

	public bool IsUndo;

	public override void Clear()
	{
		StatusId = -1;
		StatusAttackerId = -1;
		Target = null;
		GridTarget = null;
		PerformData = null;
		InterruptRemove = false;
		IsUndo = false;
	}
}
