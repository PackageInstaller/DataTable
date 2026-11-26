using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAbyssGlobalView : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__clearInheritFlag;

	[ProtoMember(1, Name = "clear_inherit_flag")]
	public bool clearInheritFlag
	{
		get
		{
			return __pbn__clearInheritFlag == true;
		}
		set
		{
			__pbn__clearInheritFlag = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetClearInheritFlag(bool clearInheritFlag)
	{
		if (!ProtoPoolBase.CheckDefault(clearInheritFlag))
		{
			this.clearInheritFlag = clearInheritFlag;
		}
	}

	public bool ShouldSerializeClearInheritFlag()
	{
		return __pbn__clearInheritFlag.HasValue;
	}

	public void ResetClearInheritFlag()
	{
		__pbn__clearInheritFlag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetClearInheritFlag();
	}
}
