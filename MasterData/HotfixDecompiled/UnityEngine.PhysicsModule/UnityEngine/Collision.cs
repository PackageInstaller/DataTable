namespace UnityEngine
{
	public class Collision
	{
		private ContactPairHeader m_Header;

		private ContactPair m_Pair;

		private bool m_Flipped;

		private ContactPoint[] m_LegacyContacts = null;

		public Vector3 relativeVelocity => m_Flipped ? m_Header.m_RelativeVelocity : (-m_Header.m_RelativeVelocity);

		public Component body => m_Flipped ? m_Header.Body : m_Header.OtherBody;

		public Collider collider => m_Flipped ? m_Pair.Collider : m_Pair.OtherCollider;

		public GameObject gameObject => (body != null) ? body.gameObject : collider.gameObject;

		internal bool Flipped
		{
			set
			{
				m_Flipped = value;
			}
		}

		public Collision()
		{
			m_Header = default;
			m_Pair = default;
			m_Flipped = false;
			m_LegacyContacts = null;
		}

		internal Collision(in ContactPairHeader header, in ContactPair pair, bool flipped)
		{
			m_LegacyContacts = new ContactPoint[pair.m_NbPoints];
			pair.ExtractContactsArray(m_LegacyContacts, flipped);
			m_Header = header;
			m_Pair = pair;
			m_Flipped = flipped;
		}

		internal void Reuse(in ContactPairHeader header, in ContactPair pair)
		{
			m_Header = header;
			m_Pair = pair;
			m_LegacyContacts = null;
			m_Flipped = false;
		}
	}
}
