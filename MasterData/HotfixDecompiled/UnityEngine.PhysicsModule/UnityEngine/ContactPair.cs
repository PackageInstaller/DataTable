namespace UnityEngine
{
	[UsedByNativeCode]
	public readonly struct ContactPair
	{
		internal readonly int m_ColliderID;

		internal readonly int m_OtherColliderID;

		internal readonly IntPtr m_StartPtr;

		internal readonly uint m_NbPoints;

		internal readonly CollisionPairFlags m_Flags;

		internal readonly CollisionPairEventFlags m_Events;

		internal readonly Vector3 m_ImpulseSum;

		public Collider Collider => (m_ColliderID == 0) ? null : Physics.GetColliderByInstanceID(m_ColliderID);

		public Collider OtherCollider => (m_OtherColliderID == 0) ? null : Physics.GetColliderByInstanceID(m_OtherColliderID);

		public bool IsCollisionEnter => (m_Events & CollisionPairEventFlags.NotifyTouchFound) != 0;

		public bool IsCollisionExit => (m_Events & CollisionPairEventFlags.NotifyTouchLost) != 0;

		public bool IsCollisionStay => (m_Events & CollisionPairEventFlags.NotifyTouchPersists) != 0;

		internal bool HasRemovedCollider => (m_Flags & CollisionPairFlags.RemovedShape) != 0 || (m_Flags & CollisionPairFlags.RemovedOtherShape) != 0;

		internal int ExtractContactsArray([Unmarshalled] ContactPoint[] managedContainer, bool flipped)
		{
			return ExtractContactsArray_Injected(ref this, managedContainer, flipped);
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern int ExtractContactsArray_Injected(ref ContactPair _unity_self, ContactPoint[] managedContainer, bool flipped);
	}
}
