using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class laborInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__laborId;

	private uint? __pbn__laborGrade;

	private uint? __pbn__upperLaborGrade;

	private uint? __pbn__laborExp;

	[ProtoMember(1, Name = "labor_id")]
	public uint laborId
	{
		get
		{
			return __pbn__laborId.GetValueOrDefault();
		}
		set
		{
			__pbn__laborId = value;
		}
	}

	[ProtoMember(2, Name = "labor_grade")]
	public uint laborGrade
	{
		get
		{
			return __pbn__laborGrade.GetValueOrDefault();
		}
		set
		{
			__pbn__laborGrade = value;
		}
	}

	[ProtoMember(3, Name = "upper_labor_grade")]
	public uint upperLaborGrade
	{
		get
		{
			return __pbn__upperLaborGrade.GetValueOrDefault();
		}
		set
		{
			__pbn__upperLaborGrade = value;
		}
	}

	[ProtoMember(4, Name = "labor_exp")]
	public uint laborExp
	{
		get
		{
			return __pbn__laborExp.GetValueOrDefault();
		}
		set
		{
			__pbn__laborExp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetLaborId(uint laborId)
	{
		if (!ProtoPoolBase.CheckDefault(laborId))
		{
			this.laborId = laborId;
		}
	}

	public bool ShouldSerializeLaborId()
	{
		return __pbn__laborId.HasValue;
	}

	public void ResetLaborId()
	{
		__pbn__laborId = null;
	}

	public void SetLaborGrade(uint laborGrade)
	{
		if (!ProtoPoolBase.CheckDefault(laborGrade))
		{
			this.laborGrade = laborGrade;
		}
	}

	public bool ShouldSerializeLaborGrade()
	{
		return __pbn__laborGrade.HasValue;
	}

	public void ResetLaborGrade()
	{
		__pbn__laborGrade = null;
	}

	public void SetUpperLaborGrade(uint upperLaborGrade)
	{
		if (!ProtoPoolBase.CheckDefault(upperLaborGrade))
		{
			this.upperLaborGrade = upperLaborGrade;
		}
	}

	public bool ShouldSerializeUpperLaborGrade()
	{
		return __pbn__upperLaborGrade.HasValue;
	}

	public void ResetUpperLaborGrade()
	{
		__pbn__upperLaborGrade = null;
	}

	public void SetLaborExp(uint laborExp)
	{
		if (!ProtoPoolBase.CheckDefault(laborExp))
		{
			this.laborExp = laborExp;
		}
	}

	public bool ShouldSerializeLaborExp()
	{
		return __pbn__laborExp.HasValue;
	}

	public void ResetLaborExp()
	{
		__pbn__laborExp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLaborId();
		ResetLaborGrade();
		ResetUpperLaborGrade();
		ResetLaborExp();
	}
}
