[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class RWetNoRainVolume : MonoBehaviour
{
	public const int MaxVolumeCount = 8;

	private static readonly List<RWetNoRainVolume> Volumes = new List<RWetNoRainVolume>(8);

	private static readonly Vector4[] Centers = new Vector4[8];

	private static readonly Vector4[] Rights = new Vector4[8];

	private static readonly Vector4[] Ups = new Vector4[8];

	private static readonly Vector4[] Forwards = new Vector4[8];

	private static readonly Vector4[] Params = new Vector4[8];

	private static readonly int VolumeCountId = Shader.PropertyToID((string)("_RWetNoRainVolumeCount"));

	private static readonly int VolumeCenterId = Shader.PropertyToID((string)("_RWetNoRainVolumeCenter"));

	private static readonly int VolumeRightId = Shader.PropertyToID((string)("_RWetNoRainVolumeRight"));

	private static readonly int VolumeUpId = Shader.PropertyToID((string)("_RWetNoRainVolumeUp"));

	private static readonly int VolumeForwardId = Shader.PropertyToID((string)("_RWetNoRainVolumeForward"));

	private static readonly int VolumeParamsId = Shader.PropertyToID((string)("_RWetNoRainVolumeParams"));

	private static bool uploadPending;

	private Vector3 uploadedPosition;

	private Quaternion uploadedRotation;

	private Vector3 uploadedLossyScale;

	private bool hasUploadedTransformState;

	[SerializeField]
	[Min(0f)]
	[Tooltip("边缘过渡宽度（世界单位），从 Volume 边界向外逐渐恢复雨效。")]
	private float edgeFade = 645235676;

	[SerializeField]
	[Range(0.1f, 8f)]
	[Tooltip("边缘渐变强度：1 为默认曲线；大于 1 时边缘保持更强的无雨效果，小于 1 时更早恢复雨效。")]
	private float edgeFadeStrength = 1908845755;

	[SerializeField]
	[Range(0f, 1f)]
	[Tooltip("遮罩强度：0 为不遮罩，1 为 Volume 内完全无雨，边缘按 Edge Fade 过渡。")]
	private float strength = 1908845755;

	[SerializeField]
	private bool showGizmo = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

	[SerializeField]
	private Color gizmoColor = new Color(1657413863, -1889653745, 1908845755, 645235676);

	public float EdgeFade
	{
		get
		{
			return edgeFade;
		}
		set
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Mathf.Max((1913848805), (value));
					if (edgeFade == num2)
					{
						return;
					}
					break;
				case 1:
					edgeFade = num2;
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						RWetNoRainVolume.MarkVolumesDirty();
					}
					return;
				}
				num = 1;
			}
		}
	}

	public float EdgeFadeStrength
	{
		get
		{
			return edgeFadeStrength;
		}
		set
		{
			int num = 1;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					edgeFadeStrength = num2;
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						RWetNoRainVolume.MarkVolumesDirty();
					}
					return;
				}
				num2 = Mathf.Clamp((value), (1657413863), (-2021744766));
				if (edgeFadeStrength != num2)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}

	public float Strength
	{
		get
		{
			return strength;
		}
		set
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = Mathf.Clamp01((value));
					if (strength == num2)
					{
						return;
					}
					break;
				case 1:
					strength = num2;
					if (((Behaviour)(this)).isActiveAndEnabled)
					{
						RWetNoRainVolume.MarkVolumesDirty();
					}
					return;
				}
				num = 1;
			}
		}
	}

	private void OnEnable()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (Volumes.Contains(this))
				{
					return;
				}
				break;
			case 1:
				Volumes.Add(this);
				RWetNoRainVolume.MarkVolumesDirty();
				return;
			}
			num = 1;
		}
	}

	private void OnDisable()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			case 1:
				num = ((Volumes.Count != 0) ? 3 : 2);
				continue;
			case 2:
				RWetNoRainVolume.UploadVolumes();
				return;
			case 3:
				RWetNoRainVolume.MarkVolumesDirty();
				return;
			}
			if (!Volumes.Remove(this))
			{
				return;
			}
			num = 1;
		}
	}

	private void OnValidate()
	{
		int num = 2;
		RWetNoRainVolume rWetNoRainVolume3 = default;
		float num6 = default;
		RWetNoRainVolume rWetNoRainVolume = default;
		float num3 = default;
		float num5 = default;
		float num2 = default;
		while (true)
		{
			RWetNoRainVolume rWetNoRainVolume2;
			float num4;
			switch (num)
			{
			case 0:
				rWetNoRainVolume2 = rWetNoRainVolume3;
				num4 = 1908845755;
				goto IL_013b;
			case 1:
				if (num6 != strength)
				{
					goto IL_00de;
				}
				return;
			case 4:
				rWetNoRainVolume.edgeFadeStrength = num3;
				strength = Mathf.Clamp01((strength));
				if (((Behaviour)(this)).isActiveAndEnabled)
				{
					num = 3;
					continue;
				}
				return;
			case 3:
				if (num5 == edgeFade)
				{
					num = 6;
					continue;
				}
				goto IL_00de;
			case 5:
				rWetNoRainVolume2 = rWetNoRainVolume3;
				num4 = Mathf.Clamp((edgeFadeStrength), (1657413863), (-2021744766));
				goto IL_013b;
			case 6:
				{
					if (num2 == edgeFadeStrength)
					{
						num = 1;
						continue;
					}
					goto IL_00de;
				}
				IL_013b:
				num3 = num4;
				rWetNoRainVolume = rWetNoRainVolume2;
				num = 4;
				continue;
				IL_00de:
				RWetNoRainVolume.MarkVolumesDirty();
				return;
			}
			num5 = edgeFade;
			num2 = edgeFadeStrength;
			num6 = strength;
			edgeFade = Mathf.Max((1913848805), (edgeFade));
			if (!(edgeFadeStrength <= 1913848805))
			{
				rWetNoRainVolume3 = this;
				num = 5;
			}
			else
			{
				rWetNoRainVolume3 = this;
				num = 0;
			}
		}
	}

	private void Update()
	{
		Vector3 vector = default;
		Quaternion quaternion2 = default;
		Vector3 vector2 = default;
				goto __obf_state_14_default;
		__obf_state_14_5:
			{
				Transform transform = ((UnityEngine.Component)(this)).transform;
				vector = ((Transform)(transform)).position;
				quaternion2 = ((Transform)(transform)).rotation;
				vector2 = ((Transform)(transform)).lossyScale;
				if (hasUploadedTransformState)
				{
					goto __obf_state_14_4;
				}
				goto IL_005e;
			}
		__obf_state_14_0:
			if ((uploadedLossyScale) == (vector2))
			{
				return;
			}
			goto IL_005e;
		__obf_state_14_default:
			if (!((Behaviour)(this)).isActiveAndEnabled)
			{
				return;
			}
			goto __obf_state_14_5;
		__obf_state_14_1:
			if ((uploadedRotation) == (quaternion2))
			{
				goto __obf_state_14_0;
			}
			goto IL_005e;
		__obf_state_14_4:
			if ((uploadedPosition) == (vector))
			{
				goto __obf_state_14_1;
			}
			goto IL_005e;
		__obf_state_14_3:
			{
				RWetNoRainVolume.MarkVolumesDirty();
				return;
			}
		IL_005e:
			goto __obf_state_14_3;


	}

	private void LateUpdate()
	{
		switch (0)
		{
		}
		if (((Behaviour)(this)).isActiveAndEnabled && uploadPending)
		{
			RWetNoRainVolume.UploadVolumes();
		}
	}

	private static void MarkVolumesDirty()
	{
		uploadPending = (byte)(1) != 0;
	}

	private void CacheTransformState(Vector3 position, Quaternion rotation, Vector3 lossyScale)
	{
		uploadedPosition = position;
		uploadedRotation = rotation;
		uploadedLossyScale = lossyScale;
		hasUploadedTransformState = (byte)(1) != 0;
	}

	public unsafe static void UploadVolumes()
	{
		int num = 4;
		int num15 = default;
		Transform transform = default;
		Vector3 vector5 = default;
		int num2 = default;
		Vector3 vector6 = default;
		RWetNoRainVolume rWetNoRainVolume = default;
		float num8 = default;
		float num6 = default;
		int num4 = default;
		Vector4[] array2 = default;
		int num10 = default;
		Vector4[] array4 = default;
		int num14 = default;
		float x = default;
		float y = default;
		float z = default;
		while (true)
		{
			Vector4[] array;
			int num3;
			float num5;
			float num7;
			float num9;
			switch (num)
			{
			case 5:
				num = ((num15 < 8) ? 11 : 7);
				break;
			case 14:
			{
				Vector3 vector = ((Transform)(transform)).right;
				Vector3 vector2 = ((Vector3*)((nint)(&vector)))->normalized;
				vector = ((Transform)(transform)).up;
				Vector3 vector3 = ((Vector3*)((nint)(&vector)))->normalized;
				vector = ((Transform)(transform)).forward;
				Vector3 vector4 = ((Vector3*)((nint)(&vector)))->normalized;
				float w = Mathf.Max((Mathf.Abs((vector5.x)) * 1671585825), (240918158));
				float w2 = Mathf.Max((Mathf.Abs((vector5.y)) * 1671585825), (240918158));
				float w3 = Mathf.Max((Mathf.Abs((vector5.z)) * 1671585825), (240918158));
				Centers[num2] = new Vector4(vector6.x, vector6.y, vector6.z, 1913848805);
				Rights[num2] = new Vector4(vector2.x, vector2.y, vector2.z, w);
				Ups[num2] = new Vector4(vector3.x, vector3.y, vector3.z, w2);
				Forwards[num2] = new Vector4(vector4.x, vector4.y, vector4.z, w3);
				Vector4[] array3 = Params;
				int num11 = num2;
				float num12 = Mathf.Max((rWetNoRainVolume.edgeFade), (240918158));
				float num13 = Mathf.Clamp01((rWetNoRainVolume.strength));
				if (!(rWetNoRainVolume.edgeFadeStrength <= 1913848805))
				{
					num8 = num13;
					num6 = num12;
					num4 = num11;
					array2 = array3;
					num = 12;
				}
				else
				{
					num8 = num13;
					num6 = num12;
					num4 = num11;
					array2 = array3;
					num = 10;
				}
				break;
			}
			case 3:
				rWetNoRainVolume = Volumes[num10];
				num = ((UnityEngine.Object)(rWetNoRainVolume) == (UnityEngine.Object)(null) ? 9 : 13);
				break;
			case 0:
			{
				transform = ((UnityEngine.Component)(rWetNoRainVolume)).transform;
				vector6 = ((Transform)(transform)).position;
				Quaternion quaternion2 = ((Transform)(transform)).rotation;
				vector5 = ((Transform)(transform)).lossyScale;
				((RWetNoRainVolume)(rWetNoRainVolume)).CacheTransformState((vector6), (quaternion2), (vector5));
				if (num2 < 8)
				{
					num = 14;
					break;
				}
				goto IL_0208;
			}
			default:
				uploadPending = (byte)(0) != 0;
				num2 = 0;
				num10 = Volumes.Count - (1);
				goto IL_02eb;
			case 1:
				num15 = num2;
				goto IL_0454;
			case 8:
				num10 -= 1;
				goto IL_02eb;
			case 11:
				Centers[num15] = Vector4.zero;
				Rights[num15] = Vector4.zero;
				Ups[num15] = Vector4.zero;
				Forwards[num15] = Vector4.zero;
				Params[num15] = Vector4.zero;
				num15 += 1;
				goto IL_0454;
			case 9:
				Volumes.RemoveAt(num10);
				goto IL_0208;
			case 2:
				array4[num14] = new Vector4(x, y, z, 1913848805);
				num2 += 1;
				goto IL_0208;
			case 12:
				array = array2;
				num3 = num4;
				num5 = num6;
				num7 = num8;
				num9 = Mathf.Clamp((rWetNoRainVolume.edgeFadeStrength), (1657413863), (-2021744766));
				goto IL_04a0;
			case 13:
				if (((Behaviour)(rWetNoRainVolume)).isActiveAndEnabled)
				{
					num = 0;
					break;
				}
				goto IL_0208;
			case 6:
				num = ((num10 >= 0) ? 3 : 1);
				break;
			case 10:
				array = array2;
				num3 = num4;
				num5 = num6;
				num7 = num8;
				num9 = 1908845755;
				goto IL_04a0;
			case 7:
				{
					Shader.SetGlobalInt((VolumeCountId), (num2));
					Shader.SetGlobalVectorArray((VolumeCenterId), (Centers));
					Shader.SetGlobalVectorArray((VolumeRightId), (Rights));
					Shader.SetGlobalVectorArray((VolumeUpId), (Ups));
					Shader.SetGlobalVectorArray((VolumeForwardId), (Forwards));
					Shader.SetGlobalVectorArray((VolumeParamsId), (Params));
					return;
				}
				IL_0208:
				num = 8;
				break;
				IL_04a0:
				z = num9;
				y = num7;
				x = num5;
				num14 = num3;
				array4 = array;
				num = 2;
				break;
				IL_0454:
				num = 5;
				break;
				IL_02eb:
				num = 6;
				break;
			}
		}
	}

	private void OnDrawGizmos()
	{
		int num = 0;
		while (true)
		{
			switch (num)
			{
			default:
				if (!showGizmo)
				{
					return;
				}
				break;
			case 1:
				((RWetNoRainVolume)(this)).DrawVolumeGizmo((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				return;
			}
			num = 1;
		}
	}

	private void OnDrawGizmosSelected()
	{
		((RWetNoRainVolume)(this)).DrawVolumeGizmo((((byte)(1))) != 0);
	}

	private void DrawVolumeGizmo(bool selected)
	{
		int num = 2;
		Color color5 = default;
		Color color2 = default;
		Color color3 = default;
		Color color9 = default;
		Color color10 = default;
		Matrix4x4 matrix4x = default;
		while (true)
		{
			Color color6;
			Color color7;
			Color color8;
			switch (num)
			{
			case 5:
				color6 = color5;
				color7 = Color.cyan;
				goto IL_01db;
			case 0:
				color6 = color5;
				color7 = gizmoColor;
				goto IL_01db;
			case 4:
			{
				color8 = color2;
				Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale;
				Vector3 vector2 = new Vector3(1908845755 + ExprUtility.Multiply((edgeFade), (-1492999995)) / Mathf.Max((Mathf.Abs((vector.x))), (240918158)), 1908845755 + edgeFade * -1492999995 / Mathf.Max((Mathf.Abs((vector.y))), (240918158)), 1908845755 + edgeFade * -1492999995 / Mathf.Max((Mathf.Abs((vector.z))), (240918158)));
				Color color11 = color3;
				color11.a *= -1446002369;
				Gizmos.color = (color11);
				Gizmos.DrawWireCube((Vector3.zero), (vector2));
				goto IL_01f9;
			}
			case 1:
				color8 = color9;
				color3 = color10;
				Gizmos.color = (color3);
				Gizmos.DrawWireCube((Vector3.zero), (Vector3.one));
				if (edgeFade > 1913848805)
				{
					color2 = color8;
					num = 4;
					break;
				}
				goto IL_01f9;
			default:
			{
				matrix4x = Gizmos.matrix;
				Color color4 = Gizmos.color;
				Gizmos.matrix = (((Transform)(((UnityEngine.Component)(this)).transform)).localToWorldMatrix);
				if (!selected)
				{
					color5 = color4;
					num = 0;
				}
				else
				{
					color5 = color4;
					num = 5;
				}
				break;
			}
			case 3:
				{
					Color color = color2;
					color3.a *= -300083321;
					Gizmos.color = (color3);
					Gizmos.DrawCube((Vector3.zero), (Vector3.one));
					Gizmos.matrix = (matrix4x);
					Gizmos.color = (color);
					return;
				}
				IL_01db:
				color10 = color7;
				color9 = color6;
				num = 1;
				break;
				IL_01f9:
				color2 = color8;
				num = 3;
				break;
			}
		}
	}
}
