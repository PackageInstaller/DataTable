using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class BattleWorldBossSettlementPOD : IPOD
{
	public static readonly Func<BattleWorldBossSettlementPOD> FACTORY = () => new BattleWorldBossSettlementPOD();

	public static Func<BattleWorldBossSettlementPOD> DynamicFactory = FACTORY;

	public int eventCfgId;

	public int newLevel;

	public long dmg;

	public bool newRecord;

	public BattleWorldBossSettlementPOD()
	{
	}

	public BattleWorldBossSettlementPOD(int eventCfgId, int newLevel, long dmg, bool newRecord)
	{
		this.eventCfgId = eventCfgId;
		this.newLevel = newLevel;
		this.dmg = dmg;
		this.newRecord = newRecord;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(eventCfgId);
		_out.Write_int(newLevel);
		_out.Write_long(dmg);
		_out.Write_boolean(newRecord);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		eventCfgId = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		newLevel = _in.Read_int();
		if (_in.HasRemaining())
		{
			dmg = _in.Read_long();
			if (_in.HasRemaining())
			{
				newRecord = _in.Read_boolean();
			}
		}
	}

	public BattleWorldBossSettlementPOD Clone()
	{
		BattleWorldBossSettlementPOD battleWorldBossSettlementPOD = DynamicFactory();
		battleWorldBossSettlementPOD.eventCfgId = eventCfgId;
		battleWorldBossSettlementPOD.newLevel = newLevel;
		battleWorldBossSettlementPOD.dmg = dmg;
		battleWorldBossSettlementPOD.newRecord = newRecord;
		return battleWorldBossSettlementPOD;
	}

	public void Clear()
	{
		eventCfgId = 0;
		newLevel = 0;
		dmg = 0L;
		newRecord = false;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleWorldBossSettlementPOD [");
		stringBuilder.Append("eventCfgId=");
		stringBuilder.Append(eventCfgId);
		stringBuilder.Append(", newLevel=");
		stringBuilder.Append(newLevel);
		stringBuilder.Append(", dmg=");
		stringBuilder.Append(dmg);
		stringBuilder.Append(", newRecord=");
		stringBuilder.Append(newRecord);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
