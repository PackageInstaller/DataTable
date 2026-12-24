namespace Animancer
{
	public class DirectionalAnimations3D<TGroup> : MonoBehaviour
	{
		public enum BillboardMode
		{
			None,
			MatchRotation,
			FacePosition,
			UprightMatchRotation,
			UprightFacePosition,
			UprightMatchRotationStretched,
			UprightFacePositionStretched
		}

		[SerializeField]
		[Tooltip("The object to rotate according to the Mode")]
		private Transform _Transform;

		[SerializeField]
		[Tooltip("The Camera to make the Transform face towards\n\nLeave this null to automatically use the Main Camera")]
		private Transform _Camera;

		[Tooltip("The AnimancerComponent to play animations on")]
		[SerializeField]
		private AnimancerComponent _Animancer;

		[SerializeField]
		[Tooltip("The DirectionalAnimationSet to play animations from (Forwards in 3D space corresponds to the Up animation)")]
		private DirectionalAnimationSet _Animations;

		[SerializeField]
		[Tooltip("The World-Space direction this character is facing used to select which animation to play")]
		private Vector3 _Forward = Vector3.forward;

		[SerializeField]
		[Tooltip("The function used to face the Transform towards the Camera:\n• None - Don't control the Transform\n• Match Rotation - Copy the Camera's rotation\n• Face Position - Face the Camera's position\n• Upright - As above, but only rotate around the Y axis\n• Stretched - As above, and also scale on the Y axis to maintain the same screen size regardless of the Camera's Euler X Angle (only use with an Orthographic Camera)")]
		private BillboardMode _Mode = BillboardMode.UprightMatchRotation;

		public readonly TimeSynchronizer<TGroup> TimeSynchronizer = new TimeSynchronizer<TGroup>(default, synchronizeDefaultGroup: true);

		public ref Transform Transform => ref _Transform;

		public Transform Camera
		{
			get
			{
				if (_Camera == null)
				{
					Camera main = UnityEngine.Camera.main;
					if (main != null)
					{
						_Camera = main.transform;
					}
				}
				return _Camera;
			}
			set
			{
				_Camera = value;
			}
		}

		public ref AnimancerComponent Animancer => ref _Animancer;

		public ref DirectionalAnimationSet Animations => ref _Animations;

		public Vector3 Forward
		{
			get
			{
				return _Forward;
			}
			set
			{
				_Forward = value;
				if (!enabled)
				{
					PlayCurrentAnimation(TimeSynchronizer.CurrentGroup);
				}
			}
		}

		public BillboardMode Mode
		{
			get
			{
				return _Mode;
			}
			set
			{
				_Mode = value;
				ResetScaleIfNotStretched();
			}
		}

		protected virtual void OnValidate()
		{
			gameObject.GetComponentInParentOrChildren(ref _Transform);
			gameObject.GetComponentInParentOrChildren(ref _Animancer);
			TryGetCurrentAnimation(out var _);
			ResetScaleIfNotStretched();
		}

		protected virtual void OnDrawGizmosSelected()
		{
			TryGetCurrentAnimation(out var _);
			if (!(_Transform == null))
			{
				Vector3 position = _Transform.position;
				float num = 1f;
				Renderer componentInChildren = GetComponentInChildren<Renderer>();
				if (componentInChildren != null)
				{
					Bounds bounds = componentInChildren.bounds;
					position.y += bounds.extents.y;
					num = bounds.extents.magnitude;
				}
				Gizmos.color = new Color(0.75f, 0.75f, 1f, 1f);
				Gizmos.DrawRay(position, Forward.normalized * num);
			}
		}

		protected virtual void Update()
		{
			UpdateTransform();
			PlayCurrentAnimation(TimeSynchronizer.CurrentGroup);
		}

		public void UpdateTransform()
		{
			switch (_Mode)
			{
			case BillboardMode.MatchRotation:
				_Transform.rotation = Camera.rotation;
				break;
			case BillboardMode.FacePosition:
				_Transform.rotation = Quaternion.LookRotation(_Transform.position - Camera.position);
				break;
			case BillboardMode.UprightMatchRotation:
				_Transform.eulerAngles = new Vector3(0f, Camera.eulerAngles.y, 0f);
				break;
			case BillboardMode.UprightFacePosition:
			{
				Vector3 vector = _Transform.position - Camera.position;
				_Transform.eulerAngles = new Vector3(0f, Mathf.Atan2(vector.x, vector.z) * 57.29578f, 0f);
				break;
			}
			case BillboardMode.UprightMatchRotationStretched:
			{
				Vector3 eulerAngles = Camera.eulerAngles;
				_Transform.eulerAngles = new Vector3(0f, eulerAngles.y, 0f);
				StretchHeight(eulerAngles.x);
				break;
			}
			case BillboardMode.UprightFacePositionStretched:
				StretchHeight(Camera.eulerAngles.x);
				goto case BillboardMode.UprightFacePosition;
			case BillboardMode.None:
				break;
			}
		}

		private void StretchHeight(float eulerX)
		{
			if (eulerX > 180f)
			{
				eulerX -= 360f;
			}
			else if (eulerX < -180f)
			{
				eulerX += 360f;
			}
			_Transform.localScale = new Vector3(1f, 1f / Mathf.Cos(eulerX * (MathF.PI / 180f)), 1f);
		}

		private void ResetScaleIfNotStretched()
		{
			if (!(_Transform == null))
			{
				BillboardMode mode = _Mode;
				if ((uint)(mode - 5) > 1u)
				{
					_Transform.localScale = Vector3.one;
				}
			}
		}

		public void SetAnimations(DirectionalAnimationSet animations, TGroup group = default(TGroup))
		{
			_Animations = animations;
			PlayCurrentAnimation(group);
		}

		public void PlayCurrentAnimation(TGroup group)
		{
			if (TryGetCurrentAnimation(out var animation))
			{
				TimeSynchronizer.StoreTime(_Animancer);
				_Animancer.Play(animation);
				TimeSynchronizer.SyncTime(_Animancer, group);
			}
		}

		private bool TryGetCurrentAnimation(out AnimationClip animation)
		{
			if (_Animations == null || _Forward == default(Vector3))
			{
				animation = null;
				return false;
			}
			Vector3 vector = _Transform.InverseTransformDirection(_Forward);
			Vector2 direction = new Vector2(vector.x, vector.z);
			animation = _Animations.GetClip(direction);
			return true;
		}
	}
}
