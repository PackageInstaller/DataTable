using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class OverStarReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__star;

	[ProtoMember(1, Name = "star")]
	public uint star
	{
		get
		{
			return __pbn__star.GetValueOrDefault();
		}
		set
		{
			__pbn__star = value;
		}
	}

	[ProtoMember(2, Name = "rewards")]
	public Rewards rewards { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStar(uint star)
	{
		if (!ProtoPoolBase.CheckDefault(star))
		{
			this.star = star;
		}
	}

	public bool ShouldSerializeStar()
	{
		return __pbn__star.HasValue;
	}

	public void ResetStar()
	{
		__pbn__star = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStar();
		if (rewards != null)
		{
			ProtoFactory.Recycle(rewards);
			rewards = null;
		}
	}
}
