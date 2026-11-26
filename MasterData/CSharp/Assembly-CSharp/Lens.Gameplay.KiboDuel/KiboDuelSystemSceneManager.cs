using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.KiboDuel;

public class KiboDuelSystemSceneManager : BasePlay
{
	private LuaTable _petDuelStore;

	private LuaTable PetDuelStore
	{
		get
		{
			if (_petDuelStore != null)
			{
				return _petDuelStore;
			}
			_petDuelStore = LuaManager.GetTable("L_PetDuelStore");
			return _petDuelStore;
		}
	}

	protected override void OnCreate()
	{
	}

	protected override void OnDispose()
	{
	}

	public void OpenKiboArenaUI(Action<bool> callback = null)
	{
		LuaTable table = LuaManager.GetLuaEnv().NewTable();
		LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
		luaUIOptions.table = table;
		luaUIOptions.controlMove = false;
		UIManager.OpenRoot("pagePetDuel", luaUIOptions, callback);
	}

	public void OpenKiboDuelUI()
	{
		UIManager.OpenRoot("pagePetDuel");
	}

	public void StartKiboDuel()
	{
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			RecordManager.ExitClear();
			if (AzurWorld.KiboDuelArenaMgr.serverStatus < KiboDuelArenaStatus.KiboDuelArenaStatusRegular)
			{
				StoreManager.GetStore<KiBoDuelStore>().ClearRecordData();
			}
			AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
			AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
		}
	}

	public void ExitKiboDuel()
	{
		AzurWorld.KiboDuelSystemMgr.OnUnloadKiBoDuel();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			if (Macro.IsKiboDuelSimulator)
			{
				UIManager.OpenRoot("pageMainKiboDuelSimulator");
			}
			else if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
			{
				UIManager.OpenRoot("pageMainCity");
			}
			KiboDuelAPI.DisposePlayerUnitAdapter();
			AzurWorld.playerMgr.myPlayerUnitAdapter.pause = false;
			AzurWorld.playerMgr.myPlayerUnitAdapter.ResumePlayerUnit();
		}
	}

	public void DealEnterKiBoDuel()
	{
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			KiboDuelAPI.SwitchEnterKiboDuel();
		}
	}

	public void RestartKiBoDuel(EKiboDuelEvent e, VarList v)
	{
		if (!AzurWorld.KiboDuelSystemMgr.isNestCoop)
		{
			AzurWorld.KiboDuelSystemMgr.OnUnloadKiBoDuel();
			KiBoDuelLuaWrapper.RestartDuel();
			int num = PetDuelStore.DoFunc<int>("getCurChallengeLevelId");
			if (num == 0)
			{
				Debug.LogError("出问题了，不该走到这,获取的关卡id为0");
				num = 1001;
			}
			DealEnterKiBoDuel();
			if (StoreManager.GetStore<EntrustTaskNewStore>().isActivityEntrustLevel(num))
			{
				LuaShitManager.L_GameEventStore.DoAction("req_CSProtoKiboDuelGetGroup", num);
			}
		}
	}
}
