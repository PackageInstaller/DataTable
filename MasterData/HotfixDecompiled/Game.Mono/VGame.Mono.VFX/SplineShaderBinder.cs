namespace VGame.Mono.VFX
{
	internal class SplineShaderBinder
	{
		private static readonly int ID_FrameTex = Shader.PropertyToID((string)("_SplinePath_FrameTex"));

		private static readonly int ID_FrameCount = Shader.PropertyToID((string)("_SplinePath_FrameCount"));

		private static readonly int ID_TotalLen = Shader.PropertyToID((string)("_SplinePath_TotalLen"));

		private static readonly int ID_Progress = Shader.PropertyToID((string)("_SplinePath_Progress"));

		private static readonly int ID_MeshRotation = Shader.PropertyToID((string)("_SplinePath_MeshRotation"));

		private static readonly int ID_MeshScale = Shader.PropertyToID((string)("_SplinePath_MeshScale"));

		private static readonly int ID_Axis = Shader.PropertyToID((string)("_SplinePath_Axis"));

		private static readonly int ID_Twist = Shader.PropertyToID((string)("_SplinePath_Twist"));

		private static readonly int ID_LocalToWorld = Shader.PropertyToID((string)("_SplinePath_LocalToWorld"));

		private static readonly int ID_WorldToLocal = Shader.PropertyToID((string)("_SplinePath_WorldToLocal"));

		private static readonly int ID_LocalMeshRotation = Shader.PropertyToID((string)("_SplinePath_LocalMeshRotation"));

		private static readonly int ID_LocalMeshScale = Shader.PropertyToID((string)("_SplinePath_LocalMeshScale"));

		private static readonly int ID_LocalOffset = Shader.PropertyToID((string)("_SplinePath_LocalOffset"));

		private readonly SplinePath spline;

		public readonly List<Renderer> targetRenderers = new List<Renderer>();

		private readonly MaterialPropertyBlock propertyBlock = new MaterialPropertyBlock();

		private Matrix4x4 lastSplineLocalToWorld;

		public SplineShaderBinder(SplinePath owner)
		{
			spline = owner;
		}

		public void RefreshRenderers()
		{
			targetRenderers.Clear();
			((UnityEngine.Component)(spline)).GetComponentsInChildren((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (List<Renderer>)(targetRenderers));
		}

		public void Tick()
		{
						goto __obf_state_208_default;
			__obf_state_208_default:
				if (!(UnityEngine.Object)(spline) == (UnityEngine.Object)(null))
				{
					goto __obf_state_208_1;
				}
				return;
			__obf_state_208_1:
				if ((((Transform)(((UnityEngine.Component)(spline)).transform)).localToWorldMatrix) != (lastSplineLocalToWorld))
				{
					goto __obf_state_208_2;
				}
				return;
			__obf_state_208_2:
				((SplineShaderBinder)(this)).ApplyToCachedRenderers();
				return;


		}

		public void DisableSplineProperties()
		{
			((SplineShaderBinder)(this)).DisableCachedRenderers();
		}

		public void ApplyToCachedRenderers()
		{
			Matrix4x4 matrix4x2 = default;
			Renderer renderer = default;
			Matrix4x4 matrix4x = default;
			int num2 = default;
						goto __obf_state_209_default;
			__obf_state_209_6:
				((SplineShaderBinder)(this)).DisableCachedRenderers();
				return;
			__obf_state_209_2:
				matrix4x2 = (lastSplineLocalToWorld = ((Transform)(((UnityEngine.Component)(spline)).transform)).localToWorldMatrix);
				if (!(UnityEngine.Object)(spline.frameTexture) == (UnityEngine.Object)(null))
				{
					goto __obf_state_209_3;
				}
				goto IL_0043;
			__obf_state_209_0:
				((SplineShaderBinder)(this)).ApplyToRenderer((Renderer)(renderer), (matrix4x2), (matrix4x));
				goto IL_0142;
			__obf_state_209_5:
				renderer = targetRenderers[num2];
				if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_209_0;
				}
				goto IL_0142;
			__obf_state_209_default:
				if (!(UnityEngine.Object)(spline) == (UnityEngine.Object)(null))
				{
					goto __obf_state_209_2;
				}
				return;
			__obf_state_209_3:
				if (spline.lineTotalLength <= 1913848805)
				{
					goto IL_0043;
				}
				goto __obf_state_209_4;
			__obf_state_209_8:
				if (num2 < targetRenderers.Count)
				{
					goto __obf_state_209_5;
				}
				return;
			__obf_state_209_4:
				matrix4x = ((Transform)(((UnityEngine.Component)(spline)).transform)).worldToLocalMatrix;
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0126;
			__obf_state_209_7:
				{
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0126;
				}
			IL_0126:
				goto __obf_state_209_8;
			IL_0142:
				goto __obf_state_209_7;
			IL_0043:
				goto __obf_state_209_6;


		}

		private unsafe void ApplyToRenderer(Renderer targetRenderer, Matrix4x4 splineLocalToWorld, Matrix4x4 splineWorldToLocal)
		{
			((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
			((MaterialPropertyBlock)(propertyBlock)).SetTexture((ID_FrameTex), (Texture)(spline.frameTexture));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_FrameCount), (((Texture)(spline.frameTexture)).height));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_TotalLen), (spline.lineTotalLength));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_Progress), (((SplinePath)(spline)).Progress));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_MeshRotation), (((SplinePath)(spline)).MeshRotation));
			((MaterialPropertyBlock)(propertyBlock)).SetVector((ID_MeshScale), ((Vector4)(((SplinePath)(spline)).MeshScale)));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_Axis), (((SplinePath)(spline)).Axis));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_Twist), (((SplinePath)(spline)).Twist));
			((MaterialPropertyBlock)(propertyBlock)).SetMatrix((ID_LocalToWorld), (splineLocalToWorld));
			((MaterialPropertyBlock)(propertyBlock)).SetMatrix((ID_WorldToLocal), (splineWorldToLocal));
			Vector3 vector = default;
			float num = default;
			Vector3 vector2 = default;
			((SplinePath)(spline)).GetRendererOverride((Renderer)(targetRenderer), out *(Vector3*)((UIntPtr)(&vector)), out *(float*)((UIntPtr)(&num)), out *(Vector3*)((UIntPtr)(&vector2)));
			((MaterialPropertyBlock)(propertyBlock)).SetVector((ID_LocalMeshScale), ((Vector4)(vector)));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_LocalMeshRotation), (num));
			((MaterialPropertyBlock)(propertyBlock)).SetVector((ID_LocalOffset), ((Vector4)(vector2)));
			((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
		}

		private void DisableCachedRenderers()
		{
			int num2 = default;
			Renderer renderer = default;
						goto __obf_state_210_default;
			__obf_state_210_4:
				if (num2 >= targetRenderers.Count)
				{
					return;
				}
				goto __obf_state_210_2;
			__obf_state_210_default:
				num2 = 0;
				goto IL_0065;
			__obf_state_210_2:
				renderer = targetRenderers[num2];
				if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
				{
					goto __obf_state_210_3;
				}
				goto IL_006d;
			__obf_state_210_0:
				num2 += 1;
				goto IL_0065;
			__obf_state_210_3:
				{
					((SplineShaderBinder)(this)).DisableRenderer((Renderer)(renderer));
					goto IL_006d;
				}
			IL_006d:
				goto __obf_state_210_0;
			IL_0065:
				goto __obf_state_210_4;


		}

		private void DisableRenderer(Renderer targetRenderer)
		{
			((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
			((MaterialPropertyBlock)(propertyBlock)).SetFloat((ID_FrameCount), (1913848805));
			((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
		}
	}
}
