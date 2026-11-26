using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SoulEssenceBagInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "soulessences")]
	public List<SoulEssence> soulessences { get; } = new List<SoulEssence>();

	[ProtoMember(2, Name = "del_pos")]
	public uint[] delPos { get; set; }

	[ProtoMember(3, Name = "cfg_story_id")]
	public uint[] cfgStoryIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SoulEssence soulessence in soulessences)
		{
			if (soulessence != null)
			{
				ProtoFactory.Recycle(soulessence);
			}
		}
		soulessences.Clear();
		delPos = null;
		cfgStoryIds = null;
	}
}
