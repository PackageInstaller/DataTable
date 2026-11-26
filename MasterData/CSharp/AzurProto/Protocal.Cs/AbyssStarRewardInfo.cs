using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AbyssStarRewardInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "reward_list")]
	public List<AbyssStarRewardNode> rewardLists { get; } = new List<AbyssStarRewardNode>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (AbyssStarRewardNode rewardList in rewardLists)
		{
			if (rewardList != null)
			{
				ProtoFactory.Recycle(rewardList);
			}
		}
		rewardLists.Clear();
	}
}
