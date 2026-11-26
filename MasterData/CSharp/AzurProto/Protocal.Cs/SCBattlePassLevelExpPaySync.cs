using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCBattlePassLevelExpPaySync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__battlepassId;

	private uint? __pbn__level;

	private uint? __pbn__exp;

	private uint? __pbn__currWeekExp;

	private uint? __pbn__payState;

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

	[ProtoMember(5, Name = "pay_state")]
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBattlepassId();
		ResetLevel();
		ResetExp();
		ResetCurrWeekExp();
		ResetPayState();
	}
}
