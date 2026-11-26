using System.Collections.Generic;
using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskNpcOperatioData
{
	[ProtoMember(520301)]
	public int npcId { get; set; }

	[ProtoMember(520302)]
	public int storyId { get; set; }

	[ProtoMember(520303)]
	public List<int> createList { get; set; }

	[ProtoMember(520304)]
	public List<int> inactiveList { get; set; }

	[ProtoMember(520305)]
	public List<int> storyList { get; set; }

	[ProtoMember(520306)]
	public long btnId { get; set; }

	[ProtoMember(520307)]
	public int npcDeletType { get; set; }

	[ProtoMember(520308)]
	public int mapId { get; set; }

	[ProtoMember(520309)]
	public int endIndex { get; set; }
}
