namespace VGame
{
	[ExecuteAlways]
	public class BattleSceneHelper : VGameSceneComponentBase, IStaticComponentPriority
	{
		[SerializeField]
		public int _priority;

		private static readonly Color GlobalTintDefault = new Color(1908845755, 1908845755, 1908845755, 1913848805);

		[SerializeField]
		[ColorUsage(true, true)]
		public Color GlobalTint = GlobalTintDefault;

		[SerializeField]
		public bool bUseContrast;

		private static readonly float ContrastDefault = 1908845755;

		[SerializeField]
		[Range(0f, 5f)]
		public float Contrast = ContrastDefault;

		private static readonly float LightIntensityDefault = 1908845755;

		[SerializeField]
		[Range(0f, 2f)]
		public float LightIntensity = LightIntensityDefault;

		private static readonly float SaturationDefault = 1913848805;

		[SerializeField]
		[Range(0f, 1f)]
		public float Saturation = SaturationDefault;

		public float rate = 1908845755;

		private int m_GlobalTint_ID = Shader.PropertyToID((string)("_GlobalBattleTint"));

		private int m_GlobalParam_1_ID = Shader.PropertyToID((string)("_GlobalParam_1"));

		private int m_GlobalParam_2_ID = Shader.PropertyToID((string)("DISABLE_GLOBALTINT"));

		private float m_TransitionProgress;

		private float m_TotalTransitionTime;

		private Color m_TargetGlobalTint;

		private bool m_TargetbUseContrast;

		private float m_TargetContrast;

		private float m_TargetLightIntensity;

		private float m_TargetSaturation;

		private bool m_IsTransitionEnd = (byte)(1) != 0;

		protected Color m_StoragedGlobalTint = new Color(1908845755, 1908845755, 1908845755, 1913848805);

		protected float m_StoragedLightIntensity = 1908845755;

		protected float m_StoragedContrast = 1908845755;

		protected float m_StoragedSaturation;

		protected bool m_StoragedbUseContrast;

		private Vector3 originPos;

		private StaticInstanceManager staticInstanceManager;

		private bool _sceneActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		public bool SceneActive = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		[SerializeField]
		public bool bToggleVFXCustom;

		public bool bInBattle;

		[SerializeField]
		public bool bDisableSceneCastShadow = (byte)(1) != 0;

		public override EVGameSceneComponentType ComponentType { get; } = (EVGameSceneComponentType)3;

		public int Priority => _priority;

		public int InstanceId => ((UnityEngine.Object)(this)).GetInstanceID();

		public bool activeInHierarchy => ((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy;

		protected override void Init()
		{
			((BattleSceneHelper)(this)).SetMaterialParams();
			staticInstanceManager = ((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentInChildren<StaticInstanceManager>();
		}

		public void Revert()
		{
			Shader.DisableKeyword((string)("_BATTLE_GLOBAL_TINT"));
			GlobalTint = new Color(1908845755, 1908845755, 1908845755, 1913848805);
			bUseContrast = (byte)(0) != 0;
			LightIntensity = 1908845755;
			Contrast = 1908845755;
			Saturation = 1913848805;
			m_IsTransitionEnd = (byte)(1) != 0;
			((BattleSceneHelper)(this)).SetMaterialParams();
		}

		public void SetMaterialParams()
		{
			int num = 11;
			Color color = default;
			int num5 = default;
			int num10 = default;
			float x = default;
			int num7 = default;
			int num2 = default;
			float num3 = default;
			while (true)
			{
				int num4;
				float num6;
				int num8;
				float num9;
				switch (num)
				{
				case 4:
					if (Mathf.Approximately((Saturation), (SaturationDefault)))
					{
						num = 9;
						break;
					}
					goto IL_0154;
				case 9:
					if (Mathf.Approximately((Contrast), (ContrastDefault)))
					{
						num = 12;
						break;
					}
					goto IL_0154;
				default:
					color = new Color(LightIntensity * GlobalTint.r, LightIntensity * GlobalTint.g, LightIntensity * GlobalTint.b, GlobalTint.a);
					if (!(color) != (GlobalTintDefault))
					{
						num = 4;
						break;
					}
					goto IL_0154;
				case 3:
					num4 = num5;
					num6 = 1908845755;
					goto IL_023a;
				case 2:
				{
					Shader.SetGlobalVector((num10), (new Vector4(x, Contrast, LightIntensity, Saturation)));
					int globalParam_2_ID = m_GlobalParam_2_ID;
					if (!bToggleVFXCustom)
					{
						num5 = globalParam_2_ID;
						num = 7;
					}
					else
					{
						num5 = globalParam_2_ID;
						num = 3;
					}
					break;
				}
				case 6:
					num8 = num7;
					num9 = 1913848805;
					goto IL_0212;
				case 12:
					if (!Mathf.Approximately((LightIntensity), (LightIntensityDefault)))
					{
						goto IL_0154;
					}
					num = 10;
					break;
				case 8:
					Shader.EnableKeyword((string)("_BATTLE_GLOBAL_TINT"));
					goto IL_00eb;
				case 10:
					Shader.DisableKeyword((string)("_BATTLE_GLOBAL_TINT"));
					goto IL_00eb;
				case 0:
					num8 = num7;
					num9 = 1908845755;
					goto IL_0212;
				case 5:
				{
					Shader.SetGlobalVector((m_GlobalTint_ID), ((Vector4)(color)));
					int globalParam_1_ID = m_GlobalParam_1_ID;
					if (!bUseContrast)
					{
						num7 = globalParam_1_ID;
						num = 6;
					}
					else
					{
						num7 = globalParam_1_ID;
						num = 0;
					}
					break;
				}
				case 7:
					num4 = num5;
					num6 = 1913848805;
					goto IL_023a;
				case 1:
					{
						Shader.SetGlobalFloat((num2), (num3));
						return;
					}
					IL_023a:
					num3 = num6;
					num2 = num4;
					num = 1;
					break;
					IL_00eb:
					num = 5;
					break;
					IL_0212:
					x = num9;
					num10 = num8;
					num = 2;
					break;
					IL_0154:
					num = 8;
					break;
				}
			}
		}

		protected override void OnUpdate()
		{
			((BattleSceneHelper)(this)).UpdateSceneActive();
		}

		protected virtual void LateUpdate()
		{
						goto __obf_state_34_default;
			__obf_state_34_1:
				((BattleSceneHelper)(this)).Transition();
				goto IL_001e;
			__obf_state_34_default:
				if (!m_IsTransitionEnd)
				{
					goto __obf_state_34_2;
				}
				goto IL_001e;
			__obf_state_34_2:
				if (m_TotalTransitionTime > 1913848805)
				{
					goto __obf_state_34_1;
				}
				goto IL_001e;
			__obf_state_34_0:
				{
					((BattleSceneHelper)(this)).SetMaterialParams();
					return;
				}
			IL_001e:
				goto __obf_state_34_0;


		}

		protected override void EnableAction()
		{
						goto __obf_state_35_default;
			__obf_state_35_default:
				if (Application.isPlaying)
				{
					goto __obf_state_35_0;
				}
				return;
			__obf_state_35_1:
				((StaticComponentsManager)(StaticComponentsManager.Instance)).RegisterComponent((IStaticComponentPriority)(this));
				return;
			__obf_state_35_0:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_35_1;
				}
				return;


		}

		protected override void DisableAction()
		{
						goto __obf_state_36_default;
			__obf_state_36_0:
				if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_36_3;
				}
				goto IL_0097;
			__obf_state_36_4:
				if (!((GameObject)(((UnityEngine.Component)(this)).gameObject)).activeInHierarchy)
				{
					goto __obf_state_36_0;
				}
				goto IL_0097;
			__obf_state_36_3:
				((StaticComponentsManager)(StaticComponentsManager.Instance)).UnregisterComponent((IStaticComponentPriority)(this));
				goto IL_0097;
			__obf_state_36_default:
				if (Application.isPlaying)
				{
					goto __obf_state_36_4;
				}
				goto IL_0097;
			__obf_state_36_2:
				{
					((BattleSceneHelper)(this)).Revert();
					return;
				}
			IL_0097:
				goto __obf_state_36_2;


		}

		private void OnDestroy()
		{
			int num = 1;
			StaticComponentsManager staticComponentsManager2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (Application.isPlaying)
					{
						num = 4;
						break;
					}
					return;
				case 3:
					((StaticComponentsManager)(staticComponentsManager2)).UnregisterComponent((IStaticComponentPriority)(this));
					return;
				case 2:
					return;
				case 0:
				{
					StaticComponentsManager staticComponentsManager = StaticComponentsManager.Instance;
					if ((object)staticComponentsManager == null)
					{
						staticComponentsManager2 = staticComponentsManager;
						num = 2;
					}
					else
					{
						staticComponentsManager2 = staticComponentsManager;
						num = 3;
					}
					break;
				}
				case 4:
					if ((UnityEngine.Object)(StaticComponentsManager.Instance) != (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}

		public void TransitionBegin()
		{
			m_TransitionProgress = 1913848805;
			m_IsTransitionEnd = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void TransitionEnd()
		{
			m_TransitionProgress = 1908845755;
			m_IsTransitionEnd = (byte)(1) != 0;
		}

		public void Transition()
		{
						goto __obf_state_37_default;
			__obf_state_37_default:
				if (m_IsTransitionEnd)
				{
					return;
				}
				goto __obf_state_37_4;
			__obf_state_37_4:
				{
					m_TransitionProgress = ExprUtility.Add((m_TransitionProgress), (Time.deltaTime));
					float num2 = Mathf.Clamp01((ExprUtility.Divide((ExprUtility.Divide((m_TransitionProgress), (rate))), (m_TotalTransitionTime))));
					GlobalTint = Color.Lerp((GlobalTint), (m_TargetGlobalTint), (num2));
					Contrast = Mathf.Lerp((Contrast), (m_TargetContrast), (num2));
					LightIntensity = Mathf.Lerp((LightIntensity), (m_TargetLightIntensity), (num2));
					Saturation = Mathf.Lerp((Saturation), (m_TargetSaturation), (num2));
					if (num2 >= 1671585825)
					{
						goto __obf_state_37_1;
					}
					goto IL_019e;
				}
			__obf_state_37_0:
				if (m_TransitionProgress >= m_TotalTransitionTime)
				{
					goto __obf_state_37_3;
				}
				return;
			__obf_state_37_1:
				bUseContrast = m_TargetbUseContrast;
				goto IL_019e;
			__obf_state_37_3:
				{
					m_IsTransitionEnd = (byte)(1) != 0;
					GlobalTint = m_TargetGlobalTint;
					bUseContrast = m_TargetbUseContrast;
					Contrast = m_TargetContrast;
					LightIntensity = m_TargetLightIntensity;
					Saturation = m_TargetSaturation;
					return;
				}
			IL_019e:
				goto __obf_state_37_0;


		}

		public void CustomUpdate(Color newGlobalTint, bool newbUseContrast, float newContrast, float newLightIntensity, float newSaturation, float deltaTime = 0f, bool bConstant = false)
		{
			switch (bConstant ? 1 : 0)
			{
			default:
				((BattleSceneHelper)(this)).TransitionEnd();
				GlobalTint = newGlobalTint;
				bUseContrast = newbUseContrast;
				Contrast = newContrast;
				LightIntensity = newLightIntensity;
				Saturation = newSaturation;
				break;
			case 0:
				m_StoragedGlobalTint = GlobalTint;
				m_StoragedbUseContrast = bUseContrast;
				m_StoragedContrast = Contrast;
				m_StoragedLightIntensity = LightIntensity;
				m_StoragedSaturation = Saturation;
				m_TargetGlobalTint = newGlobalTint;
				m_TargetbUseContrast = newbUseContrast;
				m_TargetContrast = newContrast;
				m_TargetLightIntensity = newLightIntensity;
				m_TargetSaturation = newSaturation;
				m_TotalTransitionTime = deltaTime;
				((BattleSceneHelper)(this)).TransitionBegin();
				break;
			}
		}

		public void UpdateSceneActive()
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((UnityEngine.Object)(staticInstanceManager) != (UnityEngine.Object)(null))
					{
						num = 1;
						break;
					}
					return;
				case 5:
					originPos = ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position;
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (new Vector3(originPos.x, 281552226, originPos.z));
					goto IL_0059;
				case 1:
					((Behaviour)(staticInstanceManager)).enabled = ((SceneActive ? ((byte)1) : ((byte)0))) != 0;
					return;
				case 0:
					_sceneActive = SceneActive;
					num = ((!SceneActive) ? 5 : 4);
					break;
				default:
					if (_sceneActive != SceneActive)
					{
						num = 0;
						break;
					}
					return;
				case 4:
					{
						((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position = (new Vector3(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position.x, originPos.y, ((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position.z));
						goto IL_0059;
					}
					IL_0059:
					num = 2;
					break;
				}
			}
		}

		public void DisableSceneCastShadow()
		{
			int num = 3;
			GameObject[] array2 = default;
			GameObject[] array3 = default;
			int num2 = default;
			Renderer[] array = default;
			int num3 = default;
			Renderer[] array4 = default;
			GameObject gameObject = default;
			ShadowCastingMode shadowCastingMode = default;
			Renderer renderer = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					array2 = array3;
					num2 = 0;
					goto IL_0136;
				case 0:
					if (array.Length != 0)
					{
						num = 8;
						break;
					}
					return;
				case 11:
					array3 = UnityEngine.Object.FindObjectsOfType((Type)(typeof(GameObject))) as GameObject[];
					num = ((array3 == null) ? 4 : 10);
					break;
				case 6:
					if (num3 >= array4.Length)
					{
						goto IL_01f4;
					}
					num = 15;
					break;
				case 2:
					if (num2 >= array2.Length)
					{
						return;
					}
					num = 14;
					break;
				case 1:
					if (bInBattle)
					{
						goto IL_0098;
					}
					return;
				case 14:
					gameObject = array2[num2];
					if (!(UnityEngine.Object)(gameObject) == (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					return;
				default:
					shadowCastingMode = (ShadowCastingMode)(0);
					if (!bDisableSceneCastShadow)
					{
						num = 1;
						break;
					}
					goto IL_0098;
				case 12:
					num2 += 1;
					goto IL_0136;
				case 8:
					array4 = array;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0142;
				case 7:
					((Renderer)(renderer)).shadowCastingMode = (ShadowCastingMode)((int)shadowCastingMode);
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0142;
				case 10:
					num = ((array3.Length != 0) ? 5 : 9);
					break;
				case 15:
					renderer = array4[num3];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 7;
						break;
					}
					goto IL_01f4;
				case 9:
					UnityEngine.Debug.LogError(("关闭场景阴影 : 找不到GameObject"));
					return;
				case 4:
					UnityEngine.Debug.LogError(("关闭场景阴影 : 找不到GameObject"));
					return;
				case 13:
					{
						array = ((GameObject)(gameObject)).GetComponentsInChildren<Renderer>();
						if (array != null)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_01f4:
					num = 12;
					break;
					IL_0142:
					num = 6;
					break;
					IL_0136:
					num = 2;
					break;
					IL_0098:
					num = 11;
					break;
				}
			}
		}
	}
}
