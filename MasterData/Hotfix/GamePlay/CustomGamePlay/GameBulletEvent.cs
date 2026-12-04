using CSnap.Core;

namespace CustomGamePlay;

public class GameBulletEvent : GameEvent
{
	public int BulletConfigId;

	public uint RoleEntityId;

	public bool IsBulletIdValid()
	{
		return BulletConfigId != -1;
	}

	public void Init(int bulletConfigId, uint roleId)
	{
		BulletConfigId = bulletConfigId;
		RoleEntityId = roleId;
	}

	public override void Initialize()
	{
		EventType = GAME_EVENT_TYPE.InstantAndEntityBullet;
	}

	public override void ProcessEvent(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (gameStaticsDetailComp.BulletStatisDetails.TryGetValue(BulletConfigId, out BulletStatisDetail value))
		{
			value.CreateNum++;
		}
		else
		{
			BulletStatisDetail bulletStatisDetail = new BulletStatisDetail();
			bulletStatisDetail.BulletConfigId = BulletConfigId;
			bulletStatisDetail.CreateNum = 1;
			gameStaticsDetailComp.BulletStatisDetails.Add(BulletConfigId, bulletStatisDetail);
		}
		ProcessEvent_Role_Bullet(world, gameStaticsDetailComp);
	}

	public void ProcessEvent_Role_Bullet(World world, GameStaticsDetailComponent gameStaticsDetailComp)
	{
		if (((EntityIdentity)RoleEntityId).EntityType == 12 && IsBulletIdValid())
		{
			RoleStatisDetail roleStatisDetail = gameStaticsDetailComp.TryGetRoleStatisDetail(RoleEntityId);
			int bulletConfigId = BulletConfigId;
			if (!roleStatisDetail.RoleBulletDataCollection.ContainsKey(bulletConfigId))
			{
				roleStatisDetail.RoleBulletDataCollection.Add(bulletConfigId, new BulletData());
			}
			BulletData bulletData = roleStatisDetail.RoleBulletDataCollection[bulletConfigId];
			bulletData.CommonData = new FBulletCommonData(bulletData.CommonData.CreateTimes + 1);
		}
	}

	public override void Reset()
	{
		BulletConfigId = 0;
	}
}
