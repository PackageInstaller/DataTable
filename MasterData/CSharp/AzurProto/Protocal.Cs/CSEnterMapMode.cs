using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEnterMapMode : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__singleMode;

	[ProtoMember(1, Name = "single_mode")]
	public bool singleMode
	{
		get
		{
			return __pbn__singleMode == true;
		}
		set
		{
			__pbn__singleMode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSingleMode(bool singleMode)
	{
		if (!ProtoPoolBase.CheckDefault(singleMode))
		{
			this.singleMode = singleMode;
		}
	}

	public bool ShouldSerializeSingleMode()
	{
		return __pbn__singleMode.HasValue;
	}

	public void ResetSingleMode()
	{
		__pbn__singleMode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSingleMode();
	}
}
