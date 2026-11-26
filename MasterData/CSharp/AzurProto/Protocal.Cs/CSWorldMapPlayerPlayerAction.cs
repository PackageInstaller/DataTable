using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapPlayerPlayerAction : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__action;

	[ProtoMember(1, Name = "action")]
	public uint action
	{
		get
		{
			return __pbn__action.GetValueOrDefault();
		}
		set
		{
			__pbn__action = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAction(uint action)
	{
		if (!ProtoPoolBase.CheckDefault(action))
		{
			this.action = action;
		}
	}

	public bool ShouldSerializeAction()
	{
		return __pbn__action.HasValue;
	}

	public void ResetAction()
	{
		__pbn__action = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAction();
	}
}
