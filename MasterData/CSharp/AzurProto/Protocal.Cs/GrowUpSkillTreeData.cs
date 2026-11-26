using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpSkillTreeData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "chains")]
	public List<SkillTreeChainData> chains { get; } = new List<SkillTreeChainData>();

	[ProtoMember(2, Name = "unlocked_nodes")]
	public uint[] unlockedNodes { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SkillTreeChainData chain in chains)
		{
			if (chain != null)
			{
				ProtoFactory.Recycle(chain);
			}
		}
		chains.Clear();
		unlockedNodes = null;
	}
}
