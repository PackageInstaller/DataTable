using UnityEngine;

namespace Lens.Gameplay.UI;

public class MapMythicalPetNode : MapNode
{
	public MapMythicalPetNode()
	{
	}

	public MapMythicalPetNode(int type)
		: base(type)
	{
		base.type = type;
	}

	protected override void GenerateNode(Transform parent)
	{
		base.GenerateNode(parent);
		HideNodeIconBg();
	}

	public override void LoadIconBg()
	{
		HideNodeIconBg();
	}

	private void HideNodeIconBg()
	{
		if (imgNodeGo != null)
		{
			imgNodeGo.SetActive(value: false);
		}
	}
}
