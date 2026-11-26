using Azur.Gameplay.Core;
using Azur.Gameplay.FeatureControl;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class WorldMapSPC : SProxyComponent
{
	protected override void OnCreate()
	{
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.MyPlayerPosUpdate, OnMyPlayerPosUpdate);
	}

	protected override void OnDispose()
	{
		AzurWorld.AreaTriggerBuffMgr.OnExitMap();
		AzurWorld.AreaTriggerActionMgr.OnExitMap(targetProxy.worldId);
		AzurWorld.WorldUnitGroupManager.OnExitMap();
		AzurWorld.AOI.OnSceneLeave();
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.MyPlayerPosUpdate, OnMyPlayerPosUpdate);
		AzurWorld.STPMgr.UnloadAllSTP();
		AzurWorld.EMPMgr.UnLoadAllEMP();
		AzurWorld.EEPMgr.UnloadAllEEP();
		AzurWorld.EEPMgr.ResetIdRule();
		AzurWorld.WorldMapMgr.ClearUnits();
		AzurWorld.worldUnitMgr.ClearCurSceneUnits();
		AzurWorld.worldUnitMgr.ResetIdRule();
		AzurWorld.EnemyGroupMgr.ClearEnemyGroupUnits();
		AzurWorld.service.map.ClearWorldMapData();
		AzurWorld.service.entity.ClearWorldData();
		AzurWorld.InteractMgr.OnLeaveScene();
		AzurWorld.ScreenUIMgr.OnLeaveScene();
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(targetProxy.worldId);
		AzurWorld.FeatureControlMgr.RemoveDisableFeatureId(FeatureControlTarget.WorldMapBlock, data.blockList, isAll: true);
	}

	public void OnSceneLoaded()
	{
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(targetProxy.worldId);
		AzurWorld.FeatureControlMgr.InsetDisableFeatureId(FeatureControlTarget.WorldMapBlock, data.blockList);
		if (!TDWorldBorthposTable.QueryAOIPos(targetProxy.worldId, out var pos))
		{
			MJLog.LogError("AOI初始化找不到出生点，地图id [{0}] ", targetProxy.worldId);
		}
		AzurWorld.AOI.OnSceneEnter(targetProxy.worldId, pos);
		AzurWorld.InteractMgr.OnEnterScene();
		AzurWorld.service.map.PrepareWorldMapData();
	}

	protected override void OnUpdate(float deltaTime)
	{
		AzurWorld.service.map.Refreshing(deltaTime);
	}

	private void OnMyPlayerPosUpdate(EPlayerEvent id, VarList args = null)
	{
		AzurWorld.AOI.UpdateAOI(args.GetV3(0));
	}
}
