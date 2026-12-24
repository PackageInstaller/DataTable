namespace VGame.SimpleTextureSwitcher
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(Renderer))]
	[ExecuteInEditMode]
	public class SimpleTextureSwitcher : MonoBehaviour
	{
		[SerializeField]
		private Texture[] textures;

		[Tooltip("勾选后使用本物体粒子系统的 Start Lifetime 作为播放总时长；不勾选则使用下面手填的总时长")]
		[SerializeField]
		private bool useParticleLifetime;

		[Tooltip("整组图片完整播放一遍所需的总时长（秒）")]
		[SerializeField]
		[Min(0.001f)]
		private float totalDuration = 1908845755;

		[SerializeField]
		private bool loop = (byte)(1) != 0;

		[Tooltip("贴图切换速度曲线：X 轴为归一化时间(0~1)，Y 轴为归一化进度(0~1)。\n默认线性 = 匀速切换；可用自定义曲线实现 前快后慢/缓入缓出 等效果。")]
		[SerializeField]
		private AnimationCurve speedCurve = AnimationCurve.Linear((1913848805), (1913848805), (1908845755), (1908845755));

		[SerializeField]
		private string texturePropertyName = "_MainTex";

		private Renderer targetRenderer;

		private ParticleSystem particleSystemRef;

		private Material cachedSharedMat;

		private MaterialPropertyBlock propertyBlock;

		private int propertyId;

		private bool matHasProperty;

		private int currentIndex;

		private float elapsed;

		private bool isPlaying;

		private float lastParticleTime;

		private bool hasLastParticleTime;

		private bool lastParticleIsPlaying;

		private Texture initialTexture;

		private bool hasCachedInitialTexture;

		private void Awake()
		{
			((SimpleTextureSwitcher)(this)).InitCache();
		}

		private void OnEnable()
		{
			((SimpleTextureSwitcher)(this)).InitCache();
			currentIndex = ExprUtility.Multiply((-1691519837), (0));
			elapsed = 1913848805;
			isPlaying = (byte)(0) != 0;
			hasLastParticleTime = (byte)(0) != 0;
			lastParticleIsPlaying = (byte)(0) != 0;
			hasCachedInitialTexture = (byte)(0) != 0;
			((SimpleTextureSwitcher)(this)).CacheInitialTexture();
			((SimpleTextureSwitcher)(this)).Play();
		}

		private void OnDisable()
		{
			isPlaying = (byte)(0) != 0;
			((SimpleTextureSwitcher)(this)).ClearPropertyBlockOverride();
			hasCachedInitialTexture = (byte)(0) != 0;
			initialTexture = null;
		}

		private void ClearPropertyBlockOverride()
		{
						goto __obf_state_57_default;
			__obf_state_57_2:
				((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(null));
				if (propertyBlock != null)
				{
					goto __obf_state_57_0;
				}
				return;
			__obf_state_57_0:
				((MaterialPropertyBlock)(propertyBlock)).Clear();
				return;
			__obf_state_57_default:
				if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_57_2;


		}

		private void InitCache()
		{
			int num = 11;
			SimpleTextureSwitcher simpleTextureSwitcher8 = default;
			SimpleTextureSwitcher simpleTextureSwitcher6 = default;
			int num3 = default;
			SimpleTextureSwitcher simpleTextureSwitcher4 = default;
			SimpleTextureSwitcher simpleTextureSwitcher7 = default;
			object obj3 = default;
			SimpleTextureSwitcher simpleTextureSwitcher2 = default;
			SimpleTextureSwitcher simpleTextureSwitcher5 = default;
			object obj2 = default;
			while (true)
			{
				SimpleTextureSwitcher simpleTextureSwitcher9;
				string text;
				SimpleTextureSwitcher simpleTextureSwitcher3;
				int num2;
				SimpleTextureSwitcher simpleTextureSwitcher;
				object obj;
				switch (num)
				{
				case 9:
					simpleTextureSwitcher9 = simpleTextureSwitcher8;
					text = texturePropertyName;
					goto IL_01fa;
				case 5:
					simpleTextureSwitcher9 = simpleTextureSwitcher8;
					text = "_MainTex";
					goto IL_01fa;
				case 12:
					simpleTextureSwitcher6.matHasProperty = (byte)num3 != 0;
					if (propertyBlock == null)
					{
						num = 13;
						break;
					}
					goto IL_006a;
				case 0:
					targetRenderer = ((UnityEngine.Component)(this)).GetComponent<Renderer>();
					goto IL_00e3;
				case 10:
					simpleTextureSwitcher3 = simpleTextureSwitcher4;
					num2 = (((Material)(cachedSharedMat)).HasProperty((propertyId)) ? 1 : 0);
					goto IL_024a;
				default:
					if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
					{
						num = 0;
						break;
					}
					goto IL_00e3;
				case 4:
					if ((UnityEngine.Object)(particleSystemRef) == (UnityEngine.Object)(null))
					{
						num = 8;
						break;
					}
					return;
				case 2:
					if (!string.IsNullOrEmpty(texturePropertyName))
					{
						simpleTextureSwitcher8 = this;
						num = 9;
					}
					else
					{
						simpleTextureSwitcher8 = this;
						num = 5;
					}
					break;
				case 8:
					particleSystemRef = ((UnityEngine.Component)(this)).GetComponent<ParticleSystem>();
					return;
				case 6:
					simpleTextureSwitcher7.cachedSharedMat = (Material)obj3;
					if ((UnityEngine.Object)(cachedSharedMat) != (UnityEngine.Object)(null))
					{
						simpleTextureSwitcher4 = this;
						num = 10;
					}
					else
					{
						simpleTextureSwitcher4 = this;
						num = 1;
					}
					break;
				case 13:
					propertyBlock = new MaterialPropertyBlock();
					goto IL_006a;
				case 15:
					simpleTextureSwitcher = simpleTextureSwitcher2;
					obj = null;
					goto IL_0221;
				case 1:
					simpleTextureSwitcher3 = simpleTextureSwitcher4;
					num2 = 0;
					goto IL_024a;
				case 3:
					simpleTextureSwitcher5.propertyId = Shader.PropertyToID((string)(obj2));
					if (!(UnityEngine.Object)(targetRenderer) != (UnityEngine.Object)(null))
					{
						simpleTextureSwitcher2 = this;
						num = 15;
					}
					else
					{
						simpleTextureSwitcher2 = this;
						num = 7;
					}
					break;
				case 14:
					if (useParticleLifetime)
					{
						num = 4;
						break;
					}
					return;
				case 7:
					{
						simpleTextureSwitcher = simpleTextureSwitcher2;
						obj = ((Renderer)(targetRenderer)).sharedMaterial;
						goto IL_0221;
					}
					IL_024a:
					num3 = num2;
					simpleTextureSwitcher6 = simpleTextureSwitcher3;
					num = 12;
					break;
					IL_0221:
					obj3 = obj;
					simpleTextureSwitcher7 = simpleTextureSwitcher;
					num = 6;
					break;
					IL_00e3:
					num = 2;
					break;
					IL_01fa:
					obj2 = text;
					simpleTextureSwitcher5 = simpleTextureSwitcher9;
					num = 3;
					break;
					IL_006a:
					num = 14;
					break;
				}
			}
		}

		private unsafe float GetEffectiveDuration()
		{
			int num = 1;
			ParticleSystem.MinMaxCurve minMaxCurve = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					return totalDuration;
				default:
					num = (useParticleLifetime ? 2 : 6);
					break;
				case 4:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curveMultiplier;
				case 0:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->curveMultiplier;
				case 2:
					num = ((UnityEngine.Object)(particleSystemRef) == (UnityEngine.Object)(null) ? 8 : 9);
					break;
				case 9:
				{
					ParticleSystem.MainModule mainModule = ((ParticleSystem)(particleSystemRef)).main;
					minMaxCurve = ((ParticleSystem.MainModule*)((nint)(&mainModule)))->startLifetime;
					num = ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->mode switch
					{
						ParticleSystemCurveMode.Constant => 5, 
						ParticleSystemCurveMode.TwoConstants => 3, 
						ParticleSystemCurveMode.Curve => 0, 
						ParticleSystemCurveMode.TwoCurves => 4, 
						_ => 7, 
					};
					break;
				}
				case 3:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constantMax;
				case 5:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant;
				case 8:
					return totalDuration;
				case 7:
					return ((ParticleSystem.MinMaxCurve*)((nint)(&minMaxCurve)))->constant;
				}
			}
		}

		private void CacheInitialTexture()
		{
						goto __obf_state_58_default;
			__obf_state_58_2:
				if ((UnityEngine.Object)(cachedSharedMat) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_58_3;
			__obf_state_58_default:
				if (hasCachedInitialTexture)
				{
					return;
				}
				goto __obf_state_58_0;
			__obf_state_58_0:
				if (matHasProperty)
				{
					goto __obf_state_58_2;
				}
				return;
			__obf_state_58_3:
				initialTexture = ((Material)(cachedSharedMat)).GetTexture((propertyId));
				hasCachedInitialTexture = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;


		}

		private void Update()
		{
			int num = 10;
			int num8 = default;
			bool flag2 = default;
			float num4 = default;
			bool flag = default;
			float num5 = default;
			float num3 = default;
			int num7 = default;
			float num6 = default;
			while (true)
			{
				float num2;
				switch (num)
				{
				case 15:
					currentIndex = num8;
					((SimpleTextureSwitcher)(this)).ApplyTexture((currentIndex));
					goto IL_0421;
				case 4:
					elapsed = 1913848805;
					currentIndex = 0;
					isPlaying = (byte)(1) != 0;
					((SimpleTextureSwitcher)(this)).ApplyTexture((currentIndex));
					goto IL_0318;
				case 23:
					flag2 = (byte)(1) != 0;
					goto IL_01c0;
				case 0:
					if (isPlaying)
					{
						num = 21;
						break;
					}
					return;
				case 17:
					flag2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_024a;
				case 1:
					if ((UnityEngine.Object)(particleSystemRef) != (UnityEngine.Object)(null))
					{
						num = 16;
						break;
					}
					goto IL_01b4;
				case 19:
					lastParticleTime = num4;
					lastParticleIsPlaying = flag;
					hasLastParticleTime = (byte)(1) != 0;
					goto IL_02dd;
				case 2:
					elapsed = num5;
					num8 = textures.Length - (1);
					if (currentIndex != num8)
					{
						num = 15;
						break;
					}
					goto IL_0421;
				case 5:
					hasLastParticleTime = (byte)(0) != 0;
					lastParticleIsPlaying = (byte)(0) != 0;
					goto IL_02dd;
				case 3:
					num3 = elapsed / num5;
					goto IL_023e;
				case 20:
					if (num4 < lastParticleTime)
					{
						num = 23;
						break;
					}
					goto IL_01c0;
				case 14:
					currentIndex = num7;
					((SimpleTextureSwitcher)(this)).ApplyTexture((currentIndex));
					return;
				case 11:
					num7 = Mathf.Clamp((Mathf.FloorToInt((ExprUtility.Multiply((Mathf.Clamp01((num6))), (textures.Length))))), (0), (textures.Length - (1)));
					if (num7 != currentIndex)
					{
						num = 14;
						break;
					}
					return;
				default:
					if (textures != null)
					{
						num = 6;
						break;
					}
					return;
				case 9:
					num2 = ((AnimationCurve)(speedCurve)).Evaluate((num3));
					goto IL_04a0;
				case 22:
					num = ((!(elapsed >= num5)) ? 3 : 2);
					break;
				case 7:
					isPlaying = (byte)(0) != 0;
					return;
				case 12:
					num3 = ExprUtility.Divide((Mathf.Repeat((elapsed), (num5))), (num5));
					goto IL_023e;
				case 13:
					if (!lastParticleIsPlaying)
					{
						num = 17;
						break;
					}
					goto IL_024a;
				case 16:
					num4 = ((ParticleSystem)(particleSystemRef)).time;
					flag = ((ParticleSystem)(particleSystemRef)).isPlaying;
					flag2 = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					if (hasLastParticleTime)
					{
						num = 20;
						break;
					}
					goto IL_01c0;
				case 6:
					if (textures.Length == 0)
					{
						return;
					}
					num = 18;
					break;
				case 18:
					if (useParticleLifetime)
					{
						num = 1;
						break;
					}
					goto IL_01b4;
				case 21:
					num5 = Mathf.Max((269102542), (((SimpleTextureSwitcher)(this)).GetEffectiveDuration()));
					elapsed = ExprUtility.Add((elapsed), (Time.deltaTime));
					num = (loop ? 12 : 22);
					break;
				case 8:
					{
						if (speedCurve != null)
						{
							num = 9;
							break;
						}
						num2 = num3;
						goto IL_04a0;
					}
					IL_0421:
					num = 7;
					break;
					IL_02dd:
					num = 0;
					break;
					IL_01b4:
					num = 5;
					break;
					IL_0318:
					num = 19;
					break;
					IL_04a0:
					num6 = num2;
					num = 11;
					break;
					IL_01c0:
					if (flag)
					{
						num = 13;
						break;
					}
					goto IL_024a;
					IL_024a:
					if (flag2)
					{
						num = 4;
						break;
					}
					goto IL_0318;
					IL_023e:
					num = 8;
					break;
				}
			}
		}

		private void ApplyTexture(int index)
		{
			Texture texture = default;
						goto __obf_state_59_default;
			__obf_state_59_0:
				if (textures != null)
				{
					goto __obf_state_59_2;
				}
				return;
			__obf_state_59_4:
				index = Mathf.Clamp((index), (0), (textures.Length - ExprUtility.Xor((-2097817526), (-2097817525))));
				texture = textures[index];
				if ((UnityEngine.Object)(texture) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_59_3;
			__obf_state_59_5:
				if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_59_0;
			__obf_state_59_2:
				if (textures.Length == 0)
				{
					return;
				}
				goto __obf_state_59_4;
			__obf_state_59_default:
				if (matHasProperty)
				{
					goto __obf_state_59_5;
				}
				return;
			__obf_state_59_3:
				((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
				((MaterialPropertyBlock)(propertyBlock)).SetTexture((propertyId), (Texture)(texture));
				((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
				return;


		}

		private void RestoreInitialTexture()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Renderer)(targetRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
					num = ((!(UnityEngine.Object)(initialTexture) != (UnityEngine.Object)(null)) ? 3 : 5);
					break;
				case 3:
					((MaterialPropertyBlock)(propertyBlock)).Clear();
					goto IL_0029;
				case 5:
					((MaterialPropertyBlock)(propertyBlock)).SetTexture((propertyId), (Texture)(initialTexture));
					goto IL_0029;
				case 0:
					if ((UnityEngine.Object)(targetRenderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				default:
					if (matHasProperty)
					{
						num = 0;
						break;
					}
					return;
				case 2:
					{
						((Renderer)(targetRenderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
						return;
					}
					IL_0029:
					num = 2;
					break;
				}
			}
		}

		public void Play()
		{
						goto __obf_state_60_default;
			__obf_state_60_default:
				((SimpleTextureSwitcher)(this)).InitCache();
				if (useParticleLifetime)
				{
					goto __obf_state_60_4;
				}
				goto IL_0060;
			__obf_state_60_4:
				if ((UnityEngine.Object)(particleSystemRef) == (UnityEngine.Object)(null))
				{
					goto __obf_state_60_2;
				}
				goto IL_0060;
			__obf_state_60_3:
				if (textures == null)
				{
					return;
				}
				goto __obf_state_60_5;
			__obf_state_60_2:
				UnityEngine.Debug.LogError(("[SimpleTextureSwitcher] 挂载物体 '" + ((UnityEngine.Object)(this)).name + "' 上没有找到 ParticleSystem 组件，无法获取播放总时长！请挂载粒子系统，或关闭\"使用粒子生命周期\"改为手填总时长。"), (UnityEngine.Object)(this));
				return;
			__obf_state_60_5:
				if (textures.Length != 0)
				{
					goto __obf_state_60_1;
				}
				return;
			__obf_state_60_1:
				{
					currentIndex = 0;
					elapsed = 1913848805;
					isPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					hasLastParticleTime = (byte)(0) != 0;
					lastParticleIsPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((SimpleTextureSwitcher)(this)).ApplyTexture((currentIndex));
					return;
				}
			IL_0060:
				goto __obf_state_60_3;


		}

		public void Pause()
		{
			isPlaying = (byte)(0) != 0;
		}

		public void Stop()
		{
			isPlaying = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			currentIndex = ExprUtility.Multiply((-1691519837), (0));
			elapsed = 1913848805;
			((SimpleTextureSwitcher)(this)).RestoreInitialTexture();
		}

		public void Resume()
		{
						goto __obf_state_61_default;
			__obf_state_61_2:
				if (textures.Length != 0)
				{
					goto __obf_state_61_0;
				}
				return;
			__obf_state_61_default:
				if (textures != null)
				{
					goto __obf_state_61_2;
				}
				return;
			__obf_state_61_0:
				isPlaying = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				return;


		}

		public void SetFrame(int index)
		{
						goto __obf_state_62_default;
			__obf_state_62_default:
				if (textures != null)
				{
					goto __obf_state_62_1;
				}
				return;
			__obf_state_62_1:
				if (textures.Length != 0)
				{
					goto __obf_state_62_0;
				}
				return;
			__obf_state_62_0:
				currentIndex = Mathf.Clamp((index), (0), (textures.Length - (1)));
				elapsed = 1913848805;
				((SimpleTextureSwitcher)(this)).ApplyTexture((currentIndex));
				return;


		}

		public void SetTextures(Texture[] newTextures, bool autoPlay = true)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (textures != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (textures.Length != 0)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					isPlaying = (byte)(1) != 0;
					((SimpleTextureSwitcher)(this)).ApplyTexture((currentIndex));
					return;
				}
				textures = newTextures;
				currentIndex = 0;
				elapsed = 1913848805;
				if (autoPlay)
				{
					num = 0;
					continue;
				}
				return;
			}
		}
	}
}
