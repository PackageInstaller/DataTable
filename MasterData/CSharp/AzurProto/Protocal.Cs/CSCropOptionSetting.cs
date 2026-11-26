using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCropOptionSetting : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__optionSetting;

	[ProtoMember(1, Name = "option_setting")]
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
		ResetOptionSetting();
	}
}
