using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaScoreInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "score_infos")]
	public List<KiboDuelArenaScoreInfo> scoreInfos { get; } = new List<KiboDuelArenaScoreInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (KiboDuelArenaScoreInfo scoreInfo in scoreInfos)
		{
			if (scoreInfo != null)
			{
				ProtoFactory.Recycle(scoreInfo);
			}
		}
		scoreInfos.Clear();
	}
}
