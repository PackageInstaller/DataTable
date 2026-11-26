using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;
using Protocal.ProtoID;

public class ItemStateService : BaseService, IServiceUpdate, IService
{
	public float updateFrequency { get; }

	public override void InitService()
	{
		base.InitService();
		AddNetListener(CSProtoIDType.CSProtoDungeonItemSync, OnItemSync);
	}

	public override void Dispose()
	{
		base.Dispose();
	}

	private void OnItemSync(int errorcode, object msgdata)
	{
		if (msgdata is BattleEntitySyncInfo { dungeonItemData: not null } battleEntitySyncInfo && battleEntitySyncInfo.dungeonItemData.type == DungeonItemType.DitPartyKiboCard)
		{
			AzurWorld.popperPartyMgr.OnCardStateSync(battleEntitySyncInfo);
		}
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void ClearPauseData()
	{
	}
}
