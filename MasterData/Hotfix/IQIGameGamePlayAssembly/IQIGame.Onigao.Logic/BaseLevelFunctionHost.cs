using System.Collections.Generic;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public abstract class BaseLevelFunctionHost : BaseLevelEO
{
	protected LevelBuffManager _buffManager;

	protected Dictionary<ServiceUnitIdIndex, bool> _serviceUnitEnabled = new Dictionary<ServiceUnitIdIndex, bool>();

	public abstract LevelRegion region { get; }

	public LevelBuffManager buffManager => _buffManager;

	public virtual void InitBuffs(IReadOnlyList<LevelBuffPOD> buffs)
	{
		ClearBuffMgr();
		if (buffs != null && buffs.Count > 0)
		{
			_buffManager = new LevelBuffManager(this);
			_buffManager.InitBuffs(buffs);
		}
	}

	public bool AddBuff(int cid, out LevelNormalBuff changedBuff, out int removeBuffCid)
	{
		_buffManager = _buffManager ?? new LevelBuffManager(this);
		return _buffManager.AddBuff(cid, out changedBuff, out removeBuffCid);
	}

	public bool RemoveBuff(int cid)
	{
		if (_buffManager == null)
		{
			return false;
		}
		return _buffManager.RemoveBuff(cid);
	}

	public bool AddBuffStack(int cid, int addValue, out LevelNormalBuff changeSuccessBuff)
	{
		changeSuccessBuff = null;
		if (_buffManager == null)
		{
			return false;
		}
		return _buffManager.AddBuffStack(cid, addValue, out changeSuccessBuff);
	}

	public virtual bool TriggerBuffService(ServiceTriggerType triggerType, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam))
	{
		if (_buffManager == null)
		{
			return false;
		}
		return _buffManager.TryTriggerService(triggerType, objectParam, valueTypeParam);
	}

	private void ClearBuffMgr()
	{
		if (_buffManager != null)
		{
			_buffManager.Dispose();
			_buffManager = null;
		}
	}

	public void RecordServiceUnitEnabled(int serviceId, int unitIndex, bool isEnabled)
	{
		_serviceUnitEnabled.set_Item(new ServiceUnitIdIndex(serviceId, unitIndex), isEnabled);
	}

	public bool GetRecordServiceUnitEnabled(int serviceId, int unitIndex, out bool enabled)
	{
		return _serviceUnitEnabled.TryGetValue(new ServiceUnitIdIndex(serviceId, unitIndex), out enabled);
	}

	public override void OnReset()
	{
		ClearBuffMgr();
		_serviceUnitEnabled.Clear();
	}
}
