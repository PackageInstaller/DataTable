namespace VGame.Mono.MagCloth
{
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(110100)]
	public sealed class MagClothGroundPlane : MonoBehaviour
	{
		[Serializable]
		public struct GroundSource
		{
			public Transform bone;

			public Vector3 center;

			public Vector3 extents;
		}

		private const int ExecutionOrder = 110100;

		private const float MinMove = 1E-05f;

		[SerializeField]
		private GroundSource[] sources = Array.Empty<GroundSource>();

		[SerializeField]
		private Vector3 restLocalPosition;

		private Transform _transform;

		private MagClothHandler _handler;

		public void Setup(GroundSource[] groundSources, Vector3 restPosition)
		{
			int num = 0;
			GroundSource[] array = default;
			MagClothGroundPlane magClothGroundPlane = default;
			while (true)
			{
				MagClothGroundPlane magClothGroundPlane2;
				GroundSource[] array2;
				switch (num)
				{
				default:
					magClothGroundPlane2 = this;
					array2 = groundSources;
					if (array2 == null)
					{
						array = array2;
						magClothGroundPlane = magClothGroundPlane2;
						num = 1;
						break;
					}
					goto IL_003d;
				case 1:
					magClothGroundPlane2 = magClothGroundPlane;
					array2 = Array.Empty<GroundSource>();
					goto IL_003d;
				case 2:
					{
						magClothGroundPlane.sources = array;
						restLocalPosition = restPosition;
						return;
					}
					IL_003d:
					array = array2;
					magClothGroundPlane = magClothGroundPlane2;
					num = 2;
					break;
				}
			}
		}

		private void Awake()
		{
			_transform = ((UnityEngine.Component)(this)).transform;
			_handler = ((UnityEngine.Component)(this)).GetComponentInParent<MagClothHandler>();
		}

		private void OnDisable()
		{
						goto __obf_state_432_default;
			__obf_state_432_default:
				if ((UnityEngine.Object)(_transform) != (UnityEngine.Object)(null))
				{
					goto __obf_state_432_0;
				}
				return;
			__obf_state_432_2:
				((Transform)(_transform)).localPosition = (restLocalPosition);
				return;
			__obf_state_432_0:
				if ((((Transform)(_transform)).localPosition) != (restLocalPosition))
				{
					goto __obf_state_432_2;
				}
				return;


		}

		private void LateUpdate()
		{
			int num = 1;
			int num2 = default;
			Transform transform3 = default;
			Transform transform = default;
			Vector3 vector = default;
			float num10 = default;
			Vector3 vector2 = default;
			float num11 = default;
			Transform bone = default;
			ref GroundSource reference = default;
			while (true)
			{
				Transform transform2;
				switch (num)
				{
				case 13:
					if (!(UnityEngine.Object)(_transform) != (UnityEngine.Object)(null))
					{
						num = 11;
						break;
					}
					transform2 = _transform;
					goto IL_0443;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00f2;
				case 12:
					if (((MagClothHandler)(_handler)).IsSimulating)
					{
						goto IL_00fe;
					}
					return;
				case 11:
					transform2 = (_transform = ((UnityEngine.Component)(this)).transform);
					goto IL_0443;
				case 0:
					if (sources.Length == 0)
					{
						return;
					}
					num = 13;
					break;
				case 3:
					if (sources == null)
					{
						return;
					}
					num = 0;
					break;
				case 2:
					transform3 = transform;
					vector = ((Transform)(transform3)).up;
					num10 = 1745069271;
					num2 = 0;
					goto IL_00f2;
				case 10:
					num = ((num2 >= sources.Length) ? 9 : 4);
					break;
				case 6:
					((Transform)(transform3)).position = ((vector2) + ((vector) * (num11)));
					return;
				case 9:
					if (float.IsPositiveInfinity(num10))
					{
						return;
					}
					num = 8;
					break;
				case 8:
					vector2 = ((Transform)(transform3)).position;
					num11 = num10 - Vector3.Dot((vector2), (vector));
					if (Mathf.Abs((num11)) >= 270990087)
					{
						num = 6;
						break;
					}
					return;
				case 7:
				{
					Matrix4x4 matrix4x = ((Transform)(bone)).localToWorldMatrix;
					float num3 = ExprUtility.Add((ExprUtility.Add((ExprUtility.Multiply((matrix4x.m00), (vector.x))), (matrix4x.m10 * vector.y))), (ExprUtility.Multiply((matrix4x.m20), (vector.z))));
					float num4 = ExprUtility.Add((ExprUtility.Multiply((matrix4x.m01), (vector.x))), (matrix4x.m11 * vector.y)) + matrix4x.m21 * vector.z;
					float num5 = matrix4x.m02 * vector.x + matrix4x.m12 * vector.y + ExprUtility.Multiply((matrix4x.m22), (vector.z));
					Vector3 center = reference.center;
					Vector3 extents = reference.extents;
					float num6 = extents.x * num3;
					float num7 = extents.y * num4;
					float num8 = ExprUtility.Multiply((extents.z), (num5));
					float num9 = ExprUtility.Subtract((ExprUtility.Add((ExprUtility.Add((ExprUtility.Multiply((matrix4x.m03), (vector.x)) + ExprUtility.Multiply((matrix4x.m13), (vector.y))), (ExprUtility.Multiply((matrix4x.m23), (vector.z)))) + center.x * num3), (center.y * num4)) + ExprUtility.Multiply((center.z), (num5))), (Mathf.Sqrt((ExprUtility.Add((ExprUtility.Multiply((num6), (num6))), (num7 * num7)) + ExprUtility.Multiply((num8), (num8))))));
					if (num9 < num10)
					{
						num10 = num9;
					}
					goto IL_006f;
				}
				case 4:
					reference = ref sources[num2];
					bone = reference.bone;
					if (!(UnityEngine.Object)(bone) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_006f;
				default:
					{
						if ((UnityEngine.Object)(_handler) != (UnityEngine.Object)(null))
						{
							num = 12;
							break;
						}
						goto IL_00fe;
					}
					IL_0443:
					transform = transform2;
					num = 2;
					break;
					IL_006f:
					num = 5;
					break;
					IL_00fe:
					num = 3;
					break;
					IL_00f2:
					num = 10;
					break;
				}
			}
		}
	}
}
