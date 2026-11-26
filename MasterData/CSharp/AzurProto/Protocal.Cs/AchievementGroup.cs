using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AchievementGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private bool? __pbn__isReward;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "is_reward")]
	public bool isReward
	{
		get
		{
			return __pbn__isReward == true;
		}
		set
		{
			__pbn__isReward = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetIsReward(bool isReward)
	{
		if (!ProtoPoolBase.CheckDefault(isReward))
		{
			this.isReward = isReward;
		}
	}

	public bool ShouldSerializeIsReward()
	{
		return __pbn__isReward.HasValue;
	}

	public void ResetIsReward()
	{
		__pbn__isReward = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetIsReward();
	}
}
