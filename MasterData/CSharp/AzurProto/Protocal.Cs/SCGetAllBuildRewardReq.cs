using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCGetAllBuildRewardReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__homeExp;

	[ProtoMember(1, Name = "base")]
	public List<BuildRewardBase> bases { get; } = new List<BuildRewardBase>();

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

	[ProtoMember(3, Name = "new_awards")]
	public List<Rewards> newAwards { get; } = new List<Rewards>();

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
		foreach (BuildRewardBase basis in bases)
		{
			if (basis != null)
			{
				ProtoFactory.Recycle(basis);
			}
		}
		bases.Clear();
		ResetHomeExp();
		foreach (Rewards newAward in newAwards)
		{
			if (newAward != null)
			{
				ProtoFactory.Recycle(newAward);
			}
		}
		newAwards.Clear();
	}
}
