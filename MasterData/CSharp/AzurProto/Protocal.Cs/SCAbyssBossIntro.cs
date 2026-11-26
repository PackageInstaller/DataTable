using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCAbyssBossIntro : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__stageId;

	private uint? __pbn__targetId;

	[ProtoMember(1, Name = "stage_id")]
	public uint stageId
	{
		get
		{
			return __pbn__stageId.GetValueOrDefault();
		}
		set
		{
			__pbn__stageId = value;
		}
	}

	[ProtoMember(2, Name = "target_id")]
	public uint targetId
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStageId(uint stageId)
	{
		if (!ProtoPoolBase.CheckDefault(stageId))
		{
			this.stageId = stageId;
		}
	}

	public bool ShouldSerializeStageId()
	{
		return __pbn__stageId.HasValue;
	}

	public void ResetStageId()
	{
		__pbn__stageId = null;
	}

	public void SetTargetId(uint targetId)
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
		ResetStageId();
		ResetTargetId();
	}
}
