using ProtoBuf;

namespace Azur.Gameplay.Task;

[ProtoContract]
public class TaskCondOpenPageData : TaskConditionBaseData
{
	[ProtoMember(14901)]
	public bool autoOpen { get; set; }

	[ProtoMember(14902)]
	public bool isCloseOver { get; set; }

	[ProtoMember(14903)]
	public string openPageName { get; set; }

	[ProtoMember(14904)]
	public bool isClosePageMask { get; set; }
}
