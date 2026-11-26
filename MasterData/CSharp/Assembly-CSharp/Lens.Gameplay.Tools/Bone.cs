using System.Collections.Generic;
using ProtoBuf;

namespace Lens.Gameplay.Tools;

[ProtoContract]
public class Bone
{
	[ProtoMember(1)]
	public string name { get; set; }

	[ProtoMember(2)]
	public List<BoneAnim> anims { get; set; } = new List<BoneAnim>();
}
