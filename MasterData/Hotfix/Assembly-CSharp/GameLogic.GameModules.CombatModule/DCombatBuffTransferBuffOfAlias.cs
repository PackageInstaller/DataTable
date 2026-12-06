using System.Collections.Generic;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffTransferBuffOfAlias : DCombatBuff
{
	private List<DCombatBuffData> _records;

	protected override void Start()
	{
		if (_instigator?.combater == null)
		{
			return;
		}
		_records = new List<DCombatBuffData>();
		List<DCombatBuff> list = ((!(_buffData.stringParam[1].ToLower() == "true")) ? _instigator.combater.GetBuffOfAlias(_buffData.stringParam[0]) : _core.Self.GetBuffOfAlias(_buffData.stringParam[0]));
		if (list == null || list.Count <= 0)
		{
			return;
		}
		foreach (DCombatBuff item in list)
		{
			_records.Add(item.ToData());
		}
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		if (_records == null || _records.Count == 0)
		{
			return;
		}
		foreach (DCombatBuffData record in _records)
		{
			_core.Self.CreateBuff(record.id, record.life, _instigator)?.FromData(record);
		}
	}
}
