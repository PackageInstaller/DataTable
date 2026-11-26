using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGetAutoWorkCropReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__homeExp;

	[ProtoMember(1, Name = "reward")]
	public Rewards reward { get; set; }

	[ProtoMember(2, Name = "home_exp")]
	public uint homeExp
	{
		get
		{
			return __pbn__homeExp.GetValueOrDefault();
		}
		set
		{
			__pbn__homeExp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHomeExp(uint homeExp)
	{
		if (!ProtoPoolBase.CheckDefault(homeExp))
		{
			this.homeExp = homeExp;
		}
	}

	public bool ShouldSerializeHomeExp()
	{
		return __pbn__homeExp.HasValue;
	}

	public void ResetHomeExp()
	{
		__pbn__homeExp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (reward != null)
		{
			ProtoFactory.Recycle(reward);
			reward = null;
		}
		ResetHomeExp();
	}
}
