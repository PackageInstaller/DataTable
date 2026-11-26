using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Play;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.UI.ItemCD;

public class ItemCdStore : BaseStore
{
	private Dictionary<uint, MedicineInfo> _medicineInfos = new Dictionary<uint, MedicineInfo>();

	private int m_MedicineCDUpateTimerId;

	private MedicineInfo medicineInfo;

	private readonly Dictionary<uint, uint> _lastRemainingSeconds = new Dictionary<uint, uint>();

	private readonly List<uint> _itemsToRemove = new List<uint>();

	public override void Initialize()
	{
		OnInit();
	}

	public void syncMedicineCdInfo(SCMedicineInfoSync infoSync)
	{
		if (infoSync.infos != null)
		{
			foreach (MedicineInfo info in infoSync.infos)
			{
				if (_medicineInfos.ContainsKey(info.type))
				{
					_medicineInfos.set_Item(info.type, info);
				}
				else
				{
					_medicineInfos.Add(info.type, info);
				}
			}
		}
		OnServerSync(infoSync);
	}

	public Dictionary<uint, MedicineInfo> GetMedicineCdInfos()
	{
		return _medicineInfos;
	}

	public MedicineInfo GetMedicineInfoByType(uint type)
	{
		if (_medicineInfos.ContainsKey(type))
		{
			return _medicineInfos.get_Item(type);
		}
		return null;
	}

	public int GetCurrentMedicineCDByType(uint type)
	{
		if (_medicineInfos.ContainsKey(type))
		{
			uint cdExpire = _medicineInfos.get_Item(type).cdExpire;
			uint currentUnixTimestamp = GetCurrentUnixTimestamp();
			return (int)(cdExpire - currentUnixTimestamp);
		}
		return 0;
	}

	public void RegisterEvent(EMedicineCdEvent eMedicineCdStoreEvent, IEventDispatcher<EMedicineCdEvent>.Listener listener)
	{
		EventAdapter<EMedicineCdEvent>.instance.Listen(eMedicineCdStoreEvent, listener);
	}

	public void UnregisterEvent(EMedicineCdEvent eMedicineCdStoreEvent, IEventDispatcher<EMedicineCdEvent>.Listener listener)
	{
		EventAdapter<EMedicineCdEvent>.instance.Cancel(eMedicineCdStoreEvent, listener);
	}

	public bool HasCoolDown(uint type)
	{
		if (_medicineInfos.ContainsKey(type))
		{
			return true;
		}
		return false;
	}

	public override void Clear()
	{
		_medicineInfos.Clear();
		m_MedicineCDUpateTimerId = 0;
		_lastRemainingSeconds.Clear();
		_itemsToRemove.Clear();
	}

	private void OnInit()
	{
		m_MedicineCDUpateTimerId = TimerMgr.instance.Once(UpdateTick, 0.02f);
		EventAdapter<EMedicineCdEvent>.CreateInstance();
	}

	private void OnServerSync(SCMedicineInfoSync infoSync)
	{
		if (infoSync.infos == null)
		{
			return;
		}
		long num = GetCurrentUnixTimestamp();
		foreach (MedicineInfo info in infoSync.infos)
		{
			if (num >= info.cdExpire)
			{
				if (_medicineInfos.ContainsKey(info.type))
				{
					FinishCd(info.type);
				}
			}
			else
			{
				_medicineInfos.set_Item(info.type, info);
				uint num2 = (uint)Mathf.Ceil(info.cdExpire - num);
				_lastRemainingSeconds.set_Item(info.type, num2);
				DispatchCdStartEvent(info.type, num2);
			}
		}
	}

	public void UpdateTick(float dt)
	{
		if (_medicineInfos.Count == 0)
		{
			return;
		}
		uint currentServerTimestamp = GetCurrentServerTimestamp();
		foreach (KeyValuePair<uint, MedicineInfo> medicineInfo in _medicineInfos)
		{
			uint key = medicineInfo.Key;
			MedicineInfo value = medicineInfo.Value;
			if (currentServerTimestamp >= value.cdExpire)
			{
				_itemsToRemove.Add(key);
				continue;
			}
			uint num = (uint)Mathf.Ceil(value.cdExpire - currentServerTimestamp);
			if (!_lastRemainingSeconds.ContainsKey(key) || _lastRemainingSeconds.get_Item(key) != num)
			{
				_lastRemainingSeconds.set_Item(key, num);
				DispatchCdChangeEvent(key, num);
			}
		}
		if (_itemsToRemove.Count <= 0)
		{
			return;
		}
		foreach (uint item in _itemsToRemove)
		{
			FinishCd(item);
		}
		_itemsToRemove.Clear();
	}

	private void FinishCd(uint type)
	{
		_medicineInfos.Remove(type);
		_lastRemainingSeconds.Remove(type);
		VarList varList = VarList.Get();
		varList.AddULong(type);
		EventAdapter<EMedicineCdEvent>.instance.Dispatch(EMedicineCdEvent.OnCdFinished, varList);
	}

	private void DispatchCdStartEvent(uint type, uint remainingSeconds)
	{
		VarList varList = VarList.Get();
		varList.AddULong(type);
		varList.AddULong(remainingSeconds);
		EventAdapter<EMedicineCdEvent>.instance.Dispatch(EMedicineCdEvent.OnCdStarted, varList);
	}

	private void DispatchCdChangeEvent(uint type, uint remainingSeconds)
	{
		VarList varList = VarList.Get();
		varList.AddULong(type);
		varList.AddULong(remainingSeconds);
		EventAdapter<EMedicineCdEvent>.instance.Dispatch(EMedicineCdEvent.OnCdSecondChanged, varList);
	}

	private uint GetCurrentServerTimestamp()
	{
		return (uint)TimeUtility.NowServer;
	}

	public uint GetCurrentUnixTimestamp()
	{
		return (uint)TimeUtility.NowServer;
	}
}
