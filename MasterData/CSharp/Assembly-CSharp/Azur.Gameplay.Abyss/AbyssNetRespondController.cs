using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Abyss;

public class AbyssNetRespondController : AbyssBaseController
{
	public override void OnCreate()
	{
		m_AbyssMgr.ListenNetMsg(CSProtoIDType.SCProtoAbyssDungeonInfoSync, OnSocket_SCProtoAbyssDungeonInfoSync);
		m_AbyssMgr.ListenNetMsg(CSProtoIDType.SCProtoAbyssDungeonMonsterBuffSync, OnSocket_SCProtoAbyssDungeonMonsterBuffSync);
		m_AbyssMgr.ListenNetMsg(CSProtoIDType.SCProtoAbyssDungeonEnemyHpSync, OnSocket_SCProtoAbyssDungeonEnemyHpSync);
		m_AbyssMgr.ListenNetMsg(CSProtoIDType.CSProtoAbyssDungeonEndSync, OnSocket_CSProtoAbyssDungeonEndSync);
		m_AbyssMgr.ListenNetMsg(CSProtoIDType.SCProtoAbyssBossIntro, OnSocket_SCProtoAbyssBossIntro);
	}

	public override void OnDispose()
	{
		m_AbyssMgr.CancelNetMsg(CSProtoIDType.SCProtoAbyssDungeonInfoSync, OnSocket_SCProtoAbyssDungeonInfoSync);
		m_AbyssMgr.CancelNetMsg(CSProtoIDType.SCProtoAbyssDungeonMonsterBuffSync, OnSocket_SCProtoAbyssDungeonMonsterBuffSync);
		m_AbyssMgr.CancelNetMsg(CSProtoIDType.SCProtoAbyssDungeonEnemyHpSync, OnSocket_SCProtoAbyssDungeonEnemyHpSync);
		m_AbyssMgr.CancelNetMsg(CSProtoIDType.CSProtoAbyssDungeonEndSync, OnSocket_CSProtoAbyssDungeonEndSync);
		m_AbyssMgr.CancelNetMsg(CSProtoIDType.SCProtoAbyssBossIntro, OnSocket_SCProtoAbyssBossIntro);
	}

	private void OnSocket_SCProtoAbyssDungeonInfoSync(int protoId, object netInfo)
	{
		if (netInfo is SCAbyssDungeonInfoSync info)
		{
			m_AbyssMgr.SyncAbyssGlobalServerData(info);
		}
	}

	private void OnSocket_SCProtoAbyssDungeonMonsterBuffSync(int protoId, object netInfo)
	{
		if (netInfo is SCAbyssDungeonMonsterBuffSync info)
		{
			m_AbyssMgr.SyncAbyssMonsterBuffData(info);
		}
	}

	private void OnSocket_SCProtoAbyssDungeonEnemyHpSync(int protoId, object netInfo)
	{
		if (netInfo is SCAbyssDungeonEnemyHpSync hpSyncInfo)
		{
			m_AbyssMgr.SyncAbyssEnemyHpData(hpSyncInfo);
		}
	}

	private void OnSocket_CSProtoAbyssDungeonEndSync(int protoId, object netInfo)
	{
		if (netInfo is SCAbyssDungeonEndSync info)
		{
			m_AbyssMgr.SyncAbyssLevelEndServerData(info);
		}
	}

	private void OnSocket_SCProtoAbyssBossIntro(int protoId, object netInfo)
	{
		if (netInfo is SCAbyssBossIntro info)
		{
			m_AbyssMgr.SyncAbyssBossIntroData(info);
		}
	}
}
