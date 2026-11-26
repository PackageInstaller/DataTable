using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeLevelNewBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__level;

	private uint? __pbn__exp;

	private uint? __pbn__optionSetting;

	[ProtoMember(1, Name = "level")]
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

	[ProtoMember(2, Name = "exp")]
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

	[ProtoMember(3, Name = "option_setting")]
	public uint optionSetting
	{
		get
		{
			return __pbn__optionSetting.GetValueOrDefault();
		}
		set
		{
			__pbn__optionSetting = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetOptionSetting(uint optionSetting)
	{
		if (!ProtoPoolBase.CheckDefault(optionSetting))
		{
			this.optionSetting = optionSetting;
		}
	}

	public bool ShouldSerializeOptionSetting()
	{
		return __pbn__optionSetting.HasValue;
	}

	public void ResetOptionSetting()
	{
		__pbn__optionSetting = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetLevel();
		ResetExp();
		ResetOptionSetting();
	}
}
