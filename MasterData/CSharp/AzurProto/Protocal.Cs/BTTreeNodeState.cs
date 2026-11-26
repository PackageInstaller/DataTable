using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BTTreeNodeState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private string __pbn__uid;

	private uint? __pbn__state;

	[ProtoMember(1, Name = "uid")]
	[DefaultValue("")]
	public string uid
	{
		get
		{
			return __pbn__uid ?? "";
		}
		set
		{
			__pbn__uid = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	public uint state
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

	public void SetUid(string uid)
	{
		if (!ProtoPoolBase.CheckDefault(uid))
		{
			this.uid = uid;
		}
	}

	public bool ShouldSerializeUid()
	{
		return __pbn__uid != null;
	}

	public void ResetUid()
	{
		__pbn__uid = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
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
		ResetUid();
		ResetState();
	}
}
