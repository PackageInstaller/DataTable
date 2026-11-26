using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ClientCond : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__condId;

	[ProtoMember(1, Name = "cond_id")]
	public uint condId
	{
		get
		{
			return __pbn__condId.GetValueOrDefault();
		}
		set
		{
			__pbn__condId = value;
		}
	}

	[ProtoMember(2, Name = "cond_param_list")]
	public uint[] condParamLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCondId(uint condId)
	{
		if (!ProtoPoolBase.CheckDefault(condId))
		{
			this.condId = condId;
		}
	}

	public bool ShouldSerializeCondId()
	{
		return __pbn__condId.HasValue;
	}

	public void ResetCondId()
	{
		__pbn__condId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCondId();
		condParamLists = null;
	}
}
