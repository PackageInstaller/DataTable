namespace CustomGamePlay;

public struct DelayAction
{
	public int ActionEnumIndex;

	public LevelActionData LevelActionData;

	public EventState EventState;

	public DelayAction()
	{
		ActionEnumIndex = 0;
		LevelActionData = new LevelActionData();
		EventState = EventState.None;
	}

	public DelayAction(int _actionEnumIndex, LevelActionData _levelActionData, EventState _eventState)
	{
		ActionEnumIndex = _actionEnumIndex;
		LevelActionData = _levelActionData;
		EventState = _eventState;
	}
}
