using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFightReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__reason;

	private ulong? __pbn__objId;

	[ProtoMember(1, Name = "rewards")]
	public Rewards rewards { get; set; }

	[ProtoMember(2, Name = "reason")]
	public uint reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(3, Name = "element_rewards")]
	public Rewards elementRewards { get; set; }

	[ProtoMember(4, Name = "obj_id")]
	public ulong objId
	{
		get
		{
			return __pbn__objId.GetValueOrDefault();
		}
		set
		{
			__pbn__objId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public void SetObjId(ulong objId)
	{
		if (!ProtoPoolBase.CheckDefault(objId))
		{
			this.objId = objId;
		}
	}

	public bool ShouldSerializeObjId()
	{
		return __pbn__objId.HasValue;
	}

	public void ResetObjId()
	{
		__pbn__objId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
		ResetReason();
		if (elementRewards != null)
		{
			ProtoFactory.Recycle(elementRewards);
			elementRewards = null;
		}
		ResetObjId();
	}
}
