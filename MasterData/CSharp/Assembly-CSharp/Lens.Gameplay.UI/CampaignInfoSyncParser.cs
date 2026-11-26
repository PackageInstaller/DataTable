using Azur.Gameplay.Dungeon;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CampaignInfoSyncParser : IServerParser
{
	private IDungeonManager m_dungeonManager;

	private IDungeonManager getDungeonManager
	{
		get
		{
			if (m_dungeonManager == null)
			{
				m_dungeonManager = AzurWorld.DungeonMgr;
			}
			return m_dungeonManager;
		}
	}

	public void Dispose()
	{
		m_dungeonManager = null;
	}

	public void OnSocket_9505(int errorCode, CampaignInfo o)
	{
		if (errorCode == 0)
		{
			AzurWorld.DungeonMgr.ServerInfoSync(o);
			int levelByDungeonId = TDDungeonEntrustTable.GetLevelByDungeonId((int)o.dungeonId);
			if (levelByDungeonId != 0)
			{
				StoreManager.GetStore<EntrustTaskNewStore>().setCurChallengeEntrustId(levelByDungeonId);
			}
			AzurWorld.DungeonEntrustManager.TryTriggerDungeonWin(o);
		}
	}

	public void OnSocket_9503(int errorCode, object arg2)
	{
		AzurWorld.playerMgr?.ClearCampaignPing();
	}

	public void OnSocket_9001(int errorCode, object arg2)
	{
		if (errorCode == 0 && arg2 is SCInstanceInfoSync sCInstanceInfoSync)
		{
			for (int i = 0; i < sCInstanceInfoSync.infos.Count; i++)
			{
				AzurWorld.DungeonMgr.RefreshInstanceInfo(sCInstanceInfoSync.infos.get_Item(i));
			}
		}
	}

	public void OnSocket_9004(int errorCode, CSRepeatedUint32 arg2)
	{
		if (errorCode == 0)
		{
			for (int i = 0; i < arg2.u32s.Length; i++)
			{
				AzurWorld.ManagedBattleMgr.SetShowDungeonId((int)arg2.u32s[i]);
			}
		}
	}

	public void OnSocket_9512(int errorCode, object arg2)
	{
		AzurWorld.DungeonEntrustManager.rsp_DungeonMultiCampaignInfoSync(arg2);
	}

	public void OnSocket_9513(int errorCode, object arg2)
	{
		AzurWorld.MultipleDungeonMgr.ServerInfoSync(arg2);
	}

	public void OnSocket_9567(int errorCode, MultiCampaignBaseInfo rsp)
	{
		AzurWorld.MultipleDungeonMgr.ServerBaseInfoSync(rsp);
	}

	public void OnSocket_11270(int errorCode, object arg2)
	{
		AzurWorld.MultipleDungeonMgr.ServerSyncPlayStory(arg2);
	}

	public void OnSocket_11271(int errorCode, object arg2)
	{
		AzurWorld.MultipleDungeonMgr.ServerSyncStopStory(arg2);
	}
}
