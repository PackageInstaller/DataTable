namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	public class PerspectiveRemoval : MonoBehaviour
	{
		public bool editorMode;

		[Space(5f)]
		[Header("只能在局外使用 如果局内需要使用，请联系TA沟通")]
		[Space(10f)]
		[Header("透视矫正中心点(默认头骨)")]
		public Transform centerTransform;

		[Header("透视矫正遮罩1：透视矫正半径")]
		[Range(0.01f, 10f)]
		public float removalRadius = 1908845755;

		[Header("透视矫正遮罩2：矫正上下高度")]
		public float removalStartHeight = -300083321;

		public float removalEndHeight = 2023944136;

		[Header("透视矫正程度")]
		[Range(0f, 1f)]
		public float removalAmount = 1908845755;

		private Transform _centerTransformCache;

		private float _removalRadiusCache;

		private float _removalStartHeightCache;

		private float _removalEndHeightCache;

		private float _removalAmountCache;

		private CharMaterialController charMaterialController;

		[HideInInspector]
		public List<Material> materials = new List<Material>();

		private static string[] shaderNames;

		private void OnEnable()
		{
			int num = 6;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (charMaterialController.CharacterRenderers != null)
					{
						num = 7;
						break;
					}
					return;
				case 2:
					((PerspectiveRemoval)(this)).InitCenterTransform();
					goto IL_013a;
				case 5:
					charMaterialController = ((UnityEngine.Component)(this)).GetComponent<CharMaterialController>();
					num = ((!(UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null)) ? 0 : 4);
					break;
				case 1:
					num = ((!(UnityEngine.Object)(centerTransform) == (UnityEngine.Object)(null)) ? 5 : 3);
					break;
				case 4:
					UnityEngine.Debug.LogError((((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name + " charMaterialController is null"));
					return;
				default:
					if ((UnityEngine.Object)(centerTransform) == (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_013a;
				case 3:
					UnityEngine.Debug.LogWarning((((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name + "没有Bn_Upper_Head点，请模型同学挂载其他点位"));
					return;
				case 7:
					{
						((PerspectiveRemoval)(this)).UpdateMaterialProperties();
						return;
					}
					IL_013a:
					num = 1;
					break;
				}
			}
		}

		private void OnDestroy()
		{
			((PerspectiveRemoval)(this)).ResetProperties();
		}

		private void OnDisable()
		{
			((PerspectiveRemoval)(this)).ResetProperties();
		}

		public void ResetProperties()
		{
			int num = 4;
			CharMaterialController.CharacterRendererData characterRendererData = default;
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (charMaterialController.CharacterRenderers == null)
					{
						return;
					}
					num = 8;
					break;
				case 3:
					if ((UnityEngine.Object)(characterRendererData.renderer) != (UnityEngine.Object)(null))
					{
						num = 2;
						break;
					}
					goto IL_0085;
				case 8:
					characterRenderers = charMaterialController.CharacterRenderers;
					num2 = 0;
					goto IL_0060;
				default:
					if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 5;
					break;
				case 7:
					num2 += 1;
					goto IL_0060;
				case 1:
					characterRendererData = characterRenderers[num2];
					if (characterRendererData.propertyBlock != null)
					{
						num = 3;
						break;
					}
					goto IL_0085;
				case 0:
					num = ((num2 >= characterRenderers.Length) ? 6 : 1);
					break;
				case 2:
					((Renderer)(characterRendererData.renderer)).GetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
					((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetFloat((string)("_RemovalAmount"), (1913848805));
					((Renderer)(characterRendererData.renderer)).SetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
					goto IL_0085;
				case 6:
					{
						charMaterialController = null;
						return;
					}
					IL_0060:
					num = 0;
					break;
					IL_0085:
					num = 7;
					break;
				}
			}
		}

		private void Update()
		{
						goto __obf_state_284_default;
			__obf_state_284_1:
				if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_284_0;
			__obf_state_284_0:
				if (charMaterialController.CharacterRenderers == null)
				{
					return;
				}
				goto __obf_state_284_2;
			__obf_state_284_default:
				if ((UnityEngine.Object)(centerTransform) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_284_1;
			__obf_state_284_2:
				((PerspectiveRemoval)(this)).UpdateMaterialProperties();
				return;


		}

		public void UpdateMaterialProperties()
		{
			CharMaterialController.CharacterRendererData characterRendererData = default;
			int num2 = default;
			CharMaterialController.CharacterRendererData[] characterRenderers = default;
						goto __obf_state_285_default;
			__obf_state_285_0:
				((Renderer)(characterRendererData.renderer)).GetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
				((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetVector((string)("_RemovalCenterPositionWS"), ((Vector4)(((Transform)(centerTransform)).position)));
				((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetFloat((string)("_RemovalAmount"), (removalAmount));
				((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetFloat((string)("_RemovalRadius"), (removalRadius));
				((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetFloat((string)("_RemovalStartHeight"), (((Transform)(centerTransform)).position.y + removalStartHeight));
				((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetFloat((string)("_RemovalEndHeight"), (ExprUtility.Add((((Transform)(centerTransform)).position.y), (removalEndHeight))));
				((Renderer)(characterRendererData.renderer)).SetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
				num2 += 1;
				goto IL_012d;
			__obf_state_285_1:
				if (num2 >= characterRenderers.Length)
				{
					return;
				}
				goto __obf_state_285_2;
			__obf_state_285_default:
				characterRenderers = charMaterialController.CharacterRenderers;
				num2 = 0;
				goto IL_012d;
			__obf_state_285_2:
				{
					characterRendererData = characterRenderers[num2];
					if (characterRendererData.propertyBlock != null)
					{
						goto __obf_state_285_0;
					}
					return;
				}
			IL_012d:
				goto __obf_state_285_1;


		}

		public void InitCenterTransform()
		{
			int num = 2;
			Transform transform = default;
			Transform[] array = default;
			Transform[] array2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					centerTransform = transform;
					return;
				case 10:
					num = ((((UnityEngine.Object)(transform)).name == "Bip01_Head") ? 1 : 4);
					break;
				case 0:
					array = array2;
					num2 = 0;
					goto IL_01c3;
				case 7:
					array2 = ((UnityEngine.Component)(((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).Find((string)("Root")))).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					goto IL_00cd;
				case 9:
					if (num2 >= array.Length)
					{
						return;
					}
					num = 3;
					break;
				case 1:
					centerTransform = transform;
					return;
				case 8:
					num = ((UnityEngine.Object)(((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).Find((string)("Root"))) == (UnityEngine.Object)(null) ? 5 : 7);
					break;
				case 4:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_01c3;
				case 5:
					array2 = ((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).GetComponentsInChildren<Transform>((((byte)(1))) != 0);
					goto IL_00cd;
				default:
					if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 8;
					break;
				case 3:
					{
						transform = array[num2];
						num = ((((UnityEngine.Object)(transform)).name == "Bn_Upper_Head") ? 6 : 10);
						break;
					}
					IL_00cd:
					num = 0;
					break;
					IL_01c3:
					num = 9;
					break;
				}
			}
		}

		public bool IsDirty<T>(T ori, ref T cache)
		{
			if (!EqualityComparer<T>.Default.Equals(ori, cache))
			{
				cache = ori;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		static PerspectiveRemoval()
		{
			string[] array = new string[6];
			array[0] = "ZZZ/Character/NapAvatarBase";
			array[1] = "ZZZ/Character/NapAvatarBaseTranparent";
			array[2] = "ZZZ/Character/NapAvatarBaseVFX";
			array[3] = "ZZZ/Character/NapAvatarEye";
			array[4] = "ZZZ/Character/NapAvatarFace";
			array[5] = "VGame/Character/Glass";
			shaderNames = array;
		}
	}
}
