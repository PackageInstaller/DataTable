using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class SystemUnlockStore : BaseStore
{
	private const int MaxUpOneLevelDepth = 64;

	private Dictionary<int, bool> _banMap;

	private Dictionary<uint, bool> _bitMap;

	private Dictionary<int, string> _banReason;

	public Dictionary<uint, bool> GetSystemUnlockDic => _bitMap;

	public void RspSyncLockSystem(uint[] lockSystems)
	{
		if (_bitMap == null)
		{
			_bitMap = new Dictionary<uint, bool>();
		}
		_bitMap.Clear();
		foreach (uint key in lockSystems)
		{
			_bitMap.set_Item(key, true);
		}
		AzurWorld.IntegrateMgr.SystemUnlockModule.InitalizeData();
		InitSystemUnlock();
		UnlockCSCacheStore.SetDirty();
	}

	public void RspSyncUnlockSystem(SCUnLockSync unLockData)
	{
		if (unLockData == null || unLockData.unlockIds == null || unLockData.unlockIds.Length == 0)
		{
			return;
		}
		uint[] unlockIds = unLockData.unlockIds;
		foreach (uint num in unlockIds)
		{
			if (_bitMap.ContainsKey(num))
			{
				SetSystemUnlock((int)num);
				AzurWorld.IntegrateMgr.SystemUnlockModule.AddSystem((int)num);
				AzurWorld.IntegrateMgr.SystemUnlockModule.RefreshLockers((int)num);
			}
		}
		UnlockCSCacheStore.SetDirty();
	}

	public void RspSyncBanSystem(SCProtoGMSystemCloseSync data)
	{
		if (data.syslists == null || data.syslists.Count == 0)
		{
			return;
		}
		foreach (GameSystemInfo syslist in data.syslists)
		{
			int num = (int)syslist.sysId;
			if (syslist.status != 0 && syslist.sysId != 0)
			{
				if (num == 18)
				{
					num = 99918;
				}
				_banMap.set_Item(num, true);
				_banReason.set_Item(num, syslist.reason);
			}
			else
			{
				if (num == 18)
				{
					num = 99918;
				}
				_banMap.Remove(num);
			}
			if (num == 9901 || num == 9903)
			{
				LuaShitManager.GetTable("L_WaterMarkManager").DoAction("refreshAll");
			}
			AzurWorld.IntegrateMgr.SystemUnlockModule.RefreshLockers(num);
		}
		UnlockCSCacheStore.SetDirty();
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.OnBanChange);
	}

	public void DispathChGuideTriggerEvent(int id)
	{
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.SystemUnlockGuideEvent, VarList.Get() < id);
	}

	public bool GetOnlySystemUnlock(uint systemId)
	{
		return !_bitMap.ContainsKey(systemId);
	}

	public bool GetOnlySystemUnlock(int systemId)
	{
		return !_bitMap.ContainsKey((uint)systemId);
	}

	public bool GetSystemIsOpen(int systemId)
	{
		if (GetOnlySystemUnlock(systemId))
		{
			return !GetSystemIsBan(systemId);
		}
		return false;
	}

	public bool IsUnlockedButGmBanned(int systemId)
	{
		if (GetOnlySystemUnlock(systemId))
		{
			return GetSystemIsBan(systemId);
		}
		return false;
	}

	public bool GetSystemIsBanWithReason(int systemId, out string reason)
	{
		bool systemIsBan = GetSystemIsBan(systemId);
		reason = string.Empty;
		if (systemIsBan)
		{
			reason = GetSystemBanReason(systemId);
			if (string.IsNullOrEmpty(reason))
			{
				reason = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(systemId).gmCloseTips.value;
			}
		}
		return systemIsBan;
	}

	public bool GetSystemIsBan(int systemId)
	{
		if (GetOnlySystemUnlock(systemId) && LuaShitManager.GuideManager.DoFunc<bool>("isGuideOnRunning"))
		{
			return false;
		}
		int num = systemId;
		int num2 = 0;
		while (num != 0)
		{
			if (_banMap.TryGetValue(num, out var value) & value)
			{
				return true;
			}
			TDSystemUnlock data = TDBaseTable<TDSystemUnlockTable, TDSystemUnlock, int>.GetData(num);
			if (data == null)
			{
				MJLog.LogError("系统解锁:未获取到配置{0}", num);
				return false;
			}
			num = data.upOneLevel;
			num2++;
			if (num2 > 64)
			{
				MJLog.LogError("系统解锁:上级功能配置存在循环或层级过深{0}", systemId);
				return false;
			}
		}
		return false;
	}

	public bool GetOnlySystemIsBan(int systemId)
	{
		if (_banMap.TryGetValue(systemId, out var value) & value)
		{
			return true;
		}
		return false;
	}

	public string GetSystemBanReason(int systemId)
	{
		if (_banReason.TryGetValue(systemId, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetLockedCount()
	{
		return _bitMap.Count;
	}

	public override void Initialize()
	{
		if (_banMap == null)
		{
			_banMap = new Dictionary<int, bool>();
		}
		if (_bitMap == null)
		{
			_bitMap = new Dictionary<uint, bool>();
		}
		if (_banReason == null)
		{
			_banReason = new Dictionary<int, string>();
		}
	}

	public override void Clear()
	{
		_bitMap?.Clear();
		_banMap?.Clear();
		_banReason?.Clear();
	}

	private void InitSystemUnlock()
	{
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.InitSystem, VarList.Get() < _banMap);
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.OnDataChange);
		AzurWorld.RedDotMgr.RefeshAllSystemRedDots();
	}

	public void SetSystemUnlock(int id)
	{
		SystemUnlockDriveArgs args = new SystemUnlockDriveArgs
		{
			systemID = id
		};
		DriveManager.DispatchDrive(EExternalDrive.SystemUnlock, args);
		if (_bitMap.ContainsKey((uint)id))
		{
			_bitMap.Remove((uint)id);
		}
		switch (id)
		{
		case 34:
			StoreManager.GetStore<GameEventStore>().MarkAllGameEventReddot();
			break;
		case 57:
		{
			string id2 = $"GameAct_New_{5001}";
			AzurWorld.RedDotMgr.MarkDirty(id2);
			AzurWorld.RedDotMgr.MarkDirty("GameAct");
			break;
		}
		}
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.UpdateSystem, VarList.Get() < id < value: true);
		EventAdapter<ESystemUnlockEvent>.instance?.Dispatch(ESystemUnlockEvent.OnDataChange);
	}
}
