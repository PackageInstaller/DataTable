using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueLikeScoreSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "score")]
	public List<RogueLikeScore> scores { get; } = new List<RogueLikeScore>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (RogueLikeScore score in scores)
		{
			if (score != null)
			{
				ProtoFactory.Recycle(score);
			}
		}
		scores.Clear();
	}
}
