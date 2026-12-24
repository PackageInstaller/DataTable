namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	[DefaultExecutionOrder(100)]
	public class PlanarReflectionsAdd : PlanarReflectionsBase
	{
		protected override void InitOnAwake()
		{
			planarReflectionTextureName = "_PlanarReflectionTextureAdd";
			_planarReflectionTextureId = Shader.PropertyToID((string)(planarReflectionTextureName));
		}

		protected new virtual void PlanarReflectionTexture(Camera cam)
		{
			int2 int5 = default;
						goto __obf_state_291_default;
			__obf_state_291_2:
				RenderTexture.ReleaseTemporary((RenderTexture)(_reflectionTexture));
				goto IL_0167;
			__obf_state_291_3:
				if (Application.isPlaying)
				{
					goto __obf_state_291_6;
				}
				goto IL_009a;
			__obf_state_291_default:
				int5 = ((PlanarReflectionsBase)(this)).ReflectionResolution((Camera)(cam), (((UniversalRenderPipelineAsset)(UniversalRenderPipeline.asset)).renderScale));
				if (!(UnityEngine.Object)(_reflectionTexture) == (UnityEngine.Object)(null))
				{
					goto __obf_state_291_3;
				}
				goto IL_00d8;
			__obf_state_291_6:
				if (((Texture)(_reflectionTexture)).width >= int5.x)
				{
					goto __obf_state_291_0;
				}
				goto IL_00d8;
			__obf_state_291_0:
				if (((Texture)(_reflectionTexture)).height >= int5.y)
				{
					goto IL_009a;
				}
				goto IL_00d8;
			__obf_state_291_4:
				{
					RenderTextureFormat renderTextureFormat = (RenderTextureFormat)(0);
					_reflectionTexture = RenderTexture.GetTemporary((int5.x), (int5.y), (16), (GraphicsFormat)((int)GraphicsFormatUtility.GetGraphicsFormat((RenderTextureFormat)((int)renderTextureFormat), (((byte)(1))) != 0)));
					goto IL_009a;
				}
			__obf_state_291_7:
				if ((UnityEngine.Object)(_reflectionTexture))
				{
					goto __obf_state_291_2;
				}
				goto IL_0167;
			__obf_state_291_5:
				{
					((Camera)(_reflectionCamera)).clearFlags = (CameraClearFlags)(2);
					((Camera)(_reflectionCamera)).backgroundColor = (Color.black);
					((Camera)(_reflectionCamera)).targetTexture = (RenderTexture)(_reflectionTexture);
					return;
				}
			IL_0167:
				goto __obf_state_291_4;
			IL_009a:
				goto __obf_state_291_5;
			IL_00d8:
				goto __obf_state_291_7;


		}

		public override void ExecutePlanarReflections(ScriptableRenderContext context, Camera camera)
		{
		}
	}
}
