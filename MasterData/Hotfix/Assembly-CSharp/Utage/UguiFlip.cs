using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiFlip")]
public class UguiFlip : BaseMeshEffect
{
	[SerializeField]
	private bool flipX;

	[SerializeField]
	private bool flipY;

	public bool FlipX
	{
		get
		{
			return flipX;
		}
		set
		{
			flipX = value;
			graphic.SetVerticesDirty();
		}
	}

	public bool FlipY
	{
		get
		{
			return flipY;
		}
		set
		{
			flipY = value;
			graphic.SetVerticesDirty();
		}
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!enabled || (!FlipX && !FlipY))
		{
			return;
		}
		Rect rect = graphic.rectTransform.rect;
		Vector2 pivot = graphic.rectTransform.pivot;
		float num = (0f - (pivot.x - 0.5f)) * rect.width * 2f;
		float num2 = (0f - (pivot.y - 0.5f)) * rect.height * 2f;
		UIVertex vertex = default;
		for (int i = 0; i < vh.currentVertCount; i++)
		{
			vh.PopulateUIVertex(ref vertex, i);
			if (FlipX)
			{
				vertex.position.x = 0f - vertex.position.x + num;
			}
			if (FlipY)
			{
				vertex.position.y = 0f - vertex.position.y + num2;
			}
			vh.SetUIVertex(vertex, i);
		}
	}
}
