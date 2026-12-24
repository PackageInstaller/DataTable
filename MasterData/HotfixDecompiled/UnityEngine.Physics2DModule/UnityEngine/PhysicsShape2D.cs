namespace UnityEngine
{
	[NativeHeader(Header = "Modules/Physics2D/Public/PhysicsScripting2D.h")]
	[UsedByNativeCode]
	public struct PhysicsShape2D
	{
		private PhysicsShapeType2D m_ShapeType;

		private float m_Radius;

		private int m_VertexStartIndex;

		private int m_VertexCount;

		private int m_UseAdjacentStart;

		private int m_UseAdjacentEnd;

		private Vector2 m_AdjacentStart;

		private Vector2 m_AdjacentEnd;
	}
}
