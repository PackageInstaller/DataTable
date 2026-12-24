namespace UnityEngine
{
	public class PhysicsShapeGroup2D
	{
		[NativeHeader(Header = "Modules/Physics2D/Public/PhysicsScripting2D.h")]
		internal struct GroupState
		{
			[NativeName("shapesList")]
			public List<PhysicsShape2D> m_Shapes;

			[NativeName("verticesList")]
			public List<Vector2> m_Vertices;

			[NativeName("localToWorld")]
			public Matrix4x4 m_LocalToWorld;
		}

		internal GroupState m_GroupState;
	}
}
