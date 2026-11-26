using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FsmChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__targetId;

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
	public List<FsmParamChange> paramChanges { get; } = new List<FsmParamChange>();

	[ProtoMember(3)]
	public FsmStateChange stateChanges { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTargetId();
		foreach (FsmParamChange paramChange in paramChanges)
		{
			if (paramChange != null)
			{
				ProtoFactory.Recycle(paramChange);
			}
		}
		paramChanges.Clear();
		if (stateChanges != null)
		{
			ProtoFactory.Recycle(stateChanges);
			stateChanges = null;
		}
	}
}
