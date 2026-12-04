using CSnap.Core;

namespace CSnap.Client;

public class LobbyGuideNodeGroup : IRecycle
{
	public int GuideGroupId { get; private set; }

	public int StartIndex { get; private set; }

	public int NodeCount { get; private set; }

	public void Init(int groupId, int startIndex)
	{
		GuideGroupId = groupId;
		StartIndex = startIndex;
	}

	public void OnGet()
	{
	}

	public void OnRelease()
	{
		GuideGroupId = 0;
		StartIndex = 0;
		NodeCount = 0;
	}

	public void OnDestroy()
	{
		GuideGroupId = 0;
		StartIndex = 0;
		NodeCount = 0;
	}

	public bool AddNodeCount()
	{
		NodeCount++;
		return NodeCount > 0;
	}

	public bool ReduceNodeCount()
	{
		NodeCount--;
		return NodeCount > 0;
	}
}
