namespace UnityEngine
{
	[ExecuteInEditMode]
	[DisallowMultipleComponent]
	[AddComponentMenu("Rendering/Light Anchor")]
	public class LightAnchor : MonoBehaviour
	{
		public enum UpDirection
		{
			World,
			Local
		}

		private struct Axes
		{
			public Vector3 up;

			public Vector3 right;

			public Vector3 forward;
		}

		private const float k_ArcRadius = 5f;

		private const float k_AxisLength = 10f;

		internal const float k_MaxDistance = 10000f;

		[Min(0f)]
		[SerializeField]
		private float m_Distance;

		[SerializeField]
		private UpDirection m_FrameSpace;

		[SerializeField]
		private Transform m_AnchorPositionOverride;

		[SerializeField]
		private Vector3 m_AnchorPositionOffset;

		[SerializeField]
		private float m_Yaw;

		[SerializeField]
		private float m_Pitch;

		[SerializeField]
		private float m_Roll;

		public float yaw
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(0))
				{
					return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0(this);
				}
				return m_Yaw;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(1))
				{
					WrappersManagerImpl.GetPatch(1).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Yaw = NormalizeAngleDegree(value);
				}
			}
		}

		public float pitch
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(3))
				{
					return WrappersManagerImpl.GetPatch(3).__Gen_Wrap_0(this);
				}
				return m_Pitch;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(4))
				{
					WrappersManagerImpl.GetPatch(4).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Pitch = NormalizeAngleDegree(value);
				}
			}
		}

		public float roll
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(5))
				{
					return WrappersManagerImpl.GetPatch(5).__Gen_Wrap_0(this);
				}
				return m_Roll;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(6))
				{
					WrappersManagerImpl.GetPatch(6).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Roll = NormalizeAngleDegree(value);
				}
			}
		}

		public float distance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(7))
				{
					return WrappersManagerImpl.GetPatch(7).__Gen_Wrap_0(this);
				}
				return m_Distance;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(8))
				{
					WrappersManagerImpl.GetPatch(8).__Gen_Wrap_2(this, value);
				}
				else
				{
					m_Distance = Mathf.Clamp(value, 0f, 10000f);
				}
			}
		}

		public UpDirection frameSpace
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(9))
				{
					return WrappersManagerImpl.GetPatch(9).__Gen_Wrap_3(this);
				}
				return m_FrameSpace;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(10))
				{
					WrappersManagerImpl.GetPatch(10).__Gen_Wrap_4(this, value);
				}
				else
				{
					m_FrameSpace = value;
				}
			}
		}

		public Vector3 anchorPosition
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(11))
				{
					return WrappersManagerImpl.GetPatch(11).__Gen_Wrap_6(this);
				}
				if (anchorPositionOverride != null)
				{
					return anchorPositionOverride.position + anchorPositionOverride.TransformDirection(anchorPositionOffset);
				}
				return transform.position + transform.forward * distance;
			}
		}

		public Transform anchorPositionOverride
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(12))
				{
					return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_5(this);
				}
				return m_AnchorPositionOverride;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(14))
				{
					WrappersManagerImpl.GetPatch(14).__Gen_Wrap_7(this, value);
				}
				else
				{
					m_AnchorPositionOverride = value;
				}
			}
		}

		public Vector3 anchorPositionOffset
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(13))
				{
					return WrappersManagerImpl.GetPatch(13).__Gen_Wrap_6(this);
				}
				return m_AnchorPositionOffset;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(15))
				{
					WrappersManagerImpl.GetPatch(15).__Gen_Wrap_8(this, value);
				}
				else
				{
					m_AnchorPositionOffset = value;
				}
			}
		}

		public static float NormalizeAngleDegree(float angle)
		{
			if (WrappersManagerImpl.IsPatched(2))
			{
				return WrappersManagerImpl.GetPatch(2).__Gen_Wrap_1(angle);
			}
			float num = angle - -180f;
			return num - Mathf.Floor(num / 360f) * 360f + -180f;
		}

		public void SynchronizeOnTransform(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(16))
			{
				WrappersManagerImpl.GetPatch(16).__Gen_Wrap_7(this, camera);
				return;
			}
			Axes worldSpaceAxes = GetWorldSpaceAxes(camera, anchorPosition);
			Vector3 vector = transform.position - anchorPosition;
			if (vector.magnitude == 0f)
			{
				vector = -transform.forward;
			}
			Vector3 vector2 = Vector3.ProjectOnPlane(vector, worldSpaceAxes.up);
			if (vector2.magnitude < 0.0001f)
			{
				vector2 = Vector3.ProjectOnPlane(vector, worldSpaceAxes.up + worldSpaceAxes.right * 0.0001f);
			}
			vector2.Normalize();
			float angle = Vector3.SignedAngle(worldSpaceAxes.forward, vector2, worldSpaceAxes.up);
			Vector3 axis = Quaternion.AngleAxis(angle, worldSpaceAxes.up) * worldSpaceAxes.right;
			float num = Vector3.SignedAngle(vector2, vector, axis);
			yaw = angle;
			pitch = num;
			roll = transform.rotation.eulerAngles.z;
		}

		[IDTag(1)]
		public void UpdateTransform(Camera camera, Vector3 anchor)
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				WrappersManagerImpl.GetPatch(18).__Gen_Wrap_11(this, camera, anchor);
				return;
			}
			Axes worldSpaceAxes = GetWorldSpaceAxes(camera, anchor);
			UpdateTransform(worldSpaceAxes.up, worldSpaceAxes.right, worldSpaceAxes.forward, anchor);
		}

		private Axes GetWorldSpaceAxes(Camera camera, Vector3 anchor)
		{
			if (WrappersManagerImpl.IsPatched(17))
			{
				return WrappersManagerImpl.GetPatch(17).__Gen_Wrap_9(this, camera, anchor);
			}
			if (transform.IsChildOf(camera.transform))
			{
				return new Axes
				{
					up = Vector3.up,
					right = Vector3.right,
					forward = Vector3.forward
				};
			}
			Matrix4x4 matrix4x = camera.cameraToWorldMatrix;
			if (m_FrameSpace == UpDirection.Local)
			{
				Vector3 up = Camera.main.transform.up;
				matrix4x = (Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * Matrix4x4.LookAt(camera.transform.position, anchor, up).inverse).inverse;
			}
			else if (!camera.orthographic && camera.transform.position != anchor)
			{
				Quaternion q = Quaternion.LookRotation((anchor - camera.transform.position).normalized);
				matrix4x = (Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * Matrix4x4.TRS(camera.transform.position, q, Vector3.one).inverse).inverse;
			}
			Vector3 up2 = (matrix4x * Vector3.up).normalized;
			Vector3 right = (matrix4x * Vector3.right).normalized;
			Vector3 forward = (matrix4x * Vector3.forward).normalized;
			return new Axes
			{
				up = up2,
				right = right,
				forward = forward
			};
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(20))
			{
				WrappersManagerImpl.GetPatch(20).__Gen_Wrap_12(this);
			}
			else if (!(anchorPositionOverride == null) && !(Camera.main == null) && (anchorPositionOverride.hasChanged || Camera.main.transform.hasChanged))
			{
				UpdateTransform(Camera.main, anchorPosition);
			}
		}

		private void OnDrawGizmosSelected()
		{
			if (WrappersManagerImpl.IsPatched(21))
			{
				WrappersManagerImpl.GetPatch(21).__Gen_Wrap_12(this);
				return;
			}
			Camera main = Camera.main;
			if (!(main == null))
			{
				Vector3 vector = anchorPosition;
				Axes worldSpaceAxes = GetWorldSpaceAxes(main, vector);
				Vector3.ProjectOnPlane(transform.position - vector, worldSpaceAxes.up);
				Mathf.Min(distance * 0.25f, 5f);
				Mathf.Min(distance * 0.5f, 10f);
			}
		}

		[IDTag(0)]
		private void UpdateTransform(Vector3 up, Vector3 right, Vector3 forward, Vector3 anchor)
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				WrappersManagerImpl.GetPatch(19).__Gen_Wrap_10(this, up, right, forward, anchor);
				return;
			}
			Quaternion quaternion = Quaternion.AngleAxis(m_Yaw, up);
			Quaternion quaternion2 = Quaternion.AngleAxis(m_Pitch, right);
			Vector3 position = anchor + quaternion * quaternion2 * forward * distance;
			transform.position = position;
			Vector3 eulerAngles = Quaternion.LookRotation(-(quaternion * quaternion2 * forward).normalized, up).eulerAngles;
			eulerAngles.z = m_Roll;
			transform.eulerAngles = eulerAngles;
		}
	}
}
