using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class UnlockScience : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__sciId;

	private uint? __pbn__state;

	[ProtoMember(1, Name = "sci_id")]
	public uint sciId
	{
		get
		{
			return __pbn__sciId.GetValueOrDefault();
		}
		set
		{
			__pbn__sciId = value;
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

	[ProtoMember(3, Name = "unlock_val")]
	public List<UnlockVal> unlockVals { get; } = new List<UnlockVal>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSciId(uint sciId)
	{
		if (!ProtoPoolBase.CheckDefault(sciId))
		{
			this.sciId = sciId;
		}
	}

	public bool ShouldSerializeSciId()
	{
		return __pbn__sciId.HasValue;
	}

	public void ResetSciId()
	{
		__pbn__sciId = null;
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
		ResetSciId();
		ResetState();
		foreach (UnlockVal unlockVal in unlockVals)
		{
			if (unlockVal != null)
			{
				ProtoFactory.Recycle(unlockVal);
			}
		}
		unlockVals.Clear();
	}
}
