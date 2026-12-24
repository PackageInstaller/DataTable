namespace VGame.Mono.Graphics
{
	public static class GraphicsUtils
	{
		private static readonly Dictionary<ScriptableRenderer, Dictionary<string, ScriptableRendererFeature>> s_renderFeatures = new Dictionary<ScriptableRenderer, Dictionary<string, ScriptableRendererFeature>>();

		public static int URP_ASSET_UI_RENDER = 3;

		public static int URP_ASSET_PLANERFEFLECTION = 5;

		private static string RENDERFEATURE_NAME_HBAO = "HBAO";

		private static string RENDERFEATURE_NAME_SSAO = "ScreenSpaceAmbientOcclusion";

		private static string RENDERFEATURE_NAME_UIBLUR = "TranslucentImageBlurSource";

		private static string RENDERFEATURE_NAME_CHARMASK = "CharacterRenderFeature";

		public static ScriptableRendererFeature GetRendererFeature(this ScriptableRenderer renderer, string name)
		{
			int num = 10;
			Dictionary<string, ScriptableRendererFeature> value = default;
			int num2 = default;
			List<ScriptableRendererFeature> list = default;
			PropertyInfo propertyInfo = default;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 5:
				{
					value.TryGetValue(name, out var value2);
					return value2;
				}
				case 1:
					num = ((num2 >= list.Count) ? 0 : 8);
					continue;
				case 4:
					s_renderFeatures[renderer] = null;
					goto IL_0097;
				case 2:
				{
					PropertyInfo property = renderer.GetType().GetProperty("rendererFeatures", (BindingFlags)36);
					if ((object)property == null)
					{
						propertyInfo = property;
						num = 7;
					}
					else
					{
						propertyInfo = property;
						num = 9;
					}
					continue;
				}
				default:
					if (!s_renderFeatures.TryGetValue(renderer, out value))
					{
						num = 2;
						continue;
					}
					goto IL_0097;
				case 9:
					obj2 = propertyInfo.GetValue(renderer);
					break;
				case 0:
					s_renderFeatures[renderer] = value;
					goto IL_0097;
				case 8:
				{
					ScriptableRendererFeature scriptableRendererFeature = list[num2];
					value[((UnityEngine.Object)(scriptableRendererFeature)).name] = scriptableRendererFeature;
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0122;
				}
				case 7:
					obj2 = null;
					break;
				case 3:
					list = (List<ScriptableRendererFeature>)obj;
					num = ((list != null) ? 6 : 4);
					continue;
				case 6:
					{
						value = new Dictionary<string, ScriptableRendererFeature>();
						num2 = ExprUtility.Multiply((-1691519837), (0));
						goto IL_0122;
					}
					IL_0122:
					num = 1;
					continue;
					IL_0097:
					if (value != null)
					{
						num = 5;
						continue;
					}
					return null;
				}
				obj = obj2;
				num = 3;
			}
		}

		public static UniversalAdditionalCameraData GetMainCameraData()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					UniversalAdditionalCameraData universalAdditionalCameraData = ((Camera)(Camera.main)).GetUniversalAdditionalCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
					{
						return universalAdditionalCameraData;
					}
					break;
				}
				default:
					if ((UnityEngine.Object)(Camera.main) != (UnityEngine.Object)(null))
					{
						goto IL_0016;
					}
					break;
				}
				break;
				IL_0016:
				num = 1;
			}
			return null;
		}

		public static Material GetMaterial(Renderer render)
		{
			Application.isPlaying;
			return ((Renderer)(render)).sharedMaterial;
		}

		public static void SetFloat(this Renderer renderer, string propertyName, float value)
		{
			int num = 0;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((Material)(material)).SetFloat((string)(propertyName), (value));
					return;
				}
				Material material2 = GraphicsUtils.GetMaterial((Renderer)(renderer));
				if ((object)material2 == null)
				{
					material = material2;
					num = 1;
				}
				else
				{
					material = material2;
					num = 2;
				}
			}
		}

		public static void SetTexture(this Renderer renderer, string textureName, Texture tex)
		{
			int num = 0;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return;
				case 2:
					((Material)(material)).SetTexture((string)(textureName), (Texture)(tex));
					return;
				}
				Material material2 = GraphicsUtils.GetMaterial((Renderer)(renderer));
				if ((object)material2 == null)
				{
					material = material2;
					num = 1;
				}
				else
				{
					material = material2;
					num = 2;
				}
			}
		}

		public static void SetColor(this Renderer renderer, string propertyName, Color color)
		{
			int num = 1;
			Material material = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					((Material)(material)).SetColor((string)(propertyName), (color));
					return;
				}
				Material material2 = GraphicsUtils.GetMaterial((Renderer)(renderer));
				if ((object)material2 == null)
				{
					material = material2;
					num = 2;
				}
				else
				{
					material = material2;
					num = 0;
				}
			}
		}

		public static void SetPlanerReflectionRenderer(this Camera camera)
		{
			((Camera)(camera)).SetRenderer((URP_ASSET_PLANERFEFLECTION));
		}

		public static void SetPlanerReflectionRenderer(this UniversalAdditionalCameraData cameraData)
		{
			GraphicsUtils.SetRenderer((UniversalAdditionalCameraData)(cameraData), (URP_ASSET_PLANERFEFLECTION));
		}

		public static void SetRenderer(this Camera camera, int index)
		{
			((UniversalAdditionalCameraData)(((Camera)(camera)).GetUniversalAdditionalCameraData())).SetRenderer((index));
		}

		public static void SetRenderer(this UniversalAdditionalCameraData cameraData, int index)
		{
			((UniversalAdditionalCameraData)(cameraData)).SetRenderer((index));
		}

		public static ScriptableRendererFeature GetHBAO()
		{
			int num = 0;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalAdditionalCameraData = GraphicsUtils.GetMainCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
					{
						break;
					}
					return null;
				case 1:
					return ((ScriptableRenderer)(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).scriptableRenderer)).GetRendererFeature((string)(RENDERFEATURE_NAME_HBAO));
				}
				num = 1;
			}
		}

		public static void SetHBAO(bool b)
		{
			int num = 1;
			ScriptableRendererFeature scriptableRendererFeature = default;
			while (true)
			{
				switch (num)
				{
				default:
					scriptableRendererFeature = GraphicsUtils.GetHBAO();
					if ((UnityEngine.Object)(scriptableRendererFeature) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((ScriptableRendererFeature)(scriptableRendererFeature)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static ScriptableRendererFeature GetSSAO()
		{
			int num = 0;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalAdditionalCameraData = GraphicsUtils.GetMainCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
					{
						break;
					}
					return null;
				case 1:
					return ((ScriptableRenderer)(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).scriptableRenderer)).GetRendererFeature((string)(RENDERFEATURE_NAME_SSAO));
				}
				num = 1;
			}
		}

		public static void SetSSAO(bool b)
		{
			int num = 1;
			ScriptableRendererFeature scriptableRendererFeature = default;
			while (true)
			{
				switch (num)
				{
				default:
					scriptableRendererFeature = GraphicsUtils.GetSSAO();
					if ((UnityEngine.Object)(scriptableRendererFeature) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					((ScriptableRendererFeature)(scriptableRendererFeature)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 0;
			}
		}

		public static ScriptableRendererFeature GetUIBlur()
		{
			int num = 1;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((ScriptableRenderer)(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).scriptableRenderer)).GetRendererFeature((string)(RENDERFEATURE_NAME_UIBLUR));
				}
				universalAdditionalCameraData = GraphicsUtils.GetMainCameraData();
				if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return null;
			}
		}

		public static void SetUIBlur(bool b)
		{
			int num = 0;
			ScriptableRendererFeature scriptableRendererFeature = default;
			while (true)
			{
				switch (num)
				{
				default:
					scriptableRendererFeature = GraphicsUtils.GetUIBlur();
					if ((UnityEngine.Object)(scriptableRendererFeature) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((ScriptableRendererFeature)(scriptableRendererFeature)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		public static ScriptableRendererFeature GetCharMaskFeature()
		{
			int num = 0;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalAdditionalCameraData = GraphicsUtils.GetMainCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
					{
						break;
					}
					return null;
				case 1:
					return ((ScriptableRenderer)(((UniversalAdditionalCameraData)(universalAdditionalCameraData)).scriptableRenderer)).GetRendererFeature((string)(RENDERFEATURE_NAME_CHARMASK));
				}
				num = 1;
			}
		}

		public static void SetCharMaskFeature(bool b)
		{
			int num = 1;
			ScriptableRendererFeature scriptableRendererFeature = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((ScriptableRendererFeature)(scriptableRendererFeature)).SetActive(((b ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				scriptableRendererFeature = GraphicsUtils.GetCharMaskFeature();
				if ((UnityEngine.Object)(scriptableRendererFeature) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public static void EnablePostprocessing(this Camera camera, bool enable)
		{
			int num = 0;
			UniversalAdditionalCameraData universalAdditionalCameraData = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalAdditionalCameraData = ((Camera)(camera)).GetUniversalAdditionalCameraData();
					if ((UnityEngine.Object)(universalAdditionalCameraData) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 1:
					((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderPostProcessing = ((enable ? ((byte)1) : ((byte)0))) != 0;
					return;
				}
				num = 1;
			}
		}

		public static void ToggleSpiltPostProcessing(bool b)
		{
			int num = 1;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = ((!(UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null)) ? 0 : 2);
					break;
				case 2:
					((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).UseSplitProcessingData = ((b ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 0:
					UnityEngine.Debug.Log(("current URP Asset is null!"));
					return;
				}
			}
		}

		public static bool GetSpiltPostProcessing()
		{
			int num = 1;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				default:
					universalRenderPipelineAsset = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
					num = ((!(UnityEngine.Object)(universalRenderPipelineAsset) != (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 0:
					return ((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).UseSplitProcessingData;
				case 2:
					UnityEngine.Debug.Log(("current URP Asset is null!"));
					return (byte)(0) != 0;
				}
			}
		}

		public static void InitActorSceneTimeline(GameObject sceneObj, string timelineAssetName, float initTime, out PlayableDirector playableDirector)
		{
			TimelineAsset timelineAsset = default;
						goto __obf_state_263_default;
			__obf_state_263_1:
				if (((TimelineAsset)(timelineAsset)).outputTrackCount == 0)
				{
					return;
				}
				goto __obf_state_263_3;
			__obf_state_263_default:
				playableDirector = null;
				timelineAsset = AssetCache.GetCachedAssetAutoLoad<TimelineAsset>((string)(timelineAssetName));
				if ((UnityEngine.Object)(sceneObj) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_263_2;
			__obf_state_263_2:
				if (!(UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null))
				{
					goto __obf_state_263_1;
				}
				return;
			__obf_state_263_3:
				{
					Animator animator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(sceneObj));
					((Behaviour)(animator)).enabled = (((byte)(1))) != 0;
					((Animator)(animator)).runtimeAnimatorController = (RuntimeAnimatorController)(null);
					playableDirector = GameObjectExt.GetOrAddComponent<PlayableDirector>((GameObject)(sceneObj));
					((PlayableDirector)(playableDirector)).playableAsset = (PlayableAsset)(timelineAsset);
					((PlayableDirector)(playableDirector)).SetGenericBinding((UnityEngine.Object)(((TimelineAsset)(timelineAsset)).GetOutputTrack((ExprUtility.Multiply((-1691519837), (0))))), (UnityEngine.Object)(animator));
					((PlayableDirector)(playableDirector)).initialTime = (initTime);
					return;
				}


		}

		public static void ClearActorSceneTimeline(GameObject sceneObj)
		{
			TimelineAsset timelineAsset = default;
			PlayableDirector playableDirector = default;
						goto __obf_state_264_default;
			__obf_state_264_default:
				if ((UnityEngine.Object)(sceneObj) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_264_5;
			__obf_state_264_2:
				if (((TimelineAsset)(timelineAsset)).outputTrackCount > ExprUtility.Multiply((-1691519837), (0)))
				{
					goto __obf_state_264_7;
				}
				goto IL_002e;
			__obf_state_264_6:
				((PlayableDirector)(playableDirector)).time = (((PlayableDirector)(playableDirector)).duration);
				((PlayableDirector)(playableDirector)).Evaluate();
				goto IL_0053;
			__obf_state_264_7:
				((PlayableDirector)(playableDirector)).SetGenericBinding((UnityEngine.Object)(((TimelineAsset)(timelineAsset)).GetOutputTrack((ExprUtility.Multiply((-1691519837), (0))))), (UnityEngine.Object)(null));
				goto IL_002e;
			__obf_state_264_5:
				playableDirector = ((GameObject)(sceneObj)).GetComponent<PlayableDirector>();
				if ((UnityEngine.Object)(playableDirector) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_264_1;
			__obf_state_264_1:
				if ((UnityEngine.Object)(((PlayableDirector)(playableDirector)).playableAsset) != (UnityEngine.Object)(null))
				{
					goto __obf_state_264_6;
				}
				goto IL_0053;
			__obf_state_264_0:
				((PlayableDirector)(playableDirector)).Stop();
				timelineAsset = ((PlayableDirector)(playableDirector)).playableAsset as TimelineAsset;
				if ((UnityEngine.Object)(timelineAsset) != (UnityEngine.Object)(null))
				{
					goto __obf_state_264_2;
				}
				goto IL_002e;
			__obf_state_264_4:
				{
					((PlayableDirector)(playableDirector)).playableAsset = (PlayableAsset)(null);
					return;
				}
			IL_002e:
				goto __obf_state_264_4;
			IL_0053:
				goto __obf_state_264_0;


		}

		public static void MoveTimelineTime(GameObject targetObj, out bool isTimelineEnding, float targetTime = 0f, PlayableDirector playableDirector = null)
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((UnityEngine.Object)(targetObj) == (UnityEngine.Object)(null) ? 3 : 7);
					break;
				case 5:
					((PlayableDirector)(playableDirector)).time = (targetTime);
					if (((PlayableDirector)(playableDirector)).state != (PlayState)(1))
					{
						num = 8;
						break;
					}
					goto IL_0071;
				case 8:
					if (((PlayableDirector)(playableDirector)).time < ((PlayableDirector)(playableDirector)).duration)
					{
						num = 1;
						break;
					}
					goto IL_0071;
				case 4:
					playableDirector = GameObjectExt.GetOrAddComponent<PlayableDirector>((GameObject)(targetObj));
					goto IL_011b;
				case 0:
					if (((GameObject)(targetObj)).activeInHierarchy)
					{
						num = 5;
						break;
					}
					goto IL_0071;
				case 1:
					((PlayableDirector)(playableDirector)).Play();
					((PlayableDirector)(playableDirector)).Evaluate();
					goto IL_0071;
				case 7:
					if ((UnityEngine.Object)(playableDirector) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_011b;
				case 3:
					isTimelineEnding = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					return;
				case 2:
					{
						isTimelineEnding = ((!((double)targetTime >= ((PlayableDirector)(playableDirector)).duration)) ? 1 : 0) == 0;
						return;
					}
					IL_011b:
					num = 0;
					break;
					IL_0071:
					num = 2;
					break;
				}
			}
		}
	}
}
