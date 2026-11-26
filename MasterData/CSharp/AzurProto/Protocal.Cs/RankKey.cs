using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RankKey : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private RankType? __pbn__typ;

	private uint? __pbn__activityId;

	private uint? __pbn__confId;

	[ProtoMember(1, Name = "typ")]
	[DefaultValue(RankType.RtInvalid)]
	public RankType typ
	{
		get
		{
			return __pbn__typ.GetValueOrDefault();
		}
		set
		{
			__pbn__typ = value;
		}
	}

	[ProtoMember(2, Name = "activity_id")]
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

	[ProtoMember(3, Name = "conf_id")]
	public uint confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTyp(RankType typ)
	{
		if (!ProtoPoolBase.CheckDefault(in typ))
		{
			this.typ = typ;
		}
	}

	public bool ShouldSerializeTyp()
	{
		return __pbn__typ.HasValue;
	}

	public void ResetTyp()
	{
		__pbn__typ = null;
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

	public void SetConfId(uint confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTyp();
		ResetActivityId();
		ResetConfId();
	}
}
