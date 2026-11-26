using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FsmStateChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetId;

	private int? __pbn__sourceStateType;

	private int? __pbn__targetStateType;

	private byte[] __pbn__stateArgs;

	private ulong? __pbn__elementUniqueId;

	[ProtoMember(1)]
	public ulong targetId
	{
		get
		{
			return __pbn__targetId.GetValueOrDefault();
		}
		set
		{
			__pbn__targetId = value;
		}
	}

	[ProtoMember(2)]
	public int sourceStateType
	{
		get
		{
			return __pbn__sourceStateType.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceStateType = value;
		}
	}

	[ProtoMember(3)]
	public int targetStateType
	{
		get
		{
			return __pbn__targetStateType.GetValueOrDefault();
		}
		set
		{
			__pbn__targetStateType = value;
		}
	}

	[ProtoMember(4)]
	public byte[] stateArgs
	{
		get
		{
			return __pbn__stateArgs;
		}
		set
		{
			__pbn__stateArgs = value;
		}
	}

	[ProtoMember(5)]
	public ulong elementUniqueId
	{
		get
		{
			return __pbn__elementUniqueId.GetValueOrDefault();
		}
		set
		{
			__pbn__elementUniqueId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTargetId(ulong targetId)
	{
		if (!ProtoPoolBase.CheckDefault(targetId))
		{
			this.targetId = targetId;
		}
	}

	public bool ShouldSerializeTargetId()
	{
		return __pbn__targetId.HasValue;
	}

	public void ResetTargetId()
	{
		__pbn__targetId = null;
	}

	public void SetSourceStateType(int sourceStateType)
	{
		if (!ProtoPoolBase.CheckDefault(sourceStateType))
		{
			this.sourceStateType = sourceStateType;
		}
	}

	public bool ShouldSerializeSourceStateType()
	{
		return __pbn__sourceStateType.HasValue;
	}

	public void ResetSourceStateType()
	{
		__pbn__sourceStateType = null;
	}

	public void SetTargetStateType(int targetStateType)
	{
		if (!ProtoPoolBase.CheckDefault(targetStateType))
		{
			this.targetStateType = targetStateType;
		}
	}

	public bool ShouldSerializeTargetStateType()
	{
		return __pbn__targetStateType.HasValue;
	}

	public void ResetTargetStateType()
	{
		__pbn__targetStateType = null;
	}

	public void SetStateArgs(byte[] stateArgs)
	{
		if (!ProtoPoolBase.CheckDefault(stateArgs))
		{
			this.stateArgs = stateArgs;
		}
	}

	public bool ShouldSerializeStateArgs()
	{
		return __pbn__stateArgs != null;
	}

	public void ResetStateArgs()
	{
		__pbn__stateArgs = null;
	}

	public void SetElementUniqueId(ulong elementUniqueId)
	{
		if (!ProtoPoolBase.CheckDefault(elementUniqueId))
		{
			this.elementUniqueId = elementUniqueId;
		}
	}

	public bool ShouldSerializeElementUniqueId()
	{
		return __pbn__elementUniqueId.HasValue;
	}

	public void ResetElementUniqueId()
	{
		__pbn__elementUniqueId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetId();
		ResetSourceStateType();
		ResetTargetStateType();
		ResetStateArgs();
		ResetElementUniqueId();
	}
}
