using Runtime.Geometry;
using Runtime.Geometry.Extension;
using Unity.Mathematics;

namespace Runtime.Collision;

public interface ICollisionField : ICollisionComponent, IHandles
{
	ISDF m_ShapeWS { get; set; }

	GBox m_BoundsWS { get; set; }

	GSphere m_SphereWS { get; set; }

	bool IsFieldEnabled
	{
		get
		{
			if (FieldEnabled)
			{
				return m_ShapeWS != null;
			}
			return false;
		}
	}

	float3 Center => m_BoundsWS.center;

	bool FieldEnabled => true;

	void FieldTick(float _deltaTime)
	{
	}

	void IHandles.DrawHandles()
	{
		if (object.Equals(m_ShapeWS, this))
		{
			m_BoundsWS.DrawHandles();
		}
		else if (m_ShapeWS is IHandles handles)
		{
			handles.DrawHandles();
		}
	}
}
