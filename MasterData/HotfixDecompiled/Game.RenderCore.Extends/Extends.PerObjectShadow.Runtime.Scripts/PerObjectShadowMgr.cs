namespace Extends.PerObjectShadow.Runtime.Scripts
{
	public class PerObjectShadowMgr
	{
		private enum ShaderKind
		{
			Other,
			Character,
			SceneLit,
			Matcap
		}

		public class RoleRenderers
		{
			public bool useMaterialLightShadow;

			public Vector3 mainLightDir;

			public float ditherFade;

			public Vector3 perspectiveRemovalCenter;

			public Vector4 perspectiveRemovalParas;

			public PerObjectShadow role;

			public int tileIndex = -1;

			public float sortSqrDistance;

			public List<Renderer> renderers = new List<Renderer>();

			public RoleRenderers(PerObjectShadow role)
			{
				this.role = role;
				tileIndex = -1;
				useMaterialLightShadow = role.useMaterialLightShadow;
				ditherFade = 1908845755;
				mainLightDir = role.mainLightDir;
				renderers = new List<Renderer>();
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Predicate<PerObjectShadowLight> <>9__26_0;

			internal bool <GetPerObjectShadowLight>b__26_0(PerObjectShadowLight s)
			{
				return ((PerObjectShadowLight)(s)).IsPrimary;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass33_0
		{
			public PerObjectShadow shadow;

			internal bool <SetPerObjectShadow>b__0(RoleRenderers s)
			{
				return (UnityEngine.Object)(s.role) == (UnityEngine.Object)(shadow);
			}
		}

		private const string SceneLitShaderName = "VGame/Scene/Lit";

		private const string CharacterShaderToken = "Character";

		private const string MatcapShaderToken = "Matcap";

		public static bool ForceDisablePerObjectShadow = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;

		private static bool curPerObjectShadowEnabeleState = (byte)(1) != 0;

		private static PerObjectShadowMgr _instance;

		public List<PerObjectShadowLight> PerObjectShadowLights = new List<PerObjectShadowLight>();

		public List<RoleRenderers> rolesRenderers = new List<RoleRenderers>();

		private readonly Dictionary<Shader, ShaderKind> _shaderKinds = new Dictionary<Shader, ShaderKind>();

		private readonly List<Material> _pendingLitMaterials = new List<Material>();

		public static bool useCustomMainLight = (byte)(0) != 0;

		public static Vector3 customMainLightDir;

		public static Quaternion customMainLightRotation;

		public static bool UseDynamicTile = (byte)(0) != 0;

		private bool? cacheKeywordEnable;

		public static PerObjectShadowMgr Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = new PerObjectShadowMgr();
				}
				return _instance;
			}
		}

		public bool PerObjectShadowEnableState => ((!curPerObjectShadowEnabeleState) ? 0 : 1) switch
		{
			0 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
			_ => (ForceDisablePerObjectShadow ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0)), 
		};

		public static void Unregister(PerObjectShadow shadow)
		{
			int num = 2;
			PerObjectShadowMgr perObjectShadowMgr = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					((PerObjectShadowMgr)(perObjectShadowMgr)).RemovePerObjectShadow((PerObjectShadow)(shadow));
					return;
				}
				PerObjectShadowMgr instance = _instance;
				if (instance == null)
				{
					perObjectShadowMgr = instance;
					num = 0;
				}
				else
				{
					perObjectShadowMgr = instance;
					num = 1;
				}
			}
		}

		private RoleRenderers FindRoleRenderers(PerObjectShadow role)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((!(UnityEngine.Object)(rolesRenderers[num2].role) == (UnityEngine.Object)(role)) ? 1 : 0);
					break;
				case 1:
					num2 += 1;
					goto IL_0077;
				case 0:
					return rolesRenderers[num2];
				case 4:
					if (num2 < rolesRenderers.Count)
					{
						num = 3;
						break;
					}
					return null;
				default:
					{
						num2 = 0;
						goto IL_0077;
					}
					IL_0077:
					num = 4;
					break;
				}
			}
		}

		public bool SetRoleRenderers(PerObjectShadow role, bool UseMaterialLightShadow, Vector3 MainLightDir, float DitherFade)
		{
			int num = 2;
			RoleRenderers roleRenderers = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					roleRenderers = ((PerObjectShadowMgr)(this)).FindRoleRenderers((PerObjectShadow)(role));
					num = ((roleRenderers != null) ? 4 : 0);
					break;
				default:
					num = ((!(UnityEngine.Object)(role) == (UnityEngine.Object)(null)) ? 1 : 3);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 4:
					roleRenderers.mainLightDir = MainLightDir;
					roleRenderers.useMaterialLightShadow = UseMaterialLightShadow;
					roleRenderers.ditherFade = DitherFade;
					return (byte)(1) != 0;
				}
			}
		}

		public void SetRoleLightSettings(PerObjectShadow role, bool useMaterialLightShadow, Vector3 mainLightDir)
		{
			RoleRenderers roleRenderers = default;
						goto __obf_state_80_default;
			__obf_state_80_default:
				if ((UnityEngine.Object)(role) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_80_2;
			__obf_state_80_0:
				roleRenderers.useMaterialLightShadow = useMaterialLightShadow;
				roleRenderers.mainLightDir = mainLightDir;
				return;
			__obf_state_80_2:
				roleRenderers = ((PerObjectShadowMgr)(this)).FindRoleRenderers((PerObjectShadow)(role));
				if (roleRenderers != null)
				{
					goto __obf_state_80_0;
				}
				return;


		}

		public void AddPerObjectShadowLight(PerObjectShadowLight light)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!PerObjectShadowLights.Contains(light))
					{
						break;
					}
					return;
				case 1:
					PerObjectShadowLights.Add(light);
					return;
				}
				num = 1;
			}
		}

		public void RemovePerObjectShadowLight(PerObjectShadowLight light)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					PerObjectShadowLights.Remove(light);
					return;
				}
				if (PerObjectShadowLights.Contains(light))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public PerObjectShadowLight GetPerObjectShadowLight()
		{
			int num = 1;
			List<PerObjectShadowLight> list = default;
			Predicate<PerObjectShadowLight> match = default;
			while (true)
			{
				List<PerObjectShadowLight> list2;
				Predicate<PerObjectShadowLight> predicate;
				switch (num)
				{
				case 2:
					list2 = list;
					predicate = (<>c.<>9__26_0 = (PerObjectShadowLight s) => ((PerObjectShadowLight)(s)).IsPrimary);
					goto IL_00cf;
				default:
					if (PerObjectShadowLights.Count > ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 3;
						break;
					}
					return null;
				case 3:
					list2 = PerObjectShadowLights;
					predicate = <>c.<>9__26_0;
					if (predicate == null)
					{
						match = predicate;
						list = list2;
						num = 2;
						break;
					}
					goto IL_00cf;
				case 0:
				{
					PerObjectShadowLight perObjectShadowLight = list.Find(match);
					if (!(UnityEngine.Object)(perObjectShadowLight) != (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return perObjectShadowLight;
				}
				case 4:
					{
						return PerObjectShadowLights[0];
					}
					IL_00cf:
					match = predicate;
					list = list2;
					num = 0;
					break;
				}
			}
		}

		private ShaderKind GetShaderKind(Shader shader)
		{
			int num = 10;
			ShaderKind value = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (_shaderKinds.TryGetValue(shader, out value))
					{
						return value;
					}
					num = 3;
					break;
				case 3:
					text = ((UnityEngine.Object)(shader)).name;
					num = ((text == "VGame/Scene/Lit") ? 7 : 2);
					break;
				case 2:
					num = (text.Contains("Matcap") ? 0 : 6);
					break;
				case 0:
					value = (ShaderKind)3;
					goto IL_00b1;
				default:
					num = ((UnityEngine.Object)(shader) ? 8 : 1);
					break;
				case 6:
					num = ((!text.Contains("Character")) ? 5 : 4);
					break;
				case 5:
					value = (ShaderKind)ExprUtility.Multiply((-1691519837), (0));
					goto IL_00b1;
				case 1:
					return (ShaderKind)ExprUtility.Multiply((-1691519837), (0));
				case 7:
					value = (ShaderKind)2;
					goto IL_00b1;
				case 4:
					value = (ShaderKind)(1);
					goto IL_00b1;
				case 9:
					{
						_shaderKinds.Add(shader, value);
						return value;
					}
					IL_00b1:
					num = 9;
					break;
				}
			}
		}

		private bool TryPrepareRenderer(Renderer renderer, bool filterCharacterMaterials)
		{
			int num = 7;
			Material material = default;
			Material[] array = default;
			int num2 = default;
			ShaderKind shaderKind = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					material = array[num2];
					if ((UnityEngine.Object)(material))
					{
						num = 5;
						break;
					}
					goto IL_008d;
				case 10:
					if (shaderKind != (ShaderKind)(1))
					{
						num = 2;
						break;
					}
					goto IL_008d;
				case 3:
					_pendingLitMaterials.Add(material);
					goto IL_0176;
				default:
					_pendingLitMaterials.Clear();
					flag = (byte)(1) != 0;
					array = ((Renderer)(renderer)).sharedMaterials;
					num2 = 0;
					goto IL_01d0;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01d0;
				case 0:
					flag = (byte)(0) != 0;
					goto IL_00e9;
				case 9:
					if (num2 < array.Length)
					{
						num = 6;
						break;
					}
					goto IL_00e9;
				case 2:
					if (shaderKind != (ShaderKind)2)
					{
						num = 0;
						break;
					}
					goto IL_008d;
				case 5:
					if ((UnityEngine.Object)(((Material)(material)).shader))
					{
						num = 4;
						break;
					}
					goto IL_008d;
				case 4:
					shaderKind = ((PerObjectShadowMgr)(this)).GetShaderKind((Shader)(((Material)(material)).shader));
					if (shaderKind == (ShaderKind)2)
					{
						num = 3;
						break;
					}
					goto IL_0176;
				case 8:
					_pendingLitMaterials.Clear();
					return (byte)(0) != 0;
				case 11:
					{
						return (byte)(1) != 0;
					}
					IL_01d0:
					num = 9;
					break;
					IL_0176:
					if (filterCharacterMaterials)
					{
						num = 10;
						break;
					}
					goto IL_008d;
					IL_00e9:
					num = ((!flag) ? 8 : 11);
					break;
					IL_008d:
					num = 1;
					break;
				}
			}
		}

		private void ApplySceneShadowCasterPolicy()
		{
			switch (0)
			{
			}
			List<Material>.Enumerator enumerator = _pendingLitMaterials.GetEnumerator();
			try
			{
				while (true)
				{
					IL_0066:
					int num = 0;
					while (true)
					{
						switch (num)
						{
						case 0:
							if (enumerator.MoveNext())
							{
								num = 1;
								continue;
							}
							goto end_IL_002e;
						}
						PerObjectShadow.SetSceneShadowCasterEnabled((Material)(enumerator.Current), (((byte)(0))) != 0);
						goto IL_0066;
						continue;
						end_IL_002e:
						break;
					}
					break;
				}
			}
			finally
			{
				switch (0)
				{
				default:
					((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					break;
				}
			}
			switch (0)
			{
			}
			_pendingLitMaterials.Clear();
		}

		public bool PurgeDestroyedRoles()
		{
			int num2 = default;
			bool result = default;
			RoleRenderers roleRenderers = default;
						goto __obf_state_81_default;
			__obf_state_81_5:
				num2 = ExprUtility.Subtract((num2), (1));
				goto IL_00f7;
			__obf_state_81_3:
				rolesRenderers.RemoveAt(num2);
				result = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				goto IL_00c7;
			__obf_state_81_default:
				result = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				num2 = rolesRenderers.Count - (1);
				goto IL_00f7;
			__obf_state_81_1:
				roleRenderers = rolesRenderers[num2];
				if (roleRenderers != null)
				{
					goto __obf_state_81_2;
				}
				goto IL_00aa;
			__obf_state_81_2:
				if ((UnityEngine.Object)(roleRenderers.role) == (UnityEngine.Object)(null))
				{
					goto IL_00aa;
				}
				goto IL_00c7;
			__obf_state_81_0:
				{
					if (num2 >= 0)
					{
						goto __obf_state_81_1;
					}
					return result;
				}
			IL_00c7:
				goto __obf_state_81_5;
			IL_00f7:
				goto __obf_state_81_0;
			IL_00aa:
				goto __obf_state_81_3;


		}

		public void AddPerObjectShadow(PerObjectShadow shadow)
		{
			int num = 5;
			RoleRenderers roleRenderers = default;
			Renderer renderer = default;
			Renderer[] array = default;
			int num2 = default;
			Renderer[] array2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					roleRenderers = new RoleRenderers(shadow);
					rolesRenderers.Add(roleRenderers);
					goto IL_007e;
				case 15:
					roleRenderers.renderers.Add(renderer);
					goto IL_00f5;
				case 1:
					if (!(renderer is ParticleSystemRenderer))
					{
						num = 6;
						break;
					}
					goto IL_00f5;
				case 12:
					array = null;
					if (shadow.GetRenderersCallback != null)
					{
						num = 2;
						break;
					}
					goto IL_014b;
				case 0:
					if (num2 >= array2.Length)
					{
						if (roleRenderers == null)
						{
							return;
						}
						num = 9;
					}
					else
					{
						num = 11;
					}
					break;
				case 2:
					if (!shadow.littleSceneItem)
					{
						num = 4;
						break;
					}
					goto IL_014b;
				case 9:
					roleRenderers.useMaterialLightShadow = shadow.useMaterialLightShadow;
					roleRenderers.mainLightDir = shadow.mainLightDir;
					return;
				case 14:
					if (((GameObject)(((UnityEngine.Component)(((UnityEngine.Component)(renderer)).transform)).gameObject)).activeSelf)
					{
						num = 1;
						break;
					}
					goto IL_00f5;
				case 8:
					roleRenderers = ((PerObjectShadowMgr)(this)).FindRoleRenderers((PerObjectShadow)(shadow));
					array2 = array;
					num2 = 0;
					goto IL_0057;
				case 11:
					renderer = array2[num2];
					if ((UnityEngine.Object)(renderer))
					{
						num = 14;
						break;
					}
					goto IL_00f5;
				case 3:
					array = ((UnityEngine.Component)(shadow)).GetComponentsInChildren<Renderer>();
					goto IL_0255;
				default:
					if (!(UnityEngine.Object)(shadow) == (UnityEngine.Object)(null))
					{
						num = 12;
						break;
					}
					return;
				case 16:
					((PerObjectShadowMgr)(this)).ApplySceneShadowCasterPolicy();
					if (roleRenderers == null)
					{
						num = 10;
						break;
					}
					goto IL_007e;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0057;
				case 7:
					if (!roleRenderers.renderers.Contains(renderer))
					{
						num = 15;
						break;
					}
					goto IL_00f5;
				case 4:
					array = shadow.GetRenderersCallback();
					goto IL_0255;
				case 6:
					{
						if (((PerObjectShadowMgr)(this)).TryPrepareRenderer((Renderer)(renderer), ((((shadow.littleSceneItem ? 1 : 0) == 0) ? ((byte)1) : ((byte)0))) != 0))
						{
							num = 16;
							break;
						}
						goto IL_00f5;
					}
					IL_007e:
					num = 7;
					break;
					IL_00f5:
					num = 13;
					break;
					IL_0255:
					num = 8;
					break;
					IL_0057:
					num = 0;
					break;
					IL_014b:
					num = 3;
					break;
				}
			}
		}

		public void RemovePerObjectShadow(PerObjectShadow shadow)
		{
			rolesRenderers.RemoveAll((RoleRenderers s) =>
			{
				int num;
				if (s != null)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0056;
				IL_0056:
				num = 3;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						if (!(UnityEngine.Object)(s.role) == (UnityEngine.Object)(shadow))
						{
							num = 2;
							continue;
						}
						break;
					case 2:
						if (s.renderers != null)
						{
							num = 4;
							continue;
						}
						break;
					default:
						if (!(UnityEngine.Object)(s.role) == (UnityEngine.Object)(null))
						{
							num = 1;
							continue;
						}
						break;
					case 4:
						return s.renderers.Count == ExprUtility.Multiply((-1691519837), (0));
					case 3:
						return (byte)(1) != 0;
					}
					break;
				}
				goto IL_0056;
			});
		}

		public void SetPerObjectShadow(PerObjectShadow shadow, Renderer[] renderers)
		{
			int num = 6;
			<>c__DisplayClass33_0 obj = default;
			Renderer[] array = default;
			int num2 = default;
			Renderer renderer = default;
			RoleRenderers roleRenderers = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					if (!((Behaviour)(obj.shadow)).isActiveAndEnabled)
					{
						return;
					}
					num = 11;
					continue;
				case 8:
					array = renderers;
					num2 = 0;
					goto IL_021e;
				case 5:
					if (((PerObjectShadowMgr)(this)).TryPrepareRenderer((Renderer)(renderer), (((byte)(1))) != 0))
					{
						num = 3;
						continue;
					}
					goto IL_01d1;
				case 11:
					roleRenderers = rolesRenderers.Find(obj.<SetPerObjectShadow>b__0);
					num = ((roleRenderers != null) ? 2 : 1);
					continue;
				case 2:
					roleRenderers.renderers.Clear();
					goto IL_004b;
				case 1:
					roleRenderers = new RoleRenderers(obj.shadow);
					rolesRenderers.Add(roleRenderers);
					goto IL_004b;
				case 3:
					((PerObjectShadowMgr)(this)).ApplySceneShadowCasterPolicy();
					if (!roleRenderers.renderers.Contains(renderer))
					{
						num = 13;
						continue;
					}
					goto IL_01d1;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_021e;
				case 9:
					renderer = array[num2];
					if ((UnityEngine.Object)(renderer))
					{
						num = 0;
						continue;
					}
					goto IL_01d1;
				case 13:
					roleRenderers.renderers.Add(renderer);
					goto IL_01d1;
				case 4:
					if (!(renderer is ParticleSystemRenderer))
					{
						num = 5;
						continue;
					}
					goto IL_01d1;
				case 12:
					if (num2 < array.Length)
					{
						num = 9;
						continue;
					}
					return;
				case 0:
					{
						if (((GameObject)(((UnityEngine.Component)(((UnityEngine.Component)(renderer)).transform)).gameObject)).activeSelf)
						{
							num = 4;
							continue;
						}
						goto IL_01d1;
					}
					IL_004b:
					num = 8;
					continue;
					IL_021e:
					num = 12;
					continue;
					IL_01d1:
					num = 7;
					continue;
				}
				obj = new <>c__DisplayClass33_0();
				obj.shadow = shadow;
				if (!(UnityEngine.Object)(obj.shadow) == (UnityEngine.Object)(null) && renderers != null)
				{
					num = 10;
					continue;
				}
				return;
			}
		}

		public void EnablePerObjectShadow(bool enable)
		{
			int num = 2;
			PerObjectShadowFeature perObjectShadowFeature = default;
			UniversalRenderPipelineAsset universalRenderPipelineAsset = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					curPerObjectShadowEnabeleState = enable;
					perObjectShadowFeature = ((IEnumerable<PerObjectShadowFeature>)(((IEnumerable)(((ScriptableRenderer)(((UniversalRenderPipelineAsset)(universalRenderPipelineAsset)).scriptableRenderer)).rendererFeatures)).OfType<PerObjectShadowFeature>())).FirstOrDefault();
					num = ((UnityEngine.Object)(perObjectShadowFeature) != (UnityEngine.Object)(null) ? 0 : 1);
					break;
				case 3:
					((PerObjectShadowMgr)(this)).ChangeKeyword((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					return;
				case 0:
					perObjectShadowFeature.m_Active = ((PerObjectShadowMgr)(this)).PerObjectShadowEnableState;
					((PerObjectShadowMgr)(this)).ChangeKeyword(((((PerObjectShadowMgr)(this)).PerObjectShadowEnableState ? ((byte)1) : ((byte)0))) != 0);
					return;
				default:
					universalRenderPipelineAsset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
					num = ((!(UnityEngine.Object)(universalRenderPipelineAsset) == (UnityEngine.Object)(null)) ? 4 : 3);
					break;
				case 1:
					((PerObjectShadowMgr)(this)).ChangeKeyword((((byte)(0))) != 0);
					return;
				}
			}
		}

		public void ChangeKeyword(bool enable)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					cacheKeywordEnable = enable;
					num = ((!enable) ? 1 : 4);
					break;
				case 4:
					Shader.EnableKeyword((string)("_PEROBJECT_SHADOW_RECEIVER"));
					return;
				default:
					if (cacheKeywordEnable.HasValue)
					{
						num = 3;
						break;
					}
					goto IL_0072;
				case 3:
					if (cacheKeywordEnable.Value == enable)
					{
						return;
					}
					goto IL_0072;
				case 1:
					{
						Shader.DisableKeyword((string)("_PEROBJECT_SHADOW_RECEIVER"));
						return;
					}
					IL_0072:
					num = 2;
					break;
				}
			}
		}
	}
}
