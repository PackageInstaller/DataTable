namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[RequiredByNativeCode]
	public class Collision2D
	{
		internal int m_Collider;

		internal int m_OtherCollider;

		internal int m_Rigidbody;

		internal int m_OtherRigidbody;

		internal Vector2 m_RelativeVelocity;

		internal int m_Enabled;

		internal int m_ContactCount;

		internal ContactPoint2D[] m_ReusedContacts;

		internal ContactPoint2D[] m_LegacyContacts;

		public Collider2D collider => Object.FindObjectFromInstanceID(m_Collider) as Collider2D;

		public Rigidbody2D rigidbody => Object.FindObjectFromInstanceID(m_Rigidbody) as Rigidbody2D;

		public GameObject gameObject => (rigidbody != null) ? rigidbody.gameObject : collider.gameObject;

		public Vector2 relativeVelocity => m_RelativeVelocity;
	}
}
