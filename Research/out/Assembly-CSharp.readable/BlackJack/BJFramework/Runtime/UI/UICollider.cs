using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UIExtend/UICollider", 16)]
public class UICollider : Graphic
{
	public override bool Raycast(Vector2 p1, Camera p2)
	{
		return true;
	}

	protected override void OnPopulateMesh(VertexHelper p1)
	{
		p1.Clear();
	}
}
