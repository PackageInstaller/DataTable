using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSEnterEntrust : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__entrustId;

	[ProtoMember(1, Name = "entrust_id")]
	public uint entrustId
	{
		get
		{
			return __pbn__entrustId.GetValueOrDefault();
		}
		set
		{
			__pbn__entrustId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEntrustId(uint entrustId)
	{
		if (!ProtoPoolBase.CheckDefault(entrustId))
		{
			this.entrustId = entrustId;
		}
	}

	public bool ShouldSerializeEntrustId()
	{
		return __pbn__entrustId.HasValue;
	}

	public void ResetEntrustId()
	{
		__pbn__entrustId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEntrustId();
	}
}
