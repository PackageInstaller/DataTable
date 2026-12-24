namespace UnityEngine
{
	[StructLayout(LayoutKind.Sequential)]
	[UsedByNativeCode]
	public sealed class TreePrototype
	{
		internal GameObject m_Prefab;

		internal float m_BendFactor;

		internal int m_NavMeshLod;

		public GameObject prefab => m_Prefab;

		public float bendFactor => m_BendFactor;

		public int navMeshLod => m_NavMeshLod;

		public override bool Equals(object obj)
		{
			return Equals(obj as TreePrototype);
		}

		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		private bool Equals(TreePrototype other)
		{
			if (other == null)
			{
				return false;
			}
			if (other == this)
			{
				return true;
			}
			if (GetType() != other.GetType())
			{
				return false;
			}
			return prefab == other.prefab && bendFactor == other.bendFactor && navMeshLod == other.navMeshLod;
		}
	}
}
