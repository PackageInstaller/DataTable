using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class MultiListData
{
	[ProtoMember(520101)]
	public List<MultiListBoxData> multiArray { get; set; }

	[ProtoMember(520102)]
	public int[] saveLen { get; set; }
}
