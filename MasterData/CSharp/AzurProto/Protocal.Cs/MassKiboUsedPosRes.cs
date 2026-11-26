using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MassKiboUsedPosRes : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__reqKey;

	[ProtoMember(1, Name = "req_key")]
	public uint reqKey
	{
		get
		{
			return __pbn__reqKey.GetValueOrDefault();
		}
		set
		{
			__pbn__reqKey = value;
		}
	}

	[ProtoMember(2, Name = "used_pos_list")]
	public uint[] usedPosLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReqKey(uint reqKey)
	{
		if (!ProtoPoolBase.CheckDefault(reqKey))
		{
			this.reqKey = reqKey;
		}
	}

	public bool ShouldSerializeReqKey()
	{
		return __pbn__reqKey.HasValue;
	}

	public void ResetReqKey()
	{
		__pbn__reqKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetReqKey();
		usedPosLists = null;
	}
}
