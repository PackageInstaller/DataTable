using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSFsmInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1)]
	public List<FsmParamChange> paramChanges { get; } = new List<FsmParamChange>();

	[ProtoMember(2)]
	public List<FsmStateChange> stateChanges { get; } = new List<FsmStateChange>();

	[ProtoMember(3, Name = "stringMap")]
	public List<string> stringMaps { get; } = new List<string>();

	[ProtoMember(4, Name = "changes")]
	public List<FsmChange> changes { get; } = new List<FsmChange>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FsmParamChange paramChange in paramChanges)
		{
			if (paramChange != null)
			{
				ProtoFactory.Recycle(paramChange);
			}
		}
		paramChanges.Clear();
		foreach (FsmStateChange stateChange in stateChanges)
		{
			if (stateChange != null)
			{
				ProtoFactory.Recycle(stateChange);
			}
		}
		stateChanges.Clear();
		stringMaps.Clear();
		foreach (FsmChange change in changes)
		{
			if (change != null)
			{
				ProtoFactory.Recycle(change);
			}
		}
		changes.Clear();
	}
}
