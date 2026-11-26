using System.Collections.Generic;
using ProtoBuf;

namespace Lens.Gameplay.Tools;

[ProtoContract]
public class BoneBakeData
{
	[ProtoMember(1)]
	public string rootName { get; set; }

	[ProtoMember(2)]
	public int sampleRate { get; set; }

	[ProtoMember(3)]
	public List<Bone> bones { get; set; } = new List<Bone>();
}
