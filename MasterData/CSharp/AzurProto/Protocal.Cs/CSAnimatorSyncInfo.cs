using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSAnimatorSyncInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1)]
	public List<FsmParamChange> paramChanges { get; } = new List<FsmParamChange>();

	[ProtoMember(2, Name = "animator_info")]
	public List<AnimatorInfo> animatorInfoes { get; } = new List<AnimatorInfo>();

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
		foreach (AnimatorInfo animatorInfo in animatorInfoes)
		{
			if (animatorInfo != null)
			{
				ProtoFactory.Recycle(animatorInfo);
			}
		}
		animatorInfoes.Clear();
	}
}
