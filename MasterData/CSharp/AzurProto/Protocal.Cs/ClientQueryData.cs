using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ClientQueryData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__objId;

	private QueryObjState? __pbn__state;

	[ProtoMember(1, Name = "obj_id")]
	public uint objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	[DefaultValue(QueryObjState.QueryObjStateInvalid)]
	public QueryObjState state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetObjId(uint objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public void SetState(QueryObjState state)
	{
		if (!ProtoPoolBase.CheckDefault(in state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetObjId();
		ResetState();
	}
}
