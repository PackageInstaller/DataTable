using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActGetDetail : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__actId;

	[ProtoMember(1, Name = "act_id")]
	public uint actId
	{
		get
		{
			return __pbn__actId.GetValueOrDefault();
		}
		set
		{
			__pbn__actId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActId(uint actId)
	{
		if (!ProtoPoolBase.CheckDefault(actId))
		{
			this.actId = actId;
		}
	}

	public bool ShouldSerializeActId()
	{
		return __pbn__actId.HasValue;
	}

	public void ResetActId()
	{
		__pbn__actId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActId();
	}
}
