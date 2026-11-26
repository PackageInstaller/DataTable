using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.UI;

public class AbbysHeroSlotNode
{
	private AbbysSlotNode parent;

	private string key;

	private ulong guid;

	public ulong Guid
	{
		get
		{
			return guid;
		}
		set
		{
			guid = value;
		}
	}

	public AbbysHeroSlotNode(AbbysSlotNode _parent)
	{
		parent = _parent;
		key = StringTool.Format("{0}{1}{2}{3}_hero", parent.NodeName, parent.parent.NodeName, parent.parent.parent.NodeName, parent.parent.parent.parent.NodeName);
	}

	public void RemoveLocalKey()
	{
		GameUtil.ClearLocalValue(key);
	}

	public void OnSetLocelKey()
	{
		GameUtil.SetLocalValue(key, guid);
	}
}
