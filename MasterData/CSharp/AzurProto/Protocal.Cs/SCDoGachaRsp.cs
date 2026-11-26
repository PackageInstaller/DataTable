using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCDoGachaRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "gacha_results")]
	public List<GachaResult> gachaResults { get; } = new List<GachaResult>();

	[ProtoMember(2, Name = "pool_info")]
	public GachaPoolInfo poolInfo { get; set; }

	[ProtoMember(3, Name = "other_pool_infos")]
	public List<GachaPoolInfo> otherPoolInfos { get; } = new List<GachaPoolInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (GachaResult gachaResult in gachaResults)
		{
			if (gachaResult != null)
			{
				ProtoFactory.Recycle(gachaResult);
			}
		}
		gachaResults.Clear();
		if (poolInfo != null)
		{
			ProtoFactory.Recycle(poolInfo);
			poolInfo = null;
		}
		foreach (GachaPoolInfo otherPoolInfo in otherPoolInfos)
		{
			if (otherPoolInfo != null)
			{
				ProtoFactory.Recycle(otherPoolInfo);
			}
		}
		otherPoolInfos.Clear();
	}
}
