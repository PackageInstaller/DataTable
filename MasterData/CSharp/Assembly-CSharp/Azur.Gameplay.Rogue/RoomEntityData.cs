using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public class RoomEntityData : BaseRogueData
{
	public RogueRoom roomMapData;

	public int roomVersion;

	public bool alreadyLoadPlay;

	public bool isScenePrepared;

	public bool isNotReceiveChest;

	public TDDungeonScene dungeonSceneCfg;

	public int graphOwnerRid;

	public double nowTime;

	public ERogueSettleType settleType = ERogueSettleType.None;

	public ERogueSettleStatus settleStatus = ERogueSettleStatus.None;

	public uint roomGuid => roomMapData.roomGuid;

	public ERogueNodeType roomType => roomMapData.roomType;

	public int sceneId => AzurWorld.Instance.CurWorldId;

	public override void OnReset()
	{
		roomMapData = null;
		roomVersion = 0;
		alreadyLoadPlay = false;
		isScenePrepared = false;
		isNotReceiveChest = false;
		graphOwnerRid = 0;
		nowTime = 0.0;
		settleType = ERogueSettleType.None;
		settleStatus = ERogueSettleStatus.None;
	}
}
