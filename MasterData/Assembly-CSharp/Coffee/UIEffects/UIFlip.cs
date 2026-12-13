using UnityEngine;
using UnityEngine.UI;

namespace Coffee.UIEffects;

[DisallowMultipleComponent]
[AddComponentMenu("UI/UIEffects/UIFlip", 102)]
public class UIFlip : BaseMeshEffect
{
	[Tooltip("Flip horizontally.")]
	[SerializeField]
	private bool m_Horizontal;

	[Tooltip("Flip vertically.")]
	[SerializeField]
	private bool m_Veritical;

	public bool horizontal
	{
		get
		{
			return m_Horizontal;
		}
		set
		{
			if (m_Horizontal != value)
			{
				m_Horizontal = value;
				SetEffectParamsDirty();
			}
		}
	}

	public bool vertical
	{
		get
		{
			return m_Veritical;
		}
		set
		{
			if (m_Veritical != value)
			{
				m_Veritical = value;
				SetEffectParamsDirty();
			}
		}
	}

	public override void ModifyMesh(VertexHelper _1, Graphic _1)
	{
		if (isActiveAndEnabled)
		{
			UIVertex vertex = default;
			for (int i = 0; i < _1.currentVertCount; i++)
			{
				_1.PopulateUIVertex(ref vertex, i);
				Vector3 position = vertex.position;
				vertex.position = new Vector3(m_Horizontal ? (0f - position.x) : position.x, m_Veritical ? (0f - position.y) : position.y);
				_1.SetUIVertex(vertex, i);
			}
		}
	}
}
