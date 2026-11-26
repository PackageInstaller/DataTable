using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.ProtoID;

namespace Azur.Gameplay.World.Proxy;

public class MultiDungeonProxy : SceneProxy, IProxyPrepare, IDungeonProxy
{
	private DungeonAOIRangeGetter m_DungeonAOIRangeGetter = new DungeonAOIRangeGetter();

	public int GetDungeonId()
	{
		return AzurWorld.MultipleDungeonMgr.GetDungeonID();
	}

	public void UpdateBlackboardValue(VarList data)
	{
		AzurWorld.MultipleDungeonMgr.UpdateBlackboardValue(data);
	}

	protected override void OnStart()
	{
		NetManager.SendMessage(CSProtoIDType.CSProtoMultiCampaignPlayerLoadFinish);
		AzurWorld.MultipleDungeonMgr.EnterScene(worldId);
	}

	protected override void OnDispose(VarList varList)
	{
		AzurWorld.AOI.RangeGetter = null;
		int sceneId = varList.GetInt(0);
		AzurWorld.MultipleDungeonMgr.LeaveScene(sceneId);
	}

	protected override void AddComponents()
	{
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			AddComponent<EnemyWavePreloadSPC>();
		}
		else
		{
			AddComponent<DungeonPreloadSPC>();
		}
	}

	public void PrepareProxy()
	{
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		int dungeonID = AzurWorld.MultipleDungeonMgr.GetDungeonID();
		if (component != null && 0 < dungeonID)
		{
			if (ProxyHelper.ShouldUseDungeonParam(GetDungeonId()))
			{
				m_DungeonAOIRangeGetter.InitDungeonParam();
				AzurWorld.AOI.RangeGetter = m_DungeonAOIRangeGetter;
			}
			component.StartPreload();
		}
		if (Macro.DUNGEON_WAVE_PRELOAD && 0 < dungeonID)
		{
			GetComponent<EnemyWavePreloadSPC>().StartPreload();
		}
	}

	public bool ProxyPrepared()
	{
		if (AzurWorld.MultipleDungeonMgr.GetDungeonID() == 0)
		{
			return true;
		}
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			return true;
		}
		bool result = false;
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		if (component != null)
		{
			result = component.IsLoadDone();
		}
		return result;
	}

	public float GetPrepareProgress()
	{
		if (AzurWorld.MultipleDungeonMgr.GetDungeonID() == 0)
		{
			return 1f;
		}
		if (Macro.DUNGEON_WAVE_PRELOAD)
		{
			return 1f;
		}
		float result = 0f;
		DungeonPreloadSPC component = GetComponent<DungeonPreloadSPC>();
		if (component != null)
		{
			result = component.GetProgress();
		}
		return result;
	}
}
