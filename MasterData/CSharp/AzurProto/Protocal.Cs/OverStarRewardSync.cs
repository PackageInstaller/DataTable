using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class OverStarRewardSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "data")]
	public List<OverStarReward> datas { get; } = new List<OverStarReward>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (OverStarReward data in datas)
		{
			if (data != null)
			{
				ProtoFactory.Recycle(data);
			}
		}
		datas.Clear();
	}
}
