using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapPoseInvite : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__poseId;

	[ProtoMember(1, Name = "pose_id")]
	public uint poseId
	{
		get
		{
			return __pbn__poseId.GetValueOrDefault();
		}
		set
		{
			__pbn__poseId = value;
		}
	}

	[ProtoMember(2, Name = "target_info")]
	public List<WorldMapPlayer> targetInfoes { get; } = new List<WorldMapPlayer>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPoseId(uint poseId)
	{
		if (!ProtoPoolBase.CheckDefault(poseId))
		{
			this.poseId = poseId;
		}
	}

	public bool ShouldSerializePoseId()
	{
		return __pbn__poseId.HasValue;
	}

	public void ResetPoseId()
	{
		__pbn__poseId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPoseId();
		foreach (WorldMapPlayer targetInfo in targetInfoes)
		{
			if (targetInfo != null)
			{
				ProtoFactory.Recycle(targetInfo);
			}
		}
		targetInfoes.Clear();
	}
}
