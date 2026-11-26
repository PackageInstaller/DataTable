namespace Azur.Gameplay.Task;

public interface ITaskCondSubItemData
{
	long npcId { get; set; }

	int npcType { get; set; }

	TaskNpcOverrideData createNpcData { get; set; }

	int mapId { get; set; }

	int conditionId { get; set; }

	long conditionInfoId { get; set; }

	int itemBigType { get; set; }
}
