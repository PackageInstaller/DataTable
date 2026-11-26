namespace Lens.Gameplay.UI;

public struct JourneyItem
{
	public int journeyId { get; private set; }

	public int targetId { get; private set; }

	public JourneyItemType type { get; private set; }

	public JourneyTaskType taskType { get; private set; }

	public void Init(int _journeyId, int _targetId, JourneyItemType _type, JourneyTaskType _taskType)
	{
		journeyId = _journeyId;
		targetId = _targetId;
		type = _type;
		taskType = _taskType;
	}
}
