namespace UnityEngine.Rendering
{
	public struct SortingSettings : IEquatable<SortingSettings>
	{
		private Matrix4x4 m_WorldToCameraMatrix;

		private Vector3 m_CameraPosition;

		private Vector3 m_CustomAxis;

		private SortingCriteria m_Criteria;

		private DistanceMetric m_DistanceMetric;

		public Matrix4x4 worldToCameraMatrix
		{
			get
			{
				return m_WorldToCameraMatrix;
			}
			set
			{
				m_WorldToCameraMatrix = value;
			}
		}

		public Vector3 cameraPosition
		{
			get
			{
				return m_CameraPosition;
			}
			set
			{
				m_CameraPosition = value;
			}
		}

		public Vector3 customAxis
		{
			get
			{
				return m_CustomAxis;
			}
			set
			{
				m_CustomAxis = value;
			}
		}

		public SortingCriteria criteria
		{
			get
			{
				return m_Criteria;
			}
			set
			{
				m_Criteria = value;
			}
		}

		public DistanceMetric distanceMetric
		{
			get
			{
				return m_DistanceMetric;
			}
			set
			{
				m_DistanceMetric = value;
			}
		}

		public SortingSettings(Camera camera)
		{
			ScriptableRenderContext.InitializeSortSettings(camera, out this);
			m_Criteria = criteria;
		}

		public bool Equals(SortingSettings other)
		{
			return m_WorldToCameraMatrix.Equals(other.m_WorldToCameraMatrix) && m_CameraPosition.Equals(other.m_CameraPosition) && m_CustomAxis.Equals(other.m_CustomAxis) && m_Criteria == other.m_Criteria && m_DistanceMetric == other.m_DistanceMetric;
		}

		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return false;
			}
			return obj is SortingSettings && Equals((SortingSettings)obj);
		}

		public override int GetHashCode()
		{
			int hashCode = m_WorldToCameraMatrix.GetHashCode();
			hashCode = (hashCode * 397) ^ m_CameraPosition.GetHashCode();
			hashCode = (hashCode * 397) ^ m_CustomAxis.GetHashCode();
			hashCode = (hashCode * 397) ^ (int)m_Criteria;
			return (hashCode * 397) ^ (int)m_DistanceMetric;
		}

		public static bool operator ==(SortingSettings left, SortingSettings right)
		{
			return left.Equals(right);
		}

		public static bool operator !=(SortingSettings left, SortingSettings right)
		{
			return !left.Equals(right);
		}
	}
}
