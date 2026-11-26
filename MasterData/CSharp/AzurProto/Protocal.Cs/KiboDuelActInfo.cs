using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelActInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__kiboDuelUid;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "kibo_duel_uid")]
	public uint kiboDuelUid
	{
		get
		{
			return __pbn__kiboDuelUid.GetValueOrDefault();
		}
		set
		{
			__pbn__kiboDuelUid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public void SetKiboDuelUid(uint kiboDuelUid)
	{
		if (!ProtoPoolBase.CheckDefault(kiboDuelUid))
		{
			this.kiboDuelUid = kiboDuelUid;
		}
	}

	public bool ShouldSerializeKiboDuelUid()
	{
		return __pbn__kiboDuelUid.HasValue;
	}

	public void ResetKiboDuelUid()
	{
		__pbn__kiboDuelUid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetKiboDuelUid();
	}
}
