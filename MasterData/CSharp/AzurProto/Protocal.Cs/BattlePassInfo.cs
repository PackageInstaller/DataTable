using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattlePassInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__battlepassId;

	private uint? __pbn__level;

	private uint? __pbn__exp;

	private uint? __pbn__currWeekExp;

	private uint? __pbn__payState;

	private bool? __pbn__isRefund;

	[ProtoMember(1, Name = "battlepass_id")]
	public uint battlepassId
	{
		get
		{
			return __pbn__battlepassId.GetValueOrDefault();
		}
		set
		{
			__pbn__battlepassId = value;
		}
	}

	[ProtoMember(2, Name = "level")]
	public uint level
	{
		get
		{
			return __pbn__level.GetValueOrDefault();
		}
		set
		{
			__pbn__level = value;
		}
	}

	[ProtoMember(3, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	[ProtoMember(4, Name = "curr_week_exp")]
	public uint currWeekExp
	{
		get
		{
			return __pbn__currWeekExp.GetValueOrDefault();
		}
		set
		{
			__pbn__currWeekExp = value;
		}
	}

	[ProtoMember(5, Name = "day_task")]
	public List<BattlePassTaskInfo> dayTasks { get; } = new List<BattlePassTaskInfo>();

	[ProtoMember(6, Name = "week_task")]
	public List<BattlePassTaskInfo> weekTasks { get; } = new List<BattlePassTaskInfo>();

	[ProtoMember(7, Name = "forever_task")]
	public List<BattlePassTaskInfo> foreverTasks { get; } = new List<BattlePassTaskInfo>();

	[ProtoMember(8, Name = "pay_state")]
	public uint payState
	{
		get
		{
			return __pbn__payState.GetValueOrDefault();
		}
		set
		{
			__pbn__payState = value;
		}
	}

	[ProtoMember(9, Name = "recved_free_rewards")]
	public uint[] recvedFreeRewards { get; set; }

	[ProtoMember(10, Name = "recved_pay_rewards")]
	public uint[] recvedPayRewards { get; set; }

	[ProtoMember(11, Name = "is_refund")]
	public bool isRefund
	{
		get
		{
			return __pbn__isRefund == true;
		}
		set
		{
			__pbn__isRefund = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBattlepassId(uint battlepassId)
	{
		if (!ProtoPoolBase.CheckDefault(battlepassId))
		{
			this.battlepassId = battlepassId;
		}
	}

	public bool ShouldSerializeBattlepassId()
	{
		return __pbn__battlepassId.HasValue;
	}

	public void ResetBattlepassId()
	{
		__pbn__battlepassId = null;
	}

	public void SetLevel(uint level)
	{
		if (!ProtoPoolBase.CheckDefault(level))
		{
			this.level = level;
		}
	}

	public bool ShouldSerializeLevel()
	{
		return __pbn__level.HasValue;
	}

	public void ResetLevel()
	{
		__pbn__level = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public void SetCurrWeekExp(uint currWeekExp)
	{
		if (!ProtoPoolBase.CheckDefault(currWeekExp))
		{
			this.currWeekExp = currWeekExp;
		}
	}

	public bool ShouldSerializeCurrWeekExp()
	{
		return __pbn__currWeekExp.HasValue;
	}

	public void ResetCurrWeekExp()
	{
		__pbn__currWeekExp = null;
	}

	public void SetPayState(uint payState)
	{
		if (!ProtoPoolBase.CheckDefault(payState))
		{
			this.payState = payState;
		}
	}

	public bool ShouldSerializePayState()
	{
		return __pbn__payState.HasValue;
	}

	public void ResetPayState()
	{
		__pbn__payState = null;
	}

	public void SetIsRefund(bool isRefund)
	{
		if (!ProtoPoolBase.CheckDefault(isRefund))
		{
			this.isRefund = isRefund;
		}
	}

	public bool ShouldSerializeIsRefund()
	{
		return __pbn__isRefund.HasValue;
	}

	public void ResetIsRefund()
	{
		__pbn__isRefund = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBattlepassId();
		ResetLevel();
		ResetExp();
		ResetCurrWeekExp();
		foreach (BattlePassTaskInfo dayTask in dayTasks)
		{
			if (dayTask != null)
			{
				ProtoFactory.Recycle(dayTask);
			}
		}
		dayTasks.Clear();
		foreach (BattlePassTaskInfo weekTask in weekTasks)
		{
			if (weekTask != null)
			{
				ProtoFactory.Recycle(weekTask);
			}
		}
		weekTasks.Clear();
		foreach (BattlePassTaskInfo foreverTask in foreverTasks)
		{
			if (foreverTask != null)
			{
				ProtoFactory.Recycle(foreverTask);
			}
		}
		foreverTasks.Clear();
		ResetPayState();
		recvedFreeRewards = null;
		recvedPayRewards = null;
		ResetIsRefund();
	}
}
