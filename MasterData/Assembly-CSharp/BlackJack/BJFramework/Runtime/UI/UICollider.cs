using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UIExtend/UICollider", 16)]
public class UICollider : Graphic
{
	public override bool Raycast(Vector2 _1, Camera _1)
	{
		return true;
	}

	protected override void OnPopulateMesh(VertexHelper _1)
	{
		_1.Clear();
	}
}
