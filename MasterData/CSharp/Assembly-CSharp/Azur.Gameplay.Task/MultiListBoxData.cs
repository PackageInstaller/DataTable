using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class MultiListBoxData
{
	[ProtoMember(520105)]
	public int listStartNumber { get; set; }

	[ProtoMember(520106)]
	public List<int> saveLen { get; set; }
}
