using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BreakVal : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__val;

	private ulong? __pbn__chgTimeP;

	private uint? __pbn__weakState;

	private int? __pbn__maxVal;

	private uint? __pbn__weakBreakTimes;

	private bool? __pbn__useOneBreak;

	[ProtoMember(1, Name = "val")]
	public int val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
		}
	}

	[ProtoMember(3, Name = "chg_time_p")]
	public ulong chgTimeP
	{
		get
		{
			return __pbn__chgTimeP.GetValueOrDefault();
		}
		set
		{
			__pbn__chgTimeP = value;
		}
	}

	[ProtoMember(4, Name = "weak_state")]
	public uint weakState
	{
		get
		{
			return __pbn__weakState.GetValueOrDefault();
		}
		set
		{
			__pbn__weakState = value;
		}
	}

	[ProtoMember(5, Name = "max_val")]
	public int maxVal
	{
		get
		{
			return __pbn__maxVal.GetValueOrDefault();
		}
		set
		{
			__pbn__maxVal = value;
		}
	}

	[ProtoMember(6, Name = "weak_break_times")]
	public uint weakBreakTimes
	{
		get
		{
			return __pbn__weakBreakTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__weakBreakTimes = value;
		}
	}

	[ProtoMember(7, Name = "use_one_break")]
	public bool useOneBreak
	{
		get
		{
			return __pbn__useOneBreak == true;
		}
		set
		{
			__pbn__useOneBreak = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetVal(int val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
	}

	public void SetChgTimeP(ulong chgTimeP)
	{
		if (!ProtoPoolBase.CheckDefault(chgTimeP))
		{
			this.chgTimeP = chgTimeP;
		}
	}

	public bool ShouldSerializeChgTimeP()
	{
		return __pbn__chgTimeP.HasValue;
	}

	public void ResetChgTimeP()
	{
		__pbn__chgTimeP = null;
	}

	public void SetWeakState(uint weakState)
	{
		if (!ProtoPoolBase.CheckDefault(weakState))
		{
			this.weakState = weakState;
		}
	}

	public bool ShouldSerializeWeakState()
	{
		return __pbn__weakState.HasValue;
	}

	public void ResetWeakState()
	{
		__pbn__weakState = null;
	}

	public void SetMaxVal(int maxVal)
	{
		if (!ProtoPoolBase.CheckDefault(maxVal))
		{
			this.maxVal = maxVal;
		}
	}

	public bool ShouldSerializeMaxVal()
	{
		return __pbn__maxVal.HasValue;
	}

	public void ResetMaxVal()
	{
		__pbn__maxVal = null;
	}

	public void SetWeakBreakTimes(uint weakBreakTimes)
	{
		if (!ProtoPoolBase.CheckDefault(weakBreakTimes))
		{
			this.weakBreakTimes = weakBreakTimes;
		}
	}

	public bool ShouldSerializeWeakBreakTimes()
	{
		return __pbn__weakBreakTimes.HasValue;
	}

	public void ResetWeakBreakTimes()
	{
		__pbn__weakBreakTimes = null;
	}

	public void SetUseOneBreak(bool useOneBreak)
	{
		if (!ProtoPoolBase.CheckDefault(useOneBreak))
		{
			this.useOneBreak = useOneBreak;
		}
	}

	public bool ShouldSerializeUseOneBreak()
	{
		return __pbn__useOneBreak.HasValue;
	}

	public void ResetUseOneBreak()
	{
		__pbn__useOneBreak = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetVal();
		ResetChgTimeP();
		ResetWeakState();
		ResetMaxVal();
		ResetWeakBreakTimes();
		ResetUseOneBreak();
	}
}
