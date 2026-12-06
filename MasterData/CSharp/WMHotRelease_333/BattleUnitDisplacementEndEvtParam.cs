public class BattleUnitDisplacementEndEvtParam : IParam
{
	public int InitiatorId;

	public int RecipientId;

	public GridVector LeavePos;

	public GridVector ToPos;

	public bool IsActive;

	public PerformData PerformData;
}
